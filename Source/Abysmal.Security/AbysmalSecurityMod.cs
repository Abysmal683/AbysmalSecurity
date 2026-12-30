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
        }

        public override string SettingsCategory()
        {
            return "Abysmal Security";
        }
    }
}
