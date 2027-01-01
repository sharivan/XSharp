using XSharp.Enemies.X3;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(336, -752)]
    [InlineData(-361, 361)]
    public void MetaCapsuleSuspensionKeepsTheSlotsVelocityUntilAiming(int vx, int vy)
    {
        Floor();
        var player = Target();
        var body = PlaceMetaCapsule(0);
        var pool = EnableX3ProjectileSlots();
        Assert.True(pool.TryAllocate(2000, out var prior));
        pool.WriteRetainedWord(2000, 26, unchecked((ushort)vx));
        pool.WriteRetainedWord(2000, 28, unchecked((ushort)vy));
        pool.Release(2000, (0.25, 0.5));

        player.Origin = body.Origin + (100, -8);
        AdvanceMetaCapsule(body, 36);
        var shot = Assert.Single(engine.Entities.OfType<MetaCapsuleShot>());
        shot.KillOnOffscreen = false;
        CompleteSpawns();
        Assert.Equal(prior.Address, shot.CameraEventSlotAddress);
        var anchor = shot.Origin;
        var expected = new Vector(FixedSingle.FromSubpixels(vx), FixedSingle.FromSubpixels(-vy));
        Assert.Equal(expected, shot.Velocity);
        AdvanceMetaCapsule(shot, 1 + 29);
        Assert.Equal(1, shot.Remaining);
        Assert.Equal(anchor, shot.Origin);
        Assert.Equal(expected, shot.Velocity);

        AdvanceMetaCapsule(shot);
        Assert.Equal(119, shot.Remaining);
        Assert.Equal(anchor, shot.Origin);
        var aimed = shot.Velocity;
        Assert.NotEqual(expected, aimed);
        shot.Kill();
        Assert.True(pool.TryAllocate(2001, out var next));
        Assert.Equal(prior.Address, next.Address);
        Assert.Equal(unchecked((ushort)(aimed.X.RawValue >> 8)), pool.ReadRetainedWord(2001, 26));
        Assert.Equal(unchecked((ushort)(-aimed.Y.RawValue >> 8)), pool.ReadRetainedWord(2001, 28));
    }
}
