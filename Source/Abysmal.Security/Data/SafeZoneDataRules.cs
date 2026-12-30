using System.Collections.Generic;
using Abysmal.Security.Core;

namespace Abysmal.Security.Data
{
    /// <summary>Normalization helpers for persisted safe-zone data.</summary>
    public static class SafeZoneDataRules
    {
        public static void NormalizeSafeZoneMemories(List<PawnSafeZoneMemory>? values)
        {
            if (values == null)
            {
                return;
            }
            Dictionary<int, PawnSafeZoneMemory> unique =
                new Dictionary<int, PawnSafeZoneMemory>();
            foreach (PawnSafeZoneMemory? value in values)
            {
                if (value == null || value.mapUniqueId < 0)
                {
                    continue;
                }
                value.areaUniqueId = (value.areaUniqueId ?? "").Trim();
                value.areaLabel = (value.areaLabel ?? "").Trim();
                if (!value.hadArea)
                {
                    value.areaId = 0;
                    value.areaUniqueId = "";
                    value.areaLabel = "";
                }
                unique[value.mapUniqueId] = value;
            }
            values.Clear();
            values.AddRange(unique.Values);
        }

        public static void NormalizeSafeZoneNames(List<string>? values)
        {
            if (values == null)
            {
                return;
            }
            List<string> normalized = SafeZoneRules.NormalizeNames(values);
            values.Clear();
            values.AddRange(normalized);
        }

        public static void NormalizeSafeZoneMapLists(List<PawnSafeZoneList>? values)
        {
            if (values == null)
            {
                return;
            }
            Dictionary<int, PawnSafeZoneList> unique =
                new Dictionary<int, PawnSafeZoneList>();
            foreach (PawnSafeZoneList? value in values)
            {
                if (value == null || value.mapUniqueId < 0)
                {
                    continue;
                }
                value.names = SafeZoneRules.NormalizeNames(value.names);
                value.enabledOverride = SafeZoneRules.NormalizeEnabledOverride(
                    value.enabledOverride);
                unique[value.mapUniqueId] = value;
            }
            values.Clear();
            values.AddRange(unique.Values);
        }

        public static void NormalizeSafeZoneMapOverrides(List<SafeZoneMapOverride>? values)
        {
            if (values == null)
            {
                return;
            }
            Dictionary<int, SafeZoneMapOverride> unique =
                new Dictionary<int, SafeZoneMapOverride>();
            foreach (SafeZoneMapOverride? value in values)
            {
                if (value == null || value.mapUniqueId < 0)
                {
                    continue;
                }
                value.names = SafeZoneRules.NormalizeNames(value.names);
                unique[value.mapUniqueId] = value;
            }
            values.Clear();
            values.AddRange(unique.Values);
        }
    }
}
