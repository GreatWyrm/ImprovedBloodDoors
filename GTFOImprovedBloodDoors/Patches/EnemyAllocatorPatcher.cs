using System.Collections.Generic;
using Enemies;
using GTFOImprovedBloodDoors.Data;
using HarmonyLib;

namespace GTFOImprovedBloodDoors.Patches;

[HarmonyPatch]
public class EnemyAllocatorPatcher
{
    private static readonly List<QueuedBloodDoorSpawns> QueuedSpawns = new(8);
    private static double LastSpawnedTime = 0;

    [HarmonyPostfix]
    [HarmonyPatch(typeof(EnemyAllocator), nameof(EnemyAllocator.ResetAllowedToSpawn))]
    public static void TrySpawnQueuedBloodDoors()
    {
        if (QueuedSpawns.Count == 0)
        {
            return;
        }

        if (Clock.Time < LastSpawnedTime + BloodDoorOverridesPlugin.SPAWN_DELAY.Value)
        {
            return;
        }

        var next = QueuedSpawns[0];
        
        if (next.HasCompletedSpawns())
        {
            QueuedSpawns.RemoveAt(0);
        }
        else
        {
            next.SpawnNext();
            LastSpawnedTime = Clock.TimeDouble;
        }
    }

    public static void QueueBloodDoorSpawn(QueuedBloodDoorSpawns spawn)
    {
        QueuedSpawns.Add(spawn);
    }
}