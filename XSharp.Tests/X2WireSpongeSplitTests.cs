using XSharp.Bosses.X2;
using XSharp.Engine.Collision;
using Xunit;

namespace XSharp.Tests;

public sealed class X2WireSpongeSplitTests
{
    private static CollisionData Floor(int x, int y) => y >= 32 ? CollisionData.SOLID : 0;

    private static WireSpongeSplit Start()
    {
        WireSpongeControl body = new();
        body.Advance(new(6200, 6144));
        body.Advance(new(6200, 6144));
        return new(body);
    }

    [Theory]
    [InlineData(32, 7, 0)]
    [InlineData(48, 14, 64)]
    public void FreezeReleasesBeforeGravityAndTheFloorKeepsTheFraction(int floorY, int ticks, int fraction)
    {
        CollisionData Material(int x, int y) => y >= floorY ? CollisionData.SOLID : 0;
        var split = Start();
        for (int tick = 0; tick < 61; tick++)
        {
            Assert.False(split.Advance(Material));
            Assert.Equal(40, split.Pose);
            Assert.Equal(0, split.YRaw);
        }
        for (int tick = 1; tick < ticks; tick++)
        {
            Assert.False(split.Advance(Material));
            Assert.Equal(tick * (tick + 1) * 32, split.YRaw);
            Assert.Equal(0x12, split.Animation);
        }

        Assert.False(split.Advance(Material));
        Assert.Equal(0, split.Animation);
        Assert.Equal(floorY - 26, split.Y);
        Assert.Equal(fraction, split.YRaw & 255);
    }

    [Fact]
    public void DebrisFlickersAndTheDetachedHalfWaitsForTheLastDriftStep()
    {
        var split = Start();
        for (int tick = 0; tick < 61 + 7 + 29; tick++)
        {
            Assert.False(split.Advance(Floor));
            Assert.False(split.SpawnDebris);
        }
        Assert.False(split.Advance(Floor));
        Assert.True(split.SpawnDebris);
        Assert.Equal(-1, split.DebrisPose(0));
        Assert.Equal(-1, split.DebrisPose(1));
        Assert.Equal(47, split.Pose);

        for (int age = 1; age <= 5; age++)
        {
            Assert.False(split.Advance(Floor));
            Assert.False(split.SpawnDebris);
            Assert.Equal(43 + (age & 1), split.DebrisPose(age & 1));
            Assert.Equal(-1, split.DebrisPose(1 - (age & 1)));
            Assert.Equal(split.Y + age * (age + 1) / 8, split.DebrisY);
            Assert.Equal(-1, split.FragmentPose);
            Assert.False(split.SpawnFragment);
        }
        Assert.Equal(49, split.Pose);

        int anchor = split.XRaw;
        Assert.False(split.Advance(Floor));
        Assert.True(split.SpawnFragment);
        Assert.Equal(anchor, split.XRaw);
        for (int tick = 1; tick <= 60; tick++)
        {
            Assert.False(split.Advance(Floor));
            Assert.False(split.SpawnFragment);
            Assert.Equal(anchor + 16 * tick, split.XRaw);
            Assert.Equal(tick < 60 ? 51 : 52, split.Pose);
            Assert.Equal(anchor >> 8, split.FragmentX);
            Assert.Equal(50, split.FragmentPose);
            Assert.False(split.Exploding);
        }
        Assert.True(split.Advance(Floor));
        Assert.True(split.Exploding);
        Assert.Equal(-1, split.DebrisPose(0));
        Assert.Equal(-1, split.DebrisPose(1));
        for (int tick = 2; tick <= 10; tick++)
        {
            Assert.False(split.Advance(Floor));
            Assert.Equal(tick < 9 ? 52 : 53, split.Pose);
            Assert.Equal(tick < 10 ? 50 : 54, split.FragmentPose);
        }
    }
}
