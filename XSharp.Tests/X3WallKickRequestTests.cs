using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Players;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    [Theory]
    [InlineData(2, false)]
    [InlineData(2, true)]
    [InlineData(3, false)]
    [InlineData(3, true)]
    public void NativeWallKickOwnsTheActionBeforeItOwnsTheAnimation(int game, bool slide)
    {
        var player = game switch
        {
            2 => PrepareRepeatedKick(PlayerProfile.X2, PlayerPhysicsProfile.MegaManX2),
            _ => PrepareRepeatedKick(PlayerProfile.X3, PlayerPhysicsProfile.MegaManX3)
        };
        if (slide) player.Slide(Direction.LEFT);
        var origin = player.Origin;
        player.Tick(Keys.LEFT | Keys.JUMP);
        Assert.Equal(1, player.WallJumpAge);
        Assert.Equal(PlayerState.WALL_JUMP, player.State);
        Assert.Equal(origin, player.Origin);
        player.Tick(Keys.LEFT | Keys.JUMP);
        Assert.Equal(2, player.WallJumpAge);
        Assert.Equal(PlayerState.WALL_JUMP, player.State);
        Assert.Equal(origin, player.Origin);
        if (game == 3)
            Assert.True(player.AirPresentation is { Image: 0x2A, Ticks: 3 });
    }

    [Fact]
    public void TheX3SlideSpendsItsLastTickBeforeTheKickReplacesTheCell()
    {
        // Catfish neons 47..50. $04:A77D writes $10/00 after the old
        // timer has advanced. $04:8876 runs only on the following visit.
        var player = PrepareRepeatedKick(PlayerProfile.X3, PlayerPhysicsProfile.MegaManX3);
        player.Slide(Direction.LEFT);
        player.ResolvedWallContact = Direction.LEFT;
        for (int i = 0; i < 3; i++) player.Tick(Keys.LEFT);
        Assert.True(player.WallSlidePresentation is { Image: 0x27 });
        Assert.Equal((byte)3, player.X3WallSlideTicks);
        var motion = (player.Origin, player.Velocity);
        player.Tick(Keys.LEFT | Keys.JUMP);
        Assert.Equal(PlayerState.WALL_JUMP, player.State);
        Assert.Equal(1, player.WallJumpAge);
        Assert.Equal(motion, (player.Origin, player.Velocity));
        Assert.True(player.WallSlidePresentation is { Image: 0x27 });
        Assert.Equal((byte)2, player.X3WallSlideTicks);
        player.Tick(Keys.LEFT | Keys.JUMP);
        Assert.Equal(PlayerState.WALL_JUMP, player.State);
        Assert.Null(player.WallSlidePresentation);
        Assert.True(player.AirPresentation is { Image: 0x2A, Ticks: 3 });
        Assert.Equal(motion, (player.Origin, player.Velocity));
    }
}
