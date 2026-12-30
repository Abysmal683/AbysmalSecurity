using System;

namespace Abysmal.Security.Core
{
    /// <summary>
    /// Switch node ids and dependency hierarchy for the safe-zone module and its
    /// functions. Runtime wiring registers these nodes into a switch graph.
    /// </summary>
    public static class SafeZoneSwitches
    {
        public const string ModuleId = "safe-zones";
        public const string ThreatDetectionId = "safe-zones.threat-detection";
        public const string ThreatCacheId = "safe-zones.threat-cache";
        public const string TriggersId = "safe-zones.triggers";
        public const string ResponseId = "safe-zones.response";
        public const string RestoreId = "safe-zones.restore";

        /// <summary>Registers the safe-zone module and function nodes into a switch graph.</summary>
        public static void Register(ModuleSwitchGraph graph)
        {
            ArgumentNullException.ThrowIfNull(graph);
            graph.Register(SwitchNodeKind.Module, ModuleId);
            graph.Register(SwitchNodeKind.Function, ThreatDetectionId, ModuleId);
            graph.Register(SwitchNodeKind.Function, ThreatCacheId, ThreatDetectionId);
            graph.Register(SwitchNodeKind.Function, TriggersId, ModuleId);
            graph.Register(SwitchNodeKind.Function, ResponseId, TriggersId, ThreatDetectionId);
            graph.Register(SwitchNodeKind.Function, RestoreId, ModuleId);
        }
    }
}
