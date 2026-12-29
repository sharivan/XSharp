using XSharp.Enemies.X1;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed class X1ArmorDecisionMotionTests
{
    private static byte Floor(X1TerrainSample sample) =>
        sample.Y >= 448 ? (byte)CollisionData.SOLID : (byte)0;

    [Theory]
    [InlineData(-161, 4)]
    [InlineData(-160, 4)]
    [InlineData(-159, 6)]
    [InlineData(159, 6)]
    [InlineData(160, 4)]
    [InlineData(161, 6)]
    public void ReenteringTheDecisionRetainsTheWalkDirectionAndAnimation(int dx, int phase)
    {
        var body = new IntroArmorCombat(new RoadAttackerArrival((400, 414))) { Phase = 6 };
        body.Advance(400 + dx, 16, false, () => 1, Floor, null!);
        Assert.Equal((phase, 1, dx > 0), (body.Phase, body.Step, body.Right));
        var pose = (body.Image, body.ImageTime);
        body.Advance(400 - dx, 16, false, () => 1, Floor, null!);
        if (phase == 4)
        {
            Assert.Equal((38, 0, dx > 0), (body.Phase, body.Step, body.Right));
            Assert.Equal(pose, (body.Image, body.ImageTime));
        }
        else
            Assert.Equal(dx < 0, body.Right);
    }

    // The original opening position and incoming Y speed are held
    // constant. The supplied targets differ from X by 39 pixels.
    [Theory]
    [InlineData(7451, -1)]
    [InlineData(7529, 1)]
    public void NearJumpReversesTheRetainedDashSpeedExactlyOnce(int target, int sign)
    {
        var arrival = new RoadAttackerArrival((1917684 / 256.0, 106022 / 256.0)) { Upward = -1408 };
        var body = new IntroArmorCombat(arrival);
        var random = new RNG(5920);
        for (int t = 1; t <= 48; t++)
        {
            random.NextValue();
            body.Advance(target, 16, false, () => random.NextValue(), Floor, null!);
            if (t < 46) continue;
            int x = t == 46 ? 2048 : t == 47 ? 1024 : 0;
            Assert.Equal((10, t == 46 ? 0 : 1), (body.Phase, body.Step));
            Assert.Equal(1917684 + sign * x, body.Position.X.RawValue >> 8);
            Assert.Equal(t == 46 ? 106022 : t == 47 ? 104723 : 103488, body.Position.Y.RawValue >> 8);
            Assert.Equal((t == 46 ? 1024 : -1024) * sign, body.Horizontal);
            Assert.Equal(t == 46 ? -1408 : t == 47 ? 1299 : 1235, body.Upward);
            Assert.Equal(t == 46 ? 3707 : t == 47 ? 11174 : 33320, (int)random.Value);
        }
    }

    [Theory]
    [InlineData(-376)]
    [InlineData(376)]
    public void DirectJumpEntryWithoutTheDecisionFlagRetainsItsSpeed(int speed)
    {
        var body = new IntroArmorCombat(new RoadAttackerArrival((400, 414))) { Phase = 10, Horizontal = speed };
        for (int t = 1; t <= 2; t++)
        {
            body.Advance(400, 16, false, () => 1, Floor, null!);
            Assert.Equal(speed, body.Horizontal);
            Assert.Equal(400 * 256 + t * speed, body.Position.X.RawValue >> 8);
        }
    }
}
