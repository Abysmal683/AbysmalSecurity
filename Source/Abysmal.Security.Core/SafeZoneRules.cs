using System;
using System.Collections.Generic;

namespace Abysmal.Security.Core
{
    /// <summary>Where a pawn's safe-zone list comes from.</summary>
    public enum SafeZoneMode
    {
        Inherit = 0,
        Own = 1
    }

    /// <summary>S46: per-pawn override of the global safe-zone default.</summary>
    public enum SafeZoneEnabledOverride
    {
        Inherit = 0,
        On = 1,
        Off = 2
    }

    /// <summary>Policy used when no candidate reaches the safe threshold.</summary>
    public enum SafeZoneFallbackPolicy
    {
        BestScore = 0,
        KeepCurrent = 1
    }

    /// <summary>What a calm restore should apply for a remembered previous restriction.</summary>
    public enum SafeZoneRestoreTarget
    {
        Area = 0,
        Unrestricted = 1,
        MissingArea = 2
    }

    /// <summary>Resolved state of one stored safe-zone entry on a concrete map.</summary>
    public enum SafeZoneEntryState
    {
        Ok = 0,
        MissingZone = 1,
        NoSpace = 2
    }

    /// <summary>Normalized global safe-zone weights (0..100 each).</summary>
    public sealed class SafeZoneWeights
    {
        public const int MinWeight = 0;
        public const int MaxWeight = 100;
        public const int DefaultDanger = 40;
        public const int DefaultTemperature = 25;
        public const int DefaultEnvironment = 15;
        public const int DefaultDistance = 20;
        public const int DefaultComfort = 15;

        public int Danger { get; set; } = DefaultDanger;
        public int Temperature { get; set; } = DefaultTemperature;
        public int Environment { get; set; } = DefaultEnvironment;
        public int Distance { get; set; } = DefaultDistance;
        public int Comfort { get; set; } = DefaultComfort;

        public static SafeZoneWeights Default => new SafeZoneWeights();

        public static SafeZoneWeights Clamped(int danger, int temperature, int environment,
            int distance, int comfort = DefaultComfort)
        {
            return new SafeZoneWeights
            {
                Danger = Clamp(danger),
                Temperature = Clamp(temperature),
                Environment = Clamp(environment),
                Distance = Clamp(distance),
                Comfort = Clamp(comfort)
            };
        }

        public static int Clamp(int value)
        {
            if (value < MinWeight)
            {
                return MinWeight;
            }
            if (value > MaxWeight)
            {
                return MaxWeight;
            }
            return value;
        }

        public SafeZoneWeights Clamped()
        {
            return Clamped(Danger, Temperature, Environment, Distance, Comfort);
        }

        public int BaseTotal => Clamp(Danger) + Clamp(Temperature) + Clamp(Environment)
            + Clamp(Distance);

        public int Total => BaseTotal + Clamp(Comfort);
    }

    /// <summary>
    /// One evaluated candidate: every component is a 0..1 safety score (1 = safe).
    /// </summary>
    public sealed class SafeZoneCandidate
    {
        public string Key { get; set; } = "";
        public float Danger { get; set; } = 1f;
        public float Temperature { get; set; } = 1f;
        public float Environment { get; set; } = 1f;
        public float Distance { get; set; } = 1f;
        public float Comfort { get; set; } = 1f;
        public float Food { get; set; }
        public bool EnemyInside { get; set; }
        public float ExternalBonus { get; set; }
    }

    /// <summary>R40: one map-local zone name before cross-map aggregation.</summary>
    public sealed class SafeZoneZoneSource
    {
        public string Name { get; set; } = "";
        public string Label { get; set; } = "";
        public string MapLabel { get; set; } = "";
    }

    /// <summary>R40: one unique zone name aggregated across all maps.</summary>
    public sealed class SafeZoneZoneName
    {
        public string Name { get; set; } = "";
        public string Label { get; set; } = "";
        public List<string> MapLabels { get; set; } = new List<string>();
    }

    /// <summary>R39: where safe-zone list/enable edits are written in the Zone Manager.</summary>
    public enum SafeZoneEditScope
    {
        InheritedReadOnly = 0,
        GlobalDefault = 1,
        MapOverride = 2
    }

    /// <summary>R43 S62 / R47 S73: visual states of the unified map link/scope control.</summary>
    public enum SafeZoneScopeControlState
    {
        Unavailable = 0,
        Inherits = 1,
        Override = 2
    }

    /// <summary>R43 S62/R44 S64: entries offered by the scope picker dialog.</summary>
    public enum SafeZoneScopeMenuEntryKind
    {
        ToggleOverride = 0,
        ResetAllOverrides = 2,
        ResetAllPawnOverrides = 3,
        ResetAllMapOverrides = 4,
        ResetPawnOverridesOnMap = 5
    }

    /// <summary>R43 S62/R44 S64: one deterministic entry in the scope picker.</summary>
    public sealed class SafeZoneScopeMenuEntry
    {
        public SafeZoneScopeMenuEntryKind Kind { get; set; }
        public int MapUniqueId { get; set; } = -1;
        public bool Enabled { get; set; }
        public bool Selected { get; set; }
    }

    /// <summary>R39/R46: pure clipboard list override for one pawn+map snapshot.</summary>
    public sealed class SafeZoneClipboardList
    {
        public int MapUniqueId { get; set; }
        public List<string> Names { get; set; } = new List<string>();
        public SafeZoneEnabledOverride EnabledOverride { get; set; } =
            SafeZoneEnabledOverride.Inherit;
    }

    /// <summary>R46 S70 / R47 S76: how a pawn's normal zone resolves on one map.</summary>
    public enum NormalZoneResolutionKind
    {
        None = 0,
        Shared = 1,
        Override = 2
    }

    /// <summary>
    /// R46 S70 / R47 S76: pure effective normal-zone resolution for one pawn+map.
    /// An unlinked map's explicit per-map override wins (including explicit
    /// Unrestricted); a linked map inherits the pawn's shared normal-zone
    /// assignment by area name (an explicit shared Unrestricted included). None
    /// means no saved binding applies and the caller should leave any live
    /// vanilla restriction alone.
    /// </summary>
    public sealed class NormalZoneResolution
    {
        public NormalZoneResolutionKind Kind { get; init; }
        public ZoneBinding? Binding { get; init; }

        public bool HasResolution => Kind != NormalZoneResolutionKind.None;
        public bool IsOverride => Kind == NormalZoneResolutionKind.Override;
        public bool IsShared => Kind == NormalZoneResolutionKind.Shared;
        public bool Unrestricted => Binding == null || Binding.Unrestricted;
    }

    /// <summary>R48 S80: which layer a global apply-to-all normal-zone action edits.</summary>
    public enum NormalZoneApplyAllScope
    {
        Shared = 0,
        MapOverride = 1
    }

    /// <summary>R48 S80: UI mode of the global apply-to-all normal-zone dialog.</summary>
    public enum NormalZoneApplyAllMode
    {
        SharedLinked = 0,
        MapOverrideOnly = 1
    }

    /// <summary>
    /// R48 S80: pure plan for assigning one zone (by name or none) to every pawn
    /// of a map. Shared scope writes each pawn's shared assignment (linked maps
    /// follow); map-override scope writes only per-pawn per-map overrides.
    /// </summary>
    public sealed class NormalZoneApplyAllPlan
    {
        public NormalZoneApplyAllScope Scope { get; init; }
        public bool Unrestricted { get; init; }
        public string AreaName { get; init; } = "";
        public bool TouchesSharedConfig { get; init; }
    }

    /// <summary>R39 / R47 S76: pure snapshot of one pawn's complete zone configuration.</summary>
    public sealed class PawnZoneClipboardSnapshot
    {
        public string SourceLabel { get; set; } = "";
        public bool HasSharedNormalZone { get; set; }
        public bool SharedNormalZoneUnrestricted { get; set; }
        public string SharedNormalZoneArea { get; set; } = "";
        public List<ZoneBinding> Bindings { get; set; } = new List<ZoneBinding>();
        public List<SafeZoneClipboardList> SafeLists { get; set; } =
            new List<SafeZoneClipboardList>();
    }

    /// <summary>Selection result: chosen key, score and why it was chosen.</summary>
    public sealed class SafeZoneDecision
    {
        public string Key { get; set; } = "";
        public float Score { get; set; }
        public bool HasSelection { get; set; }
        public bool Changed { get; set; }
        public bool Safe { get; set; }
        public bool Fallback { get; set; }
        public bool CurrentMatched { get; set; }
        public bool CurrentSafe { get; set; }
    }

    /// <summary>
    /// Pure safe-zone evaluator: list normalization, effective list resolution,
    /// normalized component scores, weighted score and selection with list-order
    /// tie-break and fallback. No game-engine types.
    /// </summary>
    public static partial class SafeZoneRules
    {
        public const int MaxZones = 5;
        public const string HomeKey = "home";
        public const string HomeName = "Home";
        public const int UnsetMapUniqueId = -1;

        public const float DefaultSafeThreshold = 0.5f;
        public const float DefaultDangerThreshold = 0.5f;
        public const float DefaultDangerCapacity = 3f;
        public const float DefaultDistanceRange = 60f;
        public const float DefaultTemperatureTolerance = 15f;
        public const float EnvironmentRoofWeight = 0.4f;
        public const float EnvironmentLightWeight = 0.3f;
        public const float EnvironmentTerrainWeight = 0.3f;
        public const float DefaultAreaCapacity = 120f;
        public const float DefaultBuildingCapacity = 12f;
        public const float DefaultItemCapacity = 24f;
        public const float DefaultFoodCapacity = 24f;
        public const float DefaultBedCapacity = 6f;
        public const float ComfortAreaWeight = 0.30f;
        public const float ComfortBuildingWeight = 0.25f;
        public const float ComfortItemWeight = 0.15f;
        public const float ComfortFoodWeight = 0.20f;
        public const float ComfortBedWeight = 0.10f;
        public const float EnemyInsideScoreMultiplier = 0.25f;
        public const float ScoreTieEpsilon = 0.0001f;

        /// <summary>
        /// S27 entry state on the current map: missing area means the named zone is
        /// absent on this map; an existing area with zero cells has no space.
        /// </summary>
        public static SafeZoneEntryState ResolveEntryState(bool hasArea, int cellCount)
        {
            if (!hasArea)
            {
                return SafeZoneEntryState.MissingZone;
            }
            if (cellCount <= 0)
            {
                return SafeZoneEntryState.NoSpace;
            }
            return SafeZoneEntryState.Ok;
        }

        /// <summary>
        /// Assignment rule: a missing candidate list never applies; no automatic
        /// assignment happens without a genuine threat need (explicit apply passes
        /// true); a matched safe current zone is always a no-op. R19: an unsafe
        /// current zone only falls back when a real threat need exists, so calm
        /// periodic/load triggers cannot reassign pawns in bulk.
        /// </summary>
        public static bool ShouldAssign(bool hasSelection, bool currentMatched,
            bool currentSafe, bool hasThreatNeed)
        {
            if (!hasSelection || !hasThreatNeed)
            {
                return false;
            }
            if (currentMatched && currentSafe)
            {
                return false;
            }
            return true;
        }

        /// <summary>
        /// S41: combined master and already-resolved per-pawn flag.
        /// </summary>
        public static bool IsEnabled(bool masterEnabled, bool pawnEnabled = true)
        {
            return masterEnabled && pawnEnabled;
        }

        /// <summary>S46: invalid override values fall back to Inherit.</summary>
        public static SafeZoneEnabledOverride NormalizeEnabledOverride(
            SafeZoneEnabledOverride value)
        {
            if (value == SafeZoneEnabledOverride.On || value == SafeZoneEnabledOverride.Off)
            {
                return value;
            }
            return SafeZoneEnabledOverride.Inherit;
        }

        /// <summary>
        /// S45/S46: effective enabled state = explicit per-pawn override when not
        /// Inherit, otherwise the global default. A global toggle never rewrites an
        /// explicit override.
        /// </summary>
        public static bool IsEnabled(bool globalDefault,
            SafeZoneEnabledOverride pawnOverride)
        {
            switch (NormalizeEnabledOverride(pawnOverride))
            {
                case SafeZoneEnabledOverride.On:
                    return true;
                case SafeZoneEnabledOverride.Off:
                    return false;
                default:
                    return globalDefault;
            }
        }

        /// <summary>
        /// R39 / R47 S73 layered enabled: pawn enable override ?? present map
        /// enabledDefault (unlinked map) ?? shared global default (linked map).
        /// </summary>
        public static bool IsEnabled(bool globalDefault, bool hasMapOverride,
            bool mapEnabledDefault, SafeZoneEnabledOverride pawnOverride)
        {
            bool inherited = UseMapOverride(hasMapOverride)
                ? mapEnabledDefault
                : globalDefault;
            return IsEnabled(inherited, pawnOverride);
        }

        /// <summary>
        /// S42: a remembered pawn under safe mode restores its pre-safe area when
        /// drafted (draft has no influence); the memory is kept for undraft.
        /// </summary>
        public static bool ShouldRestoreForDraft(bool masterEnabled, bool drafted,
            bool hasMemory)
        {
            return IsEnabled(masterEnabled) && drafted && hasMemory;
        }

        /// <summary>
        /// S42: after undraft, a remembered pawn reactivates safe mode when a threat
        /// is present and the master switch is on.
        /// </summary>
        public static bool ShouldReactivateAfterDraft(bool masterEnabled, bool drafted,
            bool hasMemory, bool threatPresent)
        {
            return IsEnabled(masterEnabled) && !drafted && hasMemory && threatPresent;
        }

        /// <summary>S42: a draft restore keeps the remembered area for undraft; calm clears it.</summary>
        public static bool ShouldClearMemoryAfterRestore(bool draftRestore)
        {
            return !draftRestore;
        }

        /// <summary>
        /// S39b: calm trigger is the falling edge of the map threat state
        /// (initialized map had real threats and the fresh snapshot has none).
        /// </summary>
        public static bool IsCalmTransition(bool initialized, bool previousThreatPresent,
            bool currentThreatPresent)
        {
            return initialized && previousThreatPresent && !currentThreatPresent;
        }

        /// <summary>S39a: only the first safe-mode assignment remembers the previous area.</summary>
        public static bool ShouldRememberPreviousArea(bool hasMemory)
        {
            return !hasMemory;
        }

        /// <summary>S39a/S39b: a remembered pawn restores only while the map is calm.</summary>
        public static bool ShouldRestoreRememberedArea(bool hasMemory, bool threatPresent)
        {
            return hasMemory && !threatPresent;
        }

        /// <summary>
        /// S39a: no previous area -> unrestricted; deleted remembered area -> behave
        /// like vanilla deletion (unrestricted); live remembered area -> restore it.
        /// </summary>
        public static SafeZoneRestoreTarget ResolveRestoreTarget(bool hadArea,
            bool areaResolved)
        {
            if (!hadArea)
            {
                return SafeZoneRestoreTarget.Unrestricted;
            }
            return areaResolved
                ? SafeZoneRestoreTarget.Area
                : SafeZoneRestoreTarget.MissingArea;
        }

        public const int ThreatSnapshotMaxAgeTicks = 250;

        /// <summary>
        /// S35: only a live hostile enemy or manhunter pawn present on the map is a
        /// real threat. Fires, neutral/ambient animals and non-pawn attack targets
        /// never create a threat need.
        /// </summary>
        public static bool IsRealThreat(bool isPawn, bool hostileToPlayer, bool manhunter,
            bool dead, bool spawned)
        {
            if (!isPawn || dead || !spawned)
            {
                return false;
            }
            return hostileToPlayer || manhunter;
        }

        /// <summary>
        /// B1 S2: visibility/detection gate for a threat. A visible pawn is active
        /// even without detection; an invisible pawn is active only once detected.
        /// </summary>
        public static bool IsThreatVisible(bool invisible, bool detected)
        {
            return !invisible || detected;
        }

        /// <summary>
        /// B1 S1/S2: strict active threat classification. Keeps IsRealThreat
        /// (pawn, spawned, alive, hostile or manhunter) and additionally rejects
        /// downed, sleeping, unconscious, dormant/inactive and invisible undetected
        /// pawns. Visible or detected threats remain active.
        /// </summary>
        public static bool IsActiveThreat(bool isPawn, bool hostileToPlayer,
            bool manhunter, bool dead, bool spawned, bool downed, bool sleeping,
            bool unconscious, bool dormantOrInactive, bool invisible, bool detected)
        {
            if (!IsRealThreat(isPawn, hostileToPlayer, manhunter, dead, spawned))
            {
                return false;
            }
            if (downed || sleeping || unconscious || dormantOrInactive)
            {
                return false;
            }
            return IsThreatVisible(invisible, detected);
        }

        /// <summary>
        /// B1 S1: a threat point only triggers a safe zone when its cell is inside
        /// a resolved safe-zone area and the map reports the cell as standable /
        /// traversable (adapter passes the map standable flag; pure input).
        /// </summary>
        public static bool IsThreatCellInSafeZone(bool insideArea, bool standable)
        {
            return insideArea && standable;
        }

        /// <summary>
        /// B1 S1: strict safe-zone trigger need. At least one active in-area
        /// standable threat point and at least one resolved eligible safe-zone area
        /// are required; no resolved candidate area means no trigger.
        /// </summary>
        public static bool HasThreatNeed(int activeThreatsInSafeZone,
            bool hasResolvedArea)
        {
            return hasResolvedArea && activeThreatsInSafeZone > 0;
        }

        public static bool HasThreatNeed(int threatCount)
        {
            return threatCount > 0;
        }

        /// <summary>
        /// S35: cached map threat snapshots are only valid within the TTL and when
        /// the tick did not move backwards (reload/new game); stale snapshots are
        /// rebuilt instead of leaking old threats into calm periods.
        /// </summary>
        public static bool IsThreatSnapshotFresh(int builtTick, int currentTick,
            int maxAge = ThreatSnapshotMaxAgeTicks)
        {
            if (builtTick < 0 || currentTick < builtTick || maxAge <= 0)
            {
                return false;
            }
            return currentTick - builtTick < maxAge;
        }

        public static float Clamp01(float value)
        {
            if (float.IsNaN(value))
            {
                return 0f;
            }
            if (value < 0f)
            {
                return 0f;
            }
            if (value > 1f)
            {
                return 1f;
            }
            return value;
        }

        public static float WeightedScore(float danger, float temperature, float environment,
            float distance, SafeZoneWeights? weights = null, float externalBonus = 0f)
        {
            // Legacy four-component overload keeps its original normalization so
            // callers without comfort input keep their previous scores.
            SafeZoneWeights normalized = (weights ?? SafeZoneWeights.Default).Clamped();
            int total = normalized.BaseTotal;
            if (total <= 0)
            {
                return Clamp01(externalBonus);
            }
            float weighted = Clamp01(danger) * normalized.Danger
                + Clamp01(temperature) * normalized.Temperature
                + Clamp01(environment) * normalized.Environment
                + Clamp01(distance) * normalized.Distance;
            return Clamp01(weighted / total + (float.IsNaN(externalBonus) ? 0f : externalBonus));
        }

        public static float WeightedScore(float danger, float temperature, float environment,
            float distance, float comfort, SafeZoneWeights? weights = null,
            float externalBonus = 0f, bool enemyInside = false)
        {
            SafeZoneWeights normalized = (weights ?? SafeZoneWeights.Default).Clamped();
            int total = normalized.Total;
            float score;
            if (total <= 0)
            {
                score = Clamp01(externalBonus);
            }
            else
            {
                float weighted = Clamp01(danger) * normalized.Danger
                    + Clamp01(temperature) * normalized.Temperature
                    + Clamp01(environment) * normalized.Environment
                    + Clamp01(distance) * normalized.Distance
                    + Clamp01(comfort) * normalized.Comfort;
                score = Clamp01(weighted / total
                    + (float.IsNaN(externalBonus) ? 0f : externalBonus));
            }
            if (enemyInside)
            {
                score = Clamp01(score * EnemyInsideScoreMultiplier);
            }
            return score;
        }

        public static float WeightedScore(SafeZoneCandidate? candidate, SafeZoneWeights? weights)
        {
            if (candidate == null)
            {
                return 0f;
            }
            return WeightedScore(candidate.Danger, candidate.Temperature, candidate.Environment,
                candidate.Distance, candidate.Comfort, weights, candidate.ExternalBonus,
                candidate.EnemyInside);
        }

        public static bool IsSafe(SafeZoneCandidate? candidate, SafeZoneWeights? weights = null,
            float safeThreshold = DefaultSafeThreshold,
            float dangerThreshold = DefaultDangerThreshold)
        {
            if (candidate == null || candidate.EnemyInside)
            {
                return false;
            }
            return WeightedScore(candidate, weights) >= safeThreshold
                && Clamp01(candidate.Danger) >= dangerThreshold;
        }

        public static SafeZoneDecision Select(string? currentKey,
            IReadOnlyList<SafeZoneCandidate>? candidates, SafeZoneWeights? weights = null,
            float safeThreshold = DefaultSafeThreshold,
            SafeZoneFallbackPolicy fallback = SafeZoneFallbackPolicy.BestScore,
            float dangerThreshold = DefaultDangerThreshold)
        {
            SafeZoneDecision decision = new SafeZoneDecision
            {
                Key = currentKey ?? "",
                HasSelection = false,
                Changed = false,
                Safe = false,
                Fallback = false,
                CurrentMatched = false,
                CurrentSafe = false,
                Score = 0f
            };
            if (candidates == null || candidates.Count == 0)
            {
                return decision;
            }
            int currentIndex = -1;
            int bestIndex = -1;
            float bestScore = -1f;
            float bestComfort = -1f;
            float bestFood = -1f;
            bool currentSafe = false;
            bool bestSafe = false;
            for (int i = 0; i < candidates.Count; i++)
            {
                SafeZoneCandidate? candidate = candidates[i];
                if (candidate == null)
                {
                    continue;
                }
                float score = WeightedScore(candidate, weights);
                bool safe = IsSafe(candidate, weights, safeThreshold, dangerThreshold);
                if (currentIndex < 0 && !string.IsNullOrEmpty(currentKey)
                    && string.Equals(candidate.Key ?? "", currentKey,
                        StringComparison.OrdinalIgnoreCase))
                {
                    currentIndex = i;
                    currentSafe = safe;
                    decision.Score = score;
                }
                // Higher score wins; on an equal-score tie higher food wins, then
                // richer comfort, then the earlier list entry wins (S43).
                bool better = bestIndex < 0
                    || score > bestScore + ScoreTieEpsilon
                    || (Math.Abs(score - bestScore) <= ScoreTieEpsilon
                        && (candidate.Food > bestFood + ScoreTieEpsilon
                            || (Math.Abs(candidate.Food - bestFood) <= ScoreTieEpsilon
                                && candidate.Comfort > bestComfort + ScoreTieEpsilon)));
                if (better)
                {
                    bestIndex = i;
                    bestScore = score;
                    bestComfort = candidate.Comfort;
                    bestFood = candidate.Food;
                    bestSafe = safe;
                }
            }
            decision.CurrentMatched = currentIndex >= 0;
            decision.CurrentSafe = currentIndex >= 0 && currentSafe;
            if (currentIndex >= 0 && currentSafe)
            {
                decision.Key = candidates[currentIndex]!.Key ?? "";
                decision.HasSelection = true;
                decision.Changed = !string.Equals(decision.Key, currentKey,
                    StringComparison.OrdinalIgnoreCase);
                decision.Safe = true;
                decision.Fallback = false;
                return decision;
            }
            if (bestIndex < 0)
            {
                return decision;
            }
            if (!bestSafe && fallback == SafeZoneFallbackPolicy.KeepCurrent && currentIndex >= 0)
            {
                decision.Key = candidates[currentIndex]!.Key ?? "";
                decision.Score = WeightedScore(candidates[currentIndex], weights);
                decision.HasSelection = true;
                decision.Changed = false;
                decision.Safe = false;
                decision.Fallback = true;
                return decision;
            }
            decision.Key = candidates[bestIndex]!.Key ?? "";
            decision.Score = bestScore;
            decision.HasSelection = true;
            decision.Changed = !string.Equals(decision.Key, currentKey ?? "",
                StringComparison.OrdinalIgnoreCase);
            decision.Safe = bestSafe;
            decision.Fallback = !bestSafe;
            return decision;
        }

        /// <summary>
        /// R39: eligibility keeps only the player/caravan/no-map and explicit
        /// draft guards; mental state, downed and incapable pawns still receive
        /// the allowed area so they head to the safe zone on recovery.
        /// </summary>
        public static bool CanAutoAssign(bool isFreeColonist, bool isPrisoner, bool drafted,
            bool inMentalState, bool spawned, bool hasMap, bool worldPawn,
            bool downed = false, bool incapable = false)
        {
            if (!isFreeColonist || isPrisoner || drafted)
            {
                return false;
            }
            if (!spawned || !hasMap || worldPawn)
            {
                return false;
            }
            return true;
        }

        public static bool IsMapUsable(bool hasMap, bool disposed)
        {
            return hasMap && !disposed;
        }

        public static float DangerScore(float threatLoad,
            float capacity = DefaultDangerCapacity)
        {
            if (float.IsNaN(threatLoad))
            {
                return 0f;
            }
            if (float.IsInfinity(threatLoad) || threatLoad >= capacity)
            {
                return 0f;
            }
            if (threatLoad <= 0f)
            {
                return 1f;
            }
            if (capacity <= 0f)
            {
                return 0f;
            }
            return Clamp01(1f - threatLoad / capacity);
        }

        public static float TemperatureScore(float temperature, float comfortMin,
            float comfortMax, float tolerance = DefaultTemperatureTolerance)
        {
            if (float.IsNaN(temperature) || float.IsNaN(comfortMin)
                || float.IsNaN(comfortMax))
            {
                return 0f;
            }
            if (comfortMax < comfortMin)
            {
                float swap = comfortMin;
                comfortMin = comfortMax;
                comfortMax = swap;
            }
            if (temperature >= comfortMin && temperature <= comfortMax)
            {
                return 1f;
            }
            if (tolerance <= 0f)
            {
                return 0f;
            }
            float distance = temperature < comfortMin
                ? comfortMin - temperature
                : temperature - comfortMax;
            return Clamp01(1f - distance / tolerance);
        }

        public static float DistanceScore(float distance,
            float maxDistance = DefaultDistanceRange)
        {
            if (float.IsNaN(distance) || distance <= 0f)
            {
                return float.IsNaN(distance) ? 0f : 1f;
            }
            if (maxDistance <= 0f)
            {
                return 0f;
            }
            return Clamp01(1f - distance / maxDistance);
        }

        public static float EnvironmentScore(float roofedFraction, float lightFraction,
            float standableFraction)
        {
            return Clamp01(EnvironmentRoofWeight * Clamp01(roofedFraction)
                + EnvironmentLightWeight * Clamp01(lightFraction)
                + EnvironmentTerrainWeight * Clamp01(standableFraction));
        }

        public static float FoodScore(int foodCount, float capacity = DefaultFoodCapacity)
        {
            if (float.IsNaN(capacity) || capacity <= 0f || foodCount <= 0)
            {
                return 0f;
            }
            return Clamp01(foodCount / capacity);
        }

        /// <summary>
        /// S40: values bigger and richer areas from cell count plus building, item,
        /// food (ingestible/nutrition) and bed contents. Monotonic in every count.
        /// </summary>
        public static float ComfortScore(int cellCount, int buildingCount, int itemCount,
            int foodCount, int bedCount)
        {
            return Clamp01(ComfortAreaWeight * CountFraction(cellCount, DefaultAreaCapacity)
                + ComfortBuildingWeight * CountFraction(buildingCount, DefaultBuildingCapacity)
                + ComfortItemWeight * CountFraction(itemCount, DefaultItemCapacity)
                + ComfortFoodWeight * FoodScore(foodCount)
                + ComfortBedWeight * CountFraction(bedCount, DefaultBedCapacity));
        }

        private static float CountFraction(int count, float capacity)
        {
            if (count <= 0 || capacity <= 0f)
            {
                return 0f;
            }
            return Clamp01(count / capacity);
        }
    }
}
