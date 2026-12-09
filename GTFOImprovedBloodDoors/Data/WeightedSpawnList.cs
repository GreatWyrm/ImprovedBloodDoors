using System.Collections.Generic;

namespace GTFOImprovedBloodDoors.Data;

public record WeightedSpawnList(int TotalCount, List<WeightedSpawn> SpawnWeights);