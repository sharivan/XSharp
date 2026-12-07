namespace XSharp.Engine;

/// <summary>Original X1 timing calibration, isolated from the general X1 and X2/X3 presets.</summary>
public sealed record StrictMegaManXPhysicsProfile : MegaManXPhysicsProfile
{
    public override bool UseOriginalWalkingStartTiming => true;

    public StrictMegaManXPhysicsProfile()
    {
        Name = "x1-strict";
        CompletePlayerPhysicsBeforeActors = true;
        AllowHeldDashGroundJumps = false;
        MovementInputLatency = 0;
        PrepareGroundJumpImpulse = true;
        LaunchWalkingJumpImmediately = true;
        PauseOnGroundTurn = false;
        PauseOnAirTurn = false;
        UseOriginalWallSlideTiming = true;
        DeferWorldCeilingContact = true;
        UseOriginalWallJumpTiming = true;
        WallJumpDuration = 13;
        PauseAfterWalkingAnimation = true;
        UseOriginalWalkingStopTiming = true;
        UseOriginalWalkingResumeTiming = true;
        PreserveWalkingTransitionVelocity = true;
    }
}
