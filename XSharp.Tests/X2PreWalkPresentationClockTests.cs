using XSharp.Engine;
using XSharp.Engine.Entities;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    [Theory]
    [InlineData(141, 0, 2)]
    [InlineData(8, 0, 71)]
    [InlineData(79, 1, 4)]
    [InlineData(83, 2, 8)]
    [InlineData(171, 0, 80)]
    public void X2PreWalkClockAdvancesIdleThenCountsOnlyMovement(int idleFrame, byte image, byte ticks)
    {
        using var sheet = X2LadderSheet();
        var player = StandingPlayer(PlayerPhysicsProfile.MegaManX2, Keys.NONE);
        player.Direction = Direction.RIGHT;
        player.CurrentAnimation.Start(idleFrame);
        var origin = player.Origin;
        player.Tick(Keys.RIGHT, true);
        Assert.True(player.PreWalking);
        Assert.Equal(origin, player.Origin);
        var idle = new Player.X1AirPose(image, ticks, "Stand", (idleFrame + 1) % 172);
        Assert.Equal(idle, player.X2GroundRequestPresentation);
        Assert.Null(player.X2PreWalkTicks);
        CheckX2StandingCell(player, sheet, idle.Sequence, idle.Index);
        Assert.Equal(idle, RestoreX2Clock(player).X2GroundRequestPresentation);

        for (int age = 1; age <= 4; age++)
        {
            player.Tick(Keys.RIGHT, true);
            Assert.True(player.PreWalking);
            Assert.Null(player.X2GroundRequestPresentation);
            Assert.Equal((byte)(8 - age), player.X2PreWalkTicks);
            Assert.Equal(age, player.CurrentAnimation.CurrentFrame);
            CheckX2StandingCell(player, sheet, "PreWalking", age);
        }
        Assert.Equal((byte)4, RestoreX2Clock(player).X2PreWalkTicks);
        var afterMovement = player.Origin;
        Assert.True(afterMovement.X > origin.X);
        player.Tick(Keys.RIGHT, true);
        Assert.True(player.WalkingOnly);
        Assert.Equal(afterMovement, player.Origin);
        Assert.Null(player.X2PreWalkTicks);
        var last = new Player.X1AirPose(81, 4, "PreWalking", 4);
        Assert.Equal(last, player.X2GroundRequestPresentation);
        Assert.Equal(last, RestoreX2Clock(player).X2GroundRequestPresentation);
        CheckX2StandingCell(player, sheet, "PreWalking", 4);
        player.Tick(Keys.RIGHT, true);
        Assert.Null(player.X2GroundRequestPresentation);
        Assert.Equal((byte)1, player.WalkingPresentationTicks);
    }

    [Theory]
    [InlineData(false, 2)]
    [InlineData(true, 1)]
    public void X2PreWalkClockRetainsTheInterruptedCellOnStopOrJump(bool jump, int steps)
    {
        using var sheet = X2LadderSheet();
        var player = StandingPlayer(PlayerPhysicsProfile.MegaManX2, Keys.NONE);
        player.Direction = Direction.RIGHT;
        for (int i = 0; i <= steps; i++)
            player.Tick(Keys.RIGHT, true);
        Assert.True(player.PreWalking);
        var origin = player.Origin;
        player.Tick(jump ? Keys.RIGHT | Keys.JUMP : Keys.NONE, true);
        Assert.Equal(jump, player.NormalJumping);
        Assert.Equal(!jump, player.Standing);
        Assert.Equal(origin, player.Origin);
        var held = new Player.X1AirPose(81, (byte)(8 - steps), "PreWalking", steps);
        Assert.Equal(held, player.X2GroundRequestPresentation);
        Assert.Equal(held, RestoreX2Clock(player).X2GroundRequestPresentation);
        CheckX2StandingCell(player, sheet, "PreWalking", steps);
        player.Tick(jump ? Keys.JUMP : Keys.NONE, true);
        Assert.Null(player.X2GroundRequestPresentation);
        if (jump)
            Assert.True(player.AirPresentation is { Image: 23, Ticks: 3 });
        else
        {
            Assert.True(player.Standing);
            Assert.Equal(1, player.CurrentAnimation.CurrentFrame);
        }
    }
}
