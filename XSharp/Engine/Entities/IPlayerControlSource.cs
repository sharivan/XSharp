using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities;

/// <summary>Optional scene controller, selected once before ordinary player AI.
/// The last live owner wins; inactive/unselected sources are not advanced.</summary>
public interface IPlayerControlSource
{
    bool ControlsPlayer(Player player);
    PlayerControlFrame AdvancePlayerControl(Player player);
}

/// <summary>Controller-owned speed and requested displacement are deliberately
/// separate. World/solid sweeps still constrain Motion; the controller retains
/// Velocity and Pose after collision, unless damage/death interrupts control.
/// Landing events/hazards remain active, but the controller owns landing pose
/// and sound. ResetMovement clears the outgoing firing pose and ordinary jump/dash
/// preparation on entry.</summary>
/// <param name="AnimationStart">Zero restarts the pose; minus one retains the
/// player's animation clock for a continuing action.</param>
public readonly record struct PlayerControlFrame(Vector Velocity, Vector Motion,
    PlayerState Pose, bool ResetMovement = false, int AnimationStart = 0)
{
    /// <summary>The scene keeps the standing image fixed instead of running idle animation.</summary>
    public bool HoldStandingCell { get; init; }
    /// <summary>Allow the native extended foot probe for this scripted fall.</summary>
    public bool ProbeFromSupport { get; init; }
}
