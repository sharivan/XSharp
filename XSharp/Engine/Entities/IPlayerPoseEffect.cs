namespace XSharp.Engine.Entities;

/// <summary>Prepared scene pose, selected without advancing simulation. Frame
/// IDs refer to a precached sheet; the last live provider wins.</summary>
public readonly record struct PlayerPoseOverlay(string Sheet, int Base, int? Arms = null, int? Legs = null, int? Body = null)
{
    /// <summary>Use the equipped armor layers of a normal player sheet frame.</summary>
    public bool UseEquipment { get; init; }

    /// <summary>Use each source sheet's colors for a scripted costume.</summary>
    public bool UseSheetPalette { get; init; }

    /// <summary>Use the native OBJ row (no atlas index swap) on a golden X3 costume.</summary>
    public bool UseX3HyperChipPalette { get; init; }

    /// <summary>Optional independent source sheets for mixed-family equipment.
    /// A null override uses the base sheet, preserving the original contract.</summary>
    public string ArmsSheet { get; init; }
    public string LegsSheet { get; init; }
    public string BodySheet { get; init; }
}
public interface IPlayerPoseEffect
{
    PlayerPoseOverlay? GetPlayerPose(Player player);
}
