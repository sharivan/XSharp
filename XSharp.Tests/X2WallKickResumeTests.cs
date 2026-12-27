using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Players;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    [Theory]
    [InlineData(PlayerState.FALL)]
    [InlineData(PlayerState.WALL_SLIDE)]
    public void X2OlderSecondPreparationTickStillBindsTheLeftWallBeforeTheImpulse(PlayerState priorAction)
    {
        var player = PrepareRepeatedKick(PlayerProfile.X2, PlayerPhysicsProfile.MegaManX2);
        if (priorAction == PlayerState.WALL_SLIDE)
            player.Slide(Direction.LEFT);
        player.Tick(Keys.LEFT | Keys.JUMP);
        player.Tick(Keys.LEFT | Keys.JUMP);
        Assert.Equal(Direction.LEFT, player.Direction);

        // Older saves kept the outgoing action through preparation tick
        // two. Reproduce that field combination on the live controller.
        player.State = priorAction;
        Assert.Equal(priorAction, player.State);
        Assert.Equal(2, player.WallJumpAge);
        var origin = player.Origin;
        for (int age = 3; age <= 6; age++)
        {
            player.Tick(Keys.JUMP);
            Assert.Equal(age, player.WallJumpAge);
            Assert.Equal(PlayerState.WALL_JUMP, player.State);
            Assert.True(player.WallJumpingToLeft);
            Assert.Equal(origin, player.Origin);
        }
        Assert.Equal(player.Physics.WalkingSpeed, player.Velocity.X);
        Assert.Equal(-player.Physics.JumpSpeed, player.Velocity.Y);
    }

    [Fact]
    public void X2ActiveFallCellAndClockSurviveTheKickRequestAndSnapshot()
    {
        using var sheet = X2LadderSheet();
        var player = PrepareRepeatedKick(PlayerProfile.X2, PlayerPhysicsProfile.MegaManX2);
        player.PushKeys(Keys.NONE);
        player.PushKeys(Keys.NONE);
        for (int i = 0; i < 6; i++)
            player.Tick(Keys.NONE, true);
        Assert.True(player.Falling);
        Assert.Equal(Direction.LEFT, player.GetWallJumpDir());
        var outgoing = player.AirPresentation;
        Assert.True(outgoing is { Image: 26, Ticks: 2 });

        player.Tick(Keys.JUMP, true);
        Assert.Equal(PlayerState.WALL_JUMP, player.State);
        Assert.Equal(outgoing, player.AirPresentation);
        CheckX2StandingCell(player, sheet, "Falling", 0);
        var restored = RestoreX2Clock(player);
        Assert.Equal(PlayerState.WALL_JUMP, restored.State);
        Assert.Equal(outgoing, restored.AirPresentation);

        player.Tick(Keys.JUMP, true);
        Assert.Equal(Player.WallKickPose(2, false), player.AirPresentation);
        CheckX2StandingCell(player, sheet, "WallJumping", 0);
    }
}
