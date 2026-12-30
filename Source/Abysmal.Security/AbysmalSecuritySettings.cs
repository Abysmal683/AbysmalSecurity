using Abysmal.Security.Core;
using Verse;

namespace Abysmal.Security
{
    public class AbysmalSecuritySettings : ModSettings
    {
        public const bool DefaultZoneSystemEnabled = SafeZoneFeatureRules.DefaultZoneSystemEnabled;
        public const bool DefaultSafeZoneModuleEnabled = SafeZoneFeatureRules.DefaultSafeZoneModuleEnabled;

        public bool zoneSystemEnabled = DefaultZoneSystemEnabled;
        public bool safeZoneModuleEnabled = DefaultSafeZoneModuleEnabled;
        public bool safeZonesEnabled;
        public int safeZoneDangerWeight = SafeZoneWeights.DefaultDanger;
        public int safeZoneTemperatureWeight = SafeZoneWeights.DefaultTemperature;
        public int safeZoneEnvironmentWeight = SafeZoneWeights.DefaultEnvironment;
        public int safeZoneDistanceWeight = SafeZoneWeights.DefaultDistance;
        public int safeZoneComfortWeight = SafeZoneWeights.DefaultComfort;
        public bool logSafeZones;
        public bool logSafeZoneVerbose;

        public static bool CurrentZoneSystemEnabled => ResolveZoneSystemEnabled(AbysmalSecurityMod.Settings);

        public static bool ResolveZoneSystemEnabled(AbysmalSecuritySettings? settings)
        {
            return SafeZoneFeatureRules.ResolveZoneSystemEnabled(
                settings != null ? (bool?)settings.zoneSystemEnabled : null);
        }

        public static bool CurrentSafeZoneModuleEnabled => ResolveSafeZoneModuleEnabled(AbysmalSecurityMod.Settings);

        public static bool ResolveSafeZoneModuleEnabled(AbysmalSecuritySettings? settings)
        {
            return SafeZoneFeatureRules.ResolveSafeZoneModuleEnabled(
                settings != null ? (bool?)settings.safeZoneModuleEnabled : null);
        }

        public static bool SafeZoneFeatureEnabled => ResolveSafeZoneFeatureEnabled(AbysmalSecurityMod.Settings);

        public static bool ResolveSafeZoneFeatureEnabled(AbysmalSecuritySettings? settings)
        {
            return SafeZoneFeatureRules.ResolveSafeZoneFeatureEnabled(
                settings != null ? (bool?)settings.zoneSystemEnabled : null,
                settings != null ? (bool?)settings.safeZoneModuleEnabled : null);
        }

        public static SafeZoneWeights CurrentSafeZoneWeights
        {
            get
            {
                AbysmalSecuritySettings? settings = AbysmalSecurityMod.Settings;
                if (settings == null)
                {
                    return SafeZoneWeights.Default;
                }
                return SafeZoneWeights.Clamped(
                    settings.safeZoneDangerWeight,
                    settings.safeZoneTemperatureWeight,
                    settings.safeZoneEnvironmentWeight,
                    settings.safeZoneDistanceWeight,
                    settings.safeZoneComfortWeight);
            }
        }

        public void ResetToDefaults()
        {
            zoneSystemEnabled = DefaultZoneSystemEnabled;
            safeZoneModuleEnabled = DefaultSafeZoneModuleEnabled;
            safeZonesEnabled = false;
            safeZoneDangerWeight = SafeZoneWeights.DefaultDanger;
            safeZoneTemperatureWeight = SafeZoneWeights.DefaultTemperature;
            safeZoneEnvironmentWeight = SafeZoneWeights.DefaultEnvironment;
            safeZoneDistanceWeight = SafeZoneWeights.DefaultDistance;
            safeZoneComfortWeight = SafeZoneWeights.DefaultComfort;
            logSafeZones = false;
            logSafeZoneVerbose = false;
        }

        public override void ExposeData()
        {
            Scribe_Values.Look(ref zoneSystemEnabled, "zoneSystemEnabled", DefaultZoneSystemEnabled);
            Scribe_Values.Look(ref safeZoneModuleEnabled, "safeZoneModuleEnabled", DefaultSafeZoneModuleEnabled);
            Scribe_Values.Look(ref safeZonesEnabled, "safeZonesEnabled", false);
            Scribe_Values.Look(ref safeZoneDangerWeight, "safeZoneDangerWeight", SafeZoneWeights.DefaultDanger);
            Scribe_Values.Look(ref safeZoneTemperatureWeight, "safeZoneTemperatureWeight", SafeZoneWeights.DefaultTemperature);
            Scribe_Values.Look(ref safeZoneEnvironmentWeight, "safeZoneEnvironmentWeight", SafeZoneWeights.DefaultEnvironment);
            Scribe_Values.Look(ref safeZoneDistanceWeight, "safeZoneDistanceWeight", SafeZoneWeights.DefaultDistance);
            Scribe_Values.Look(ref safeZoneComfortWeight, "safeZoneComfortWeight", SafeZoneWeights.DefaultComfort);
            Scribe_Values.Look(ref logSafeZones, "logSafeZones", false);
            Scribe_Values.Look(ref logSafeZoneVerbose, "logSafeZoneVerbose", false);

            if (Scribe.mode == LoadSaveMode.LoadingVars)
            {
                safeZoneDangerWeight = SafeZoneWeights.Clamp(safeZoneDangerWeight);
                safeZoneTemperatureWeight = SafeZoneWeights.Clamp(safeZoneTemperatureWeight);
                safeZoneEnvironmentWeight = SafeZoneWeights.Clamp(safeZoneEnvironmentWeight);
                safeZoneDistanceWeight = SafeZoneWeights.Clamp(safeZoneDistanceWeight);
                safeZoneComfortWeight = SafeZoneWeights.Clamp(safeZoneComfortWeight);
            }
        }
    }
}
