using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Entities;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    // All four neutral Jump edges in the retained elevator climb, translated
    // by whole cells. Each probes the right $3E column at +15, +8. In three
    // of these cases X faces left, so recoil moves toward that wall.
    [Theory]
    [InlineData(29618, 26736, 256, Direction.RIGHT, -138)]
    [InlineData(30400, 27558, 256, Direction.LEFT, 138)]
    [InlineData(30818, 26870, 256, Direction.LEFT, 138)]
    [InlineData(30724, 25850, 192, Direction.LEFT, 138)]
    public void X1ElevatorSpikeKickDefersTheImpulseAndDoesNotDebitHealth(
        int x, int y, int fallingSpeed, Direction facing, int recoil)
    {
        var player = PrepareNeutralSpikeKick("x1-strict", Direction.RIGHT);
        engine.World.ForegroundLayout.AddMap((128, 112), CollisionData.NON_LETHAL_SPIKE);
        player.Origin = (FixedSingle.FromSubpixels(x), FixedSingle.FromSubpixels(y));
        player.Direction = facing;
        player.Health = 11;
        var incoming = new Vector(0, FixedSingle.FromSubpixels(fallingSpeed));
        player.Velocity = incoming;
        var start = player.Origin;
        Assert.True(player.CanWallJump);

        player.Tick(Keys.JUMP);
        Assert.True(player.TakingDamage);
        Assert.False(player.WallJumping);
        Assert.Equal(0, player.TakingDamageFrameCounter);
        Assert.Equal(start, player.Origin);
        Assert.Equal(incoming, player.ControllerVelocity);
        Assert.Equal(facing, player.Direction);
        Assert.Equal((FixedSingle)11, player.Health);

        player.Tick(Keys.JUMP);
        Assert.Equal(1, player.TakingDamageFrameCounter);
        Assert.Equal(start, player.Origin);
        Assert.Equal(new Vector(FixedSingle.FromSubpixels(recoil), -2), player.ControllerVelocity);
        Assert.Equal((byte)0x33, player.X1RecoilPresentation!.Value.Image);
        Assert.Equal((byte)4, player.X1RecoilPresentation!.Value.Ticks);

        player.Tick(Keys.JUMP);
        var motion = new Vector(FixedSingle.FromSubpixels(recoil), FixedSingle.FromSubpixels(-448));
        Assert.Equal(start + motion, player.Origin);
        Assert.Equal(motion, player.ControllerVelocity);
        Assert.Equal((FixedSingle)11, player.Health);
    }

    [Fact]
    public void X1ElevatorSpikeProbeKeepsAnImmuneKick()
    {
        var player = PrepareNeutralSpikeKick("x1-strict", Direction.RIGHT);
        engine.World.ForegroundLayout.AddMap((128, 112), CollisionData.NON_LETHAL_SPIKE);
        player.Origin = (FixedSingle.FromSubpixels(29618), FixedSingle.FromSubpixels(26736));
        player.MakeInvincible(60);
        player.Tick(Keys.JUMP);
        Assert.True(player.WallJumping);
        Assert.False(player.TakingDamage);
        Assert.Equal((FixedSingle)16, player.Health);
    }
}
