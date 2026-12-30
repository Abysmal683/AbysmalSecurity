using Verse;

namespace Abysmal.Security
{
    /// <summary>Opt-in logging helper for Abysmal Security diagnostics.</summary>
    public static class AbysmalSecurityLog
    {
        public const string Prefix = "[Abysmal Security]";

        public static bool SafeZoneSummaryEnabled => AbysmalSecurityMod.Settings != null
            && AbysmalSecurityMod.Settings.logSafeZones;

        public static bool SafeZoneVerboseEnabled => SafeZoneSummaryEnabled
            && AbysmalSecurityMod.Settings is { logSafeZoneVerbose: true };

        public static void SafeZone(string message)
        {
            if (!SafeZoneSummaryEnabled)
            {
                return;
            }
            Log.Message(Prefix + " " + message);
        }

        public static void SafeZoneVerbose(string message)
        {
            if (!SafeZoneVerboseEnabled)
            {
                return;
            }
            Log.Message(Prefix + " " + message);
        }

        public static void Error(string message)
        {
            Log.Error(Prefix + " " + message);
        }

        public static void ErrorOnce(string message, int key)
        {
            Log.ErrorOnce(Prefix + " " + message, key);
        }
    }
}
