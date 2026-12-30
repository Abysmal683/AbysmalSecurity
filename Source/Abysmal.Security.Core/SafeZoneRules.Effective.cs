using System;
using System.Collections.Generic;

namespace Abysmal.Security.Core
{
    public static partial class SafeZoneRules
    {
        /// <summary>
        /// Effective global list: a null stored list means unset and resolves to
        /// the default [Home]; an explicit empty list stays empty.
        /// </summary>
        public static List<string> EffectiveNames(IEnumerable<string>? storedNames)
        {
            return storedNames == null
                ? DefaultNames()
                : NormalizeNames(storedNames);
        }

        /// <summary>
        /// R39 / R47 S73 linked maps: effective map-level names. A present map
        /// override (unlinked map) wins (an explicit empty list stays empty); a
        /// linked map (no override) uses the shared global default (unset = [Home]).
        /// No map is special and no source map exists.
        /// </summary>
        public static List<string> MapEffectiveNames(bool hasMapOverride,
            IEnumerable<string>? mapOverrideNames, IEnumerable<string>? globalNames)
        {
            return UseMapOverride(hasMapOverride)
                ? NormalizeNames(mapOverrideNames)
                : EffectiveNames(globalNames);
        }

        /// <summary>
        /// R47 S73: the map override applies whenever the map has one; every map
        /// can be unlinked and linked maps use the shared config.
        /// </summary>
        public static bool UseMapOverride(bool hasMapOverride)
        {
            return hasMapOverride;
        }

        /// <summary>
        /// R39 / R47 S73 layered names: pawn-map Own ?? present map override
        /// (unlinked map) ?? shared global default (linked map).
        /// </summary>
        public static List<string> EffectiveNames(bool hasPawnMapOwn,
            IEnumerable<string>? pawnMapNames, bool hasMapOverride,
            IEnumerable<string>? mapOverrideNames, IEnumerable<string>? globalNames)
        {
            if (hasPawnMapOwn)
            {
                return NormalizeNames(pawnMapNames);
            }
            return MapEffectiveNames(hasMapOverride, mapOverrideNames, globalNames);
        }

        /// <summary>
        /// R46 S68/S69 / R47 S73: effective enabled for one pawn on one map. A
        /// per-pawn per-map override entry wins (Inherit falls back to the
        /// effective map enabled); without a per-map entry the pawn inherits the
        /// effective map enabled. A linked map uses the shared global default; an
        /// unlinked map with an override uses its own.
        /// </summary>
        public static bool EffectivePawnEnabled(bool globalDefault,
            bool hasMapOverride, bool mapEnabledDefault, bool hasPawnMapOverride,
            SafeZoneEnabledOverride pawnMapEnabledOverride)
        {
            bool inheritedMapEnabled = IsEnabled(globalDefault, hasMapOverride,
                mapEnabledDefault, SafeZoneEnabledOverride.Inherit);
            if (!hasPawnMapOverride)
            {
                return inheritedMapEnabled;
            }
            return IsEnabled(inheritedMapEnabled,
                NormalizeEnabledOverride(pawnMapEnabledOverride));
        }

        /// <summary>R46: explicit per-map enable override copied from an effective map state.</summary>
        public static SafeZoneEnabledOverride EnabledOverrideFor(bool effectiveEnabled)
        {
            return effectiveEnabled
                ? SafeZoneEnabledOverride.On
                : SafeZoneEnabledOverride.Off;
        }

        /// <summary>
        /// R47 S76: pure normal-zone resolution for one pawn+map under the linked
        /// maps model. An unlinked map's per-map override wins (including explicit
        /// Unrestricted); a linked map inherits the pawn's shared assignment by
        /// area name (explicit shared Unrestricted included). No shared binding and
        /// no override resolves to None so live vanilla restrictions remain.
        /// </summary>
        public static NormalZoneResolution ResolveNormalZone(
            bool hasShared, bool sharedUnrestricted, string? sharedAreaName,
            IReadOnlyList<ZoneBinding>? overrides, int mapUniqueId)
        {
            if (mapUniqueId < 0)
            {
                return new NormalZoneResolution
                {
                    Kind = NormalZoneResolutionKind.None
                };
            }
            ZoneBinding? overrideBinding = SafeZoneBindings.FindBinding(overrides,
                mapUniqueId);
            if (overrideBinding != null)
            {
                return new NormalZoneResolution
                {
                    Kind = NormalZoneResolutionKind.Override,
                    Binding = CopyZoneBinding(overrideBinding, mapUniqueId)
                };
            }
            if (!hasShared)
            {
                return new NormalZoneResolution
                {
                    Kind = NormalZoneResolutionKind.None
                };
            }
            if (sharedUnrestricted)
            {
                return new NormalZoneResolution
                {
                    Kind = NormalZoneResolutionKind.Shared,
                    Binding = new ZoneBinding
                    {
                        MapUniqueId = mapUniqueId,
                        Unrestricted = true
                    }
                };
            }
            string name = NormalizeSharedAreaName(sharedAreaName);
            if (name.Length == 0)
            {
                return new NormalZoneResolution
                {
                    Kind = NormalZoneResolutionKind.None
                };
            }
            return new NormalZoneResolution
            {
                Kind = NormalZoneResolutionKind.Shared,
                Binding = new ZoneBinding
                {
                    MapUniqueId = mapUniqueId,
                    AreaId = 0,
                    AreaUniqueId = "",
                    AreaLabel = name,
                    ZoneKey = name,
                    Unrestricted = false
                }
            };
        }

        /// <summary>R47 S76: trims a shared normal-zone area name (Home key canonicalizes).</summary>
        public static string NormalizeSharedAreaName(string? areaName)
        {
            string trimmed = (areaName ?? "").Trim();
            if (trimmed.Length == 0)
            {
                return "";
            }
            return IsHomeKey(trimmed) ? HomeName : trimmed;
        }

        public static string NormalZoneAreaName(ZoneBinding? binding)
        {
            if (binding == null)
            {
                return "";
            }
            string key = (binding.ZoneKey ?? "").Trim();
            if (key.Length > 0)
            {
                return key;
            }
            return (binding.AreaLabel ?? "").Trim();
        }

        private static ZoneBinding CopyZoneBinding(ZoneBinding binding, int mapUniqueId)
        {
            return new ZoneBinding
            {
                MapUniqueId = mapUniqueId,
                AreaId = binding.Unrestricted ? 0 : binding.AreaId,
                AreaUniqueId = binding.Unrestricted ? "" : (binding.AreaUniqueId ?? ""),
                AreaLabel = binding.Unrestricted ? "" : (binding.AreaLabel ?? ""),
                Unrestricted = binding.Unrestricted,
                ZoneKey = binding.Unrestricted ? "" : (binding.ZoneKey ?? "")
            };
        }

        /// <summary>
        /// R47 S76: creates the per-map override base used when unlinking a map for
        /// a pawn: copies the inherited effective assignment (by area name or
        /// explicit Unrestricted); without a shared binding the base is explicit
        /// none (Unrestricted).
        /// </summary>
        public static ZoneBinding? CreateNormalZoneOverrideFromInherited(
            bool hasShared, bool sharedUnrestricted, string? sharedAreaName,
            int mapUniqueId)
        {
            if (mapUniqueId < 0)
            {
                return null;
            }
            if (!hasShared || sharedUnrestricted)
            {
                return new ZoneBinding { MapUniqueId = mapUniqueId, Unrestricted = true };
            }
            string name = NormalizeSharedAreaName(sharedAreaName);
            if (name.Length == 0)
            {
                return new ZoneBinding { MapUniqueId = mapUniqueId, Unrestricted = true };
            }
            return new ZoneBinding
            {
                MapUniqueId = mapUniqueId,
                AreaLabel = name,
                ZoneKey = name
            };
        }

        /// <summary>R47 S76: upserts one map's normal-zone override (unrestricted or area name).</summary>
        public static List<ZoneBinding> UpsertNormalZoneOverride(
            IEnumerable<ZoneBinding>? overrides, int mapUniqueId, bool unrestricted,
            string? areaName)
        {
            if (unrestricted)
            {
                return SafeZoneBindings.UpsertBinding(overrides, mapUniqueId,
                    ZoneTarget.UnrestrictedTarget);
            }
            string name = NormalizeSharedAreaName(areaName);
            if (name.Length == 0)
            {
                return SafeZoneBindings.UpsertBinding(overrides, mapUniqueId,
                    ZoneTarget.UnrestrictedTarget);
            }
            return SafeZoneBindings.UpsertBinding(overrides, mapUniqueId,
                ZoneTarget.ForArea(0, "", name, name));
        }

        /// <summary>R47 S76: removes one map's normal-zone override (relink).</summary>
        public static List<ZoneBinding> RemoveNormalZoneOverride(
            IEnumerable<ZoneBinding>? overrides, int mapUniqueId)
        {
            List<ZoneBinding> result = new List<ZoneBinding>();
            if (overrides == null)
            {
                return result;
            }
            foreach (ZoneBinding? binding in overrides)
            {
                if (binding == null)
                {
                    continue;
                }
                if (mapUniqueId >= 0 && binding.MapUniqueId == mapUniqueId)
                {
                    continue;
                }
                result.Add(CopyZoneBinding(binding, binding.MapUniqueId));
            }
            return result;
        }

        /// <summary>R47 S76: removes every per-map normal-zone override (relink all maps).</summary>
        public static List<ZoneBinding> RemoveAllNormalZoneOverrides(
            IEnumerable<ZoneBinding>? overrides)
        {
            return new List<ZoneBinding>();
        }

        public static bool HasNormalZoneOverrides(IEnumerable<ZoneBinding>? overrides)
        {
            if (overrides == null)
            {
                return false;
            }
            foreach (ZoneBinding? binding in overrides)
            {
                if (binding != null && binding.MapUniqueId >= 0)
                {
                    return true;
                }
            }
            return false;
        }

        public static bool HasNormalZoneOverrideForMap(IEnumerable<ZoneBinding>? overrides,
            int mapUniqueId)
        {
            if (overrides == null || mapUniqueId < 0)
            {
                return false;
            }
            foreach (ZoneBinding? binding in overrides)
            {
                if (binding != null && binding.MapUniqueId == mapUniqueId)
                {
                    return true;
                }
            }
            return false;
        }

        /// <summary>R47 S75: pure state of the normal-zone link check for one map.</summary>
        public static bool IsNormalZoneLinked(IEnumerable<ZoneBinding>? overrides,
            int mapUniqueId)
        {
            return mapUniqueId >= 0
                && !HasNormalZoneOverrideForMap(overrides, mapUniqueId);
        }

        /// <summary>
        /// R48 S80: UI mode of the global apply-to-all normal-zone dialog. A linked
        /// map (no map override) assigns into the shared config and warns that
        /// linked maps follow; an unlinked map only touches its own overrides.
        /// </summary>
        public static NormalZoneApplyAllMode ResolveNormalZoneApplyAllMode(
            bool mapHasOverride)
        {
            return UseMapOverride(mapHasOverride)
                ? NormalZoneApplyAllMode.MapOverrideOnly
                : NormalZoneApplyAllMode.SharedLinked;
        }

        /// <summary>R48 S80: whether the primary apply-to-all action changes linked maps.</summary>
        public static bool ApplyAllNormalZoneAffectsLinkedMaps(bool mapHasOverride)
        {
            return ResolveNormalZoneApplyAllMode(mapHasOverride)
                == NormalZoneApplyAllMode.SharedLinked;
        }

        /// <summary>
        /// R48 S80: scope of a global apply-to-all normal-zone assignment on a map.
        /// A linked map (no map override) edits each pawn's shared assignment so
        /// linked maps follow; an unlinked map or a forced unlink/override action
        /// only edits per-pawn per-map overrides so shared config stays untouched.
        /// </summary>
        public static NormalZoneApplyAllScope ResolveNormalZoneApplyAllScope(
            bool mapHasOverride, bool forceMapOverride)
        {
            return forceMapOverride || UseMapOverride(mapHasOverride)
                ? NormalZoneApplyAllScope.MapOverride
                : NormalZoneApplyAllScope.Shared;
        }

        /// <summary>
        /// R48 S80: pure plan for assigning a zone by name (or none when blank) to
        /// every pawn of a map. Shared scope writes the shared pawn assignment of
        /// linked maps; map-override scope (unlinked map or the explicit
        /// unlink/override action) writes only per-map overrides.
        /// </summary>
        public static NormalZoneApplyAllPlan ResolveNormalZoneApplyAll(
            bool mapHasOverride, bool forceMapOverride, string? areaName)
        {
            NormalZoneApplyAllScope scope = ResolveNormalZoneApplyAllScope(
                mapHasOverride, forceMapOverride);
            string name = NormalizeSharedAreaName(areaName);
            return new NormalZoneApplyAllPlan
            {
                Scope = scope,
                Unrestricted = name.Length == 0,
                AreaName = name,
                TouchesSharedConfig = scope == NormalZoneApplyAllScope.Shared
            };
        }

        public static List<ZoneBinding> CopyClipboardBindings(
            IEnumerable<ZoneBinding>? bindings)
        {
            List<ZoneBinding> result = new List<ZoneBinding>();
            if (bindings == null)
            {
                return result;
            }
            Dictionary<int, int> positions = new Dictionary<int, int>();
            foreach (ZoneBinding? binding in bindings)
            {
                if (binding == null || binding.MapUniqueId < 0)
                {
                    continue;
                }
                ZoneBinding copy = binding.Unrestricted
                    ? new ZoneBinding
                    {
                        MapUniqueId = binding.MapUniqueId,
                        Unrestricted = true
                    }
                    : new ZoneBinding
                    {
                        MapUniqueId = binding.MapUniqueId,
                        AreaId = binding.AreaId,
                        AreaUniqueId = (binding.AreaUniqueId ?? "").Trim(),
                        AreaLabel = (binding.AreaLabel ?? "").Trim(),
                        ZoneKey = (binding.ZoneKey ?? "").Trim()
                    };
                if (positions.TryGetValue(copy.MapUniqueId, out int at))
                {
                    result[at] = copy;
                }
                else
                {
                    positions[copy.MapUniqueId] = result.Count;
                    result.Add(copy);
                }
            }
            return result;
        }

        public static List<SafeZoneClipboardList> CopyClipboardSafeLists(
            IEnumerable<SafeZoneClipboardList>? lists)
        {
            List<SafeZoneClipboardList> result = new List<SafeZoneClipboardList>();
            if (lists == null)
            {
                return result;
            }
            Dictionary<int, int> positions = new Dictionary<int, int>();
            foreach (SafeZoneClipboardList? list in lists)
            {
                if (list == null || list.MapUniqueId < 0)
                {
                    continue;
                }
                SafeZoneClipboardList copy = new SafeZoneClipboardList
                {
                    MapUniqueId = list.MapUniqueId,
                    Names = NormalizeNames(list.Names),
                    EnabledOverride = NormalizeEnabledOverride(list.EnabledOverride)
                };
                if (positions.TryGetValue(copy.MapUniqueId, out int at))
                {
                    result[at] = copy;
                }
                else
                {
                    positions[copy.MapUniqueId] = result.Count;
                    result.Add(copy);
                }
            }
            return result;
        }

        /// <summary>
        /// R47 S76 / R48 S77: clipboard snapshot carrying the pawn's shared
        /// normal-zone assignment (area name or explicit Unrestricted, distinct from
        /// "no shared binding") plus its per-map normal-zone overrides and per-map
        /// safe-zone lists (with their per-map enabled overrides).
        /// </summary>
        public static PawnZoneClipboardSnapshot CopyClipboardSnapshot(
            string? sourceLabel, bool hasSharedNormalZone,
            bool sharedNormalZoneUnrestricted, string? sharedNormalZoneArea,
            IEnumerable<ZoneBinding>? bindings,
            IEnumerable<SafeZoneClipboardList>? safeLists)
        {
            string sharedArea = hasSharedNormalZone && !sharedNormalZoneUnrestricted
                ? NormalizeSharedAreaName(sharedNormalZoneArea)
                : "";
            bool normalizedHasShared = hasSharedNormalZone
                && (sharedNormalZoneUnrestricted || sharedArea.Length > 0);
            return new PawnZoneClipboardSnapshot
            {
                SourceLabel = (sourceLabel ?? "").Trim(),
                HasSharedNormalZone = normalizedHasShared,
                SharedNormalZoneUnrestricted = normalizedHasShared
                    && sharedNormalZoneUnrestricted,
                SharedNormalZoneArea = sharedArea,
                Bindings = CopyClipboardBindings(bindings),
                SafeLists = CopyClipboardSafeLists(safeLists)
            };
        }
    }
}
