namespace XSharp.Engine;

/// <summary>Original X1 timing calibration, isolated from the general X1 and X2/X3 presets.</summary>
public sealed record StrictMegaManXPhysicsProfile : MegaManXPhysicsProfile
{
    public override bool UseOriginalWalkingStartTiming => true;

    public StrictMegaManXPhysicsProfile()
    {
        Name = "x1-strict";
        AllowHeldDashGroundJumps = false;
        MovementInputLatency = 0;
        PrepareGroundJumpImpulse = true;
        LaunchWalkingJumpImmediately = true;
        PauseOnGroundTurn = false;
        PauseAfterWalkingAnimation = true;
        UseOriginalWalkingStopTiming = true;
        UseOriginalWalkingResumeTiming = true;
        PreserveWalkingTransitionVelocity = true;
    }
}
