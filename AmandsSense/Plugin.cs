using AmandsSense.Components;
using AmandsSense.Helpers;
using BepInEx;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;
using SPTushonka.Reflection.Patching;
using System.IO;
using System.Reflection;
using AmandsSense.Patches;

namespace AmandsSense
{
    [BepInPlugin("xyz.drakia.Sense", "Sense", "3.2.0")]
    [BepInDependency("com.sptushonka.core", "~5.0.0")]
    public class AmandsSensePlugin : BasePlugin
    {
        public static string PluginFolder = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);

        internal static ManualLogSource LogSource { get; private set; }

        public override void Load()
        {
            LogSource = Log;

            Settings.Init(Config, MetadataHelper.GetMetadata(this));

            new GameStartedPatch().Enable();
            new AmandsPlayerPatch().Enable();
            new AmandsKillPatch().Enable();
            new AmandsSenseExfiltrationPatch().Enable();
            new AmandsSensePrismEffectsPatch().Enable();

            ModulePatch.Summarise("AmandsSense");
        }
    }
}
