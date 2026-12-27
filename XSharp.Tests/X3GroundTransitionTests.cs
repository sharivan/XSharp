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
        player.Tick(Keys.NONE, animate: true);
        Assert.Equal(PlayerState.STAND, player.State);
        Assert.Equal(10, player.WalkingResumeUpdates);
        Assert.Equal(origin, player.Origin);
        Assert.Equal(velocity, player.Velocity);
        Assert.Equal(new Player.X1RequestPose(3, "Walking", 0), player.MovementRequestPresentation);

        // Climb 773..775, Neons 630..632 and Heart 408..410 all have
        // +4F = 10, 10, 9. Idle initialization loads the full 80-tick cell.
        player.Tick(Keys.NONE, animate: true);
        Assert.Null(player.MovementRequestPresentation);
        Assert.Equal("Stand", player.CurrentAnimationName);
        Assert.Equal(0, player.CurrentAnimation.CurrentFrame);
        Assert.Equal(10, player.WalkingResumeUpdates);
        Assert.Equal(FixedSingle.ZERO, player.Velocity.X);
        Assert.Equal(origin, player.Origin);
        player.Tick(held, animate: true);
        Assert.True(player.WalkingOnly);
        Assert.Equal(9, player.WalkingResumeUpdates);
        Assert.Equal(new Player.X1RequestPose(0, "Stand", 0), player.MovementRequestPresentation);
        Assert.Equal(origin, player.Origin);
    }

    [Theory]
    [InlineData(8, PlayerState.WALK)]
    [InlineData(9, PlayerState.PRE_WALK)]
    public void X3WalkToIdleStartsTheClockOnlyAfterTheInitialCell(int elapsed, PlayerState next)
    {
        var player = StandingPlayer(PlayerPhysicsProfile.MegaManX3, Keys.LEFT);
        player.Walk(Direction.LEFT);
        player.Tick(Keys.LEFT, animate: true);
        player.Tick(Keys.LEFT, animate: true);
        var origin = player.Origin;

        player.Tick(Keys.UP, animate: true);
        Assert.True(player.MovementRequestPresentation is { Sequence: "Walking", Image: 4 });
        for (int i = 0; i <= elapsed; i++)
        {
            player.Tick(Keys.NONE, animate: true);
            Assert.True(player.Standing);
            Assert.Null(player.MovementRequestPresentation);
            Assert.Equal(origin, player.Origin);
            Assert.Equal(10 - i, player.WalkingResumeUpdates);
            // The test sheet has four repeated frames in its idle cycle.
            Assert.Equal(i % 4, player.CurrentAnimation.CurrentFrame);
        }
        player.Tick(Keys.RIGHT, animate: true);
        Assert.Equal(next, player.State);
        Assert.Equal(9 - elapsed, player.WalkingResumeUpdates);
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
