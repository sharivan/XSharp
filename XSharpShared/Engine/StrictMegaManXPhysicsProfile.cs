namespace XSharp.Engine;

/// <summary>Original X1 timing calibration, isolated from the general X1 and X2/X3 presets.</summary>
public sealed record StrictMegaManXPhysicsProfile : MegaManXPhysicsProfile
{
    public override bool WalkToCenterAfterBossDefeat => true;
    public override bool UseOriginalWalkingStartTiming => true;
    public override XSharp.Math.Fixed.Geometry.Box GroundDashCollisionBox => ((0,-1),(-9,-17),(9,17));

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
        DeferFlatFloorContact = true;
        DeferTopLadderContact = true;
        // $84:92D5..9302 probes the center, upper and lower offsets.
        // $86:A552 and $86:BB38 both reach Y + 8. The side boxes use
        // an exclusive bottom, so include that final pixel here.
        SideCollisionLegsHeight = 7;
        UseInclusiveWorldFloorProbes = true;
        UseOriginalLandingTiming = true;
        UseOriginalGroundSupportLossTiming = true;
        UseOriginalDashStopTiming = true;
        UseOriginalWallJumpTiming = true;
        WallJumpDuration = 13;
        PauseAfterWalkingAnimation = true;
        UseOriginalWalkingStopTiming = true;
        UseOriginalWalkingResumeTiming = true;
        PreserveWalkingTransitionVelocity = true;
    }
}
