using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Abysmal.Security.Core;
using Abysmal.Security.Data;
using RimWorld;
using RimWorld.Planet;
using Verse;
using Verse.AI;

namespace Abysmal.Security.Services
{
    /// <summary>Trigger kinds accepted by the safe-zone runtime.</summary>
    public enum SafeZoneTrigger
    {
        Manual = 0,
        Draft = 1,
        Undraft = 2,
        Threat = 3,
        ThreatChanged = Threat,
        HostileChange = Threat,
        MapChange = 4,
        MapChanged = MapChange,
        Spawn = 5,
        Spawned = Spawn,
        Load = 6,
        Loaded = Load,
        Periodic = 7,
        Calm = 8
    }

    /// <summary>Result of evaluating one pawn's effective safe-zone candidates.</summary>
    public sealed class SafeZoneEvaluation
    {
        public string CurrentKey { get; set; } = "";
        public bool Eligible { get; set; }
        public bool Disabled { get; set; }
        public bool SkippedDraft { get; set; }
        public bool Applied { get; set; }
        public bool RememberedPrevious { get; set; }
        public string PreviousArea { get; set; } = "";
        public int MapUniqueId { get; set; }
        public SafeZoneDecision Decision { get; set; } = new SafeZoneDecision();
    }

    /// <summary>
    /// RimWorld adapter for safe-zone evaluation: cached threat snapshot per map,
    /// normalized candidate scoring, allowed-area application for undrafted free
    /// colonists and trigger processing. Called only from triggers and the 250-tick
    /// game component tick; no per-frame work.
    /// </summary>
    public static partial class SafeZoneService
    {
        private const int PeriodicTicks = 250;
        private const int SampleCells = 16;
        private const float ThreatRadius = 12f;

        private struct ThreatPoint
        {
            public IntVec3 Cell;
            public float Weight;
            public bool Standable;
        }

        private sealed class MapThreatSnapshot
        {
            public int BuiltTick = -1;
            public int HostileCount;
            public int ManhunterCount;
            public int ExcludedDowned;
            public int ExcludedSleeping;
            public int ExcludedUnconscious;
            public int ExcludedInactive;
            public int ExcludedHidden;
            public List<ThreatPoint> Points = new List<ThreatPoint>();
            public Dictionary<Area, AreaContentStats> AreaContents =
                new Dictionary<Area, AreaContentStats>();
        }

        private sealed class AreaContentStats
        {
            public int CellCount;
            public int BuildingCount;
            public int ItemCount;
            public int FoodCount;
            public int BedCount;
            public float Comfort;
            public float Food;
        }

        private sealed class CandidateArea
        {
            public string Key = "";
            public Area Area = null!;
        }

        private sealed class InternalResult
        {
            public SafeZoneEvaluation Public = new SafeZoneEvaluation();
            public Area? CurrentArea;
            public Area? SelectedArea;
            public bool ThreatPresent;
            public int ThreatCount;
            public int HostileCount;
            public int ManhunterCount;
            public int ThreatInAreaCount;
            public int ThreatOutsideAreaCount;
            public int ThreatNonStandableCount;
            public int ExcludedDowned;
            public int ExcludedSleeping;
            public int ExcludedUnconscious;
            public int ExcludedInactive;
            public int ExcludedHidden;
            public int SnapshotTick = -1;
            public int SnapshotAgeTicks;
            public string CandidateScores = "";
            public string Weights = "";
        }

        private static ConditionalWeakTable<Map, MapThreatSnapshot> threatSnapshots =
            new ConditionalWeakTable<Map, MapThreatSnapshot>();

        private static bool SummaryLogEnabled => AbysmalSecurityLog.SafeZoneSummaryEnabled;

        private static bool VerboseLogEnabled => AbysmalSecurityLog.SafeZoneVerboseEnabled;

        private static bool IsPawnEnabled(AbysmalSecurityGameComponent? component,
            PawnSafeZoneRecord? entry, int mapUniqueId)
        {
            return AbysmalSecuritySettings.SafeZoneFeatureEnabled
                && SafeZoneStore.CopyEffectivePawnEnabled(component, entry,
                    mapUniqueId);
        }

        private static bool HasAnyEnabledSource()
        {
            if (!AbysmalSecuritySettings.SafeZoneFeatureEnabled)
            {
                return false;
            }
            if (SafeZoneStore.CopyDefaultEnabled())
            {
                return true;
            }
            AbysmalSecurityGameComponent? component = AbysmalSecurityGameComponent.GetOrCreate();
            if (component == null)
            {
                return false;
            }
            if (component.safeZoneMapOverrides != null)
            {
                for (int i = 0; i < component.safeZoneMapOverrides.Count; i++)
                {
                    SafeZoneMapOverride? mapOverride = component.safeZoneMapOverrides[i];
                    if (mapOverride != null && mapOverride.enabledDefault)
                    {
                        return true;
                    }
                }
            }
            if (component.entries == null)
            {
                return false;
            }
            for (int i = 0; i < component.entries.Count; i++)
            {
                PawnSafeZoneRecord? entry = component.entries[i];
                if (entry == null)
                {
                    continue;
                }
                if (entry.safeZoneMapLists == null)
                {
                    continue;
                }
                for (int m = 0; m < entry.safeZoneMapLists.Count; m++)
                {
                    PawnSafeZoneList? mapList = entry.safeZoneMapLists[m];
                    if (mapList != null && SafeZoneRules.NormalizeEnabledOverride(
                            mapList.enabledOverride) == SafeZoneEnabledOverride.On)
                    {
                        return true;
                    }
                }
            }
            return false;
        }

        private static void LogMessage(string message)
        {
            if (!SummaryLogEnabled)
            {
                return;
            }
            AbysmalSecurityLog.SafeZone("[SafeZone] " + message);
        }

        private static void LogVerbose(string message)
        {
            if (!VerboseLogEnabled)
            {
                return;
            }
            AbysmalSecurityLog.SafeZoneVerbose("[SafeZone] " + message);
        }

        private static string PawnName(Pawn? pawn)
        {
            if (pawn == null)
            {
                return "-";
            }
            string label = pawn.LabelShort;
            return string.IsNullOrEmpty(label) ? pawn.GetUniqueLoadID() : label;
        }

        private static void LogSkip(Pawn pawn, SafeZoneTrigger trigger, string reason,
            InternalResult? result, string? source = null)
        {
            if (!VerboseLogEnabled)
            {
                return;
            }
            string detail = "pawn=" + PawnName(pawn) + " trigger=" + trigger
                + " skip=" + reason;
            if (!string.IsNullOrEmpty(source))
            {
                detail += " source=" + source;
            }
            if (result != null)
            {
                SafeZoneEvaluation evaluation = result.Public;
                detail += " current=" + (string.IsNullOrEmpty(evaluation.CurrentKey)
                        ? "-" : evaluation.CurrentKey)
                    + " target=" + (string.IsNullOrEmpty(evaluation.Decision.Key)
                        ? "-" : evaluation.Decision.Key)
                    + " hasSelection=" + evaluation.Decision.HasSelection
                    + " currentMatched=" + evaluation.Decision.CurrentMatched
                    + " currentSafe=" + evaluation.Decision.CurrentSafe
                    + " score=" + evaluation.Decision.Score.ToString("0.000",
                        System.Globalization.CultureInfo.InvariantCulture)
                    + " fallback=" + evaluation.Decision.Fallback
                    + ThreatDiagnostics(result);
            }
            detail += " drafted=" + pawn.Drafted + " mental=" + pawn.InMentalState
                + " downed=" + pawn.Downed;
            LogVerbose(detail);
        }

        private static void LogAssign(Pawn pawn, SafeZoneTrigger trigger,
            InternalResult result, string? source = null)
        {
            if (!SummaryLogEnabled)
            {
                return;
            }
            string detail = "pawn=" + PawnName(pawn) + " trigger=" + trigger
                + " assign from=" + (string.IsNullOrEmpty(result.Public.CurrentKey)
                    ? "-" : result.Public.CurrentKey)
                + " to=" + (string.IsNullOrEmpty(result.Public.Decision.Key)
                    ? "-" : result.Public.Decision.Key)
                + " area=" + (result.SelectedArea?.Label ?? "-")
                + " score=" + result.Public.Decision.Score.ToString("0.000",
                    System.Globalization.CultureInfo.InvariantCulture)
                + " fallback=" + result.Public.Decision.Fallback
                + " hasSelection=" + result.Public.Decision.HasSelection
                + " currentMatched=" + result.Public.Decision.CurrentMatched
                + " currentSafe=" + result.Public.Decision.CurrentSafe
                + " previous=" + (string.IsNullOrEmpty(result.Public.PreviousArea)
                    ? "-" : result.Public.PreviousArea)
                + " remembered=" + result.Public.RememberedPrevious
                + ThreatDiagnostics(result);
            if (!string.IsNullOrEmpty(source))
            {
                detail += " source=" + source;
            }
            AbysmalSecurityLog.SafeZone("[SafeZone] " + detail);
        }

        private static void LogRestore(Pawn pawn, Map map, SafeZoneTrigger trigger,
            string fromLabel, string toLabel, PawnSafeZoneMemory memory, bool missingArea,
            bool changed, MapThreatSnapshot snapshot)
        {
            if (!SummaryLogEnabled)
            {
                return;
            }
            string detail = "pawn=" + PawnName(pawn) + " trigger=" + trigger
                + " map=" + map.uniqueID + " calm=true restore from=" + fromLabel
                + " to=" + toLabel + " hadArea=" + memory.hadArea
                + " rememberedArea=" + MemoryLabel(memory)
                + " missingArea=" + missingArea + " changed=" + changed
                + " threats=" + snapshot.Points.Count
                + " hostile=" + snapshot.HostileCount
                + " manhunter=" + snapshot.ManhunterCount
                + " snapshotTick=" + snapshot.BuiltTick;
            AbysmalSecurityLog.SafeZone("[SafeZone] " + detail);
        }

        private static void LogDraftRestore(Pawn pawn, Map map, SafeZoneTrigger trigger,
            string fromLabel, string toLabel, PawnSafeZoneMemory memory, bool changed,
            MapThreatSnapshot snapshot)
        {
            if (!SummaryLogEnabled)
            {
                return;
            }
            string detail = "pawn=" + PawnName(pawn) + " trigger=" + trigger
                + " map=" + map.uniqueID + " draft=true draft_restore=true from="
                + fromLabel + " to=" + toLabel + " hadArea=" + memory.hadArea
                + " rememberedArea=" + MemoryLabel(memory)
                + " memoryKept=true changed=" + changed
                + " threats=" + snapshot.Points.Count
                + " hostile=" + snapshot.HostileCount
                + " manhunter=" + snapshot.ManhunterCount
                + " snapshotTick=" + snapshot.BuiltTick;
            AbysmalSecurityLog.SafeZone("[SafeZone] " + detail);
        }

        private static string ThreatDiagnostics(InternalResult result)
        {
            return " threatNeed=" + result.ThreatPresent
                + " threats=" + result.ThreatCount
                + " hostile=" + result.HostileCount
                + " manhunter=" + result.ManhunterCount
                + " threatsInArea=" + result.ThreatInAreaCount
                + " threatsOutsideArea=" + result.ThreatOutsideAreaCount
                + " threatsNonStandable=" + result.ThreatNonStandableCount
                + " excludedDowned=" + result.ExcludedDowned
                + " excludedSleeping=" + result.ExcludedSleeping
                + " excludedUnconscious=" + result.ExcludedUnconscious
                + " excludedInactive=" + result.ExcludedInactive
                + " excludedHidden=" + result.ExcludedHidden
                + " cacheTick=" + result.SnapshotTick
                + " cacheAge=" + result.SnapshotAgeTicks
                + " weights=" + (string.IsNullOrEmpty(result.Weights)
                    ? "-" : result.Weights)
                + " scores=" + (string.IsNullOrEmpty(result.CandidateScores)
                    ? "-" : result.CandidateScores);
        }

        private static int CurrentTick()
        {
            return Find.TickManager != null ? Find.TickManager.TicksGame : 0;
        }

        private static string FormatWeights(SafeZoneWeights weights)
        {
            return weights.Danger + "/" + weights.Temperature + "/"
                + weights.Environment + "/" + weights.Distance + "/" + weights.Comfort;
        }

        private static string AppendCandidateScores(List<CandidateArea> candidates,
            List<SafeZoneCandidate> scored, SafeZoneWeights weights)
        {
            StringBuilder builder = new StringBuilder();
            for (int i = 0; i < scored.Count && i < candidates.Count; i++)
            {
                SafeZoneCandidate candidate = scored[i];
                if (i > 0)
                {
                    builder.Append(';');
                }
                builder.Append(candidates[i].Key);
                builder.Append('=');
                builder.Append(SafeZoneRules.WeightedScore(candidate, weights)
                    .ToString("0.000", System.Globalization.CultureInfo.InvariantCulture));
                builder.Append("[d=");
                builder.Append(candidate.Danger.ToString("0.000",
                    System.Globalization.CultureInfo.InvariantCulture));
                builder.Append(",t=");
                builder.Append(candidate.Temperature.ToString("0.000",
                    System.Globalization.CultureInfo.InvariantCulture));
                builder.Append(",e=");
                builder.Append(candidate.Environment.ToString("0.000",
                    System.Globalization.CultureInfo.InvariantCulture));
                builder.Append(",dist=");
                builder.Append(candidate.Distance.ToString("0.000",
                    System.Globalization.CultureInfo.InvariantCulture));
                builder.Append(",comfort=");
                builder.Append(candidate.Comfort.ToString("0.000",
                    System.Globalization.CultureInfo.InvariantCulture));
                builder.Append(",food=");
                builder.Append(candidate.Food.ToString("0.000",
                    System.Globalization.CultureInfo.InvariantCulture));
                builder.Append(",enemyInside=");
                builder.Append(candidate.EnemyInside);
                builder.Append(']');
            }
            return builder.ToString();
        }

        private static string SkipReason(InternalResult result, bool explicitApply)
        {
            if (result.Public.Disabled)
            {
                return "disabled";
            }
            if (!result.Public.Eligible)
            {
                return "ineligible";
            }
            if (!result.Public.Decision.HasSelection)
            {
                return "no_selection";
            }
            if (result.SelectedArea == null)
            {
                return "unresolved_area";
            }
            if (result.Public.Decision.CurrentMatched && result.Public.Decision.CurrentSafe)
            {
                return "current_safe";
            }
            if (!(result.ThreatPresent || explicitApply))
            {
                return "no_threat_need";
            }
            return "rule_rejected";
        }

        private static bool IsEligiblePawn(Pawn pawn, Map map)
        {
            if (!SafeZoneAssignmentService.IsUsablePawn(pawn) || pawn.Map != map)
            {
                return false;
            }
            bool worldPawn = !pawn.Spawned;
            try
            {
                worldPawn = worldPawn || pawn.IsWorldPawn();
            }
            catch (Exception)
            {
                // IsWorldPawn is an extension with no side effects; keep spawned guard.
            }
            // R39: mental state, downed and incapable pawns still receive the
            // allowed area so they head for the safe zone on recovery.
            return SafeZoneRules.CanAutoAssign(
                pawn.IsFreeColonist,
                pawn.IsPrisoner,
                pawn.Drafted,
                pawn.InMentalState,
                pawn.Spawned,
                pawn.Map != null,
                worldPawn,
                pawn.Downed,
                false);
        }

        private static bool SameArea(Area? left, Area? right)
        {
            if (ReferenceEquals(left, right))
            {
                return true;
            }
            if (left == null || right == null)
            {
                return false;
            }
            if (left.Map != right.Map)
            {
                return false;
            }
            if (left.ID != 0 && left.ID == right.ID)
            {
                return true;
            }
            return string.Equals(left.GetUniqueLoadID(), right.GetUniqueLoadID(),
                StringComparison.Ordinal);
        }
    }
}
