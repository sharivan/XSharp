using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void GarakutaFacesThePlayerWithTheOffsetOfTheCurrentLayer(bool right)
    {
        Prepare(typeof(GarakutaRobot));
        var body = (GarakutaRobot)Spawn(typeof(GarakutaRobot));
        var motion = Assert.Single(engine.Entities.OfType<GarakutaRobotControl>()).Motion;
        body.Origin = (3862.75, 1695.25);
        body.Direction = right ? Direction.RIGHT : Direction.LEFT;
        for (int layer = 0; layer < 3; layer++)
        {
            if (layer != 0) Assert.False(motion.BreakLayer());
            int cx = 3862 + (right ? -1 : 1) * (layer == 2 ? 1 : 3);
            int cy = 1695 - (layer == 2 ? 5 : 12);
            int rx = layer == 2 ? 12 : 11;
            int ry = layer == 2 ? 14 : 22;
            var box = body.Hitbox.RoundOriginToFloor();
            Assert.Equal(cx - rx, box.Left.Floor());
            Assert.Equal(cx + rx, box.Right.Floor());
            Assert.Equal(cy - ry, box.Top.Floor());
            Assert.Equal(cy + ry, box.Bottom.Floor());
            // Use the standing player rectangle, immediately inside and
            // outside each of the two horizontal edges.
            foreach (int sign in new[] { -1, 1 })
            {
                Assert.True(body.IntersectsHitbox(new Box(cx + sign * (rx + 5) - 6, cy - 14, 12, 28)));
                Assert.False(body.IntersectsHitbox(new Box(cx + sign * (rx + 7) - 6, cy - 14, 12, 28)));
            }
        }
    }
}
