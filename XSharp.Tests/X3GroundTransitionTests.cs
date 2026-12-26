using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    [Theory]
    [InlineData(-1, 0)]
    [InlineData(1, 0)]
    [InlineData(-1, 1)]
    [InlineData(1, 1)]
    [InlineData(-1, 2)]
    [InlineData(1, 2)]
    [InlineData(-1, 0, true)]
    [InlineData(1, 0, true)]
    [InlineData(-1, 8, true)]
    [InlineData(1, 8, true)]
    public void X3IdleRequestsWalkingNowAndMovesOnTheFollowingUpdate(int sign, int resume, bool turn = false)
    {
        var player = StandingPlayer(PlayerPhysicsProfile.MegaManX3, Keys.NONE);
        var origin = player.Origin;
        var held = sign < 0 ? Keys.LEFT : Keys.RIGHT;
        player.Direction = (sign < 0) != turn ? Direction.LEFT : Direction.RIGHT;
        player.WalkingResumeUpdates = resume;
        player.Tick(held, true);
        Assert.Equal(sign < 0 ? Direction.LEFT : Direction.RIGHT, player.Direction);
        Assert.Equal(resume > 1 ? PlayerState.WALK : PlayerState.PRE_WALK, player.State);
        Assert.Equal(resume > 0 ? resume - 1 : 0, player.WalkingResumeUpdates);
        Assert.Equal(new Player.X1RequestPose(0, "Stand", 0), player.MovementRequestPresentation);
        Assert.Equal(origin, player.Origin);
        Assert.Equal(FixedSingle.ZERO, player.Velocity.X);

        player.Tick(held, true);
        Assert.Null(player.MovementRequestPresentation);
        var speed = resume > 1 ? player.Physics.WalkingSpeed : player.Physics.PreWalkingSpeed;
        Assert.Equal(sign * speed, player.Velocity.X);
        Assert.Equal(origin.X + sign * speed, player.Origin.X);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(1)]
    public void X3FullWalkReleaseHoldsVelocityAndStartsTheResumeWindow(int sign)
    {
        var held = sign < 0 ? Keys.LEFT : Keys.RIGHT;
        var player = StandingPlayer(PlayerPhysicsProfile.MegaManX3, held);
        player.Walk(sign < 0 ? Direction.LEFT : Direction.RIGHT);
        var origin = player.Origin;
        var velocity = player.Velocity;
        player.Tick(Keys.NONE);
        Assert.Equal(PlayerState.STAND, player.State);
        Assert.Equal(10, player.WalkingResumeUpdates);
        Assert.Equal(origin, player.Origin);
        Assert.Equal(velocity, player.Velocity);
        Assert.Equal(new Player.X1RequestPose(3, "Walking", 0), player.MovementRequestPresentation);
        player.Tick(Keys.NONE);
        Assert.Null(player.MovementRequestPresentation);
        Assert.Equal(FixedSingle.ZERO, player.Velocity.X);
        Assert.Equal(origin, player.Origin);
        player.Tick(held);
        Assert.True(player.WalkingOnly);
        Assert.Equal(8, player.WalkingResumeUpdates);
        Assert.Equal(origin, player.Origin);
    }

    [Theory]
    [InlineData(PlayerState.STAND)]
    [InlineData(PlayerState.WALK)]
    [InlineData(PlayerState.DASH)]
    public void X3SupportLossProcessesChargeOnceBeforeTheFallRequest(PlayerState state)
    {
        var player = PrepareEquippedX3Arms();
        player.CapturePhysics(PlayerPhysicsProfile.MegaManX3);
        player.Origin = (128, 48);
        if (state == PlayerState.DASH)
            player.Dash(Direction.RIGHT);
        else if (state == PlayerState.WALK)
            player.Walk(Direction.RIGHT);
        else
            player.SetStandState(Direction.RIGHT);
        player.ClearFloorContact();
        var input = Keys.SHOT | (state == PlayerState.STAND ? Keys.NONE : Keys.RIGHT) |
            (state == PlayerState.DASH ? Keys.DASH : Keys.NONE);
        player.PushKeys(input);
        player.PushKeys(input);
        // Catfish (heart tank), dispatcher samples 56..58. $04:8207
        // must run even when the outgoing action only requests a fall.
        player.RestoreNativeBusterCharge(new(159, 8, 1, 2, 12, 1, 1));
        var origin = player.Origin;
        player.Tick(input);
        Assert.Equal(PlayerState.FALL, player.State);
        Assert.Equal(origin, player.Origin);
        Assert.Equal(new SnesBusterChargeControl.State(160, 8, 1, 1, 12, 1, 1), player.NativeBusterChargeState);
        Assert.False(player.Shooting);
        player.Tick(input);
        Assert.Equal(new SnesBusterChargeControl.State(161, 8, 1, 2, 14, 1, 1), player.NativeBusterChargeState);
        Assert.Equal(origin.Y + FixedSingle.FromSubpixels(64), player.Origin.Y);
    }
}
