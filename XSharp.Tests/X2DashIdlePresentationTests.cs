using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Players;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    [Fact]
    public void X2IdleAfterDashStopKeepsTheLastStopCellThenAdvancesTheFirstBlinkOnTime()
    {
        using var sheet = X2LadderSheet();
        var player = StandingPlayer(PlayerPhysicsProfile.MegaManX2);
        player.Direction = Direction.RIGHT;
        player.Tick(Keys.NONE, true);
        for (int tick = 0; tick < 7; tick++)
            player.Tick(Keys.DASH, true);
        player.Tick(Keys.NONE, true);
        Assert.True(player.PostDashing);
        for (int tick = 0; tick < 8; tick++)
            player.Tick(Keys.NONE, true);

        // Basic Movements 805. The idle request preserves the final tick
        // of $2F:A625. The next dispatch spends one tick of $2F:A4D1.
        Assert.True(player.Standing);
        Assert.Equal((byte)54, player.HorizontalDashPresentation?.Image);
        Assert.Equal((byte)1, player.HorizontalDashPresentation?.Ticks);
        CheckX2StandingCell(player, sheet, "PostDashing", 0);
        var origin = player.Origin;
        for (int tick = 1; tick <= 134; tick++)
        {
            player.Tick(Keys.NONE, true);
            Assert.True(player.Standing);
            Assert.Equal(origin, player.Origin);
            Assert.Null(player.HorizontalDashPresentation);
            Assert.Equal("Stand", player.CurrentAnimationName);
            Assert.Equal(tick, player.CurrentAnimation.CurrentFrame);
            if (tick is 1 or 79 or 80 or 83 or 84 or 91 or 92 or 95 or 96)
                CheckX2StandingCell(player, sheet, "Stand", tick);
        }

        // $08:970E advances the outgoing idle row before starting the walk.
        player.Tick(Keys.RIGHT, true);
        Assert.True(player.PreWalking);
        Assert.Equal(new Player.X1AirPose(0, 9, "Stand", 135), player.X2GroundRequestPresentation);
    }
}
