using Verse;

namespace Abysmal.Security.Services
{
    /// <summary>Public trigger facade usable by the game component and other modules.</summary>
    public static class SafeZoneTriggers
    {
        public static void Notify(SafeZoneTrigger kind, Map? map = null)
        {
            SafeZoneService.HandleTrigger(kind, map);
        }
    }
}
