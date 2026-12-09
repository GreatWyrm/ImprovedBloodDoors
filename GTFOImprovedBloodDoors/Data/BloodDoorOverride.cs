using GameData;
using LevelGeneration;

namespace GTFOImprovedBloodDoors.Data;

public record BloodDoorOverride(eLocalZoneIndex LocalIndex, LG_LayerType Layer, eDimensionIndex DimensionIndex, WeightedSpawnList EnemiesOnDoor, WeightedSpawnList EnemiesInRoom, bool SuppressVanillaSpawns = true);