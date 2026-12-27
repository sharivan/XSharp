namespace XSharp.Engine;

/// <summary>
/// X3 movement overrides verified independently of the X2 profile.
/// </summary>
public sealed record MegaManX3PhysicsProfile : PlayerPhysicsProfile
{
    // $04:8322 decrements +4F before reading direction. $04:8333
    // requests $02 or $04, leaving motion to the following update.
    public override bool UseOriginalWalkingStartTiming => true;

    public MegaManX3PhysicsProfile()
    {
        Name = "x3";
        // X3 US idle, pre-walk and dash tail-call $04:A6FE. Full walk
        // ($04:841C) returns from it and enters $04:845C in the same update.
        PrepareGroundJumpImpulse = true;
        LaunchWalkingJumpImmediately = true;
        // $04:83D2 tail-calls $04:B900 on the last pre-walk tick.
        // The velocity at +1A is only replaced on entry to $04:83EC.
        PreserveWalkingTransitionVelocity = true;
        // $04:8422 clears +4F against a wall. $04:8438 sets it to
        // ten on release, then requests idle without integrating +1A.
        UseOriginalWalkingStopTiming = true;
        UseOriginalWalkingResumeTiming = true;
        // $04:8517 tests the latched +5E floor bit before dispatching
        // $04:85B8, which can enter full walk in this same update.
        DeferFlatFloorContact = true;
        // $04:C17B probes the center and both endpoints of the feet.
        // The final probe at $04:C1DF includes X + halfWidth.
        UseInclusiveWorldFloorProbes = true;
        // X3 US $04:C21A..C23B uses Y-1 ± (17-8) for both player
        // records ($06:B404/B418). $04:CA87 checks the same Y+8 on
        // a kick. Include that last pixel in the half-open side box
        // while keeping the upper Y-10 probe.
        SideCollisionLegsHeight = 7;
        UseOriginalLandingTiming = true;
        // $04:8573 consumes last update's wall contact. $04:8961 and
        // $04:8844 prepare the slide and kick on separate updates.
        UseOriginalWallSlideTiming = true;
        UseOriginalWallJumpTiming = true;
        // $04:8896 loads eight into +4E at impulse preparation.
        // $04:8922 returns to ascent without moving on the eighth tick.
        WallJumpDuration = 13;
        // $04:AFA6 resolves facing via $04:A62A and applies signed +5C
        // before integration, including the first steer after a wall kick.
        // Ascent ($04:8497) and fall ($04:858C) clear VX before reading
        // this update's +$37. Releasing the direction stops X immediately.
        AirMovementInputLatency = 0;
        PauseOnAirTurn = false;
        // $04:8328 calls the same facing routine before requesting
        // movement. Turning consumes the request tick, not an extra tick.
        PauseOnGroundTurn = false;
        // $04:8A99 requests post-dash before moving on release.
        UseOriginalDashStopTiming = true;
        // $04:83C1/$842F/$8A81 request fall before moving beyond a ledge.
        UseOriginalGroundSupportLossTiming = true;
        // $00:D98B dispatches the player before $00:DB9F reads the gun position.
        CompletePlayerPhysicsBeforeActors = true;
    }
}
