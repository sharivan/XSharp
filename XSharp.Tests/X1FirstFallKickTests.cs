using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Entities;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    [Theory]
    [InlineData(true, false)]
    [InlineData(false, false)]
    [InlineData(true, true)]
    [InlineData(false, true)]
    public void X1FirstFallKickRetainsTheFreshCellBeforeTheKickRow(bool left, bool wait)
    {
        // Penguin Fight 1207..1210, Rev 1. Release after the slide flips,
        // then press Jump on the fall initializer or one visit later.
        for (int y = 128; y < 448; y += 16)
            engine.World.ForegroundLayout.AddMap((left ? 96 : 224, y), CollisionData.SOLID);
        Probe player = engine.Entities.Create<Probe>(new
        {
            Origin = new Vector(left ? 130 : 206, 300)
        });
        player.Prepare(PlayerPhysicsProfile.MegaManXStrict);
        player.Fall();
        var toward = left ? Keys.LEFT : Keys.RIGHT;
        var wall = left ? Direction.LEFT : Direction.RIGHT;
        player.PushKeys(toward);
        player.PushKeys(toward);
        player.SetAirSpeed(player.Physics.DashSpeed);
        player.Velocity = (left ? -player.Physics.DashSpeed : player.Physics.DashSpeed, 1);
        for (int i = 0; i < 8 && !player.WallSliding; i++)
            player.Tick(toward, true);
        Assert.True(player.WallSliding);
        for (int i = 0; i < 6; i++)
            player.Tick(toward, true);
        Assert.True(player.X1WallSlidePresentation is { Image: 0x28 });
        Assert.Equal((byte)6, player.X1WallSlideTicks);

        player.Tick(Keys.NONE, true);
        Assert.True(player.Falling);
        Assert.True(player.X1RequestPresentation is { Image: 0x28 });
        Assert.Equal((byte)5, player.X1MovementRequestTicks);
        Assert.Equal(wall.Oposite(), player.Direction);
        if (wait)
        {
            player.Tick(Keys.NONE, true);
            Assert.True(player.X1AirPresentation is { Image: 0x19, Ticks: 3 });
        }
        var origin = player.Origin;
        var speed = player.Velocity;
        Assert.Equal(wall, player.GetWallJumpDir());
        player.Tick(Keys.JUMP, true);
        Assert.Equal(1, player.WallJumpAge);
        Assert.Equal((byte)0, player.X1WallKickSubstate);
        Assert.Equal(origin, player.Origin);
        Assert.Equal(wait ? speed : Vector.NULL_VECTOR, player.Velocity);
        Assert.Equal(wall.Oposite(), player.Direction);
        Assert.Null(player.X1RequestPresentation);
        Assert.Equal(new Player.X1AirPose(0x19, (byte)(wait ? 3 : 4), "GoingUp", 0), player.X1AirPresentation);
        player.Tick(Keys.JUMP, true);
        Assert.Equal((byte)2, player.X1WallKickSubstate);
        Assert.Equal(wall, player.Direction);
        Assert.Equal(origin, player.Origin);
        Assert.Equal(new Player.X1AirPose(0x2A, 3, "WallJumping", 0), player.X1AirPresentation);
    }
}
