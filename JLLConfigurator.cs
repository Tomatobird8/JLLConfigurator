using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using HarmonyLib;
using JLLConfigurator.Modules;
using JLLConfigurator.Patches;

namespace JLLConfigurator
{
    [BepInPlugin(MyPluginInfo.PLUGIN_GUID, MyPluginInfo.PLUGIN_NAME, MyPluginInfo.PLUGIN_VERSION)]
    [BepInDependency("JacobG5.JLL")]
    public class JLLConfigurator : BaseUnityPlugin
    {
        public static JLLConfigurator Instance { get; private set; } = null!;
        internal new static ManualLogSource Logger { get; private set; } = null!;
        internal static Harmony? Harmony { get; set; }

        internal static JRandomPropPlacerModule jRandomPropPlacerModule = null!;

        internal static ConfigFile config = null!;

        private void Awake()
        {
            Logger = base.Logger;
            Instance = this;

            config = Config;

            jRandomPropPlacerModule = new(Config);

            Patch();

            Logger.LogInfo($"{MyPluginInfo.PLUGIN_GUID} v{MyPluginInfo.PLUGIN_VERSION} has loaded!");
        }

        internal static void Patch()
        {
            Harmony ??= new Harmony(MyPluginInfo.PLUGIN_GUID);

            Logger.LogDebug("Patching...");

            jRandomPropPlacerModule.TryPatch(Harmony, typeof(JRandomPropPlacerPatcher));

            Logger.LogDebug("Finished patching!");
        }

        internal static void Unpatch()
        {
            Logger.LogDebug("Unpatching...");

            Harmony?.UnpatchSelf();

            Logger.LogDebug("Finished unpatching!");
        }
    }
}
