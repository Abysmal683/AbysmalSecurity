using System;
using System.Collections.Generic;

namespace Abysmal.Security.Core
{
    /// <summary>
    /// Pure target of a per-map zone assignment: either Unrestricted or one map area.
    /// </summary>
    public readonly struct ZoneTarget
    {
        private readonly int areaId;
        private readonly string areaUniqueId;
        private readonly string areaLabel;
        private readonly string zoneKey;
        private readonly bool unrestricted;

        private ZoneTarget(bool unrestricted, int areaId, string areaUniqueId,
            string areaLabel, string zoneKey)
        {
            this.unrestricted = unrestricted;
            this.areaId = areaId;
            this.areaUniqueId = areaUniqueId ?? "";
            this.areaLabel = areaLabel ?? "";
            this.zoneKey = zoneKey ?? "";
        }

        public int AreaId => areaId;
        public string AreaUniqueId => areaUniqueId;
        public string AreaLabel => areaLabel;
        public string ZoneKey => zoneKey;
        public bool Unrestricted => unrestricted;

        public static ZoneTarget UnrestrictedTarget => new ZoneTarget(true, 0, "", "", "");

        public static ZoneTarget ForArea(int areaId, string? areaUniqueId,
            string? areaLabel, string? zoneKey = null)
        {
            return new ZoneTarget(false, areaId, areaUniqueId ?? "",
                areaLabel ?? "", zoneKey ?? "");
        }
    }

    /// <summary>Core zone binding data.</summary>
    public sealed class ZoneBinding
    {
        public int MapUniqueId { get; init; }
        public int AreaId { get; init; }
        public string AreaUniqueId { get; init; } = "";
        public string AreaLabel { get; init; } = "";
        public bool Unrestricted { get; init; }
        public string ZoneKey { get; init; } = "";
    }

    /// <summary>
    /// Minimal safe-zone binding helpers: per-map lookup and non-mutating upsert.
    /// </summary>
    public static class SafeZoneBindings
    {
        public static ZoneBinding? FindBinding(IReadOnlyList<ZoneBinding>? bindings,
            int mapUniqueId)
        {
            if (bindings == null)
            {
                return null;
            }
            for (int i = 0; i < bindings.Count; i++)
            {
                ZoneBinding? binding = bindings[i];
                if (binding != null && binding.MapUniqueId == mapUniqueId)
                {
                    return binding;
                }
            }
            return null;
        }

        public static List<ZoneBinding> UpsertBinding(
            IEnumerable<ZoneBinding>? bindings, int mapUniqueId, ZoneTarget target)
        {
            List<ZoneBinding> result = new List<ZoneBinding>();
            bool hasMap = mapUniqueId >= 0;
            if (bindings != null)
            {
                foreach (ZoneBinding? binding in bindings)
                {
                    if (binding == null)
                    {
                        continue;
                    }
                    if (hasMap && binding.MapUniqueId == mapUniqueId)
                    {
                        continue;
                    }
                    result.Add(Copy(binding));
                }
            }
            if (hasMap)
            {
                result.Add(Create(mapUniqueId, target));
            }
            return result;
        }

        private static ZoneBinding Copy(ZoneBinding binding)
        {
            return new ZoneBinding
            {
                MapUniqueId = binding.MapUniqueId,
                AreaId = binding.AreaId,
                AreaUniqueId = binding.AreaUniqueId ?? "",
                AreaLabel = binding.AreaLabel ?? "",
                Unrestricted = binding.Unrestricted,
                ZoneKey = binding.ZoneKey ?? ""
            };
        }

        private static ZoneBinding Create(int mapUniqueId, ZoneTarget target)
        {
            if (target.Unrestricted)
            {
                return new ZoneBinding
                {
                    MapUniqueId = mapUniqueId,
                    AreaId = 0,
                    AreaUniqueId = "",
                    AreaLabel = "",
                    Unrestricted = true,
                    ZoneKey = ""
                };
            }
            return new ZoneBinding
            {
                MapUniqueId = mapUniqueId,
                AreaId = target.AreaId,
                AreaUniqueId = target.AreaUniqueId ?? "",
                AreaLabel = target.AreaLabel ?? "",
                Unrestricted = false,
                ZoneKey = target.ZoneKey ?? ""
            };
        }
    }
}
