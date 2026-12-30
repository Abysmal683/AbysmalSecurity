using System;
using System.Collections.Generic;
using System.Reflection;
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
    public static partial class SafeZoneService
    {
        private static bool ShouldApply(InternalResult result, bool explicitApply)
        {
            SafeZoneDecision decision = result.Public.Decision;
            if (!result.Public.Eligible || !decision.HasSelection
                || result.SelectedArea == null)
            {
                return false;
            }
            return SafeZoneRules.ShouldAssign(decision.HasSelection, decision.CurrentMatched,
                decision.CurrentSafe, result.ThreatPresent || explicitApply);
        }

        private static InternalResult? EvaluateInternal(Pawn? pawn, bool force)
        {
            if (pawn == null)
            {
                return null;
            }
            InternalResult result = new InternalResult();
            Map? map = pawn.Map;
            AbysmalSecurityGameComponent? component = AbysmalSecurityGameComponent.GetOrCreate();
            PawnSafeZoneRecord? entry = component?.GetEntry(pawn);
            int initialMapId = map != null
                ? map.uniqueID
                : SafeZoneRules.UnsetMapUniqueId;
            if (!IsPawnEnabled(component, entry, initialMapId))
            {
                result.Public.Eligible = false;
                result.Public.Disabled = true;
                result.Public.SkippedDraft = pawn.Drafted;
                result.Public.MapUniqueId = map != null
                    ? map.uniqueID
                    : SafeZoneRules.UnsetMapUniqueId;
                return result;
            }
            if (!SafeZoneRules.IsMapUsable(map != null, map?.Disposed == true)
                || pawn.playerSettings == null)
            {
                result.Public.Eligible = false;
                result.Public.SkippedDraft = pawn.Drafted;
                return result;
            }
            int mapId = map!.uniqueID;
            result.Public.MapUniqueId = mapId;
            result.Public.Eligible = IsEligiblePawn(pawn, map);
            result.Public.SkippedDraft = pawn.Drafted;
            if (!result.Public.Eligible)
            {
                return result;
            }
            MapThreatSnapshot snapshot = GetThreatSnapshot(map, force);
            List<string> globalNames = SafeZoneStore.CopyEffectiveNames();
            InternalResult? evaluated = EvaluateForMap(pawn, map, snapshot, globalNames,
                component, result);
            return evaluated ?? result;
        }

        private static InternalResult? EvaluateForMap(Pawn pawn, Map map,
            MapThreatSnapshot snapshot, List<string> globalNames,
            AbysmalSecurityGameComponent? component, InternalResult? reuse = null)
        {
            InternalResult result = reuse ?? new InternalResult();
            result.Public.MapUniqueId = map.uniqueID;
            result.Public.Eligible = IsEligiblePawn(pawn, map);
            result.Public.SkippedDraft = pawn.Drafted;
            result.ThreatCount = snapshot.Points.Count;
            result.HostileCount = snapshot.HostileCount;
            result.ManhunterCount = snapshot.ManhunterCount;
            result.ExcludedDowned = snapshot.ExcludedDowned;
            result.ExcludedSleeping = snapshot.ExcludedSleeping;
            result.ExcludedUnconscious = snapshot.ExcludedUnconscious;
            result.ExcludedInactive = snapshot.ExcludedInactive;
            result.ExcludedHidden = snapshot.ExcludedHidden;
            result.SnapshotTick = snapshot.BuiltTick;
            result.SnapshotAgeTicks = CurrentTick() - snapshot.BuiltTick;
            result.ThreatPresent = false;
            if (!result.Public.Eligible)
            {
                return result;
            }
            PawnSafeZoneRecord? entry = component?.GetEntry(pawn);
            if (!IsPawnEnabled(component, entry, map.uniqueID))
            {
                result.Public.Disabled = true;
                result.Public.Eligible = false;
                return result;
            }
            List<string> names = SafeZoneStore.CopyEffectivePawnNames(component, entry,
                map.uniqueID, globalNames);
            List<CandidateArea> candidates = ResolveCandidates(names, map);
            ThreatAreaCounts threatCounts = CountThreatPoints(snapshot, candidates);
            result.ThreatInAreaCount = threatCounts.InAreaStandable;
            result.ThreatOutsideAreaCount = threatCounts.OutsideArea;
            result.ThreatNonStandableCount = threatCounts.InAreaNonStandable;
            result.ThreatPresent = SafeZoneRules.HasThreatNeed(
                threatCounts.InAreaStandable, candidates.Count > 0);
            Area? currentArea = pawn.playerSettings?.AreaRestrictionInPawnCurrentMap;
            result.CurrentArea = currentArea;
            result.Public.CurrentKey = "";
            if (currentArea != null)
            {
                for (int i = 0; i < candidates.Count; i++)
                {
                    if (SameArea(currentArea, candidates[i].Area))
                    {
                        result.Public.CurrentKey = candidates[i].Key;
                        break;
                    }
                }
            }
            if (candidates.Count == 0)
            {
                result.Public.Decision = new SafeZoneDecision
                {
                    Key = result.Public.CurrentKey,
                    HasSelection = false,
                    Changed = false,
                    Safe = false,
                    Fallback = false,
                    Score = 0f
                };
                result.SelectedArea = null;
                result.Weights = "";
                result.CandidateScores = "";
                return result;
            }
            SafeZoneWeights weights = AbysmalSecuritySettings.CurrentSafeZoneWeights;
            List<SafeZoneCandidate> scored = new List<SafeZoneCandidate>(candidates.Count);
            for (int i = 0; i < candidates.Count; i++)
            {
                CandidateArea candidate = candidates[i];
                scored.Add(ScoreCandidate(pawn, map, candidate, snapshot, weights));
            }
            result.Weights = FormatWeights(weights);
            result.CandidateScores = AppendCandidateScores(candidates, scored, weights);
            SafeZoneDecision decision = SafeZoneRules.Select(result.Public.CurrentKey, scored,
                weights);
            result.Public.Decision = decision;
            result.SelectedArea = null;
            if (decision.HasSelection)
            {
                for (int i = 0; i < candidates.Count; i++)
                {
                    if (string.Equals(candidates[i].Key, decision.Key,
                        StringComparison.OrdinalIgnoreCase))
                    {
                        result.SelectedArea = candidates[i].Area;
                        break;
                    }
                }
            }
            return result;
        }

        private sealed class ThreatAreaCounts
        {
            public int InAreaStandable;
            public int InAreaNonStandable;
            public int OutsideArea;
        }

        private static List<CandidateArea> ResolveMapCandidates(Map map)
        {
            List<string> names = new List<string>();
            names.AddRange(SafeZoneStore.CopyEffectiveMapNames(map.uniqueID));
            AbysmalSecurityGameComponent? component = AbysmalSecurityGameComponent.GetOrCreate();
            if (component?.entries != null)
            {
                for (int i = 0; i < component.entries.Count; i++)
                {
                    PawnSafeZoneRecord? entry = component.entries[i];
                    if (entry == null)
                    {
                        continue;
                    }
                    Pawn? pawn = entry.pawn;
                    if (pawn == null || pawn.Map != map)
                    {
                        continue;
                    }
                    PawnSafeZoneList? own = SafeZoneStore.FindPawnMapList(entry,
                        map.uniqueID);
                    if (own == null)
                    {
                        continue;
                    }
                    List<string> ownNames = SafeZoneRules.NormalizeNames(own.names);
                    for (int n = 0; n < ownNames.Count; n++)
                    {
                        names.Add(ownNames[n]);
                    }
                }
            }
            return ResolveCandidates(names, map);
        }

        private static ThreatAreaCounts CountThreatPoints(MapThreatSnapshot snapshot,
            List<CandidateArea> candidates)
        {
            ThreatAreaCounts counts = new ThreatAreaCounts();
            for (int i = 0; i < snapshot.Points.Count; i++)
            {
                ThreatPoint point = snapshot.Points[i];
                bool inside = false;
                for (int c = 0; c < candidates.Count; c++)
                {
                    Area? area = candidates[c].Area;
                    if (area != null && area[point.Cell])
                    {
                        inside = true;
                        break;
                    }
                }
                if (!inside)
                {
                    counts.OutsideArea++;
                    continue;
                }
                if (SafeZoneRules.IsThreatCellInSafeZone(true, point.Standable))
                {
                    counts.InAreaStandable++;
                }
                else
                {
                    counts.InAreaNonStandable++;
                }
            }
            return counts;
        }

        private static bool ComputePawnThreatPresent(Pawn pawn, Map map,
            MapThreatSnapshot snapshot, List<string> globalNames,
            AbysmalSecurityGameComponent? component)
        {
            PawnSafeZoneRecord? entry = component?.GetEntry(pawn);
            List<string> names = SafeZoneStore.CopyEffectivePawnNames(component, entry,
                map.uniqueID, globalNames);
            List<CandidateArea> candidates = ResolveCandidates(names, map);
            ThreatAreaCounts counts = CountThreatPoints(snapshot, candidates);
            return SafeZoneRules.HasThreatNeed(counts.InAreaStandable,
                candidates.Count > 0);
        }

        private static List<CandidateArea> ResolveCandidates(List<string> names, Map map)
        {
            List<CandidateArea> result = new List<CandidateArea>();
            if (names == null || names.Count == 0)
            {
                return result;
            }
            HashSet<string> seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            for (int i = 0; i < names.Count; i++)
            {
                string name = names[i];
                if (string.IsNullOrEmpty(name) || !seen.Add(name))
                {
                    continue;
                }
                Area? area = SafeZoneAssignmentService.ResolveSafeZoneArea(map, name);
                if (area == null)
                {
                    continue;
                }
                result.Add(new CandidateArea { Key = name, Area = area });
            }
            return result;
        }

        private static SafeZoneCandidate ScoreCandidate(Pawn pawn, Map map,
            CandidateArea candidate, MapThreatSnapshot snapshot, SafeZoneWeights weights)
        {
            Area area = candidate.Area;
            List<IntVec3> cells = SampleAreaCells(area, SampleCells);
            float dangerLoad = ThreatLoad(snapshot, area, cells);
            bool enemyInside = ThreatInside(snapshot, area);
            float danger = SafeZoneRules.DangerScore(dangerLoad);
            float temperature = TemperatureScore(pawn, map, cells);
            float environment = EnvironmentScore(map, cells);
            float distance = SafeZoneRules.DistanceScore(
                DistanceToArea(pawn.Position, area, cells));
            AreaContentStats content = GetAreaContentStats(map, area, snapshot);
            float comfort = content.Comfort;
            float food = content.Food;
            SafeZoneRuleContext context = new SafeZoneRuleContext
            {
                Key = candidate.Key,
                AreaLabel = area.Label ?? "",
                Danger = danger,
                Temperature = temperature,
                Environment = environment,
                Distance = distance,
                Comfort = comfort,
                Food = food,
                EnemyInside = enemyInside,
                AreaSize = content.CellCount,
                BuildingCount = content.BuildingCount,
                ItemCount = content.ItemCount,
                FoodCount = content.FoodCount,
                BedCount = content.BedCount,
                BaseScore = SafeZoneRules.WeightedScore(danger, temperature, environment,
                    distance, comfort, weights, 0f, enemyInside)
            };
            float bonus = SafeZoneApi.InvokeRules(pawn, context);
            return new SafeZoneCandidate
            {
                Key = candidate.Key,
                Danger = danger,
                Temperature = temperature,
                Environment = environment,
                Distance = distance,
                Comfort = comfort,
                Food = food,
                EnemyInside = enemyInside,
                ExternalBonus = bonus
            };
        }

        private static bool ApplyResult(Pawn pawn, InternalResult result)
        {
            if (pawn.playerSettings == null || result.SelectedArea == null)
            {
                return false;
            }
            if (SameArea(result.CurrentArea, result.SelectedArea))
            {
                result.Public.Applied = true;
                return false;
            }
            Map? map = pawn.Map;
            if (map == null)
            {
                return false;
            }
            RememberPreviousArea(pawn, map, result.ThreatPresent, out bool saved,
                out string previousLabel);
            result.Public.RememberedPrevious = saved;
            result.Public.PreviousArea = previousLabel;
            string oldKey = result.Public.CurrentKey;
            pawn.playerSettings.AreaRestrictionInPawnCurrentMap = result.SelectedArea;
            result.Public.Applied = true;
            result.Public.Decision.Changed = true;
            SafeZoneApi.RaiseChanged(new SafeZoneChangedEventArgs
            {
                Pawn = pawn,
                Map = map,
                OldKey = oldKey,
                NewKey = result.Public.Decision.Key,
                Score = result.Public.Decision.Score,
                Fallback = result.Public.Decision.Fallback
            });
            return true;
        }

        internal static PawnSafeZoneMemory? FindMemory(PawnSafeZoneRecord? entry, int mapUniqueId)
        {
            if (entry?.safeZoneRestore == null)
            {
                return null;
            }
            for (int i = 0; i < entry.safeZoneRestore.Count; i++)
            {
                PawnSafeZoneMemory memory = entry.safeZoneRestore[i];
                if (memory != null && memory.mapUniqueId == mapUniqueId)
                {
                    return memory;
                }
            }
            return null;
        }

        private static string MemoryLabel(PawnSafeZoneMemory? memory)
        {
            if (memory == null)
            {
                return "-";
            }
            if (!memory.hadArea)
            {
                return "Unrestricted";
            }
            string label = (memory.areaLabel ?? "").Trim();
            if (label.Length > 0)
            {
                return label;
            }
            if (memory.areaId != 0)
            {
                return "Area_" + memory.areaId;
            }
            return string.IsNullOrEmpty(memory.areaUniqueId)
                ? "Area" : memory.areaUniqueId;
        }

        private static string DescribeArea(Area? area)
        {
            if (area == null)
            {
                return "Unrestricted";
            }
            string label = (area.Label ?? "").Trim();
            return label.Length > 0 ? label : "Area_" + area.ID;
        }

        private static PawnSafeZoneMemory? RememberPreviousArea(Pawn pawn, Map map,
            bool threatPresent, out bool saved, out string previousLabel)
        {
            saved = false;
            previousLabel = "Unrestricted";
            AbysmalSecurityGameComponent? component = AbysmalSecurityGameComponent.GetOrCreate();
            PawnSafeZoneRecord? entry = component?.GetOrCreateEntry(pawn);
            if (entry == null)
            {
                return null;
            }
            if (entry.safeZoneRestore == null)
            {
                entry.safeZoneRestore = new List<PawnSafeZoneMemory>();
            }
            PawnSafeZoneMemory? existing = FindMemory(entry, map.uniqueID);
            if (!SafeZoneRules.ShouldRememberPreviousArea(existing != null)
                && existing != null)
            {
                if (threatPresent)
                {
                    existing.threatSeen = true;
                }
                previousLabel = MemoryLabel(existing);
                return existing;
            }
            Area? previous = pawn.playerSettings?.AreaRestrictionInPawnCurrentMap;
            PawnSafeZoneMemory memory = new PawnSafeZoneMemory
            {
                mapUniqueId = map.uniqueID,
                hadArea = previous != null,
                threatSeen = threatPresent
            };
            if (previous != null)
            {
                memory.areaId = previous.ID;
                memory.areaUniqueId = previous.GetUniqueLoadID() ?? "";
                memory.areaLabel = (previous.Label ?? "").Trim();
            }
            entry.safeZoneRestore.Add(memory);
            saved = true;
            previousLabel = MemoryLabel(memory);
            return memory;
        }

        private static bool RestorePawn(Pawn pawn, Map map, PawnSafeZoneRecord entry,
            PawnSafeZoneMemory memory, SafeZoneTrigger trigger,
            MapThreatSnapshot snapshot, bool draftRestore = false)
        {
            if (pawn.playerSettings == null)
            {
                return false;
            }
            Area? current = pawn.playerSettings.AreaRestrictionInPawnCurrentMap;
            string fromLabel = DescribeArea(current);
            Area? target = null;
            bool areaResolved = false;
            if (memory.hadArea)
            {
                target = SafeZoneAssignmentService.ResolveRememberedArea(map, memory);
                areaResolved = target != null;
            }
            SafeZoneRestoreTarget targetKind = SafeZoneRules.ResolveRestoreTarget(
                memory.hadArea, areaResolved);
            bool missingArea = targetKind == SafeZoneRestoreTarget.MissingArea;
            if (targetKind != SafeZoneRestoreTarget.Area)
            {
                target = null;
            }
            string toLabel = DescribeArea(target);
            bool changed = !SameArea(current, target);
            if (changed)
            {
                pawn.playerSettings.AreaRestrictionInPawnCurrentMap = target;
                SafeZoneApi.RaiseChanged(new SafeZoneChangedEventArgs
                {
                    Pawn = pawn,
                    Map = map,
                    OldKey = fromLabel,
                    NewKey = toLabel,
                    Score = 0f,
                    Fallback = false,
                    Restored = true
                });
            }
            if (SafeZoneRules.ShouldClearMemoryAfterRestore(draftRestore))
            {
                entry.safeZoneRestore?.Remove(memory);
            }
            if (draftRestore)
            {
                if (changed || trigger == SafeZoneTrigger.Draft)
                {
                    LogDraftRestore(pawn, map, trigger, fromLabel, toLabel, memory,
                        changed, snapshot);
                }
            }
            else
            {
                LogRestore(pawn, map, trigger, fromLabel, toLabel, memory, missingArea,
                    changed, snapshot);
            }
            return true;
        }

        private static List<IntVec3> SampleAreaCells(Area area, int maxSamples)
        {
            List<IntVec3> cells = new List<IntVec3>();
            if (area == null || maxSamples <= 0)
            {
                return cells;
            }
            int total = area.TrueCount;
            if (total <= 0)
            {
                return cells;
            }
            int step = Math.Max(1, total / maxSamples);
            int index = 0;
            foreach (IntVec3 cell in area.ActiveCells)
            {
                if (index % step == 0 && cells.Count < maxSamples)
                {
                    cells.Add(cell);
                }
                index++;
                if (cells.Count >= maxSamples)
                {
                    break;
                }
            }
            return cells;
        }

        private static float ThreatLoad(MapThreatSnapshot snapshot, Area area,
            List<IntVec3> cells)
        {
            if (snapshot.Points.Count == 0 || cells.Count == 0)
            {
                return 0f;
            }
            float load = 0f;
            for (int i = 0; i < snapshot.Points.Count; i++)
            {
                ThreatPoint point = snapshot.Points[i];
                if (area[point.Cell])
                {
                    load += point.Weight;
                    continue;
                }
                float nearest = float.MaxValue;
                for (int c = 0; c < cells.Count; c++)
                {
                    float distance = cells[c].DistanceTo(point.Cell);
                    if (distance < nearest)
                    {
                        nearest = distance;
                    }
                }
                if (nearest < ThreatRadius)
                {
                    load += point.Weight * (1f - nearest / ThreatRadius);
                }
            }
            return load;
        }

        private static bool ThreatInside(MapThreatSnapshot snapshot, Area area)
        {
            for (int i = 0; i < snapshot.Points.Count; i++)
            {
                ThreatPoint point = snapshot.Points[i];
                if (SafeZoneRules.IsThreatCellInSafeZone(area[point.Cell],
                    point.Standable))
                {
                    return true;
                }
            }
            return false;
        }

        private static float TemperatureScore(Pawn pawn, Map map, List<IntVec3> cells)
        {
            if (cells.Count == 0)
            {
                return 0f;
            }
            FloatRange comfort = GenTemperature.ComfortableTemperatureRange(pawn);
            float total = 0f;
            for (int i = 0; i < cells.Count; i++)
            {
                float temperature;
                if (!GenTemperature.TryGetTemperatureForCell(cells[i], map,
                    out temperature))
                {
                    temperature = GenTemperature.GetTemperatureForCell(cells[i], map);
                }
                total += SafeZoneRules.TemperatureScore(temperature, comfort.min,
                    comfort.max);
            }
            return SafeZoneRules.Clamp01(total / cells.Count);
        }

        private static float EnvironmentScore(Map map, List<IntVec3> cells)
        {
            if (cells.Count == 0)
            {
                return 0f;
            }
            float roofed = 0f;
            float light = 0f;
            float standable = 0f;
            for (int i = 0; i < cells.Count; i++)
            {
                IntVec3 cell = cells[i];
                if (map.roofGrid != null && map.roofGrid.Roofed(cell))
                {
                    roofed += 1f;
                }
                if (map.glowGrid != null)
                {
                    light += SafeZoneRules.Clamp01(
                        map.glowGrid.GroundGlowAt(cell, false, false));
                }
                TerrainDef? terrain = map.terrainGrid?.TerrainAt(cell);
                if (terrain != null && terrain.passability == Traversability.Standable)
                {
                    standable += 1f;
                }
            }
            return SafeZoneRules.EnvironmentScore(roofed / cells.Count, light / cells.Count,
                standable / cells.Count);
        }

        private static AreaContentStats GetAreaContentStats(Map map, Area area,
            MapThreatSnapshot snapshot)
        {
            if (snapshot.AreaContents == null)
            {
                snapshot.AreaContents = new Dictionary<Area, AreaContentStats>();
            }
            if (snapshot.AreaContents.TryGetValue(area, out AreaContentStats? cached)
                && cached != null)
            {
                return cached;
            }
            AreaContentStats stats = new AreaContentStats
            {
                CellCount = Math.Max(0, area.TrueCount)
            };
            if (map.listerThings?.AllThings != null)
            {
                foreach (Thing thing in map.listerThings.AllThings)
                {
                    if (thing == null || thing.Destroyed || thing is Pawn
                        || !area[thing.Position])
                    {
                        continue;
                    }
                    if (thing is Building building)
                    {
                        stats.BuildingCount++;
                        if (building is Building_Bed)
                        {
                            stats.BedCount++;
                        }
                        continue;
                    }
                    ThingDef? def = thing.def;
                    if (def == null)
                    {
                        continue;
                    }
                    int stack = Math.Max(1, thing.stackCount);
                    if (def.IsIngestible)
                    {
                        stats.FoodCount += stack;
                    }
                    else if (def.category == ThingCategory.Item)
                    {
                        stats.ItemCount += stack;
                    }
                }
            }
            stats.Food = SafeZoneRules.FoodScore(stats.FoodCount);
            stats.Comfort = SafeZoneRules.ComfortScore(stats.CellCount,
                stats.BuildingCount, stats.ItemCount, stats.FoodCount, stats.BedCount);
            snapshot.AreaContents[area] = stats;
            return stats;
        }

        private static float DistanceToArea(IntVec3 position, Area area,
            List<IntVec3> cells)
        {
            if (area[position])
            {
                return 0f;
            }
            if (cells.Count == 0)
            {
                return SafeZoneRules.DefaultDistanceRange;
            }
            float nearest = float.MaxValue;
            for (int i = 0; i < cells.Count; i++)
            {
                float distance = position.DistanceTo(cells[i]);
                if (distance < nearest)
                {
                    nearest = distance;
                }
            }
            return nearest;
        }

        private sealed class ThreatBuildStats
        {
            public int HostileCount;
            public int ManhunterCount;
            public int ExcludedDowned;
            public int ExcludedSleeping;
            public int ExcludedUnconscious;
            public int ExcludedInactive;
            public int ExcludedHidden;
        }

        private static class ThreatVisibilityApi
        {
            private static readonly object Gate = new object();
            private static bool resolved;
            private static MethodInfo? isHiddenFromPlayer;
            private static MethodInfo? isPsychologicallyInvisible;
            private static Type? sightstealerType;
            private static FieldInfo? sightstealerLastDetectedTick;

            public static void EnsureResolved()
            {
                if (resolved)
                {
                    return;
                }
                lock (Gate)
                {
                    if (resolved)
                    {
                        return;
                    }
                    resolved = true;
                    try
                    {
                        Type? utility = typeof(Pawn).Assembly.GetType(
                            "RimWorld.InvisibilityUtility", false);
                        if (utility != null)
                        {
                            isHiddenFromPlayer = utility.GetMethod(
                                "IsHiddenFromPlayer",
                                BindingFlags.Public | BindingFlags.Static, null,
                                new[] { typeof(Pawn) }, null);
                            isPsychologicallyInvisible = utility.GetMethod(
                                "IsPsychologicallyInvisible",
                                BindingFlags.Public | BindingFlags.Static, null,
                                new[] { typeof(Pawn) }, null);
                        }
                        sightstealerType = typeof(Pawn).Assembly.GetType(
                            "RimWorld.CompSightstealer", false);
                        if (sightstealerType != null)
                        {
                            sightstealerLastDetectedTick = sightstealerType.GetField(
                                "lastDetectedTick",
                                BindingFlags.Instance | BindingFlags.NonPublic);
                        }
                    }
                    catch (Exception)
                    {
                        isHiddenFromPlayer = null;
                        isPsychologicallyInvisible = null;
                        sightstealerType = null;
                        sightstealerLastDetectedTick = null;
                    }
                }
            }

            public static bool HasInvisibilityApi => isHiddenFromPlayer != null
                || isPsychologicallyInvisible != null;

            public static MethodInfo? HiddenFromPlayerMethod => isHiddenFromPlayer;
            public static MethodInfo? PsychologicallyInvisibleMethod
                => isPsychologicallyInvisible;
            public static Type? SightstealerType => sightstealerType;
            public static FieldInfo? SightstealerLastDetectedTick
                => sightstealerLastDetectedTick;

            public static bool InvokeBool(MethodInfo? method, Pawn pawn)
            {
                if (method == null)
                {
                    return false;
                }
                try
                {
                    object? value = method.Invoke(null, new object[] { pawn });
                    return value is bool flag && flag;
                }
                catch (Exception)
                {
                    return false;
                }
            }
        }

        private static void GetThreatRestState(Pawn pawn, out bool sleeping,
            out bool unconscious)
        {
            sleeping = false;
            unconscious = false;
            try
            {
                bool canBeAwake = pawn.health?.capacities?.CanBeAwake ?? true;
                if (!canBeAwake)
                {
                    unconscious = true;
                    return;
                }
                if (!RestUtility.Awake(pawn))
                {
                    sleeping = true;
                }
            }
            catch (Exception)
            {
                // Missing health/rest APIs fall back to awake.
            }
        }

        private static bool IsThreatInactive(Pawn pawn)
        {
            try
            {
                if (pawn.canBeDormant != null && !pawn.canBeDormant.Awake)
                {
                    return true;
                }
            }
            catch (Exception)
            {
                // Optional dormant API fallback: treat as active.
            }
            try
            {
                if (pawn.activity != null
                    && (!pawn.activity.IsActive || pawn.activity.Deactivated))
                {
                    return true;
                }
            }
            catch (Exception)
            {
                // Optional activity API fallback: treat as active.
            }
            try
            {
                if (RestUtility.IsDeactivated(pawn)
                    || RestUtility.IsSelfShutdown(pawn))
                {
                    return true;
                }
            }
            catch (Exception)
            {
                // Optional mechanoid state API fallback: treat as active.
            }
            return false;
        }

        private static void GetThreatVisibility(Pawn pawn, out bool invisible,
            out bool detected)
        {
            invisible = false;
            detected = true;
            ThreatVisibilityApi.EnsureResolved();
            if (!ThreatVisibilityApi.HasInvisibilityApi)
            {
                return;
            }
            bool hasHidden = ThreatVisibilityApi.HiddenFromPlayerMethod != null;
            bool hidden = hasHidden && ThreatVisibilityApi.InvokeBool(
                ThreatVisibilityApi.HiddenFromPlayerMethod, pawn);
            bool psychologicallyInvisible = ThreatVisibilityApi.InvokeBool(
                ThreatVisibilityApi.PsychologicallyInvisibleMethod, pawn);
            if (!hasHidden && ThreatVisibilityApi.PsychologicallyInvisibleMethod != null)
            {
                hidden = psychologicallyInvisible;
            }
            bool detectedBySightstealer = IsSightstealerDetected(pawn);
            invisible = hidden || (psychologicallyInvisible && !detectedBySightstealer);
            detected = !hidden || detectedBySightstealer;
        }

        private static bool IsSightstealerDetected(Pawn pawn)
        {
            Type? type = ThreatVisibilityApi.SightstealerType;
            FieldInfo? field = ThreatVisibilityApi.SightstealerLastDetectedTick;
            if (type == null || field == null)
            {
                return false;
            }
            try
            {
                List<ThingComp>? comps = pawn.AllComps;
                if (comps == null)
                {
                    return false;
                }
                int tick = CurrentTick();
                for (int i = 0; i < comps.Count; i++)
                {
                    ThingComp? comp = comps[i];
                    if (comp == null || !type.IsInstanceOfType(comp))
                    {
                        continue;
                    }
                    object? value = field.GetValue(comp);
                    if (value is int last && last > 0 && tick >= last
                        && tick - last <= 1200)
                    {
                        return true;
                    }
                }
            }
            catch (Exception)
            {
                // Optional sightstealer detection fallback: rely on visibility.
            }
            return false;
        }

        private static bool IsStandableThreatCell(Map map, IntVec3 cell)
        {
            try
            {
                return cell.InBounds(map) && cell.Standable(map);
            }
            catch (Exception)
            {
                return false;
            }
        }

        private static void LogThreatFilterSummary(Map map, MapThreatSnapshot snapshot)
        {
            if (snapshot.ExcludedDowned + snapshot.ExcludedSleeping
                    + snapshot.ExcludedUnconscious + snapshot.ExcludedInactive
                    + snapshot.ExcludedHidden <= 0)
            {
                return;
            }
            LogVerbose("threat_filter map=" + map.uniqueID
                + " active=" + snapshot.Points.Count
                + " hostile=" + snapshot.HostileCount
                + " manhunter=" + snapshot.ManhunterCount
                + " excludedDowned=" + snapshot.ExcludedDowned
                + " excludedSleeping=" + snapshot.ExcludedSleeping
                + " excludedUnconscious=" + snapshot.ExcludedUnconscious
                + " excludedInactive=" + snapshot.ExcludedInactive
                + " excludedHidden=" + snapshot.ExcludedHidden);
        }

        private static MapThreatSnapshot GetThreatSnapshot(Map map, bool force)
        {
            MapThreatSnapshot? found;
            MapThreatSnapshot snapshot;
            if (threatSnapshots.TryGetValue(map, out found) && found != null)
            {
                snapshot = found;
            }
            else
            {
                snapshot = new MapThreatSnapshot();
                threatSnapshots.Add(map, snapshot);
            }
            int tick = CurrentTick();
            if (force || !SafeZoneRules.IsThreatSnapshotFresh(snapshot.BuiltTick, tick,
                    PeriodicTicks))
            {
                ThreatBuildStats stats = new ThreatBuildStats();
                snapshot.Points = BuildThreatPoints(map, stats);
                snapshot.HostileCount = stats.HostileCount;
                snapshot.ManhunterCount = stats.ManhunterCount;
                snapshot.ExcludedDowned = stats.ExcludedDowned;
                snapshot.ExcludedSleeping = stats.ExcludedSleeping;
                snapshot.ExcludedUnconscious = stats.ExcludedUnconscious;
                snapshot.ExcludedInactive = stats.ExcludedInactive;
                snapshot.ExcludedHidden = stats.ExcludedHidden;
                snapshot.AreaContents = new Dictionary<Area, AreaContentStats>();
                snapshot.BuiltTick = tick;
                LogThreatFilterSummary(map, snapshot);
            }
            return snapshot;
        }

        private static void InvalidateThreatSnapshot(Map? map)
        {
            if (map != null)
            {
                threatSnapshots.Remove(map);
                return;
            }
            threatSnapshots = new ConditionalWeakTable<Map, MapThreatSnapshot>();
        }

        private static List<ThreatPoint> BuildThreatPoints(Map map, ThreatBuildStats stats)
        {
            // S35 + B1 S1/S2: strict active threat set = live hostile enemy pawns
            // or manhunter pawns on this map that are awake, not downed, not
            // dormant/inactive and visible or detected. Fires, neutral animals,
            // non-pawn targets and hidden undetected enemies never create a threat.
            List<ThreatPoint> points = new List<ThreatPoint>();
            Faction? player = Faction.OfPlayer;
            if (map.mapPawns?.AllPawnsSpawned == null)
            {
                return points;
            }
            IReadOnlyList<Pawn> spawned = map.mapPawns.AllPawnsSpawned;
            for (int i = 0; i < spawned.Count; i++)
            {
                Pawn? pawn = spawned[i];
                if (pawn == null || pawn.Map != map)
                {
                    continue;
                }
                bool hostile = player != null && pawn.Faction != null
                    && pawn.Faction.HostileTo(player);
                MentalStateDef? state = pawn.InMentalState ? pawn.MentalStateDef : null;
                bool manhunter = state == MentalStateDefOf.Manhunter
                    || state == MentalStateDefOf.ManhunterPermanent
                    || state == MentalStateDefOf.ManhunterBloodRain;
                if (!SafeZoneRules.IsRealThreat(true, hostile, manhunter, pawn.Dead,
                    pawn.Spawned))
                {
                    continue;
                }
                bool downed = pawn.Downed;
                GetThreatRestState(pawn, out bool sleeping, out bool unconscious);
                bool inactive = IsThreatInactive(pawn);
                GetThreatVisibility(pawn, out bool invisible, out bool detected);
                if (!SafeZoneRules.IsActiveThreat(true, hostile, manhunter, pawn.Dead,
                    pawn.Spawned, downed, sleeping, unconscious, inactive, invisible,
                    detected))
                {
                    if (downed)
                    {
                        stats.ExcludedDowned++;
                    }
                    else if (unconscious)
                    {
                        stats.ExcludedUnconscious++;
                    }
                    else if (sleeping)
                    {
                        stats.ExcludedSleeping++;
                    }
                    else if (inactive)
                    {
                        stats.ExcludedInactive++;
                    }
                    else
                    {
                        stats.ExcludedHidden++;
                    }
                    continue;
                }
                if (hostile)
                {
                    stats.HostileCount++;
                }
                if (manhunter)
                {
                    stats.ManhunterCount++;
                }
                float weight = hostile ? 1.5f : 1f;
                points.Add(new ThreatPoint
                {
                    Cell = pawn.Position,
                    Weight = weight,
                    Standable = IsStandableThreatCell(map, pawn.Position)
                });
            }
            return points;
        }
    }
}
