using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Games;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    // The positive/negative probes at $08:D673 and $04:CA52 select a side
    // independently of held directions. The player is already beside the tile.
    [Theory]
    [InlineData("x1", Direction.LEFT, 16)]
    [InlineData("x1", Direction.RIGHT, 16)]
    [InlineData("x1-strict", Direction.LEFT, 16)]
    [InlineData("x1-strict", Direction.RIGHT, 16)]
    [InlineData("x2", Direction.LEFT, 14)]
    [InlineData("x2", Direction.RIGHT, 14)]
    [InlineData("x3", Direction.LEFT, 14)]
    [InlineData("x3", Direction.RIGHT, 14)]
    [InlineData("legacy", Direction.LEFT, 16)]
    [InlineData("legacy", Direction.RIGHT, 16)]
    public void SpikeWallKickWithoutHorizontalInputDistinguishesHurtPoseFromDamage(
        string profile, Direction side, int expected)
    {
        var player = PrepareNeutralSpikeKick(profile, side);
        player.Tick(Keys.JUMP);
        Assert.Equal(Keys.JUMP, player.Keys);
        Assert.False(player.WallJumping);
        Assert.True(player.TakingDamage);
        Assert.Equal((FixedSingle)expected, player.Health);
    }

    [Theory]
    [InlineData("x2", false, 0)]
    [InlineData("x2", true, 1)]
    [InlineData("x3", false, 0)]
    [InlineData("x3", true, 1)]
    public void SpikeWallKickAtTwoHpStillAppliesBodyProtection(string profile, bool armored, int expected)
    {
        var player = PrepareNeutralSpikeKick(profile, Direction.RIGHT);
        player.Health = 2;
        if (armored)
            engine.EquipArmor(ArmorParts.Body, new(profile == "x2" ? OriginalGame.X2 : OriginalGame.X3));
        player.Tick(Keys.JUMP);
        Assert.Equal((FixedSingle)expected, player.Health);
        Assert.Equal(!armored, player.Dying);
        Assert.Equal(armored, player.TakingDamage);
    }

    [Theory]
    [InlineData("x2")]
    [InlineData("x3")]
    public void SpikeWallKickWhenImmuneKeepsTheOrdinaryKick(string profile)
    {
        var player = PrepareNeutralSpikeKick(profile, Direction.RIGHT);
        player.MakeInvincible(60);
        player.Tick(Keys.JUMP);
        Assert.True(player.WallJumping);
        Assert.False(player.TakingDamage);
        Assert.Equal((FixedSingle)16, player.Health);
    }

    private Probe PrepareNeutralSpikeKick(string profile, Direction side)
    {
        var player = PrepareSpikeContact(PlayerPhysicsProfile.FromName(profile), side);
        player.Fall();
        player.ClearFloorContact();
        player.Velocity = Vector.NULL_VECTOR;
        player.PushKeys(Keys.NONE);
        player.PushKeys(Keys.NONE);
        Assert.False(player.Landed);
        Assert.True(player.CanWallJump);
        Assert.Equal(side, player.GetWallJumpDir());
        Assert.True(side == Direction.LEFT ? player.TouchingNonLethalSpikeLeft : player.TouchingNonLethalSpikeRight);
        return player;
    }
}
