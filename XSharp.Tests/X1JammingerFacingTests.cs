using XSharp.Engine;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(10, -1)]
    [InlineData(200, 1)]
    public void X1JammingerHorizontalMotionLeavesTheNativeImageAndReceiverUnmirrored(int playerX, int sign)
    {
        var body = PrepareNativeJamminger((playerX, 102));
        Assert.Equal(Direction.LEFT, body.DefaultDirection);
        for (int i = 0; i < 4; i++)
        {
            TickJamminger(body);
            Assert.Equal(Direction.LEFT, body.Direction);
            Assert.True(sign * body.Velocity.X > FixedSingle.ZERO);
            Assert.Equal(body.Origin + new Vector(1, 4), body.Hitbox.Center);
            Assert.Equal(body.Origin.X - 10, body.Hitbox.Left);
            Assert.Equal(body.Origin.X + 12, body.Hitbox.Right);
        }
    }
}
