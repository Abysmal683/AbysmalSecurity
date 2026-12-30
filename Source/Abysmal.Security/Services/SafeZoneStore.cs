using System;
using System.Collections.Generic;
using Abysmal.Security.Core;
using Abysmal.Security.Data;

namespace Abysmal.Security.Services
{
    /// <summary>
    /// Per-save safe-zone configuration stored by logical zone names (up to five)
    /// in the save's AbysmalSecurityGameComponent: one shared default list and
    /// enabled flag, optional per-map override blocks and per-pawn per-map list
    /// overrides on PawnSafeZoneRecord.
    /// </summary>
    public static class SafeZoneStore
    {
        private static int version;

        public static int Version => version;

        /// <summary>Bumps the store revision so UI caches refresh after game changes.</summary>
        public static void NotifyGameContextChanged()
        {
            version++;
        }

        /// <summary>
        /// Normalizes the per-save safe-zone containers on the component: the
        /// shared name list defaults to [Home] only when it is unset (an explicit
        /// empty list stays empty) and the per-map override list drops invalid or
        /// duplicate blocks.
        /// </summary>
        public static void EnsureInitialized(AbysmalSecurityGameComponent? component)
        {
            if (component == null)
            {
                return;
            }
            bool changed = false;
            if (component.safeZoneNames == null)
            {
                component.safeZoneNames = SafeZoneRules.DefaultNames();
                changed = true;
            }
            if (component.safeZoneMapOverrides == null)
            {
                component.safeZoneMapOverrides = new List<SafeZoneMapOverride>();
                changed = true;
            }
            else
            {
                SafeZoneDataRules.NormalizeSafeZoneMapOverrides(component.safeZoneMapOverrides);
            }
            if (changed)
            {
                version++;
            }
        }

        private static List<string> EffectiveMapNamesRaw(
            AbysmalSecurityGameComponent? component, int mapUniqueId)
        {
            if (component == null)
            {
                return SafeZoneRules.DefaultNames();
            }
            SafeZoneMapOverride? mapOverride = FindMapOverride(component, mapUniqueId);
            if (mapOverride != null)
            {
                return SafeZoneRules.NormalizeNames(mapOverride.names);
            }
            return SafeZoneRules.EffectiveNames(component.safeZoneNames);
        }

        private static bool EffectiveMapEnabledRaw(
            AbysmalSecurityGameComponent? component, int mapUniqueId)
        {
            if (component == null)
            {
                return AbysmalSecurityMod.Settings != null
                    && AbysmalSecurityMod.Settings.safeZonesEnabled;
            }
            SafeZoneMapOverride? mapOverride = FindMapOverride(component, mapUniqueId);
            return mapOverride != null
                ? mapOverride.enabledDefault
                : component.safeZoneDefaultEnabled;
        }

        /// <summary>Effective shared names for this save: default [Home] when unset, explicit empty stays empty.</summary>
        public static List<string> CopyEffectiveNames()
        {
            AbysmalSecurityGameComponent? component = AbysmalSecurityGameComponent.GetOrCreate();
            if (component == null)
            {
                return SafeZoneRules.DefaultNames();
            }
            EnsureInitialized(component);
            return SafeZoneRules.EffectiveNames(component.safeZoneNames);
        }

        /// <summary>Stores the normalized shared safe-zone names in the current save only.</summary>
        public static bool SaveNames(IEnumerable<string>? names)
        {
            AbysmalSecurityGameComponent? component = AbysmalSecurityGameComponent.GetOrCreate();
            if (component == null)
            {
                return false;
            }
            EnsureInitialized(component);
            component.safeZoneNames = SafeZoneRules.NormalizeNames(names);
            version++;
            return true;
        }

        /// <summary>Per-save shared enabled default (falls back to the mod setting without a game).</summary>
        public static bool CopyDefaultEnabled()
        {
            AbysmalSecurityGameComponent? component = AbysmalSecurityGameComponent.GetOrCreate();
            if (component == null)
            {
                return AbysmalSecurityMod.Settings != null
                    && AbysmalSecurityMod.Settings.safeZonesEnabled;
            }
            EnsureInitialized(component);
            return component.safeZoneDefaultEnabled;
        }

        /// <summary>Stores the per-save shared enabled default flag.</summary>
        public static bool SaveDefaultEnabled(bool enabled)
        {
            AbysmalSecurityGameComponent? component = AbysmalSecurityGameComponent.GetOrCreate();
            if (component == null)
            {
                if (AbysmalSecurityMod.Settings != null)
                {
                    AbysmalSecurityMod.Settings.safeZonesEnabled = enabled;
                }
                return false;
            }
            EnsureInitialized(component);
            if (component.safeZoneDefaultEnabled != enabled)
            {
                component.safeZoneDefaultEnabled = enabled;
                version++;
            }
            return true;
        }

        private static SafeZoneMapOverride? FindMapOverride(
            AbysmalSecurityGameComponent? component, int mapUniqueId)
        {
            if (component?.safeZoneMapOverrides == null || mapUniqueId < 0)
            {
                return null;
            }
            for (int i = 0; i < component.safeZoneMapOverrides.Count; i++)
            {
                SafeZoneMapOverride? entry = component.safeZoneMapOverrides[i];
                if (entry != null && entry.mapUniqueId == mapUniqueId)
                {
                    return entry;
                }
            }
            return null;
        }

        public static bool HasMapOverride(int mapUniqueId)
        {
            AbysmalSecurityGameComponent? component = AbysmalSecurityGameComponent.GetOrCreate();
            if (component == null)
            {
                return false;
            }
            EnsureInitialized(component);
            return FindMapOverride(component, mapUniqueId) != null;
        }

        /// <summary>
        /// Unlinks a map by enabling its per-map override, copying the shared
        /// default names and enabled default into its own editable block.
        /// Any map can be unlinked (no source map restriction).
        /// </summary>
        public static bool EnableMapOverride(int mapUniqueId)
        {
            AbysmalSecurityGameComponent? component = AbysmalSecurityGameComponent.GetOrCreate();
            if (component == null || mapUniqueId < 0)
            {
                return false;
            }
            EnsureInitialized(component);
            if (FindMapOverride(component, mapUniqueId) != null)
            {
                return false;
            }
            if (component.safeZoneMapOverrides == null)
            {
                component.safeZoneMapOverrides = new List<SafeZoneMapOverride>();
            }
            component.safeZoneMapOverrides.Add(new SafeZoneMapOverride
            {
                mapUniqueId = mapUniqueId,
                names = SafeZoneRules.CopyNamesForOverride(
                    SafeZoneRules.EffectiveNames(component.safeZoneNames)),
                enabledDefault = component.safeZoneDefaultEnabled
            });
            version++;
            return true;
        }

        /// <summary>Stores an existing (or new) per-map override block (unlinked map).</summary>
        public static bool SaveMapOverride(int mapUniqueId, IEnumerable<string>? names,
            bool enabledDefault)
        {
            AbysmalSecurityGameComponent? component = AbysmalSecurityGameComponent.GetOrCreate();
            if (component == null || mapUniqueId < 0)
            {
                return false;
            }
            EnsureInitialized(component);
            if (component.safeZoneMapOverrides == null)
            {
                component.safeZoneMapOverrides = new List<SafeZoneMapOverride>();
            }
            SafeZoneMapOverride? mapOverride = FindMapOverride(component, mapUniqueId);
            if (mapOverride == null)
            {
                mapOverride = new SafeZoneMapOverride { mapUniqueId = mapUniqueId };
                component.safeZoneMapOverrides.Add(mapOverride);
            }
            mapOverride.names = SafeZoneRules.NormalizeNames(names);
            mapOverride.enabledDefault = enabledDefault;
            version++;
            return true;
        }

        /// <summary>Removes the per-map override so the map is linked to the shared config again.</summary>
        public static bool DisableMapOverride(int mapUniqueId)
        {
            AbysmalSecurityGameComponent? component = AbysmalSecurityGameComponent.GetOrCreate();
            if (component == null || mapUniqueId < 0)
            {
                return false;
            }
            EnsureInitialized(component);
            SafeZoneMapOverride? mapOverride = FindMapOverride(component, mapUniqueId);
            if (mapOverride == null)
            {
                return false;
            }
            component.safeZoneMapOverrides.Remove(mapOverride);
            version++;
            return true;
        }

        /// <summary>
        /// Linked maps: resolves the layer a list/enable edit writes to. A linked
        /// map (no active override) edits the shared global default so every
        /// linked map follows; only an unlinked map (active override) edits its
        /// isolated block. Never auto-creates a map override on edit.
        /// </summary>
        public static SafeZoneEditScope PrepareMapEdit(int mapUniqueId)
        {
            if (mapUniqueId < 0)
            {
                return SafeZoneEditScope.InheritedReadOnly;
            }
            AbysmalSecurityGameComponent? component = AbysmalSecurityGameComponent.GetOrCreate();
            if (component == null)
            {
                return SafeZoneEditScope.InheritedReadOnly;
            }
            EnsureInitialized(component);
            bool isUnique = FindMapOverride(component, mapUniqueId) != null;
            return SafeZoneRules.ResolveEditScope(isUnique);
        }

        /// <summary>Map-level effective names: own map override when present, else shared default.</summary>
        public static List<string> CopyEffectiveMapNames(int mapUniqueId)
        {
            AbysmalSecurityGameComponent? component = AbysmalSecurityGameComponent.GetOrCreate();
            if (component == null)
            {
                return SafeZoneRules.DefaultNames();
            }
            EnsureInitialized(component);
            return EffectiveMapNamesRaw(component, mapUniqueId);
        }

        /// <summary>Map-level effective enabled default: map override when present, else shared default.</summary>
        public static bool CopyEffectiveMapEnabled(int mapUniqueId)
        {
            AbysmalSecurityGameComponent? component = AbysmalSecurityGameComponent.GetOrCreate();
            if (component == null)
            {
                return AbysmalSecurityMod.Settings != null
                    && AbysmalSecurityMod.Settings.safeZonesEnabled;
            }
            EnsureInitialized(component);
            return EffectiveMapEnabledRaw(component, mapUniqueId);
        }

        public static PawnSafeZoneList? FindPawnMapList(PawnSafeZoneRecord? entry,
            int mapUniqueId)
        {
            if (entry?.safeZoneMapLists == null || mapUniqueId < 0)
            {
                return null;
            }
            for (int i = 0; i < entry.safeZoneMapLists.Count; i++)
            {
                PawnSafeZoneList? list = entry.safeZoneMapLists[i];
                if (list != null && list.mapUniqueId == mapUniqueId)
                {
                    return list;
                }
            }
            return null;
        }

        /// <summary>Per-pawn list mode for one map: a stored per-map block means Own, otherwise Inherit.</summary>
        public static SafeZoneMode ResolvePawnListMode(PawnSafeZoneRecord? entry,
            int mapUniqueId)
        {
            if (entry == null || mapUniqueId < 0)
            {
                return SafeZoneMode.Inherit;
            }
            return FindPawnMapList(entry, mapUniqueId) != null
                ? SafeZoneMode.Own
                : SafeZoneMode.Inherit;
        }

        /// <summary>Own names for one map; an empty list when the pawn has no per-map override.</summary>
        public static List<string> CopyPawnMapNames(PawnSafeZoneRecord? entry,
            int mapUniqueId)
        {
            PawnSafeZoneList? list = FindPawnMapList(entry, mapUniqueId);
            return list != null
                ? SafeZoneRules.NormalizeNames(list.names)
                : new List<string>();
        }

        /// <summary>
        /// Effective safe-zone names for a pawn on a map:
        /// pawn-map Own ?? present map override (unlinked map) ?? shared default.
        /// </summary>
        public static List<string> CopyEffectivePawnNames(
            AbysmalSecurityGameComponent? component, PawnSafeZoneRecord? entry,
            int mapUniqueId, IEnumerable<string>? globalNames = null)
        {
            PawnSafeZoneList? pawnList = FindPawnMapList(entry, mapUniqueId);
            SafeZoneMapOverride? mapOverride = FindMapOverride(component, mapUniqueId);
            List<string> global = globalNames != null
                ? SafeZoneRules.NormalizeNames(globalNames)
                : CopyEffectiveNames();
            return SafeZoneRules.EffectiveNames(pawnList != null, pawnList?.names,
                mapOverride != null, mapOverride?.names, global);
        }

        /// <summary>Effective enabled for this pawn and map (per-map entry, else effective map enabled).</summary>
        public static bool CopyEffectivePawnEnabled(AbysmalSecurityGameComponent? component,
            PawnSafeZoneRecord? entry, int mapUniqueId)
        {
            if (component == null)
            {
                return EffectiveMapEnabledRaw(null, mapUniqueId);
            }
            EnsureInitialized(component);
            bool hasMapOverride = FindMapOverride(component, mapUniqueId) != null;
            PawnSafeZoneList? mapEntry = FindPawnMapList(entry, mapUniqueId);
            return SafeZoneRules.EffectivePawnEnabled(component.safeZoneDefaultEnabled,
                hasMapOverride, EffectiveMapEnabledRaw(component, mapUniqueId),
                mapEntry != null, ResolvePawnMapEnabledOverride(entry, mapUniqueId));
        }

        private static SafeZoneEnabledOverride EffectiveEnabledOverride(
            AbysmalSecurityGameComponent? component, int mapUniqueId)
        {
            return SafeZoneRules.EnabledOverrideFor(
                EffectiveMapEnabledRaw(component, mapUniqueId));
        }

        private static void EnsurePawnMapLists(PawnSafeZoneRecord entry)
        {
            if (entry.safeZoneMapLists == null)
            {
                entry.safeZoneMapLists = new List<PawnSafeZoneList>();
            }
        }

        private static PawnSafeZoneList CreatePawnMapEntryFromEffective(
            AbysmalSecurityGameComponent? component, int mapUniqueId,
            SafeZoneEnabledOverride enabledOverride)
        {
            return new PawnSafeZoneList
            {
                mapUniqueId = mapUniqueId,
                names = SafeZoneRules.CopyNamesForOverride(
                    EffectiveMapNamesRaw(component, mapUniqueId)),
                enabledOverride = enabledOverride
            };
        }

        /// <summary>Enable override shown for a pawn and map (Inherit without a per-map entry).</summary>
        public static SafeZoneEnabledOverride ResolvePawnMapEnabledOverride(
            PawnSafeZoneRecord? entry, int mapUniqueId)
        {
            PawnSafeZoneList? mapEntry = FindPawnMapList(entry, mapUniqueId);
            return mapEntry != null
                ? SafeZoneRules.NormalizeEnabledOverride(mapEntry.enabledOverride)
                : SafeZoneEnabledOverride.Inherit;
        }

        /// <summary>
        /// Enables the per-pawn per-map override by copying the effective map list
        /// and effective map enabled state into a new block. An existing list-only
        /// block upgrades its Inherit enable to the copied map state.
        /// </summary>
        public static bool CopyPawnMapOverride(PawnSafeZoneRecord? entry, int mapUniqueId)
        {
            if (entry == null || mapUniqueId < 0)
            {
                return false;
            }
            AbysmalSecurityGameComponent? component = AbysmalSecurityGameComponent.GetOrCreate();
            if (component != null)
            {
                EnsureInitialized(component);
            }
            EnsurePawnMapLists(entry);
            PawnSafeZoneList? existing = FindPawnMapList(entry, mapUniqueId);
            if (existing != null)
            {
                if (existing.enabledOverride != SafeZoneEnabledOverride.Inherit)
                {
                    return false;
                }
                existing.enabledOverride = EffectiveEnabledOverride(component,
                    mapUniqueId);
                version++;
                return true;
            }
            entry.safeZoneMapLists.Add(CreatePawnMapEntryFromEffective(component,
                mapUniqueId, EffectiveEnabledOverride(component, mapUniqueId)));
            version++;
            return true;
        }

        /// <summary>
        /// Removes a per-pawn per-map override so the pawn inherits the effective
        /// map config again.
        /// </summary>
        public static bool DisablePawnMapOverride(PawnSafeZoneRecord? entry, int mapUniqueId)
        {
            if (entry == null || mapUniqueId < 0)
            {
                return false;
            }
            PawnSafeZoneList? existing = FindPawnMapList(entry, mapUniqueId);
            if (existing == null || entry.safeZoneMapLists == null)
            {
                return false;
            }
            entry.safeZoneMapLists.Remove(existing);
            version++;
            return true;
        }

        /// <summary>
        /// Stores the per-pawn per-map enable override. Creating the entry copies
        /// the effective map list and enabled state; Inherit on an existing entry
        /// keeps the own list and follows the effective map enabled.
        /// </summary>
        public static bool SavePawnMapEnabled(PawnSafeZoneRecord? entry, int mapUniqueId,
            SafeZoneEnabledOverride enabled)
        {
            if (entry == null || mapUniqueId < 0)
            {
                return false;
            }
            SafeZoneEnabledOverride normalized = SafeZoneRules.NormalizeEnabledOverride(enabled);
            PawnSafeZoneList? existing = FindPawnMapList(entry, mapUniqueId);
            if (existing == null)
            {
                if (normalized == SafeZoneEnabledOverride.Inherit)
                {
                    return false;
                }
                AbysmalSecurityGameComponent? component = AbysmalSecurityGameComponent.GetOrCreate();
                if (component != null)
                {
                    EnsureInitialized(component);
                }
                EnsurePawnMapLists(entry);
                entry.safeZoneMapLists.Add(CreatePawnMapEntryFromEffective(component,
                    mapUniqueId, normalized));
                version++;
                return true;
            }
            if (existing.enabledOverride == normalized)
            {
                return false;
            }
            existing.enabledOverride = normalized;
            version++;
            return true;
        }

        /// <summary>
        /// Sets the per-pawn list mode for one map. Own creates the per-map
        /// override (copying the effective map list and enabled); Inherit removes
        /// the per-map entry so the pawn inherits the effective map config again.
        /// </summary>
        public static bool SetPawnMapMode(PawnSafeZoneRecord? entry, int mapUniqueId,
            SafeZoneMode mode)
        {
            if (entry == null || mapUniqueId < 0)
            {
                return false;
            }
            if (mode == SafeZoneMode.Own)
            {
                return CopyPawnMapOverride(entry, mapUniqueId);
            }
            return DisablePawnMapOverride(entry, mapUniqueId);
        }

        /// <summary>Stores normalized Own names for this pawn and map list (creating the entry if needed).</summary>
        public static bool SavePawnMapNames(PawnSafeZoneRecord? entry, int mapUniqueId,
            IEnumerable<string>? names)
        {
            if (entry == null || mapUniqueId < 0)
            {
                return false;
            }
            EnsurePawnMapLists(entry);
            PawnSafeZoneList? existing = FindPawnMapList(entry, mapUniqueId);
            if (existing == null)
            {
                AbysmalSecurityGameComponent? component = AbysmalSecurityGameComponent.GetOrCreate();
                if (component != null)
                {
                    EnsureInitialized(component);
                }
                existing = new PawnSafeZoneList
                {
                    mapUniqueId = mapUniqueId,
                    names = SafeZoneRules.NormalizeNames(names),
                    enabledOverride = EffectiveEnabledOverride(component, mapUniqueId)
                };
                entry.safeZoneMapLists.Add(existing);
                version++;
                return true;
            }
            existing.names = SafeZoneRules.NormalizeNames(names);
            version++;
            return true;
        }

        /// <summary>Clears every safe-zone override of one pawn (returns cleared records).</summary>
        public static int ClearPawnSafeZoneOverrides(PawnSafeZoneRecord? entry)
        {
            if (entry == null)
            {
                return 0;
            }
            int reset = 0;
            if (entry.safeZoneMapLists != null && entry.safeZoneMapLists.Count > 0)
            {
                for (int i = 0; i < entry.safeZoneMapLists.Count; i++)
                {
                    if (entry.safeZoneMapLists[i] != null)
                    {
                        reset++;
                    }
                }
                entry.safeZoneMapLists.Clear();
            }
            if (reset > 0)
            {
                version++;
            }
            return reset;
        }

        /// <summary>Clears one map's per-pawn safe-zone override entry.</summary>
        public static bool ClearPawnSafeZoneOverrideForMap(PawnSafeZoneRecord? entry,
            int mapUniqueId)
        {
            PawnSafeZoneList? existing = FindPawnMapList(entry, mapUniqueId);
            if (existing == null || entry == null || entry.safeZoneMapLists == null)
            {
                return false;
            }
            entry.safeZoneMapLists.Remove(existing);
            version++;
            return true;
        }

        /// <summary>
        /// Follows an area rename in every stored safe-zone name list: the save's
        /// shared default, per-map overrides and per-pawn map lists. Writes only
        /// when the old name was stored.
        /// </summary>
        public static bool RenameName(string? oldName, string? newName)
        {
            AbysmalSecurityGameComponent? component = AbysmalSecurityGameComponent.GetOrCreate();
            if (component == null)
            {
                return false;
            }
            EnsureInitialized(component);
            string oldTrimmed = (oldName ?? "").Trim();
            string newTrimmed = (newName ?? "").Trim();
            if (oldTrimmed.Length == 0 || newTrimmed.Length == 0
                || string.Equals(oldTrimmed, newTrimmed, StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }
            bool changed = false;
            if (SafeZoneRules.ContainsName(component.safeZoneNames, oldTrimmed))
            {
                component.safeZoneNames = SafeZoneRules.RenameName(component.safeZoneNames,
                    oldTrimmed, newTrimmed);
                changed = true;
            }
            if (component.safeZoneMapOverrides != null)
            {
                for (int i = 0; i < component.safeZoneMapOverrides.Count; i++)
                {
                    SafeZoneMapOverride? mapOverride = component.safeZoneMapOverrides[i];
                    if (mapOverride == null
                        || !SafeZoneRules.ContainsName(mapOverride.names, oldTrimmed))
                    {
                        continue;
                    }
                    mapOverride.names = SafeZoneRules.RenameName(mapOverride.names,
                        oldTrimmed, newTrimmed);
                    changed = true;
                }
            }
            if (component.entries != null)
            {
                for (int i = 0; i < component.entries.Count; i++)
                {
                    PawnSafeZoneRecord? entry = component.entries[i];
                    if (entry?.safeZoneMapLists == null)
                    {
                        continue;
                    }
                    for (int m = 0; m < entry.safeZoneMapLists.Count; m++)
                    {
                        PawnSafeZoneList? list = entry.safeZoneMapLists[m];
                        if (list == null
                            || !SafeZoneRules.ContainsName(list.names, oldTrimmed))
                        {
                            continue;
                        }
                        list.names = SafeZoneRules.RenameName(list.names,
                            oldTrimmed, newTrimmed);
                        changed = true;
                    }
                }
            }
            if (changed)
            {
                version++;
            }
            return changed;
        }
    }
}
