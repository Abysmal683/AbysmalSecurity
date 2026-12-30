using System;
using System.Collections.Generic;
using Abysmal.Security.Core;
using Abysmal.Security.Services;
using Verse;

namespace Abysmal.Security.Data
{
    /// <summary>Save-scoped safe-zone configuration and per-pawn records.</summary>
    public class AbysmalSecurityGameComponent : GameComponent
    {
        public const int CurrentSchemaVersion = 1;

        public int schemaVersion = CurrentSchemaVersion;
        public List<string> safeZoneNames = SafeZoneRules.DefaultNames();
        public bool safeZoneDefaultEnabled;
        public List<SafeZoneMapOverride> safeZoneMapOverrides = new List<SafeZoneMapOverride>();
        public List<PawnSafeZoneRecord> entries = new List<PawnSafeZoneRecord>();

        public AbysmalSecurityGameComponent(Game game) : base()
        {
            SafeZoneService.Reset();
        }

        public override void LoadedGame()
        {
            base.LoadedGame();
            SafeZoneService.Reset();
            SafeZoneStore.EnsureInitialized(this);
            SafeZoneStore.NotifyGameContextChanged();
            SafeZoneTriggers.Notify(SafeZoneTrigger.Load, null);
        }

        public override void StartedNewGame()
        {
            base.StartedNewGame();
            safeZoneNames = SafeZoneRules.DefaultNames();
            safeZoneDefaultEnabled = false;
            safeZoneMapOverrides = new List<SafeZoneMapOverride>();
            entries = new List<PawnSafeZoneRecord>();
            schemaVersion = CurrentSchemaVersion;
            SafeZoneService.Reset();
            SafeZoneStore.EnsureInitialized(this);
            SafeZoneStore.NotifyGameContextChanged();
            SafeZoneTriggers.Notify(SafeZoneTrigger.Spawn, null);
        }

        public override void GameComponentTick()
        {
            if (Find.TickManager != null && Find.TickManager.TicksGame % 250 == 0)
            {
                SafeZoneService.Tick();
            }
        }

        public override void ExposeData()
        {
            Scribe_Values.Look(ref schemaVersion, "schemaVersion", CurrentSchemaVersion);
            Scribe_Collections.Look(ref safeZoneNames, "safeZoneNames", LookMode.Value);
            Scribe_Values.Look(ref safeZoneDefaultEnabled, "safeZoneDefaultEnabled", false);
            Scribe_Collections.Look(ref safeZoneMapOverrides, "safeZoneMapOverrides",
                LookMode.Deep);
            Scribe_Collections.Look(ref entries, "entries", LookMode.Deep);

            if (Scribe.mode == LoadSaveMode.LoadingVars)
            {
                if (schemaVersion <= 0)
                {
                    schemaVersion = CurrentSchemaVersion;
                }
                safeZoneNames = safeZoneNames == null
                    ? SafeZoneRules.DefaultNames()
                    : SafeZoneRules.NormalizeNames(safeZoneNames);
                if (safeZoneMapOverrides == null)
                {
                    safeZoneMapOverrides = new List<SafeZoneMapOverride>();
                }
                else
                {
                    SafeZoneDataRules.NormalizeSafeZoneMapOverrides(safeZoneMapOverrides);
                }
                if (entries == null)
                {
                    entries = new List<PawnSafeZoneRecord>();
                }
            }
            if (Scribe.mode == LoadSaveMode.PostLoadInit)
            {
                SafeZoneDataRules.NormalizeSafeZoneMapOverrides(safeZoneMapOverrides);
                if (entries != null)
                {
                    for (int i = 0; i < entries.Count; i++)
                    {
                        entries[i]?.Normalize();
                    }
                }
            }
        }

        public PawnSafeZoneRecord? GetEntry(Pawn? pawn)
        {
            if (pawn == null || entries == null)
            {
                return null;
            }
            for (int i = 0; i < entries.Count; i++)
            {
                PawnSafeZoneRecord? entry = entries[i];
                if (entry != null && entry.pawn == pawn)
                {
                    return entry;
                }
            }
            return null;
        }

        public PawnSafeZoneRecord? GetOrCreateEntry(Pawn? pawn)
        {
            if (pawn == null)
            {
                return null;
            }
            PawnSafeZoneRecord? entry = GetEntry(pawn);
            if (entry == null)
            {
                entry = new PawnSafeZoneRecord { pawn = pawn, pawnId = pawn.GetUniqueLoadID() };
                if (entries == null)
                {
                    entries = new List<PawnSafeZoneRecord>();
                }
                entries.Add(entry);
            }
            entry.Normalize();
            return entry;
        }

        /// <summary>
        /// Returns the live component, creating one if the game did not auto-register it.
        /// Returns null only when no game is loaded or creation fails.
        /// </summary>
        public static AbysmalSecurityGameComponent? GetOrCreate()
        {
            if (Current.Game == null)
            {
                return null;
            }
            AbysmalSecurityGameComponent? component =
                Current.Game.GetComponent<AbysmalSecurityGameComponent>();
            if (component != null)
            {
                return component;
            }
            try
            {
                component = new AbysmalSecurityGameComponent(Current.Game);
                Current.Game.components.Add(component);
                return component;
            }
            catch (Exception exception)
            {
                AbysmalSecurityLog.Error(
                    "Could not create AbysmalSecurityGameComponent: " + exception);
                return null;
            }
        }
    }
}
