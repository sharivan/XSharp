using XSharp.Math.Fixed;

namespace XSharp.Engine;

/// <summary>X2-specific movement and timing verified against original-runtime traces.</summary>
public sealed record MegaManX2PhysicsProfile : PlayerPhysicsProfile
{
    // $08:96FB requests pre-walk or walk. $08:9753 starts moving next tick.
    public override bool UseOriginalWalkingStartTiming => true;

    public MegaManX2PhysicsProfile()
    {
        Name = "x2";
        CompletePlayerPhysicsBeforeActors = true;
        WalkingSpeed = FixedSingle.FromSubpixels(0x178);
        DashSpeed = FixedSingle.FromSubpixels(0x375);
        JumpSpeed = FixedSingle.FromSubpixels(0x553);
        Gravity = FixedSingle.FromSubpixels(0x40);
        MaximumFallSpeed = FixedSingle.FromSubpixels(0x5C0);
        PrepareGroundJumpImpulse = true;
        LaunchWalkingJumpImmediately = true;
        UseOriginalWallJumpTiming = true;
        UseOriginalWallSlideTiming = true;
        WallSlideFloorSnapDistance = 6;
        AirMovementInputLatency = 0;
        LadderMovementInputLatency = 0;
        LadderDescentInputLatency = 0;
        UseOriginalLadderTiming = true;
        LadderMountDuration = 7;
        TopLadderDescendOffset = 24;
        UseOriginalDashStopTiming = true;
        UseOriginalWalkingStopTiming = true;
        UseOriginalWalkingResumeTiming = true;
        UseOriginalGroundSupportLossTiming = true;
        UseOriginalLandingTiming = true;
        SideCollisionHeadHeight = 9;
        SideCollisionLegsHeight = 7;
        PauseOnAirTurn = false;
        PauseOnGroundTurn = false;
        PreserveWalkingTransitionVelocity = true;
        DeferFlatFloorContact = true;
        DeferTopLadderContact = true;
        DeferWorldCeilingContact = true;
        UseInclusiveWorldFloorProbes = true;
        WallJumpDuration = 13;
    }
}
