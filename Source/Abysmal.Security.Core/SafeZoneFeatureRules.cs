namespace Abysmal.Security.Core
{
    /// <summary>
    /// Pure feature gates for the safe-zone module. Both root switches default ON;
    /// an absent stored value resolves back to ON for backwards compatibility. The
    /// existing per-save/per-pawn safe-zone default stays beneath these root gates.
    /// </summary>
    public static class SafeZoneFeatureRules
    {
        public const bool DefaultZoneSystemEnabled = true;
        public const bool DefaultSafeZoneModuleEnabled = true;

        public static bool ResolveZoneSystemEnabled(bool? stored)
        {
            return stored ?? DefaultZoneSystemEnabled;
        }

        public static bool ResolveSafeZoneModuleEnabled(bool? stored)
        {
            return stored ?? DefaultSafeZoneModuleEnabled;
        }

        public static bool IsSafeZoneFeatureEnabled(bool zoneSystemEnabled,
            bool safeZoneModuleEnabled)
        {
            return zoneSystemEnabled && safeZoneModuleEnabled;
        }

        public static bool ResolveSafeZoneFeatureEnabled(bool? storedZoneSystem,
            bool? storedSafeZoneModule)
        {
            return IsSafeZoneFeatureEnabled(
                ResolveZoneSystemEnabled(storedZoneSystem),
                ResolveSafeZoneModuleEnabled(storedSafeZoneModule));
        }

        /// <summary>
        /// Effective safe-zone activity: the root feature must be on and the
        /// existing safe-zone default/override resolution stays beneath it.
        /// </summary>
        public static bool IsSafeZoneEnabled(bool zoneSystemEnabled,
            bool safeZoneModuleEnabled, bool safeZoneEffectiveEnabled)
        {
            return IsSafeZoneFeatureEnabled(zoneSystemEnabled,
                    safeZoneModuleEnabled)
                && safeZoneEffectiveEnabled;
        }

        public static bool ShowSafeZoneUi(bool zoneSystemEnabled,
            bool safeZoneModuleEnabled)
        {
            return IsSafeZoneFeatureEnabled(zoneSystemEnabled,
                safeZoneModuleEnabled);
        }

        public static bool ShouldApplySafeZone(bool zoneSystemEnabled,
            bool safeZoneModuleEnabled)
        {
            return IsSafeZoneFeatureEnabled(zoneSystemEnabled,
                safeZoneModuleEnabled);
        }

        public static bool ShouldReleaseSafeZone(bool zoneSystemEnabled,
            bool safeZoneModuleEnabled)
        {
            return !IsSafeZoneFeatureEnabled(zoneSystemEnabled,
                safeZoneModuleEnabled);
        }

        /// <summary>
        /// A safe-zone assignment is released when the feature is off and the pawn
        /// either has an active restore memory or is sitting in a safe-zone area.
        /// </summary>
        public static bool ShouldReleaseSafeZoneRestriction(bool featureEnabled,
            bool hasMemory, bool currentMatchesSafeArea)
        {
            return !featureEnabled && (hasMemory || currentMatchesSafeArea);
        }
    }
}
