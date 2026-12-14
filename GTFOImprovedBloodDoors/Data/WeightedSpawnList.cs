using System.Collections.Generic;

namespace GTFOImprovedBloodDoors.Data;

public record WeightedSpawnList(
    int TotalCount,
    List<WeightedSpawn> SpawnWeights,
    SpawnMethod SpawnMethod = SpawnMethod.UseCount)
{
    /**
     * Filters the internal list based on the current world event conditions, returning a new list as a result
     */
    public List<WeightedSpawn> FilterFromConditions()
    {
        List<WeightedSpawn> newList = new();

        foreach (var weightedSpawn in this.SpawnWeights)
        {
            if (weightedSpawn.Condition == null || weightedSpawn.Condition.ConditionIndex == -1)
            {
                // No condition set, always added
                newList.Add(weightedSpawn);
            }
            else
            {
                bool value = WorldEventManager.GetCondition(weightedSpawn.Condition.ConditionIndex);
                if (value == weightedSpawn.Condition.IsTrue)
                {
                    newList.Add(weightedSpawn);
                }
            }
        }
        return newList;
    }
}