using XSharp.Engine;
using XSharp.Engine.Entities;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    [Theory]
    [InlineData(6, 4, false)]
    [InlineData(8, 2, true)]
    [InlineData(79, 2, false)]
    public void X2WalkResumeKeepsTheIdleClockUntilTheFirstMovingUpdate(int frame, int remaining, bool right)
    {
        using var sheet = X2LadderSheet();
        var player = StandingPlayer(PlayerPhysicsProfile.MegaManX2, Keys.NONE);
        player.Direction = right ? Direction.RIGHT : Direction.LEFT;
        player.WalkingResumeUpdates = remaining;
        player.CurrentAnimation.Start(frame);
        var direction = right ? Keys.RIGHT : Keys.LEFT;
        var start = player.Origin;
        player.Tick(direction, true);

        Assert.True(player.WalkingOnly);
        Assert.Equal(start, player.Origin);
        Assert.Equal(remaining - 1, player.WalkingResumeUpdates);
        var held = new Player.X1AirPose(0, (byte)(80 - frame), "Stand", frame);
        Assert.Equal(held, player.X2GroundRequestPresentation);
        Assert.Equal(held.Ticks, player.X2MovementRequestTicks);
        Assert.Null(player.WalkingPresentationTicks);
        CheckX2StandingCell(player, sheet, "Stand", frame);
        Assert.Equal(held, RestoreX2Clock(player).X2GroundRequestPresentation);

        player.Tick(direction, true);
        Assert.Null(player.X2GroundRequestPresentation);
        Assert.Null(player.X2MovementRequestTicks);
        Assert.Equal((byte)1, player.WalkingPresentationTicks);
        Assert.Equal(start.X + (right ? player.Physics.WalkingSpeed : -player.Physics.WalkingSpeed), player.Origin.X);
        CheckX2StandingCell(player, sheet, "Walking", 0);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void X2WalkResumeInitializesTheWalkCellBeforeReleaseOrSideContact(bool blocked)
    {
        using var sheet = X2LadderSheet();
        var player = StandingPlayer(PlayerPhysicsProfile.MegaManX2, Keys.NONE);
        player.Direction = Direction.RIGHT;
        for (int i = 0; i < 6; i++)
            player.Tick(Keys.RIGHT, true);
        Assert.True(player.WalkingOnly);
        Assert.True(player.X2GroundRequestPresentation is { Image: 81, Ticks: 4 });
        var start = player.Origin;
        if (blocked)
            player.ResolvedWallContact = Direction.RIGHT;
        player.Tick(blocked ? Keys.RIGHT : Keys.NONE, true);

        Assert.True(player.Standing);
        Assert.Equal(start, player.Origin);
        var held = new Player.X1AirPose(3, 2, "Walking", 0);
        Assert.Equal(held, player.X2GroundRequestPresentation);
        Assert.Equal(held.Ticks, player.X2MovementRequestTicks);
        Assert.Equal(0, player.CurrentAnimation.CurrentFrame);
        CheckX2StandingCell(player, sheet, "Walking", 0);
        Assert.Equal(held, RestoreX2Clock(player).X2GroundRequestPresentation);

        player.Tick(Keys.NONE, true);
        Assert.True(player.Standing);
        Assert.Null(player.X2GroundRequestPresentation);
        Assert.Equal(1, player.CurrentAnimation.CurrentFrame);
        CheckX2StandingCell(player, sheet, "Stand", 1);
    }
}
