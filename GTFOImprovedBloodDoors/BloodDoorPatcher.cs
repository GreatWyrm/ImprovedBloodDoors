using System.Collections.Generic;
using Agents;
using AIGraph;
using Enemies;
using GameData;
using GTFOImprovedBloodDoors.Data;
using HarmonyLib;
using LevelGeneration;
using SNetwork;
using UnityEngine;

namespace GTFOImprovedBloodDoors;

[HarmonyPatch]
public class BloodDoorPatcher
{
    private static bool SuppressVanillaBloodDoorSpawns;

    [HarmonyPrefix]
    [HarmonyPatch(typeof(LG_SecurityDoor), nameof(LG_SecurityDoor.OnSyncDoorStatusChange))]
    public static bool OnOpenBloodDoor(LG_SecurityDoor __instance, pDoorState state, bool isRecall)
    {
        // Check if it's a blood door
        if (__instance.ActiveEnemyWaveData == null) return true;
        if (!__instance.ActiveEnemyWaveData.HasActiveEnemyWave) return true;
        if (state.status != eDoorStatus.Open) return true;
        
        // Check if we have a definition
        if (!BloodDoorOverridesPlugin.TryGetBloodDoorOverride(RundownManager.ActiveExpedition.LevelLayoutData, __instance.LinkedToZoneData.LocalIndex, __instance.LinksToLayerType, __instance.Gate.DimensionIndex, out var overrideData))
        {
            return true;
        }
        
        if (SNet.IsMaster && !isRecall)
        {
            SuppressVanillaBloodDoorSpawns = overrideData.SuppressVanillaSpawns;
            BloodDoorOverridesPlugin.L.LogInfo($"Set SuppressVanillaSpawns to {SuppressVanillaBloodDoorSpawns}");
            AIG_CourseNode oppositeRoom =
                __instance.Gate.GetOppositeArea(__instance.Gate.ProgressionSourceArea).m_courseNode;
            Vector3 baseSpawnPosition = __instance.transform.position + __instance.Gate.CoursePortal.DirectionTowardsNode(oppositeRoom) * 1.5f + Vector3.up * 0.3f;
            QueueBloodDoorSpawning(oppositeRoom, baseSpawnPosition, __instance.Gate.GetGateCrossingVec(), overrideData);
        }
        return true;
    }
    
    [HarmonyPostfix]
    [HarmonyPatch(typeof(LG_SecurityDoor), nameof(LG_SecurityDoor.OnSyncDoorStatusChange))]
    public static void OnBloodDoorOpeningDone(pDoorState state, bool isRecall)
    {
        // If we've set our suppress flag to true, reset it once the function ends
        if (SuppressVanillaBloodDoorSpawns)
        {
            SuppressVanillaBloodDoorSpawns = false;
            BloodDoorOverridesPlugin.L.LogInfo("Reset SuppressVanillaSpawns to false");
        }
    }

    [HarmonyPrefix]
    [HarmonyPatch(typeof(Mastermind), nameof(Mastermind.SpawnGroup))]
    public static bool DisableBloodDoorSpawns(Vector3 position, AIG_CourseNode node, EnemyGroupType groupType,
        eEnemyGroupSpawnType spawnType, EnemyGroupDataBlock data, float populationScore, Vector3 spawnOnLineVec, IReplicator targetReplicator)
    {
        if (SuppressVanillaBloodDoorSpawns)
        {
            return false;
        }
        
        return true;
    }

    private static void QueueBloodDoorSpawning(AIG_CourseNode spawnRoom, Vector3 baseSpawnPos, Vector3 gateCrossingVec, BloodDoorOverride overrideData)
    {
        List<uint> enemiesToSpawnNextToDoor = GetEnemyIdsToSpawn(overrideData.EnemiesOnDoor);
        List<uint> enemiesToSpawnInRoom = GetEnemyIdsToSpawn(overrideData.EnemiesInRoom);
        string doorValues = string.Join(", ", enemiesToSpawnNextToDoor);
        string roomValues = string.Join(", ", enemiesToSpawnInRoom);
        
        BloodDoorOverridesPlugin.L.LogInfo($"Door Spawn enemies count: {enemiesToSpawnNextToDoor.Count}, value {doorValues}");
        BloodDoorOverridesPlugin.L.LogInfo($"Room Spawn enemies count: {enemiesToSpawnInRoom.Count}, value {roomValues}");
        
        // Calculate spawns along the gate crossing line
        List<Vector3> lineSpawnPositions = new();
        Vector3 baseOffset = baseSpawnPos - gateCrossingVec / 2;
        int spawnPosCount = Mathf.RoundToInt(gateCrossingVec.magnitude * 2);
        Vector3 step = Vector3.Normalize(gateCrossingVec) * (gateCrossingVec.magnitude / spawnPosCount);
        

        for (int i = 0; i < spawnPosCount; i++)
        {
            lineSpawnPositions.Add(baseOffset + step * i);
        }

        foreach (var enemyId in enemiesToSpawnNextToDoor)
        {
            var randomLook = Random.insideUnitCircle;
            var quaternion = Quaternion.LookRotation(new Vector3(randomLook.x, 0.0f, randomLook.y), Vector3.up);
            Vector3 chosenPos = lineSpawnPositions[System.Random.Shared.Next(lineSpawnPositions.Count)];
            
            EnemyAllocator.Current.SpawnEnemy(enemyId, spawnRoom, AgentMode.Agressive, chosenPos, quaternion);
        }
        
        foreach (var enemyId in enemiesToSpawnInRoom)
        {
            var randomLook = Random.insideUnitCircle;
            EnemyAllocator.Current.SpawnEnemy(enemyId, spawnRoom, AgentMode.Agressive, spawnRoom.GetRandomPositionInside(), Quaternion.LookRotation(new Vector3(randomLook.x, 0.0f, randomLook.y), Vector3.up));
        }
    }

    private static List<uint> GetEnemyIdsToSpawn(WeightedSpawnList spawnList)
    {
        switch (spawnList.SpawnMethod)
        {
            case SpawnMethod.UseCount:
                return GetEnemyIdsToSpawnFromRandom(spawnList);
            case SpawnMethod.FixedAmount:
                return GetEnemyIdsToSpawnFromFixed(spawnList);
        }

        return new List<uint>();
    }

    private static List<uint> GetEnemyIdsToSpawnFromFixed(WeightedSpawnList spawnList)
    {
        List<uint> enemyIds = new();

        foreach (var weightedSpawn in spawnList.SpawnWeights)
        {
            for (int i = 0; i < weightedSpawn.FixedAmount; i++)
            {
                enemyIds.Add(weightedSpawn.EnemyId);
            }
        }

        return enemyIds;
    }

    private static List<uint> GetEnemyIdsToSpawnFromRandom(WeightedSpawnList spawnList)
    {
        int weightCount = 0;
        int attemptsLeft = BloodDoorOverridesPlugin.MAX_SPAWN_ATTEMPTS.Value;
        int totalCount = spawnList.TotalCount;
        List<uint> enemyIds = new();

        foreach (var weightedSpawn in spawnList.SpawnWeights)
        {
            if (weightedSpawn.Weight <= 0)
            {
                BloodDoorOverridesPlugin.L.LogWarning($"Enemy Id: {weightedSpawn.EnemyId} has a weight of 0 or less, which means it cannot be rolled!");
            }
            else
            {
                weightCount += weightedSpawn.Weight;
            }
        }

        if (weightCount <= 0)
        {
            BloodDoorOverridesPlugin.L.LogWarning($"Weight sum was 0 or less, which means there's nothing to roll! Skipping...");
            return enemyIds;
        }

        
        while (totalCount > 0 && attemptsLeft > 0)
        {
            int rand = System.Random.Shared.Next(weightCount);
            foreach (var weightedSpawn in spawnList.SpawnWeights)
            {
                rand -= weightedSpawn.Weight;
                if (rand <= 0)
                {
                    enemyIds.Add(weightedSpawn.EnemyId);
                    totalCount -= weightedSpawn.CostToSpawn;
                    break;
                }
            }

            attemptsLeft--;
        }

        return enemyIds;
    }
}