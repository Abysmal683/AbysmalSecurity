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
    public static partial class SafeZoneService
    {
        private sealed class MapThreatState
        {
            public bool Initialized;
            public bool LastThreatPresent;
        }

        private sealed class DraftState
        {
            public bool Drafted;
        }

        private enum SaveCleanupRestrictionAction
        {
            Keep = 0,
            RestoreRememberedArea = 1,
            ClearUnrestricted = 2
        }

        private static ConditionalWeakTable<Map, MapThreatState> threatStates =
            new ConditionalWeakTable<Map, MapThreatState>();
        private static ConditionalWeakTable<Pawn, DraftState> draftStates =
            new ConditionalWeakTable<Pawn, DraftState>();
        private static int lastMapSignature = int.MinValue;
        private static int lastTickProcessed = -1;
        private static bool? lastSafeFeatureEnabled;

        private static MapThreatState GetThreatState(Map map)
        {
            if (threatStates.TryGetValue(map, out MapThreatState? found) && found != null)
            {
                return found;
            }
            MapThreatState state = new MapThreatState();
            threatStates.Add(map, state);
            return state;
        }

        private static SaveCleanupRestrictionAction DecideRestrictionRelease(
            bool hasRestoreMemory, bool memoryHadArea, bool rememberedAreaResolved,
            bool currentMatchesManagedArea)
        {
            if (hasRestoreMemory)
            {
                return memoryHadArea && rememberedAreaResolved
                    ? SaveCleanupRestrictionAction.RestoreRememberedArea
                    : SaveCleanupRestrictionAction.ClearUnrestricted;
            }
            return currentMatchesManagedArea
                ? SaveCleanupRestrictionAction.ClearUnrestricted
                : SaveCleanupRestrictionAction.Keep;
        }

        public static void Reset()
        {
            threatSnapshots = new ConditionalWeakTable<Map, MapThreatSnapshot>();
            threatStates = new ConditionalWeakTable<Map, MapThreatState>();
            draftStates = new ConditionalWeakTable<Pawn, DraftState>();
            lastMapSignature = int.MinValue;
            lastTickProcessed = -1;
            lastSafeFeatureEnabled = null;
        }

        /// <summary>
        /// Reconciles the safe-zone root gates with live assignments. When the
        /// feature is off (safe-zone root or zones system off), active safe-zone
        /// memories/restrictions are released once back to their remembered area
        /// while all stored configuration stays intact.
        /// Returns whether safe-zone evaluation may run now.
        /// </summary>
        internal static bool ReconcileFeatureState()
        {
            bool enabled = AbysmalSecuritySettings.SafeZoneFeatureEnabled;
            bool? previous = lastSafeFeatureEnabled;
            lastSafeFeatureEnabled = enabled;
            if (!enabled)
            {
                if (previous != false)
                {
                    int released = ReleaseActiveSafeZones();
                    if (released > 0)
                    {
                        LogMessage("feature_disabled released=" + released);
                    }
                }
                return false;
            }
            return true;
        }

        private static int ReleaseActiveSafeZones()
        {
            AbysmalSecurityGameComponent? component = AbysmalSecurityGameComponent.GetOrCreate();
            if (component?.entries == null)
            {
                return 0;
            }
            int released = 0;
            List<string>? globalNames = null;
            for (int i = 0; i < component.entries.Count; i++)
            {
                PawnSafeZoneRecord? entry = component.entries[i];
                Pawn? pawn = entry?.pawn;
                if (pawn == null || pawn.Dead || pawn.Destroyed)
                {
                    continue;
                }
                Map? map = pawn.Map;
                if (map == null || pawn.playerSettings == null)
                {
                    continue;
                }
                PawnSafeZoneMemory? memory = FindMemory(entry, map.uniqueID);
                Area? current = pawn.playerSettings.AreaRestrictionInPawnCurrentMap;
                bool currentMatchesSafe = false;
                if (memory == null && current != null)
                {
                    globalNames ??= SafeZoneStore.CopyEffectiveNames();
                    List<string> names = SafeZoneStore.CopyEffectivePawnNames(
                        component, entry, map.uniqueID, globalNames);
                    List<CandidateArea> candidates = ResolveCandidates(names, map);
                    for (int c = 0; c < candidates.Count; c++)
                    {
                        if (SameArea(current, candidates[c].Area))
                        {
                            currentMatchesSafe = true;
                            break;
                        }
                    }
                }
                if (!SafeZoneFeatureRules.ShouldReleaseSafeZoneRestriction(
                    AbysmalSecuritySettings.SafeZoneFeatureEnabled, memory != null,
                    currentMatchesSafe))
                {
                    continue;
                }
                released++;
                if (memory != null)
                {
                    Area? target = ResolveMemoryRestoreArea(map, memory);
                    SetReleasedArea(pawn, map, target, current);
                    entry!.safeZoneRestore?.Remove(memory);
                }
                else
                {
                    SetReleasedArea(pawn, map, null, current);
                }
            }
            return released;
        }

        /// <summary>
        /// Inside-save cleanup restriction release: restores each pawn's valid
        /// remembered vanilla area from safeZoneRestore when available, otherwise
        /// clears mod-managed safe-zone restrictions to unrestricted and leaves
        /// unmanaged vanilla restrictions untouched. Never mutates or deletes
        /// Area_Allowed/Area_Home zones or map data.
        /// </summary>
        internal static int ReleaseManagedRestrictionsForSaveCleanup()
        {
            AbysmalSecurityGameComponent? component = Current.Game != null
                ? Current.Game.GetComponent<AbysmalSecurityGameComponent>()
                : null;
            if (component?.entries == null)
            {
                return 0;
            }
            int released = 0;
            List<string>? globalNames = null;
            for (int i = 0; i < component.entries.Count; i++)
            {
                PawnSafeZoneRecord? entry = component.entries[i];
                Pawn? pawn = entry?.pawn;
                if (entry == null || pawn == null || pawn.Destroyed
                    || pawn.Map == null || pawn.playerSettings == null)
                {
                    continue;
                }
                Map map = pawn.Map;
                Area? current = pawn.playerSettings.AreaRestrictionInPawnCurrentMap;
                PawnSafeZoneMemory? memory = FindMemory(entry, map.uniqueID);
                Area? remembered = memory != null && memory.hadArea
                    ? SafeZoneAssignmentService.ResolveRememberedArea(map, memory)
                    : null;
                bool currentMatchesManaged = false;
                if (current != null && memory == null)
                {
                    globalNames ??= SafeZoneStore.CopyEffectiveNames();
                    List<string> names = SafeZoneStore.CopyEffectivePawnNames(
                        component, entry, map.uniqueID, globalNames);
                    List<CandidateArea> candidates = ResolveCandidates(names, map);
                    for (int c = 0; c < candidates.Count; c++)
                    {
                        if (SameArea(current, candidates[c].Area))
                        {
                            currentMatchesManaged = true;
                            break;
                        }
                    }
                }
                SaveCleanupRestrictionAction action =
                    DecideRestrictionRelease(memory != null,
                        memory?.hadArea == true, remembered != null,
                        currentMatchesManaged);
                if (action == SaveCleanupRestrictionAction.RestoreRememberedArea)
                {
                    Area? before = current;
                    SetReleasedArea(pawn, map, remembered, current);
                    if (!SameArea(before, remembered))
                    {
                        released++;
                    }
                }
                else if (action == SaveCleanupRestrictionAction.ClearUnrestricted
                    && current != null)
                {
                    SetReleasedArea(pawn, map, null, current);
                    released++;
                }
            }
            return released;
        }

        private static Area? ResolveMemoryRestoreArea(Map map,
            PawnSafeZoneMemory memory)
        {
            Area? target = null;
            bool areaResolved = false;
            if (memory.hadArea)
            {
                target = SafeZoneAssignmentService.ResolveRememberedArea(map, memory);
                areaResolved = target != null;
            }
            SafeZoneRestoreTarget targetKind = SafeZoneRules.ResolveRestoreTarget(
                memory.hadArea, areaResolved);
            return targetKind == SafeZoneRestoreTarget.Area ? target : null;
        }

        private static void SetReleasedArea(Pawn pawn, Map map, Area? target,
            Area? current)
        {
            if (pawn.playerSettings == null || SameArea(current, target))
            {
                return;
            }
            pawn.playerSettings.AreaRestrictionInPawnCurrentMap = target;
            SafeZoneApi.RaiseChanged(new SafeZoneChangedEventArgs
            {
                Pawn = pawn,
                Map = map,
                OldKey = DescribeArea(current),
                NewKey = DescribeArea(target),
                Score = 0f,
                Fallback = false,
                Restored = true
            });
        }

        /// <summary>Periodic entry point; called by the game component every 250 ticks.</summary>
        public static void Tick()
        {
            if (Find.TickManager == null || Find.Maps == null)
            {
                return;
            }
            if (!ReconcileFeatureState())
            {
                return;
            }
            int tick = Find.TickManager.TicksGame;
            if (tick == lastTickProcessed)
            {
                return;
            }
            lastTickProcessed = tick;
            int mapSignature = ComputeMapSignature();
            if (lastMapSignature == int.MinValue)
            {
                lastMapSignature = mapSignature;
            }
            else if (mapSignature != lastMapSignature)
            {
                lastMapSignature = mapSignature;
                HandleTrigger(SafeZoneTrigger.MapChange, null);
                return;
            }
            if (DetectDraftChange(out Map? draftMap, out bool drafted))
            {
                HandleTrigger(drafted ? SafeZoneTrigger.Draft : SafeZoneTrigger.Undraft,
                    draftMap);
                return;
            }
            HandleTrigger(SafeZoneTrigger.Periodic, null);
        }

        internal static void HandleTrigger(SafeZoneTrigger kind, Map? map)
        {
            if (!ReconcileFeatureState())
            {
                return;
            }
            if (!HasAnyEnabledSource())
            {
                LogMessage("trigger=" + kind + " map="
                    + (map != null
                        ? map.uniqueID.ToString(System.Globalization.CultureInfo.InvariantCulture)
                        : "all")
                    + " disabled=true reason=global_default");
                return;
            }
            LogMessage("trigger=" + kind + " map="
                + (map != null
                    ? map.uniqueID.ToString(System.Globalization.CultureInfo.InvariantCulture)
                    : "all"));
            PruneSafeZoneMemories();
            // S35: every trigger evaluates live threats; never reuse a snapshot from
            // a previous threat window (fires, dead hostiles or stale TTL).
            InvalidateThreatSnapshot(map);
            if (kind == SafeZoneTrigger.Load || kind == SafeZoneTrigger.Spawn
                || kind == SafeZoneTrigger.MapChange)
            {
                lastMapSignature = ComputeMapSignature();
            }
            if (map != null)
            {
                ProcessMap(map, true, kind, ResolveMapCandidates(map));
                return;
            }
            if (Find.Maps == null)
            {
                return;
            }
            for (int i = 0; i < Find.Maps.Count; i++)
            {
                Map? current = Find.Maps[i];
                if (current != null)
                {
                    ProcessMap(current, true, kind, ResolveMapCandidates(current));
                }
            }
        }

        public static SafeZoneEvaluation? Evaluate(Pawn? pawn, bool force = false)
        {
            if (!ReconcileFeatureState())
            {
                return null;
            }
            InternalResult? result = EvaluateInternal(pawn, force);
            if (pawn != null && result != null)
            {
                LogMessage("evaluate pawn=" + PawnName(pawn) + " trigger=Api"
                    + " current=" + (string.IsNullOrEmpty(result.Public.CurrentKey)
                        ? "-" : result.Public.CurrentKey)
                    + " target=" + (string.IsNullOrEmpty(result.Public.Decision.Key)
                        ? "-" : result.Public.Decision.Key)
                    + " hasSelection=" + result.Public.Decision.HasSelection
                    + " score=" + result.Public.Decision.Score.ToString("0.000",
                        System.Globalization.CultureInfo.InvariantCulture)
                    + ThreatDiagnostics(result));
            }
            return result != null ? result.Public : null;
        }

        public static bool ApplySafeZone(Pawn? pawn)
        {
            if (!ReconcileFeatureState())
            {
                return false;
            }
            InternalResult? result = EvaluateInternal(pawn, true);
            if (result == null || !ShouldApply(result, true))
            {
                if (pawn != null)
                {
                    LogSkip(pawn, SafeZoneTrigger.Manual,
                        result == null ? "no_evaluation" : SkipReason(result, true),
                        result, "explicit");
                }
                return false;
            }
            bool changed = ApplyResult(pawn!, result);
            if (changed)
            {
                LogAssign(pawn!, SafeZoneTrigger.Manual, result, "explicit");
            }
            else
            {
                LogSkip(pawn!, SafeZoneTrigger.Manual, "same_area", result, "explicit");
            }
            return changed;
        }

        public static List<string> EffectiveKeys(Pawn? pawn)
        {
            if (pawn == null)
            {
                return new List<string>();
            }
            AbysmalSecurityGameComponent? component = AbysmalSecurityGameComponent.GetOrCreate();
            PawnSafeZoneRecord? entry = component?.GetEntry(pawn);
            int mapUniqueId = pawn.Map != null
                ? pawn.Map.uniqueID
                : SafeZoneRules.UnsetMapUniqueId;
            return SafeZoneStore.CopyEffectivePawnNames(component, entry, mapUniqueId,
                SafeZoneStore.CopyEffectiveNames());
        }

        /// <summary>R43 S62: whether any per-map safe-zone override block exists (unlinked map).</summary>
        public static bool HasAnyMapOverrides()
        {
            AbysmalSecurityGameComponent? component = AbysmalSecurityGameComponent.GetOrCreate();
            if (component?.safeZoneMapOverrides == null)
            {
                return false;
            }
            for (int i = 0; i < component.safeZoneMapOverrides.Count; i++)
            {
                SafeZoneMapOverride? mapOverride = component.safeZoneMapOverrides[i];
                if (mapOverride != null && mapOverride.mapUniqueId >= 0
                    && SafeZoneStore.HasMapOverride(mapOverride.mapUniqueId))
                {
                    return true;
                }
            }
            return false;
        }

        /// <summary>R43 S62: whether any pawn has an explicit safe-zone override.</summary>
        public static bool HasAnyPawnOverrides()
        {
            AbysmalSecurityGameComponent? component = AbysmalSecurityGameComponent.GetOrCreate();
            if (component?.entries == null)
            {
                return false;
            }
            for (int i = 0; i < component.entries.Count; i++)
            {
                PawnSafeZoneRecord? entry = component.entries[i];
                if (EntryHasPawnOverrides(entry))
                {
                    return true;
                }
            }
            return false;
        }

        private static bool EntryHasPawnOverrides(PawnSafeZoneRecord? entry)
        {
            return entry != null
                && entry.safeZoneMapLists != null
                && entry.safeZoneMapLists.Count > 0;
        }

        /// <summary>
        /// R47 S75: whether this pawn has any safe-zone override that a reset can
        /// clear (per-map lists and enable overrides). Drives the Details reset
        /// button enabled state.
        /// </summary>
        public static bool PawnHasOverrides(Pawn? pawn)
        {
            if (pawn == null)
            {
                return false;
            }
            AbysmalSecurityGameComponent? component = AbysmalSecurityGameComponent.GetOrCreate();
            return EntryHasPawnOverrides(component?.GetEntry(pawn));
        }

        /// <summary>R46 S71: whether any pawn has an override tied to one map.</summary>
        public static bool HasPawnOverridesOnMap(int mapUniqueId)
        {
            AbysmalSecurityGameComponent? component = AbysmalSecurityGameComponent.GetOrCreate();
            if (component?.entries == null || mapUniqueId < 0)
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
                if (SafeZoneStore.FindPawnMapList(entry, mapUniqueId) != null)
                {
                    return true;
                }
            }
            return false;
        }

        /// <summary>
        /// R44 S64: resets every per-map override block only.
        /// </summary>
        public static int ResetAllMapOverrides()
        {
            AbysmalSecurityGameComponent? component = AbysmalSecurityGameComponent.GetOrCreate();
            int reset = ClearAllMapOverrides(component);
            if (reset > 0)
            {
                SafeZoneStore.NotifyGameContextChanged();
            }
            return reset;
        }

        /// <summary>
        /// R44 S64/R46: resets every pawn override across all maps: safe-zone
        /// per-map lists and per-map enable overrides.
        /// </summary>
        public static int ResetAllPawnOverrides()
        {
            AbysmalSecurityGameComponent? component = AbysmalSecurityGameComponent.GetOrCreate();
            int reset = ResetAllPawnEntriesInternal(component);
            if (reset > 0)
            {
                SafeZoneStore.NotifyGameContextChanged();
            }
            return reset;
        }

        /// <summary>
        /// R46 S71: resets all overrides of the current pawn (safe-zone per-map
        /// lists and enable states).
        /// </summary>
        public static int ResetPawnOverrides(Pawn? pawn)
        {
            if (pawn == null)
            {
                return 0;
            }
            AbysmalSecurityGameComponent? component = AbysmalSecurityGameComponent.GetOrCreate();
            PawnSafeZoneRecord? entry = component?.GetEntry(pawn);
            if (entry == null)
            {
                return 0;
            }
            int reset = ResetPawnOverridesInternal(entry);
            if (reset > 0)
            {
                SafeZoneStore.NotifyGameContextChanged();
            }
            return reset;
        }

        /// <summary>
        /// R46 S70: resets all overrides of one pawn on one map (safe-zone per-map
        /// list/enable entry). Other maps keep their overrides.
        /// </summary>
        public static int ResetPawnOverridesOnMap(Pawn? pawn, int mapUniqueId)
        {
            if (pawn == null || mapUniqueId < 0)
            {
                return 0;
            }
            AbysmalSecurityGameComponent? component = AbysmalSecurityGameComponent.GetOrCreate();
            PawnSafeZoneRecord? entry = component?.GetEntry(pawn);
            if (entry == null)
            {
                return 0;
            }
            int reset = 0;
            if (SafeZoneStore.ClearPawnSafeZoneOverrideForMap(entry, mapUniqueId))
            {
                reset++;
            }
            if (reset > 0)
            {
                SafeZoneStore.NotifyGameContextChanged();
            }
            return reset;
        }

        /// <summary>
        /// R46 S71: resets all pawn overrides tied to one map for every pawn (the
        /// per-map safe-zone list/enable entry); other maps keep their overrides.
        /// </summary>
        public static int ResetAllPawnOverridesOnMap(int mapUniqueId)
        {
            if (mapUniqueId < 0)
            {
                return 0;
            }
            AbysmalSecurityGameComponent? component = AbysmalSecurityGameComponent.GetOrCreate();
            if (component?.entries == null)
            {
                return 0;
            }
            int reset = 0;
            for (int i = 0; i < component.entries.Count; i++)
            {
                PawnSafeZoneRecord? entry = component.entries[i];
                if (entry == null)
                {
                    continue;
                }
                if (SafeZoneStore.ClearPawnSafeZoneOverrideForMap(entry, mapUniqueId))
                {
                    reset++;
                }
            }
            if (reset > 0)
            {
                SafeZoneStore.NotifyGameContextChanged();
            }
            return reset;
        }

        private static int ResetPawnOverridesInternal(PawnSafeZoneRecord entry)
        {
            return SafeZoneStore.ClearPawnSafeZoneOverrides(entry);
        }

        private static int ClearAllMapOverrides(AbysmalSecurityGameComponent? component)
        {
            if (component?.safeZoneMapOverrides == null
                || component.safeZoneMapOverrides.Count == 0)
            {
                return 0;
            }
            int reset = 0;
            for (int i = 0; i < component.safeZoneMapOverrides.Count; i++)
            {
                SafeZoneMapOverride? mapOverride = component.safeZoneMapOverrides[i];
                if (mapOverride != null && mapOverride.mapUniqueId >= 0)
                {
                    reset++;
                }
            }
            component.safeZoneMapOverrides.Clear();
            return reset;
        }

        private static int ResetAllPawnEntriesInternal(
            AbysmalSecurityGameComponent? component)
        {
            if (component?.entries == null)
            {
                return 0;
            }
            int reset = 0;
            for (int i = 0; i < component.entries.Count; i++)
            {
                PawnSafeZoneRecord? entry = component.entries[i];
                if (entry != null)
                {
                    reset += ResetPawnOverridesInternal(entry);
                }
            }
            return reset;
        }

        /// <summary>
        /// R39/R44/R46: explicit reset clears every layered override back to the
        /// global default: map unique blocks and per-pawn safe-zone overrides.
        /// Returns the number of cleared records.
        /// </summary>
        public static int ResetAllOverrides()
        {
            AbysmalSecurityGameComponent? component = AbysmalSecurityGameComponent.GetOrCreate();
            if (component == null)
            {
                return 0;
            }
            int reset = ClearAllMapOverrides(component);
            reset += ResetAllPawnEntriesInternal(component);
            if (reset > 0)
            {
                SafeZoneStore.NotifyGameContextChanged();
            }
            return reset;
        }

        private static void ProcessMap(Map map, bool forceThreatRefresh,
            SafeZoneTrigger trigger, List<CandidateArea>? mapCandidates = null)
        {
            if (!SafeZoneRules.IsMapUsable(true, map.Disposed) || map.mapPawns == null)
            {
                return;
            }
            if (mapCandidates == null)
            {
                mapCandidates = ResolveMapCandidates(map);
            }
            MapThreatSnapshot snapshot = GetThreatSnapshot(map, forceThreatRefresh);
            int snapshotAge = CurrentTick() - snapshot.BuiltTick;
            ThreatAreaCounts mapThreatCounts = CountThreatPoints(snapshot, mapCandidates);
            bool threatPresent = SafeZoneRules.HasThreatNeed(
                mapThreatCounts.InAreaStandable, mapCandidates.Count > 0);
            MapThreatState state = GetThreatState(map);
            bool threatStarted = state.Initialized && !state.LastThreatPresent && threatPresent;
            bool calmTransition = SafeZoneRules.IsCalmTransition(state.Initialized,
                state.LastThreatPresent, threatPresent);
            state.Initialized = true;
            state.LastThreatPresent = threatPresent;
            SafeZoneTrigger effectiveTrigger = calmTransition
                ? SafeZoneTrigger.Calm : trigger;
            if (threatStarted)
            {
                LogMessage("threat_start map=" + map.uniqueID + " trigger=" + trigger
                    + " hostile=" + snapshot.HostileCount
                    + " manhunter=" + snapshot.ManhunterCount
                    + " threats=" + snapshot.Points.Count
                    + " threatsInArea=" + mapThreatCounts.InAreaStandable);
            }
            if (calmTransition)
            {
                LogMessage("calm map=" + map.uniqueID + " trigger=Calm"
                    + " hostile=0 manhunter=0"
                    + " snapshotTick=" + snapshot.BuiltTick
                    + " cacheAge=" + snapshotAge);
            }
            List<Pawn>? pawns = map.mapPawns.FreeColonists;
            if (pawns == null || pawns.Count == 0)
            {
                return;
            }
            LogMessage("threat map=" + map.uniqueID + " points=" + snapshot.Points.Count
                + " hostile=" + snapshot.HostileCount
                + " manhunter=" + snapshot.ManhunterCount
                + " threatsInArea=" + mapThreatCounts.InAreaStandable
                + " threatsOutsideArea=" + mapThreatCounts.OutsideArea
                + " threatsNonStandable=" + mapThreatCounts.InAreaNonStandable
                + " snapshotTick=" + snapshot.BuiltTick
                + " cacheAge=" + snapshotAge
                + " threatNeed=" + threatPresent);
            List<string> globalNames = SafeZoneStore.CopyEffectiveNames();
            AbysmalSecurityGameComponent? component = AbysmalSecurityGameComponent.GetOrCreate();
            int eligible = 0;
            int assigned = 0;
            int restored = 0;
            int skipped = 0;
            int ineligible = 0;
            for (int i = 0; i < pawns.Count; i++)
            {
                Pawn? pawn = pawns[i];
                if (pawn == null || pawn.Map != map)
                {
                    ineligible++;
                    if (pawn != null)
                    {
                        LogSkip(pawn, effectiveTrigger, "ineligible", null);
                    }
                    continue;
                }
                PawnSafeZoneRecord? entry = component?.GetEntry(pawn);
                PawnSafeZoneMemory? memory = FindMemory(entry, map.uniqueID);
                bool enabled = IsPawnEnabled(component, entry, map.uniqueID);
                if (!enabled)
                {
                    skipped++;
                    LogSkip(pawn, effectiveTrigger, "disabled", null);
                    continue;
                }
                // S42: a drafted pawn under safe mode immediately returns to its
                // pre-safe remembered area without clearing the memory, so undraft
                // can reactivate safe mode when a threat is still present.
                if (SafeZoneRules.ShouldRestoreForDraft(enabled, pawn.Drafted,
                        memory != null))
                {
                    if (RestorePawn(pawn, map, entry!, memory!, effectiveTrigger,
                            snapshot, draftRestore: true))
                    {
                        restored++;
                        continue;
                    }
                }
                bool pawnThreatPresent = ComputePawnThreatPresent(pawn, map, snapshot,
                    globalNames, component);
                if (!IsEligiblePawn(pawn, map))
                {
                    ineligible++;
                    bool pendingRestore = !pawnThreatPresent && memory != null;
                    LogSkip(pawn, effectiveTrigger,
                        pendingRestore ? "restore_ineligible" : "ineligible", null);
                    continue;
                }
                eligible++;
                if (memory != null && pawnThreatPresent)
                {
                    memory.threatSeen = true;
                }
                if (trigger == SafeZoneTrigger.Undraft && memory != null
                    && SafeZoneRules.ShouldReactivateAfterDraft(enabled,
                        pawn.Drafted, true, pawnThreatPresent))
                {
                    LogMessage("trigger=" + effectiveTrigger + " reactivate pawn="
                        + PawnName(pawn) + " map=" + map.uniqueID
                        + " remembered=" + MemoryLabel(memory)
                        + " threatNeed=true");
                }
                if (memory != null && memory.threatSeen
                    && SafeZoneRules.ShouldRestoreRememberedArea(true, pawnThreatPresent))
                {
                    if (RestorePawn(pawn, map, entry!, memory, effectiveTrigger, snapshot))
                    {
                        restored++;
                        continue;
                    }
                }
                InternalResult? result = EvaluateForMap(pawn, map, snapshot,
                    globalNames, component);
                if (result == null)
                {
                    skipped++;
                    LogSkip(pawn, effectiveTrigger, "no_evaluation", null);
                    continue;
                }
                if (!ShouldApply(result, false))
                {
                    skipped++;
                    LogSkip(pawn, effectiveTrigger, SkipReason(result, false), result);
                    continue;
                }
                if (ApplyResult(pawn, result))
                {
                    assigned++;
                    LogAssign(pawn, effectiveTrigger, result);
                }
                else
                {
                    skipped++;
                    LogSkip(pawn, effectiveTrigger, "same_area", result);
                }
            }
            LogMessage("trigger=" + effectiveTrigger + " map=" + map.uniqueID
                + " summary pawns=" + pawns.Count + " eligible=" + eligible
                + " assigned=" + assigned + " restored=" + restored
                + " skipped=" + skipped
                + " ineligible=" + ineligible + " threats=" + snapshot.Points.Count
                + " hostile=" + snapshot.HostileCount
                + " manhunter=" + snapshot.ManhunterCount
                + " threatsInArea=" + mapThreatCounts.InAreaStandable
                + " snapshotTick=" + snapshot.BuiltTick
                + " cacheAge=" + snapshotAge
                + " threatNeed=" + threatPresent);
        }

        private static void PruneSafeZoneMemories()
        {
            AbysmalSecurityGameComponent? component = AbysmalSecurityGameComponent.GetOrCreate();
            if (component?.entries == null)
            {
                return;
            }
            HashSet<int>? liveMaps = null;
            if (Find.Maps != null)
            {
                liveMaps = new HashSet<int>();
                for (int i = 0; i < Find.Maps.Count; i++)
                {
                    Map? map = Find.Maps[i];
                    if (map != null)
                    {
                        liveMaps.Add(map.uniqueID);
                    }
                }
            }
            for (int i = 0; i < component.entries.Count; i++)
            {
                PawnSafeZoneRecord? entry = component.entries[i];
                if (entry?.safeZoneRestore == null || entry.safeZoneRestore.Count == 0)
                {
                    continue;
                }
                Pawn? pawn = entry.pawn;
                if (pawn == null || pawn.Destroyed || pawn.Dead)
                {
                    entry.safeZoneRestore.Clear();
                    continue;
                }
                if (liveMaps == null)
                {
                    continue;
                }
                entry.safeZoneRestore.RemoveAll(memory =>
                    memory == null || !liveMaps.Contains(memory.mapUniqueId));
            }
        }

        private static bool DetectDraftChange(out Map? changedMap, out bool drafted)
        {
            changedMap = null;
            drafted = false;
            if (Find.Maps == null)
            {
                return false;
            }
            for (int m = 0; m < Find.Maps.Count; m++)
            {
                Map? map = Find.Maps[m];
                if (map?.mapPawns?.FreeColonists == null)
                {
                    continue;
                }
                List<Pawn> pawns = map.mapPawns.FreeColonists;
                for (int i = 0; i < pawns.Count; i++)
                {
                    Pawn? pawn = pawns[i];
                    if (pawn == null || pawn.Dead)
                    {
                        continue;
                    }
                    bool isDrafted = pawn.Drafted;
                    DraftState? foundState;
                    DraftState state;
                    if (draftStates.TryGetValue(pawn, out foundState))
                    {
                        state = foundState;
                    }
                    else
                    {
                        state = new DraftState { Drafted = isDrafted };
                        draftStates.Add(pawn, state);
                        continue;
                    }
                    if (state.Drafted != isDrafted)
                    {
                        state.Drafted = isDrafted;
                        changedMap = map;
                        drafted = isDrafted;
                        return true;
                    }
                }
            }
            return false;
        }

        private static int ComputeMapSignature()
        {
            if (Find.Maps == null)
            {
                return 0;
            }
            int hash = 17;
            for (int i = 0; i < Find.Maps.Count; i++)
            {
                Map? map = Find.Maps[i];
                if (map != null)
                {
                    hash = unchecked(hash * 31 + map.uniqueID);
                }
            }
            return hash;
        }
    }
}
