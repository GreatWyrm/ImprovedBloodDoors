using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Text.Json;
using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;
using GameData;
using HarmonyLib;
using GTFOImprovedBloodDoors;
using GTFOImprovedBloodDoors.Data;
using LevelGeneration;
using MTFO.API;

[assembly: AssemblyVersion(BloodDoorOverridesPlugin.VERSION)]
[assembly: AssemblyFileVersion(BloodDoorOverridesPlugin.VERSION)]
[assembly: AssemblyInformationalVersion(BloodDoorOverridesPlugin.VERSION)]

namespace GTFOImprovedBloodDoors;

[BepInPlugin(GUID, MOD_NAME, VERSION)]
[BepInDependency("dev.gtfomodding.gtfo-api")]
[BepInDependency("com.dak.MTFO")]
public class BloodDoorOverridesPlugin : BasePlugin
{
    public const string GUID = "dev.Giginss.gtfo.GTFOImprovedBloodDoors";
    public const string MOD_NAME = ManifestInfo.TSName;
    public const string VERSION = ManifestInfo.TSVersion;
    public const string CUSTOM_SUBFOLDER = "ImprovedBloodDoors";

    internal static ManualLogSource L;
    
    private static readonly Harmony _harmony = new(GUID);
    private static readonly Dictionary<uint, BloodDoorOverrideData> OverrideDefinitions = new ();
    public static ConfigEntry<int> MAX_SPAWN_ATTEMPTS;
    public static ConfigEntry<double> SPAWN_DELAY;
    
    public override void Load()
    {
        L = Log;

        MAX_SPAWN_ATTEMPTS = Config.Bind<int>("Base Config", "Max Spawn Attempts", 200, "How many enemies the blood door will attempt to spawn (independent cap for both the enemies next to the door and the enemies in the room)");
        SPAWN_DELAY =
            Config.Bind<double>("Base Config", "Enemy Spawn Delay", 0.02, "The minimum time in between spawns. Spawns are tried once per frame, so a delay of 0 or less will have the spawn attempts at the once per frame rate.");
        
        _harmony.PatchAll(Assembly.GetExecutingAssembly());
        if (MTFOPathAPI.HasCustomPath)
        {
            var customFolderPath = Path.Combine(MTFOPathAPI.CustomPath, CUSTOM_SUBFOLDER);
            if (!Directory.Exists(customFolderPath))
            {
                Directory.CreateDirectory(customFolderPath);
            }
            else
            {
                foreach (var config in Directory.EnumerateFiles(customFolderPath, "*.json", SearchOption.TopDirectoryOnly))
                {
                    try
                    {
                        var levelDefinition = JsonSerializer.Deserialize<BloodDoorOverrideData>(File.ReadAllText(config), GTFO.API.JSON.JsonSerializer.DefaultSerializerSettings);
                        OverrideDefinitions.Add(levelDefinition.LevelLayoutID, levelDefinition);
                    }
                    catch (JsonException exception)
                    {
                        Log.LogError($"Failed to read from file {config}. {exception.Message}");
                    }
                }
                L.LogInfo($"Loaded a total of {OverrideDefinitions.Count} blood door overrides");
            }
        }
        
        L.LogInfo("Loaded Improved Blood Doors!");
    }

    public static bool TryGetBloodDoorOverride(uint levelLayoutId, eLocalZoneIndex localIndex, LG_LayerType layer, eDimensionIndex dimensionIndex,
        out BloodDoorOverride overrideData)
    {
        if (OverrideDefinitions.TryGetValue(levelLayoutId, out var definition))
        {
            foreach (var overrideZone in definition.BloodDoorOverrides)
            {
                if (overrideZone.LocalIndex == localIndex && overrideZone.Layer == layer && overrideZone.DimensionIndex == dimensionIndex)
                {
                    overrideData = overrideZone;
                    return true;
                }
            }
        }
        
        overrideData = null;
        return false;
    }
}