using System;
using System.Collections.Generic;

namespace Abysmal.Security.Core
{
    public static partial class SafeZoneRules
    {
        public static bool IsHomeKey(string? key)
        {
            return string.Equals((key ?? "").Trim(), HomeKey,
                StringComparison.OrdinalIgnoreCase);
        }

        public static bool NameEquals(string? left, string? right)
        {
            string a = (left ?? "").Trim();
            string b = (right ?? "").Trim();
            return a.Length > 0 && b.Length > 0
                && string.Equals(a, b, StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>
        /// S27: a safe-zone name matches a map area by trimmed case-insensitive
        /// label; the reserved Home name also matches the map's Home area
        /// regardless of the localized Home area label.
        /// </summary>
        public static bool MatchesAreaName(string? name, string? areaLabel, bool isHomeArea)
        {
            string trimmed = (name ?? "").Trim();
            if (trimmed.Length == 0)
            {
                return false;
            }
            if (NameEquals(trimmed, areaLabel))
            {
                return true;
            }
            return isHomeArea && IsHomeKey(trimmed);
        }

        public static List<string> DefaultNames()
        {
            return new List<string> { HomeName };
        }

        /// <summary>
        /// Normalizes global safe-zone names: trimmed, deduped case-insensitively,
        /// max five, first casing/order kept; Home aliases canonicalize to Home.
        /// </summary>
        public static List<string> NormalizeNames(IEnumerable<string>? names)
        {
            List<string> result = new List<string>();
            if (names == null)
            {
                return result;
            }
            HashSet<string> seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (string? raw in names)
            {
                if (result.Count >= MaxZones)
                {
                    break;
                }
                string name = (raw ?? "").Trim();
                if (name.Length == 0)
                {
                    continue;
                }
                if (IsHomeKey(name))
                {
                    name = HomeName;
                }
                if (!seen.Add(name))
                {
                    continue;
                }
                result.Add(name);
            }
            return result;
        }

        /// <summary>
        /// R41 S52: primary line of a safe-zone candidate row: the trimmed zone
        /// label, falling back to the stored name.
        /// </summary>
        public static string CandidateRowLabel(string? label, string? name)
        {
            string trimmed = (label ?? "").Trim();
            return trimmed.Length > 0 ? trimmed : (name ?? "").Trim();
        }

        /// <summary>
        /// R41 S52: secondary line of a candidate row: every map label that
        /// contains the zone, deduped in order and comma-separated.
        /// </summary>
        public static string CandidateMapsDetail(IEnumerable<string>? mapLabels)
        {
            return string.Join(", ", DistinctLabels(mapLabels));
        }

        /// <summary>
        /// R41 S52: candidate tooltip map list wrapped into rows of at most
        /// <paramref name="perRow"/> labels so many maps stay readable.
        /// </summary>
        public static string CandidateMapsTooltip(IEnumerable<string>? mapLabels,
            int perRow = 3)
        {
            List<string> labels = DistinctLabels(mapLabels);
            if (labels.Count == 0)
            {
                return "";
            }
            int width = perRow > 0 ? perRow : 1;
            List<string> rows = new List<string>();
            for (int i = 0; i < labels.Count; i += width)
            {
                rows.Add(string.Join(", ",
                    labels.GetRange(i, Math.Min(width, labels.Count - i))));
            }
            return string.Join("\n", rows);
        }

        /// <summary>
        /// R41 S52: complete tooltip for a candidate row: zone name, maps heading
        /// and every map label wrapped into readable rows.
        /// </summary>
        public static string CandidateTooltip(string? label, string? name,
            string? mapsHeading, IEnumerable<string>? mapLabels, int perRow = 3)
        {
            string title = CandidateRowLabel(label, name);
            string maps = CandidateMapsTooltip(mapLabels, perRow);
            if (maps.Length == 0)
            {
                return title;
            }
            string heading = (mapsHeading ?? "").Trim();
            return heading.Length == 0
                ? title + "\n" + maps
                : title + "\n" + heading + "\n" + maps;
        }

        /// <summary>
        /// R41 S52: picker search matches the zone label, stored name or any map
        /// label containing the zone.
        /// </summary>
        public static bool CandidateMatchesSearch(string? term, string? label,
            string? name, IEnumerable<string>? mapLabels)
        {
            string query = (term ?? "").Trim();
            if (query.Length == 0)
            {
                return true;
            }
            if ((label ?? "").Contains(query, StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }
            if ((name ?? "").Contains(query, StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }
            if (mapLabels != null)
            {
                foreach (string? map in mapLabels)
                {
                    if ((map ?? "").Contains(query,
                        StringComparison.OrdinalIgnoreCase))
                    {
                        return true;
                    }
                }
            }
            return false;
        }

        private static List<string> DistinctLabels(IEnumerable<string>? labels)
        {
            List<string> result = new List<string>();
            if (labels == null)
            {
                return result;
            }
            HashSet<string> seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (string? raw in labels)
            {
                string trimmed = (raw ?? "").Trim();
                if (trimmed.Length == 0 || !seen.Add(trimmed))
                {
                    continue;
                }
                result.Add(trimmed);
            }
            return result;
        }

        public static List<SafeZoneZoneName> AggregateZoneNames(
            IEnumerable<SafeZoneZoneSource>? sources,
            IEnumerable<string>? presentNames = null)
        {
            List<SafeZoneZoneName> result = new List<SafeZoneZoneName>();
            if (sources == null)
            {
                return result;
            }
            List<string> present = NormalizeNames(presentNames);
            Dictionary<string, int> byName =
                new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
            foreach (SafeZoneZoneSource? source in sources)
            {
                if (source == null)
                {
                    continue;
                }
                string name = (source.Name ?? "").Trim();
                if (name.Length == 0)
                {
                    continue;
                }
                if (IsHomeKey(name))
                {
                    name = HomeName;
                }
                if (ContainsName(present, name))
                {
                    continue;
                }
                string label = (source.Label ?? "").Trim();
                string mapLabel = (source.MapLabel ?? "").Trim();
                if (byName.TryGetValue(name, out int index))
                {
                    SafeZoneZoneName existing = result[index];
                    if (existing.Label.Length == 0 && label.Length > 0)
                    {
                        existing.Label = label;
                    }
                    if (mapLabel.Length > 0 && !ContainsName(existing.MapLabels, mapLabel))
                    {
                        existing.MapLabels.Add(mapLabel);
                    }
                    continue;
                }
                SafeZoneZoneName entry = new SafeZoneZoneName
                {
                    Name = name,
                    Label = label.Length > 0 ? label : name
                };
                if (mapLabel.Length > 0)
                {
                    entry.MapLabels.Add(mapLabel);
                }
                byName[name] = result.Count;
                result.Add(entry);
            }
            return result;
        }

        /// <summary>
        /// R39: copies the inherited effective list into a new override block.
        /// An unset inherited list resolves to the default [Home]; explicit empty
        /// stays empty.
        /// </summary>
        public static List<string> CopyNamesForOverride(
            IEnumerable<string>? inheritedEffectiveNames)
        {
            return inheritedEffectiveNames == null
                ? DefaultNames()
                : NormalizeNames(inheritedEffectiveNames);
        }

        public static bool ContainsName(IEnumerable<string>? names, string? name)
        {
            string trimmed = (name ?? "").Trim();
            if (trimmed.Length == 0 || names == null)
            {
                return false;
            }
            if (IsHomeKey(trimmed))
            {
                trimmed = HomeName;
            }
            foreach (string? existing in names)
            {
                if (NameEquals(existing, trimmed))
                {
                    return true;
                }
            }
            return false;
        }

        /// <summary>
        /// Toggles a zone name in a safe-zone list: present removes it; absent adds
        /// it when there is room (max 5), preserving order and normalization.
        /// </summary>
        public static List<string> ToggleName(IEnumerable<string>? names, string? name)
        {
            List<string> result = NormalizeNames(names);
            string trimmed = (name ?? "").Trim();
            if (trimmed.Length == 0)
            {
                return result;
            }
            if (IsHomeKey(trimmed))
            {
                trimmed = HomeName;
            }
            for (int i = 0; i < result.Count; i++)
            {
                if (NameEquals(result[i], trimmed))
                {
                    result.RemoveAt(i);
                    return result;
                }
            }
            if (result.Count < MaxZones)
            {
                result.Add(trimmed);
            }
            return result;
        }

        /// <summary>
        /// Follows an area rename in stored safe-zone names, preserving order and
        /// collapsing duplicates.
        /// </summary>
        public static List<string> RenameName(IEnumerable<string>? names,
            string? oldName, string? newName)
        {
            List<string> result = new List<string>();
            if (names != null)
            {
                string oldTrimmed = (oldName ?? "").Trim();
                string newTrimmed = (newName ?? "").Trim();
                if (IsHomeKey(newTrimmed))
                {
                    newTrimmed = HomeName;
                }
                foreach (string? raw in names)
                {
                    string name = (raw ?? "").Trim();
                    if (name.Length == 0)
                    {
                        continue;
                    }
                    if (oldTrimmed.Length > 0 && newTrimmed.Length > 0
                        && NameEquals(name, oldTrimmed))
                    {
                        result.Add(newTrimmed);
                    }
                    else
                    {
                        result.Add(name);
                    }
                }
            }
            return NormalizeNames(result);
        }
    }
}
