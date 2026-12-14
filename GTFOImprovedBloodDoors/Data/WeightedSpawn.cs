namespace GTFOImprovedBloodDoors.Data;

public record WeightedSpawn(uint EnemyId, int Weight, int FixedAmount, int CostToSpawn = 1, WeightedSpawnCondition Condition = null);