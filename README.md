# GTFOImprovedBloodDoors

A plugin to make setting up blood doors a little less annoying. Allows finer-grained control of exactly what can spawn and the spawn chances, without having to mess around with EnemyGroupDatablock.

## Data Format

Files are read from the `Custom/ImprovedBloodDoors` folder.

### File format

```json
{
  "LevelLayoutID": 0, // The Main Level Layout of the Level
  "BloodDoorOverrides": [ // A list of blood doors to override
    {
      "LocalIndex": 0, // The global index of the blood door
      "Layer": 0,
      "DimensionIndex": 0,
      "SuppressVanillaSpawns": true, // If true, disables the vanilla door spawns. False will allow vanilla blood door spawning alongside the custom spawns
      "EnemiesOnDoor": { // The possible enemies to spawn next to the door.
        "TotalCount": 10, // Total 'points' count that this blood door will spawn from
        "SpawnMethod": "UseCount", // What kind of spawns to do.
        "SpawnWeights": [ // A list of weighted spawns to roll from
          {
            "EnemyId": 0, // The enemy id as found in EnemyDatablock
            "Weight": 0, // The weight that this enemy has. All weights are summed together and then rolled from. 
            "CostToSpawn": 1, // The point cost to spawn this enemy.
            "FixedAmount": 5 // The amount of enemies of this type to spawn, if the spawnmethod is 'FixedAmount'
            "Condition": { // An optional condition attached to this spawn weight. Behaves the same as in WardenObjectiveEvents, if the comparison evaluates to false, this spawn weight cannot be rolled when picking enemies
              "ConditionIndex": -1,
              "IsTrue": false
            }
          }
        ]
      },
      "EnemiesInRoom": { // Same format as the EnemiesOnDoor, but this will spawn enemies in the room instead
        "TotalCount": 10,
        "SpawnMethod": "FixedAmount"
        "SpawnWeights": [
          {
            "EnemyId": 0,
            "Weight": 0,
            "CostToSpawn": 1,
            "FixedAmount": 1,
            "Condition": { 
              "ConditionIndex": 0,
              "IsTrue": true
            }
          }
        ]
      }
    }
  ]
}
```

## Notes

- Weights 0 or less will not be rolled, and will log a warning when they are getting parsed.
- Cost as 0 or less will cause issues. The plugin has a built-in limit of maximum spawn attempts (default 200, can be changed in the config), but still, spawning up to 200 enemies is not recommended.
- Each level definition must be its own separate file

## Credits

- Thank you to Becky for the amazing icon
- Thank you to AuriRex for the plugin template