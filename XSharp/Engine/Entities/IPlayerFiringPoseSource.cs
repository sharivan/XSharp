namespace XSharp.Engine.Entities;

/// <summary>A live action can retain the player's gun pose while it is attached
/// or otherwise still firing. Independent projectiles should not implement this
/// merely because they remain alive after being launched.</summary>
public interface IPlayerFiringPoseSource
{
    bool HoldsFiringPose(Player player);
}
