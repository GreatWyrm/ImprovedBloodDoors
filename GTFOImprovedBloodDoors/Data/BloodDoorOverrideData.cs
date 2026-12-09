using System.Collections.Generic;

namespace GTFOImprovedBloodDoors.Data;

public record BloodDoorOverrideData(uint LevelLayoutID, List<BloodDoorOverride> BloodDoorOverrides);