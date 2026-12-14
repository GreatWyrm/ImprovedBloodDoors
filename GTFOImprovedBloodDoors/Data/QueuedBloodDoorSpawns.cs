using System.Collections.Generic;
using Agents;
using AIGraph;
using Enemies;
using UnityEngine;

namespace GTFOImprovedBloodDoors.Data;

public class QueuedBloodDoorSpawns
{
    private readonly List<uint> enemyIds;
    private readonly List<Vector3> enemyPositions;
    private readonly AIG_CourseNode spawnRoom;
    private int index;
    
    public QueuedBloodDoorSpawns(List<uint> enemyIdList, List<Vector3> spawnPositions, AIG_CourseNode spawnRoom)
    {
        if (enemyIdList.Count != spawnPositions.Count)
        {
            BloodDoorOverridesPlugin.L.LogWarning($"Desynced count between enemy ids and position list! Enemy ID Count: {enemyIdList.Count}, Position Count: {spawnPositions.Count}.");
        }

        this.enemyIds = enemyIdList;
        this.enemyPositions = spawnPositions;
        this.spawnRoom = spawnRoom;
    }

    public bool HasCompletedSpawns()
    {
        return index >= enemyIds.Count || index >= enemyPositions.Count;
    }

    public void SpawnNext()
    {
        if (HasCompletedSpawns()) return; // Index bounds check
        
        EnemyAllocator.Current.SpawnEnemy(enemyIds[index], spawnRoom, AgentMode.Agressive, enemyPositions[index],GetRandomLook());
        index++;
    }

    private Quaternion GetRandomLook()
    {
        var randomLook = Random.insideUnitCircle;
        return Quaternion.LookRotation(new Vector3(randomLook.x, 0.0f, randomLook.y), Vector3.up);
    }
}