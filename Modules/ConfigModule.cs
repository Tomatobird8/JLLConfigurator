using BepInEx.Configuration;
using HarmonyLib;
using System;

namespace JLLConfigurator.Modules
{
    internal abstract class ConfigModule
    {
        public string Name { get; }
        public ConfigEntry<bool> Enabled;

        internal ConfigModule(ConfigFile config, string moduleName)
        {
            Name = moduleName;
            Enabled = config.Bind("General", $"Enable{moduleName}Config", true, $"Enable configuration of {moduleName}?");

            BindSettings(config);
        }

        internal abstract void BindSettings(ConfigFile config);

        public void TryPatch(Harmony harmony, Type patchClass)
        {
            if (Enabled.Value)
            {
                JLLConfigurator.Logger.LogDebug($"Patching {patchClass.Name}");
                harmony.PatchAll(patchClass);
            }
        }
    }
}
