using System.Collections.Generic;
using Abysmal.Security.Core;
using Verse;

namespace Abysmal.Security.Data
{
    /// <summary>Remembered previous allowed area for one pawn and map.</summary>
    public class PawnSafeZoneMemory : IExposable
    {
        public int mapUniqueId;
        public bool hadArea;
        public int areaId;
        public string areaUniqueId = "";
        public string areaLabel = "";
        public bool threatSeen;

        public void ExposeData()
        {
            Scribe_Values.Look(ref mapUniqueId, "mapUniqueId", 0);
            Scribe_Values.Look(ref hadArea, "hadArea", false);
            Scribe_Values.Look(ref areaId, "areaId", 0);
            Scribe_Values.Look(ref areaUniqueId, "areaUniqueId", "");
            Scribe_Values.Look(ref areaLabel, "areaLabel", "");
            Scribe_Values.Look(ref threatSeen, "threatSeen", false);
            if (Scribe.mode == LoadSaveMode.LoadingVars)
            {
                if (areaUniqueId == null) areaUniqueId = "";
                if (areaLabel == null) areaLabel = "";
            }
        }
    }

    /// <summary>Per-pawn per-map safe-zone list and enable override block.</summary>
    public class PawnSafeZoneList : IExposable
    {
        public int mapUniqueId;
        public List<string> names = new List<string>();
        public SafeZoneEnabledOverride enabledOverride = SafeZoneEnabledOverride.Inherit;

        public void ExposeData()
        {
            Scribe_Values.Look(ref mapUniqueId, "mapUniqueId", 0);
            Scribe_Collections.Look(ref names, "names", LookMode.Value);
            Scribe_Values.Look(ref enabledOverride, "enabledOverride",
                SafeZoneEnabledOverride.Inherit);
            if (Scribe.mode == LoadSaveMode.LoadingVars)
            {
                if (names == null)
                {
                    names = new List<string>();
                }
                else
                {
                    SafeZoneDataRules.NormalizeSafeZoneNames(names);
                }
                enabledOverride = SafeZoneRules.NormalizeEnabledOverride(enabledOverride);
            }
        }
    }

    /// <summary>Optional per-map override block for safe-zone names and enabled default.</summary>
    public class SafeZoneMapOverride : IExposable
    {
        public int mapUniqueId;
        public List<string> names = new List<string>();
        public bool enabledDefault;

        public void ExposeData()
        {
            Scribe_Values.Look(ref mapUniqueId, "mapUniqueId", 0);
            Scribe_Collections.Look(ref names, "names", LookMode.Value);
            Scribe_Values.Look(ref enabledDefault, "enabledDefault", false);
            if (Scribe.mode == LoadSaveMode.LoadingVars)
            {
                if (names == null)
                {
                    names = new List<string>();
                }
                else
                {
                    SafeZoneDataRules.NormalizeSafeZoneNames(names);
                }
            }
        }
    }

    /// <summary>One saved pawn record holding safe-zone overrides and restore memories.</summary>
    public class PawnSafeZoneRecord : IExposable
    {
        public Pawn pawn = null!;
        public string pawnId = "";
        public List<PawnSafeZoneList> safeZoneMapLists = new List<PawnSafeZoneList>();
        public List<PawnSafeZoneMemory> safeZoneRestore = new List<PawnSafeZoneMemory>();

        public void ExposeData()
        {
            Scribe_References.Look(ref pawn, "pawn");
            Scribe_Values.Look(ref pawnId, "pawnId", "");
            Scribe_Collections.Look(ref safeZoneMapLists, "safeZoneMapLists", LookMode.Deep);
            Scribe_Collections.Look(ref safeZoneRestore, "safeZoneRestore", LookMode.Deep);
            if (Scribe.mode == LoadSaveMode.LoadingVars)
            {
                if (pawnId == null) pawnId = "";
                if (safeZoneMapLists == null) safeZoneMapLists = new List<PawnSafeZoneList>();
                if (safeZoneRestore == null) safeZoneRestore = new List<PawnSafeZoneMemory>();
            }
            if (Scribe.mode == LoadSaveMode.PostLoadInit)
            {
                Normalize();
            }
        }

        public void Normalize()
        {
            if (pawn != null && string.IsNullOrEmpty(pawnId))
            {
                pawnId = pawn.GetUniqueLoadID();
            }
            if (pawnId == null) pawnId = "";
            if (safeZoneMapLists == null) safeZoneMapLists = new List<PawnSafeZoneList>();
            if (safeZoneRestore == null) safeZoneRestore = new List<PawnSafeZoneMemory>();
            SafeZoneDataRules.NormalizeSafeZoneMapLists(safeZoneMapLists);
            SafeZoneDataRules.NormalizeSafeZoneMemories(safeZoneRestore);
        }
    }
}
