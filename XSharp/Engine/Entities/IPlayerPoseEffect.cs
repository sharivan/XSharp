namespace XSharp.Engine.Entities;

/// <summary>Prepared scene pose, selected without advancing simulation. Frame
/// IDs refer to a precached sheet; the last live provider wins.</summary>
public readonly record struct PlayerPoseOverlay(string Sheet, int Base, int? Arms = null, int? Legs = null, int? Body = null);
public interface IPlayerPoseEffect
{
    PlayerPoseOverlay? GetPlayerPose(Player player);
}
