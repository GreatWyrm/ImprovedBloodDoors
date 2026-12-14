using GameData;
using HarmonyLib;
using LevelGeneration;
using UnityEngine;

namespace GTFOImprovedBloodDoors.Patches;

[HarmonyPatch]
public class LevelGenPatches
{
    private static readonly ActiveEnemyWaveData EmptyData = new()
    {
        HasActiveEnemyWave = true,
        EnemyGroupInArea = 0,
        EnemyGroupInfrontOfDoor = 0,
        EnemyGroupsInArea = 0
    };

    [HarmonyPostfix]
    [HarmonyPatch(typeof(LG_BuildGateJob), nameof(LG_BuildGateJob.SetupDoor))]
    public static void SetBloodDoorIfNotAlready(LG_BuildGateJob __instance, GameObject doorGO, iLG_Door_Core __result)
    {
        var secDoor = __result.TryCast<LG_SecurityDoor>();
        if (secDoor == null) return;

        var localIndex = secDoor.LinkedToZoneData.LocalIndex;
        var layer = secDoor.LinksToLayerType;
        var dimension = __instance.m_gate.DimensionIndex;
        if (secDoor.ActiveEnemyWaveData == null ||
            (secDoor.ActiveEnemyWaveData != null && !secDoor.ActiveEnemyWaveData.HasActiveEnemyWave))
        {
            if (BloodDoorOverridesPlugin.TryGetBloodDoorOverride(RundownManager.ActiveExpedition.LevelLayoutData,
                    localIndex,
                    layer,
                    dimension, out _))
            {
                BloodDoorOverridesPlugin.L.LogInfo(
                    $"Security Door at LocalIndex {localIndex}, Layer {layer}, and DimensionIndex {dimension} is not set as a blood door, adding empty ActiveEnemyWaveData...");
                // Add fake enemy wave data
                secDoor.SetupActiveEnemyWaveData(EmptyData);
            }
        }
    }
}