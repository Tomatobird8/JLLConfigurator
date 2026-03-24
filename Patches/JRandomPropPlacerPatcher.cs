using HarmonyLib;
using JLL.Components;
using JLLConfigurator.Modules;
using JLLConfigurator.Utils;

namespace JLLConfigurator.Patches
{
    [HarmonyPatch(typeof(JRandomPropPlacer))]
    internal class JRandomPropPlacerPatcher
    {
        [HarmonyPatch("SpawnProps")]
        [HarmonyPrefix]
        internal static bool SpawnProps_Prefix(JRandomPropPlacer __instance)
        {
            if (JLLConfigurator.jRandomPropPlacerModule.DisableSpawning.Value)
            {
                JLLConfigurator.Logger.LogInfo("JRandomPropPlacer blocked from spawnning props.");
                return false;
            }

            if (__instance.spawnableProps == null) return true;

            foreach (JRandomPropPlacer.SpawnableProp prop in __instance.spawnableProps)
            {
                if (prop == null || prop.prefabToSpawn == null) continue;

                if (!JRandomPropPlacerModule.ConfigCache.TryGetValue(prop.prefabToSpawn.name, out var settings))
                {
                    JLLConfigurator.Logger.LogDebug($"Generating configs for {prop.prefabToSpawn.name}");
                    settings = new JRandomPropPlacerModule.PropSetSettings(JLLConfigurator.config, prop);
                    JRandomPropPlacerModule.ConfigCache.Add(prop.prefabToSpawn.name, settings);
                }

                prop.randomAmount = CurveUtil.CreateCurve(settings.randomAmount.Value);
                prop.prefabWidth = settings.prefabWidth.Value;
                prop.spawnRotation = settings.spawnRotation.Value;
                prop.spawnFlushAgainstWall = settings.spawnFlushAgainstWall.Value;
                prop.distanceFromEntrances = settings.distanceFromEntrances.Value;
                prop.distanceBetweenSpawns = settings.distanceBetweenSpawns.Value;
                prop.randomSpawnRange = settings.randomSpawnRange.Value;
            }

            return true;
        }
    }
}
