using System;
using System.IO;

namespace XSharp.Engine.Games;

public enum X3Officer { Bit, Byte }
public enum X3EncounterResult { Pending, Retreated, Destroyed }

/// <summary>A successful room selection persists across retries, as does the result of the fight.</summary>
public sealed record X3PoliceEncounter(int Stage, X3EncounterResult Result = X3EncounterResult.Pending)
{
    internal void Validate()
    {
        if (Stage is < 1 or > 8 || !Enum.IsDefined(Result))
            throw new InvalidDataException("Invalid X3 officer encounter.");
    }

    // X3 USA $07:8F85 and $3C:C486. Test the stage weapon before consuming
    // randomness. The two dispatchers check their result bits after the roll.
    public static bool CanEnter(X3Officer officer, int stage, int acquired, bool cleared,
        int rememberedStage, bool resolved, Func<int> random)
    {
        if (!Enum.IsDefined(officer) || stage is < 1 or > 8 || cleared || acquired is < 2 or > 7) return false;
        if (officer == X3Officer.Bit ? acquired > 4 : acquired < 5) return false;
        if (acquired is not (4 or 7) && rememberedStage != stage && (random() & 1) == 0) return false;
        return !resolved;
    }

    // $07:9187 and $3C:C6AB compare the lethal hit's native damage column.
    public static X3EncounterResult ResultFor(X3Officer officer, int column)
    {
        bool destroyed = officer == X3Officer.Bit
            ? column is 0x0D or 0x16 or 0x21 or 0x09 or 0x1B or 0x0F or 0x12
            : column is 0x0B or 0x14 or 0x1C or 0x0E or 0x17;
        return destroyed ? X3EncounterResult.Destroyed : X3EncounterResult.Retreated;
    }
}
