using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed class X2DiskBoy08ReviewTests
{
    [Theory]
    [InlineData(false, false)]
    [InlineData(false, true)]
    [InlineData(true, false)]
    public void ThrowAlwaysCuesButOnlyASuccessfulAllocationSetsTheOwnerFlag(bool succeeds, bool alreadyOutstanding)
    {
        var body = new DiskBoyMotion((720, 896), 599) { DiskOutstanding = alreadyOutstanding };
        int attempts = 0;
        byte Advance() => body.Advance(599, 0, 0, () => 10, _ => CollisionData.NONE, () =>
        {
            attempts++;
            return succeeds;
        });

        // First captured throw starts at 17054. The release flag is set for 17081 only.
        for (int i = 0; i < 27; i++)
        {
            Assert.Equal(0, Advance());
            Assert.False(body.RequestsDisk);
        }
        Assert.Equal(0, attempts);
        Assert.Equal(alreadyOutstanding, body.DiskOutstanding);
        Assert.Equal(4, body.State);
        Assert.False(body.ShieldVisible);
        Assert.Equal(8, body.Animation.Frame);
        Assert.Equal(0, body.Animation.Flags);

        Assert.Equal(0x3B, Advance());
        Assert.True(body.RequestsDisk);
        Assert.Equal(1, attempts);
        Assert.Equal(1, body.Animation.Flags);
        Assert.Equal(alreadyOutstanding || succeeds, body.DiskOutstanding);

        for (int i = 0; i < 10; i++)
        {
            Assert.Equal(0, Advance());
            Assert.False(body.RequestsDisk);
            Assert.Equal(4, body.State);
        }
        Assert.Equal(0, Advance());
        Assert.Equal(2, body.State);
        Assert.Equal(2, body.Step);
        Assert.Equal(59, body.Timer);
        Assert.True(body.ShieldVisible);
        Assert.Equal(1, attempts);
        Assert.Equal(alreadyOutstanding || succeeds, body.DiskOutstanding);
    }

    [Fact]
    public void DiskBlinksOnlyBelowThirtyTicksAndStopsOnTheHundredthUpdate()
    {
        var disk = new DiskBoyProjectileMotion((100, 100), Direction.RIGHT);
        // Keep the player beyond the whole flight so the pass check never starts braking.
        for (int tick = 1; tick <= 100; tick++)
        {
            disk.Advance((600, 100));
            int remaining = 100 - tick;
            Assert.Equal(remaining, disk.Lifetime);
            Assert.Equal(0, disk.State);
            Assert.Equal(new Vector(136 + 4 * tick, 90), disk.Origin);
            Assert.Equal(new Vector(4, 0), disk.Velocity);
            Assert.Equal(remaining == 0, disk.Finished);
            Assert.Equal(remaining >= 30, disk.RequestsDraw(0));
            Assert.Equal(remaining > 0, disk.RequestsDraw(1));
        }
        disk.Advance((600, 100));
        Assert.Equal(0, disk.Lifetime);
        Assert.Equal(new Vector(536, 90), disk.Origin);
        Assert.False(disk.RequestsDraw(1));
    }
}
