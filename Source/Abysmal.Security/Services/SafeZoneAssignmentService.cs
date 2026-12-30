using System;
using System.Collections.Generic;
using Abysmal.Security.Core;
using Abysmal.Security.Data;
using RimWorld;
using Verse;

namespace Abysmal.Security.Services
{
    /// <summary>
    /// RimWorld adapter for safe-zone map areas: area collection, candidate
    /// resolution and remembered-area lookup. No per-tick or per-frame work;
    /// called from UI actions and service reads only.
    /// </summary>
    public static partial class SafeZoneAssignmentService
    {
        public static bool IsAssignableArea(Area? area)
        {
            return area is Area_Allowed || area is Area_Home;
        }

        public static List<Area> CollectMapAreas(Map? map)
        {
            List<Area> result = new List<Area>();
            AreaManager? manager = map?.areaManager;
            if (manager == null)
            {
                return result;
            }
            HashSet<Area> seen = new HashSet<Area>();
            if (manager.AllAreas != null)
            {
                foreach (Area area in manager.AllAreas)
                {
                    if (IsAssignableArea(area))
                    {
                        AddArea(result, seen, area);
                    }
                }
            }
            if (manager.Home is Area_Home)
            {
                AddArea(result, seen, manager.Home);
            }
            return result;
        }

        private static void AddArea(List<Area> areas, HashSet<Area> seen, Area? area)
        {
            if (area != null && seen.Add(area))
            {
                areas.Add(area);
            }
        }

        internal static bool IsUsablePawn(Pawn? pawn)
        {
            return pawn != null && !pawn.Dead && pawn.playerSettings != null;
        }

        internal static bool MatchesAreaIdentity(Area? area, int areaId,
            string? areaUniqueId)
        {
            if (area == null)
            {
                return false;
            }
            if (areaId != 0 && area.ID == areaId)
            {
                return true;
            }
            return !string.IsNullOrEmpty(areaUniqueId)
                && string.Equals(area.GetUniqueLoadID(), areaUniqueId,
                    StringComparison.Ordinal);
        }

        /// <summary>
        /// Resolves a stored safe-zone name on a map by matching an important
        /// area label (allowed or Home), trimmed case-insensitively. Technical
        /// vanilla areas are never returned; a missing name returns null.
        /// </summary>
        public static Area? ResolveSafeZoneArea(Map? map, string? name)
        {
            if (map == null || string.IsNullOrWhiteSpace(name))
            {
                return null;
            }
            string trimmed = name.Trim();
            foreach (Area area in CollectMapAreas(map))
            {
                if (area != null
                    && SafeZoneRules.MatchesAreaName(trimmed, area.Label,
                        area is Area_Home))
                {
                    return area;
                }
            }
            return null;
        }

        /// <summary>
        /// Resolves a remembered safe-zone previous area by live area ID or
        /// unique load ID only. A deleted area returns null so the caller restores
        /// unrestricted.
        /// </summary>
        public static Area? ResolveRememberedArea(Map? map, PawnSafeZoneMemory? memory)
        {
            if (map?.areaManager == null || memory == null || !memory.hadArea)
            {
                return null;
            }
            if (map.areaManager.AllAreas != null)
            {
                foreach (Area area in map.areaManager.AllAreas)
                {
                    if (MatchesRememberedArea(area, memory))
                    {
                        return area;
                    }
                }
            }
            Area? home = map.areaManager.Home;
            return home != null && MatchesRememberedArea(home, memory) ? home : null;
        }

        private static bool MatchesRememberedArea(Area? area, PawnSafeZoneMemory memory)
        {
            return MatchesAreaIdentity(area, memory.areaId, memory.areaUniqueId);
        }

        /// <summary>
        /// Resolves a saved binding on a map by live area ID or unique load ID first,
        /// then by its stored zone name against a matching important area label.
        /// </summary>
        public static Area? ResolveArea(Map? map, ZoneBinding? binding)
        {
            if (map == null || binding == null || binding.Unrestricted)
            {
                return null;
            }
            List<Area> areas = CollectMapAreas(map);
            if (areas.Count == 0)
            {
                return null;
            }
            for (int i = 0; i < areas.Count; i++)
            {
                Area area = areas[i];
                if (MatchesAreaIdentity(area, binding.AreaId, binding.AreaUniqueId))
                {
                    return area;
                }
            }
            string zoneName = (binding.ZoneKey ?? "").Trim();
            if (zoneName.Length > 0)
            {
                for (int i = 0; i < areas.Count; i++)
                {
                    if (SafeZoneRules.MatchesAreaName(zoneName, areas[i].Label,
                        areas[i] is Area_Home))
                    {
                        return areas[i];
                    }
                }
            }
            return null;
        }

        /// <summary>One option of the safe-zone add menu, aggregated across all maps.</summary>
        public sealed class SafeZoneCandidate
        {
            public string Name { get; init; } = "";
            public string Label { get; init; } = "";
            public List<string> MapLabels { get; init; } = new List<string>();
        }

        /// <summary>
        /// Safe-zone add candidates aggregated from every loaded map, one row
        /// per unique zone name (trimmed case-insensitive, Home canonicalized) with
        /// the reference map labels as detail. Technical vanilla areas are never offered.
        /// </summary>
        public static List<SafeZoneCandidate> SafeZoneCandidates(
            IEnumerable<string>? presentNames)
        {
            List<SafeZoneZoneSource> sources = new List<SafeZoneZoneSource>();
            if (Find.Maps != null)
            {
                for (int m = 0; m < Find.Maps.Count; m++)
                {
                    Map? map = Find.Maps[m];
                    if (map == null || map.Disposed)
                    {
                        continue;
                    }
                    string mapLabel = MapDisplayLabel(map);
                    Area_Home? home = map.areaManager?.Home as Area_Home;
                    if (home != null)
                    {
                        string homeLabel = (home.Label ?? "").Trim();
                        sources.Add(new SafeZoneZoneSource
                        {
                            Name = SafeZoneRules.HomeName,
                            Label = homeLabel.Length > 0
                                ? homeLabel
                                : SafeZoneRules.HomeName,
                            MapLabel = mapLabel
                        });
                    }
                    List<Area> assignable = CollectMapAreas(map);
                    assignable.Sort((left, right) => string.Compare(
                        left?.Label ?? "", right?.Label ?? "",
                        StringComparison.OrdinalIgnoreCase));
                    foreach (Area area in assignable)
                    {
                        if (!(area is Area_Allowed allowed))
                        {
                            continue;
                        }
                        string areaLabel = (allowed.Label ?? "").Trim();
                        if (areaLabel.Length == 0
                            || !IsValidAreaLabel(areaLabel))
                        {
                            continue;
                        }
                        sources.Add(new SafeZoneZoneSource
                        {
                            Name = areaLabel,
                            Label = areaLabel,
                            MapLabel = mapLabel
                        });
                    }
                }
            }
            List<SafeZoneZoneName> aggregated = SafeZoneRules.AggregateZoneNames(
                sources, presentNames);
            List<SafeZoneCandidate> result = new List<SafeZoneCandidate>(aggregated.Count);
            for (int i = 0; i < aggregated.Count; i++)
            {
                SafeZoneZoneName entry = aggregated[i];
                result.Add(new SafeZoneCandidate
                {
                    Name = entry.Name,
                    Label = entry.Label,
                    MapLabels = entry.MapLabels
                });
            }
            return result;
        }

        private static bool IsValidAreaLabel(string? label)
        {
            string trimmed = (label ?? "").Trim();
            return trimmed.Length > 0
                && !string.Equals(trimmed, "Home", StringComparison.OrdinalIgnoreCase)
                && !SafeZoneRules.IsHomeKey(trimmed);
        }

        private static string MapDisplayLabel(Map? map)
        {
            return map == null ? "—" : map.ToString();
        }
    }
}
