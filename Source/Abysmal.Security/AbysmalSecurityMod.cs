using Abysmal.Security.Core;
using Verse;

namespace Abysmal.Security
{
    public partial class AbysmalSecurityMod : Mod
    {
        public static AbysmalSecuritySettings Settings { get; private set; } = null!;
        public static ModuleSwitchGraph Switches { get; private set; } = new ModuleSwitchGraph();

        public AbysmalSecurityMod(ModContentPack content) : base(content)
        {
            Settings = GetSettings<AbysmalSecuritySettings>();
            ModuleSwitchGraph graph = new ModuleSwitchGraph();
            SafeZoneSwitches.Register(graph);
            graph.Validate();
            Switches = graph;
            ApplySafeZoneModuleSwitch(Settings.safeZoneModuleEnabled);
        }

        public static bool SafeZoneModuleSwitchEnabled =>
            Switches.EffectiveEnabled(SafeZoneSwitches.ModuleId);

        public static bool SafeZoneUiEnabled =>
            AbysmalSecuritySettings.SafeZoneFeatureEnabled && SafeZoneModuleSwitchEnabled;

        /// <summary>
        /// Mirrors the safe-zone module setting into the Core switch graph so the
        /// module and its function nodes follow the ordered shutdown hierarchy.
        /// </summary>
        public static void ApplySafeZoneModuleSwitch(bool enabled)
        {
            if (enabled)
            {
                Switches.Enable(SafeZoneSwitches.ModuleId);
                Switches.Enable(SafeZoneSwitches.ThreatDetectionId);
                Switches.Enable(SafeZoneSwitches.ThreatCacheId);
                Switches.Enable(SafeZoneSwitches.TriggersId);
                Switches.Enable(SafeZoneSwitches.ResponseId);
                Switches.Enable(SafeZoneSwitches.RestoreId);
                return;
            }
            Switches.Disable(SafeZoneSwitches.ModuleId);
        }

        public override string SettingsCategory()
        {
            return "Abysmal Security";
        }
    }
}
