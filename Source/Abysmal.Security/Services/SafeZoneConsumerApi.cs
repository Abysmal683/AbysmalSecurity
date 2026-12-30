using System;
using System.Collections.Generic;
using Abysmal.Security.Core;
using Abysmal.Security.Data;
using Verse;

namespace Abysmal.Security.Services
{
    /// <summary>
    /// Which layer an effective safe-zone list resolves from: the shared global
    /// default, an unlinked map override, or the pawn's own per-map override.
    /// </summary>
    public enum SafeZoneLayer
    {
        GlobalSharedDefault = 0,
        MapOverride = 1,
        PawnOwnOverride = 2
    }

    /// <summary>One effective safe-zone entry together with the layer it came from.</summary>
    public sealed class SafeZoneEntry
    {
        public string Name { get; internal set; } = "";
        public SafeZoneLayer Source { get; internal set; }
    }

    /// <summary>
    /// Read-only effective safe-zone snapshot for one pawn on one map. Values are
    /// copies so consumers never touch internal store models.
    /// </summary>
    public sealed class SafeZonePawnState
    {
        public SafeZoneLayer Source { get; internal set; }
        public bool Enabled { get; internal set; }
        public bool HasOwnOverride { get; internal set; }
        public bool HasMapOverride { get; internal set; }
        public bool HasRestoreMemory { get; internal set; }
        public List<SafeZoneEntry> Entries { get; internal set; } = new List<SafeZoneEntry>();
        public List<string> OwnNames { get; internal set; } = new List<string>();
    }

    /// <summary>
    /// Read-only effective safe-zone snapshot for one map: effective names, enabled
    /// flag and whether a map override is active instead of the shared default.
    /// </summary>
    public sealed class SafeZoneMapState
    {
        public SafeZoneLayer Source { get; internal set; }
        public bool Enabled { get; internal set; }
        public bool HasMapOverride { get; internal set; }
        public List<string> Names { get; internal set; } = new List<string>();
    }

    /// <summary>
    /// Public safe-zone consumption surface for optional external consumers.
    /// This is a soft-consumability surface: optional consumers call it through
    /// reflection or guarded assembly load and there is no hard dependency on
    /// either side. Security owns the safe-zone data and is the authoritative
    /// source of truth while the module is available. Every method is a no-throw
    /// boundary returning a safe fallback when the module is unavailable or when
    /// inputs are null or invalid.
    /// </summary>
    public static class SafeZoneConsumerApi
    {
        /// <summary>Package id of the mod that owns this API.</summary>
        public const string OwnerPackageId = "Abysmal683.AbysmalSecurity";

        private const int ErrorKey = 733201;

        /// <summary>
        /// Whether Security is loaded with the zone system and safe-zone module
        /// switches enabled. Returns false when the module is unavailable or the
        /// switch graph is not ready. Soft-consumability surface: optional
        /// consumers call it through reflection or guarded assembly load and there
        /// is no hard dependency on either side.
        /// </summary>
        public static bool IsAvailable
        {
            get
            {
                try
                {
                    AbysmalSecuritySettings? settings = AbysmalSecurityMod.Settings;
                    if (settings == null)
                    {
                        return false;
                    }
                    if (!SafeZoneFeatureRules.IsSafeZoneFeatureEnabled(
                            settings.zoneSystemEnabled, settings.safeZoneModuleEnabled))
                    {
                        return false;
                    }
                    return AbysmalSecurityMod.SafeZoneModuleSwitchEnabled;
                }
                catch (Exception)
                {
                    return false;
                }
            }
        }

        /// <summary>
        /// Authoritative-owner marker: Security is the source of truth for safe
        /// zones while it is available. Returns false when unavailable. Soft-
        /// consumability surface: optional consumers call it through reflection or
        /// guarded assembly load and there is no hard dependency on either side.
        /// </summary>
        public static bool IsAuthoritativeOwner
        {
            get { return IsAvailable; }
        }

        /// <summary>
        /// Effective safe-zone state for a pawn on a map: names annotated with
        /// their source layer, scope state, effective enabled flag, override flags,
        /// own names and restore-memory presence. Returns null when unavailable,
        /// pawn is null, map is null, the map id is invalid or no game component is
        /// loaded. Soft-consumability surface: optional consumers call it through
        /// reflection or guarded assembly load and there is no hard dependency on
        /// either side.
        /// </summary>
        public static SafeZonePawnState? GetPawnState(Pawn? pawn, Map? map)
        {
            return Execute<SafeZonePawnState?>("GetPawnState", () =>
            {
                if (!TryResolvePawnMap(pawn, map, out AbysmalSecurityGameComponent? component,
                        out int mapUniqueId))
                {
                    return null;
                }
                PawnSafeZoneRecord? entry = component!.GetEntry(pawn);
                bool hasOwn = SafeZoneStore.FindPawnMapList(entry, mapUniqueId) != null;
                bool hasMap = SafeZoneStore.HasMapOverride(mapUniqueId);
                SafeZoneLayer source = hasOwn
                    ? SafeZoneLayer.PawnOwnOverride
                    : hasMap ? SafeZoneLayer.MapOverride : SafeZoneLayer.GlobalSharedDefault;
                List<string> names = SafeZoneStore.CopyEffectivePawnNames(
                    component, entry, mapUniqueId);
                List<SafeZoneEntry> entries = new List<SafeZoneEntry>(names.Count);
                for (int i = 0; i < names.Count; i++)
                {
                    entries.Add(new SafeZoneEntry
                    {
                        Name = names[i],
                        Source = source
                    });
                }
                return new SafeZonePawnState
                {
                    Source = source,
                    Enabled = SafeZoneStore.CopyEffectivePawnEnabled(
                        component, entry, mapUniqueId),
                    HasOwnOverride = hasOwn,
                    HasMapOverride = hasMap,
                    HasRestoreMemory = SafeZoneService.FindMemory(entry, mapUniqueId) != null,
                    Entries = entries,
                    OwnNames = SafeZoneStore.CopyPawnMapNames(entry, mapUniqueId)
                };
            }, null);
        }

        /// <summary>
        /// Effective safe-zone state for a map: effective names, effective enabled
        /// flag and whether the map override is active instead of the shared
        /// global default. Returns null when unavailable, map is null, the map id
        /// is invalid or no game component is loaded. Soft-consumability surface:
        /// optional consumers call it through reflection or guarded assembly load
        /// and there is no hard dependency on either side.
        /// </summary>
        public static SafeZoneMapState? GetMapState(Map? map)
        {
            return Execute<SafeZoneMapState?>("GetMapState", () =>
            {
                if (!TryResolveMap(map, out int mapUniqueId))
                {
                    return null;
                }
                bool hasMap = SafeZoneStore.HasMapOverride(mapUniqueId);
                return new SafeZoneMapState
                {
                    Source = hasMap
                        ? SafeZoneLayer.MapOverride
                        : SafeZoneLayer.GlobalSharedDefault,
                    Enabled = SafeZoneStore.CopyEffectiveMapEnabled(mapUniqueId),
                    HasMapOverride = hasMap,
                    Names = SafeZoneStore.CopyEffectiveMapNames(mapUniqueId)
                };
            }, null);
        }

        /// <summary>
        /// Whether the pawn has a remembered restore area for this map. Returns
        /// false when unavailable, pawn is null, map is null or no memory exists.
        /// Soft-consumability surface: optional consumers call it through
        /// reflection or guarded assembly load and there is no hard dependency on
        /// either side.
        /// </summary>
        public static bool HasRestoreMemory(Pawn? pawn, Map? map)
        {
            return Execute("HasRestoreMemory", () =>
            {
                if (!TryResolvePawnMap(pawn, map, out AbysmalSecurityGameComponent? component,
                        out int mapUniqueId))
                {
                    return false;
                }
                PawnSafeZoneRecord? entry = component!.GetEntry(pawn);
                return SafeZoneService.FindMemory(entry, mapUniqueId) != null;
            }, false);
        }

        /// <summary>
        /// Safe-zone candidate names aggregated across loaded maps through the
        /// Security assignment service; present names are excluded. Returns an
        /// empty list when unavailable; null present names are allowed. Soft-
        /// consumability surface: optional consumers call it through reflection or
        /// guarded assembly load and there is no hard dependency on either side.
        /// </summary>
        public static List<string> GetCandidateNames(IEnumerable<string>? presentNames = null)
        {
            return Execute("GetCandidateNames", () =>
            {
                List<string> names = new List<string>();
                if (!IsAvailable)
                {
                    return names;
                }
                List<SafeZoneAssignmentService.SafeZoneCandidate> candidates =
                    SafeZoneAssignmentService.SafeZoneCandidates(presentNames);
                for (int i = 0; i < candidates.Count; i++)
                {
                    string name = (candidates[i].Name ?? "").Trim();
                    if (name.Length > 0)
                    {
                        names.Add(name);
                    }
                }
                return names;
            }, new List<string>());
        }

        /// <summary>
        /// Enables (own = true) or clears (own = false) the pawn's own safe-zone
        /// override for one map. Returns false without throwing when unavailable,
        /// pawn is null, map is null, no game component is loaded, or the change is
        /// a no-op (already own or already inheriting). Soft-consumability surface:
        /// optional consumers call it through reflection or guarded assembly load
        /// and there is no hard dependency on either side.
        /// </summary>
        public static bool SetPawnOwnOverride(Pawn? pawn, Map? map, bool own)
        {
            return Execute("SetPawnOwnOverride", () =>
            {
                if (!TryResolvePawnMap(pawn, map, out AbysmalSecurityGameComponent? component,
                        out int mapUniqueId))
                {
                    return false;
                }
                if (!own)
                {
                    PawnSafeZoneRecord? existing = component!.GetEntry(pawn);
                    bool disabled = SafeZoneStore.SetPawnMapMode(
                        existing, mapUniqueId, SafeZoneMode.Inherit);
                    return CompleteWrite(disabled, pawn, map);
                }
                PawnSafeZoneRecord? entry = component!.GetOrCreateEntry(pawn);
                bool created = SafeZoneStore.SetPawnMapMode(
                    entry, mapUniqueId, SafeZoneMode.Own);
                return CompleteWrite(created, pawn, map);
            }, false);
        }

        /// <summary>
        /// Stores normalized names in the pawn's own safe-zone list for one map,
        /// creating the own override when needed. Returns false without throwing
        /// when unavailable, pawn is null, map is null, names cannot be stored or
        /// the change is a no-op. Soft-consumability surface: optional consumers
        /// call it through reflection or guarded assembly load and there is
        /// no hard dependency on either side.
        /// </summary>
        public static bool SetPawnOwnNames(Pawn? pawn, Map? map,
            IEnumerable<string>? names)
        {
            return Execute("SetPawnOwnNames", () =>
            {
                if (!TryResolvePawnMap(pawn, map, out AbysmalSecurityGameComponent? component,
                        out int mapUniqueId))
                {
                    return false;
                }
                PawnSafeZoneRecord? entry = component!.GetOrCreateEntry(pawn);
                if (entry == null)
                {
                    return false;
                }
                bool stored = SafeZoneStore.SavePawnMapNames(entry, mapUniqueId, names);
                return CompleteWrite(stored, pawn, map);
            }, false);
        }

        /// <summary>
        /// Clears the pawn's own safe-zone list for one map to an empty own list
        /// while keeping the own override. Returns false without throwing when
        /// unavailable, pawn is null, map is null, no own override exists or the
        /// own list is already empty (no-op). Soft-consumability surface: optional
        /// consumers call it through reflection or guarded assembly load and there
        /// is no hard dependency on either side.
        /// </summary>
        public static bool ClearPawnOwnNames(Pawn? pawn, Map? map)
        {
            return Execute("ClearPawnOwnNames", () =>
            {
                if (!TryResolvePawnMap(pawn, map, out AbysmalSecurityGameComponent? component,
                        out int mapUniqueId))
                {
                    return false;
                }
                PawnSafeZoneRecord? entry = component!.GetEntry(pawn);
                if (entry == null
                    || SafeZoneStore.FindPawnMapList(entry, mapUniqueId) == null)
                {
                    return false;
                }
                if (SafeZoneStore.CopyPawnMapNames(entry, mapUniqueId).Count == 0)
                {
                    return false;
                }
                bool cleared = SafeZoneStore.SavePawnMapNames(
                    entry, mapUniqueId, new List<string>());
                return CompleteWrite(cleared, pawn, map);
            }, false);
        }

        /// <summary>
        /// Sets the pawn's per-map enabled override to on or off, creating the
        /// per-map own override block when needed. Returns false without throwing
        /// when unavailable, pawn is null, map is null, no game component is loaded
        /// or the stored override already matches (no-op). Soft-consumability
        /// surface: optional consumers call it through reflection or guarded
        /// assembly load and there is no hard dependency on either side.
        /// </summary>
        public static bool SetPawnEnabledOverride(Pawn? pawn, Map? map, bool enabled)
        {
            return Execute("SetPawnEnabledOverride", () =>
            {
                if (!TryResolvePawnMap(pawn, map, out AbysmalSecurityGameComponent? component,
                        out int mapUniqueId))
                {
                    return false;
                }
                PawnSafeZoneRecord? entry = component!.GetOrCreateEntry(pawn);
                if (entry == null)
                {
                    return false;
                }
                bool stored = SafeZoneStore.SavePawnMapEnabled(entry, mapUniqueId,
                    SafeZoneRules.EnabledOverrideFor(enabled));
                return CompleteWrite(stored, pawn, map);
            }, false);
        }

        /// <summary>
        /// Clears the pawn's per-map enabled override back to inherit while
        /// keeping the own list. Returns false without throwing when unavailable,
        /// pawn is null, map is null, no override exists or it already inherits
        /// (no-op). Soft-consumability surface: optional consumers call it through
        /// reflection or guarded assembly load and there is no hard dependency on
        /// either side.
        /// </summary>
        public static bool ClearPawnEnabledOverride(Pawn? pawn, Map? map)
        {
            return Execute("ClearPawnEnabledOverride", () =>
            {
                if (!TryResolvePawnMap(pawn, map, out AbysmalSecurityGameComponent? component,
                        out int mapUniqueId))
                {
                    return false;
                }
                PawnSafeZoneRecord? entry = component!.GetEntry(pawn);
                if (entry == null
                    || SafeZoneStore.FindPawnMapList(entry, mapUniqueId) == null)
                {
                    return false;
                }
                bool cleared = SafeZoneStore.SavePawnMapEnabled(
                    entry, mapUniqueId, SafeZoneEnabledOverride.Inherit);
                return CompleteWrite(cleared, pawn, map);
            }, false);
        }

        /// <summary>
        /// Resets all safe-zone overrides of one pawn on one map (list and enabled
        /// override), so the pawn inherits the map config again. Returns false
        /// without throwing when unavailable, pawn is null, map is null or there
        /// was no override to reset (no-op). Soft-consumability surface: optional
        /// consumers call it through reflection or guarded assembly load and there
        /// is no hard dependency on either side.
        /// </summary>
        public static bool ResetPawnOverridesOnMap(Pawn? pawn, Map? map)
        {
            return Execute("ResetPawnOverridesOnMap", () =>
            {
                if (!TryResolvePawnMap(pawn, map, out AbysmalSecurityGameComponent? component,
                        out int mapUniqueId))
                {
                    return false;
                }
                bool reset = SafeZoneService.ResetPawnOverridesOnMap(pawn, mapUniqueId) > 0;
                return CompleteWrite(reset, pawn, map);
            }, false);
        }

        /// <summary>
        /// Resets every safe-zone override of one pawn across all maps. Returns
        /// false without throwing when unavailable, pawn is null or there was no
        /// override to reset (no-op). Soft-consumability surface: optional
        /// consumers call it through reflection or guarded assembly load and there
        /// is no hard dependency on either side.
        /// </summary>
        public static bool ResetPawnOverrides(Pawn? pawn)
        {
            return Execute("ResetPawnOverrides", () =>
            {
                if (!IsAvailable || pawn == null)
                {
                    return false;
                }
                bool reset = SafeZoneService.ResetPawnOverrides(pawn) > 0;
                if (reset)
                {
                    NotifyChanged(pawn, pawn.Map);
                }
                return reset;
            }, false);
        }

        /// <summary>
        /// Resets every map and pawn override back to the shared global default and
        /// returns the number of cleared records. Returns 0 without throwing when
        /// unavailable, there is no pawn or map input to be null or nothing was reset.
        /// Soft-consumability surface: optional consumers call it through reflection
        /// or guarded assembly load and there is no hard dependency on either side.
        /// </summary>
        public static int ResetAllOverrides()
        {
            return Execute("ResetAllOverrides", () =>
            {
                if (!IsAvailable)
                {
                    return 0;
                }
                int reset = SafeZoneService.ResetAllOverrides();
                if (reset > 0)
                {
                    NotifyChanged(null, null);
                }
                return reset;
            }, 0);
        }

        /// <summary>
        /// Resets every pawn override on every map and returns the number of cleared
        /// records. Returns 0 without throwing when unavailable, there is no pawn or
        /// map input to be null or nothing was reset. Soft-consumability surface:
        /// optional consumers call it through reflection or guarded assembly load
        /// and there is no hard dependency on either side.
        /// </summary>
        public static int ResetAllPawnOverrides()
        {
            return Execute("ResetAllPawnOverrides", () =>
            {
                if (!IsAvailable)
                {
                    return 0;
                }
                int reset = SafeZoneService.ResetAllPawnOverrides();
                if (reset > 0)
                {
                    NotifyChanged(null, null);
                }
                return reset;
            }, 0);
        }

        /// <summary>
        /// Resets every per-map override block and returns the number of cleared
        /// records. Returns 0 without throwing when unavailable, there is no pawn or
        /// map input to be null or nothing was reset. Soft-consumability surface:
        /// optional consumers call it through reflection or guarded assembly load
        /// and there is no hard dependency on either side.
        /// </summary>
        public static int ResetAllMapOverrides()
        {
            return Execute("ResetAllMapOverrides", () =>
            {
                if (!IsAvailable)
                {
                    return 0;
                }
                int reset = SafeZoneService.ResetAllMapOverrides();
                if (reset > 0)
                {
                    NotifyChanged(null, null);
                }
                return reset;
            }, 0);
        }

        /// <summary>
        /// Resets every pawn override tied to one map and returns the number of
        /// cleared records. Returns 0 without throwing when unavailable, map is
        /// null, the map id is invalid, no pawn override exists on that map (no-op)
        /// or no game component is loaded. Soft-consumability surface: optional
        /// consumers call it through reflection or guarded assembly load and there
        /// is no hard dependency on either side.
        /// </summary>
        public static int ResetAllPawnOverridesOnMap(Map? map)
        {
            return Execute("ResetAllPawnOverridesOnMap", () =>
            {
                if (!TryResolveMap(map, out int mapUniqueId))
                {
                    return 0;
                }
                int reset = SafeZoneService.ResetAllPawnOverridesOnMap(mapUniqueId);
                if (reset > 0)
                {
                    NotifyChanged(null, map);
                }
                return reset;
            }, 0);
        }

        private static bool TryResolvePawnMap(Pawn? pawn, Map? map,
            out AbysmalSecurityGameComponent? component, out int mapUniqueId)
        {
            component = null;
            mapUniqueId = SafeZoneRules.UnsetMapUniqueId;
            if (!IsAvailable || pawn == null || map == null)
            {
                return false;
            }
            mapUniqueId = map.uniqueID;
            if (mapUniqueId < 0)
            {
                return false;
            }
            component = AbysmalSecurityGameComponent.GetOrCreate();
            return component != null;
        }

        private static bool TryResolveMap(Map? map, out int mapUniqueId)
        {
            mapUniqueId = SafeZoneRules.UnsetMapUniqueId;
            if (!IsAvailable || map == null)
            {
                return false;
            }
            mapUniqueId = map.uniqueID;
            if (mapUniqueId < 0)
            {
                return false;
            }
            return AbysmalSecurityGameComponent.GetOrCreate() != null;
        }

        private static bool CompleteWrite(bool changed, Pawn? pawn, Map? map)
        {
            if (changed)
            {
                NotifyChanged(pawn, map);
            }
            return changed;
        }

        private static void NotifyChanged(Pawn? pawn, Map? map)
        {
            try
            {
                SafeZoneApi.RaiseChanged(new SafeZoneChangedEventArgs
                {
                    Pawn = pawn,
                    Map = map,
                    OldKey = "",
                    NewKey = "",
                    Score = 0f,
                    Fallback = false,
                    Restored = false
                });
            }
            catch (Exception exception)
            {
                AbysmalSecurityLog.ErrorOnce(
                    "Safe-zone consumer API event failed: " + exception, ErrorKey + 1);
            }
            try
            {
                SafeZoneTriggers.Notify(SafeZoneTrigger.Manual, map);
            }
            catch (Exception exception)
            {
                AbysmalSecurityLog.ErrorOnce(
                    "Safe-zone consumer API trigger failed: " + exception, ErrorKey + 2);
            }
        }

        private static T Execute<T>(string operation, Func<T> action, T fallback)
        {
            try
            {
                return action();
            }
            catch (Exception exception)
            {
                AbysmalSecurityLog.ErrorOnce(
                    "Safe-zone consumer API " + operation + " failed: " + exception,
                    ErrorKey);
                return fallback;
            }
        }
    }
}
