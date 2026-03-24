using BepInEx.Configuration;
using JLL.Components;
using System;
using System.Collections.Generic;

namespace JLLConfigurator.Modules
{
    internal class JRandomPropPlacerModule(ConfigFile config) : ConfigModule(config, "JRandomPropPlacer")
    {
        public ConfigEntry<bool> DisableSpawning { get; private set; } = null!;
        public static Dictionary<string, PropSetSettings> ConfigCache = [];

        internal override void BindSettings(ConfigFile config)
        {
            DisableSpawning = config.Bind<bool>(Name, "DisableSpawning", false, "Should JRandomPropPlacer be allowed to spawn objects? Setting this on effectively disables JRandomPropPlacer.");
        }

        internal class PropSetSettings
        {
            public ConfigEntry<string> randomAmount;
            public ConfigEntry<float> prefabWidth;
            public ConfigEntry<SpawnRotation> spawnRotation;
            public ConfigEntry<bool> spawnFlushAgainstWall;
            public ConfigEntry<float> distanceFromEntrances;
            public ConfigEntry<float> distanceBetweenSpawns;
            public ConfigEntry<float> randomSpawnRange;

            public PropSetSettings(ConfigFile config, JRandomPropPlacer.SpawnableProp prop)
            {
                string section = $"JRandomPropPlacer.Prop.{prop.prefabToSpawn.name}";

                randomAmount = config.Bind<string>(section, "RandomAmount", Utils.CurveUtil.CurveToString(prop.randomAmount), "The randomizer curve used to randomize how many props should spawn. Values are evaluated from 0 to 1. Ex: 0,5 ; 0.5,5 ; 1,10 for a curve with first half flat at value 5 then linear increase to value 15 on other half. You can type in a single constant value as well. Ex: 10 You can also define in/out tangets and weights for each key like so: 0.4,0.2,1.1,2,0.4,0.6 (Check Keyframe declaration in unity documentation!)");
                prefabWidth = config.Bind<float>(section, "PrefabWidth", prop.prefabWidth, "Define width of the prefab.");
                spawnRotation = config.Bind<SpawnRotation>(section, "SpawnRotation", prop.spawnRotation, "Define spawn rotation.");
                spawnFlushAgainstWall = config.Bind<bool>(section, "SpawnFlushAgainstWall", prop.spawnFlushAgainstWall, "Should prop spawn flush against wall?");
                distanceFromEntrances = config.Bind<float>(section, "DistanceFromEntrances", prop.distanceFromEntrances, "Define distance from entrances.");
                distanceBetweenSpawns = config.Bind<float>(section, "DistanceBetweenSpawns", prop.distanceBetweenSpawns, "Define distance between sapawns.");
                randomSpawnRange = config.Bind<float>(section, "RandomSpawnRange", prop.randomSpawnRange, "Define random spawn range.");
            }
        }
    }
}
