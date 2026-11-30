using XSharp.Enemies.X2;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed class CannonDriverHeavyMotionTests
{
    [Fact]
    public void RecycledTimerIsPreservedUntilTheTrailInitializerOwnsIt()
    {
        var shot = new CannonDriverHeavyMotion((100.5, 200.25), -640, 38);
        shot.Advance(() => false);
        Assert.Equal(38, shot.Timer);
        Assert.Equal(0, shot.State);
        shot.Advance(() => true);
        Assert.Equal(64, shot.Timer);
        Assert.Equal(2, shot.State);
    }

    [Fact]
    public void TrailAllocationMustSucceedBeforeTheSixtyFourUpdateHorizontalFlight()
    {
        var shot = new CannonDriverHeavyMotion((100.5, 200.25), -640);
        for (int i = 0; i < 4; i++)
            shot.Advance(() => false);
        Assert.Equal(new Vector(100.5, 200.25), shot.Origin);
        Assert.Equal(0, shot.State);
        Assert.Equal(17, shot.Animation.Frame);
        shot.Advance(() => true);
        Assert.Equal(2, shot.State);
        Assert.Equal(64, shot.Timer);
        for (int i = 0; i < 63; i++)
            shot.Advance(() => throw new InvalidOperationException("Trail was allocated twice."));
        Assert.Equal(new Vector(-57, 200.25), shot.Origin);
        Assert.Equal(1, shot.Timer);
        Assert.False(shot.RequestsExplosion);
        shot.Advance(() => false);
        Assert.Equal(new Vector(-59.5, 200.25), shot.Origin);
        Assert.Equal(4, shot.State);
        Assert.False(shot.RequestsExplosion);
        shot.Advance(() => false);
        Assert.True(shot.RequestsExplosion);
        Assert.Equal(new Vector(-60, 208), shot.EffectOrigin);
        shot.Advance(() => false);
        Assert.Equal(4, shot.Routine);
        Assert.False(shot.Finished);
        shot.Advance(() => false);
        Assert.True(shot.Finished);
    }

    [Theory]
    [InlineData(0x32, false)]
    [InlineData(0x33, true)]
    [InlineData(0xFF, true)]
    public void TerrainResponseUsesTheOriginalThreshold(byte terrain, bool impact)
    {
        var shot = new CannonDriverHeavyMotion((100, 200), 640);
        shot.Advance(() => true);
        shot.Advance(() => false, terrain: terrain);
        Assert.Equal(impact ? 4 : 2, shot.State);
        Assert.Equal(new Vector(102.5, 200), shot.Origin);
    }

    [Fact]
    public void OffscreenCleanupDoesNotRequestAnExplosion()
    {
        var shot = new CannonDriverHeavyMotion((100, 200), -640);
        shot.Advance(() => true, outside: true);
        Assert.Equal(4, shot.Routine);
        Assert.False(shot.RequestsExplosion);
        shot.Advance(() => false);
        Assert.True(shot.Finished);
    }

    [Fact]
    public void HostQueriesObserveMovedPositionAndNativeShortCircuitOrder()
    {
        var shot = new CannonDriverHeavyMotion((100, 200), 640);
        shot.Advance(() => true);
        var calls = new List<string>();
        shot.Advance(() => throw new InvalidOperationException(), p =>
        {
            Assert.Equal(new Vector(102.5, 200), p);
            calls.Add("terrain");
            return 0;
        },
        () => { calls.Add("weapon"); return true; }, () => throw new InvalidOperationException("Contact after accepted weapon hit."),
        () => throw new InvalidOperationException("Cull after accepted weapon hit."));
        Assert.Equal(new[] { "terrain", "weapon" }, calls);
        Assert.False(shot.RequestsDraw);
        Assert.Equal(4, shot.State);
        Assert.Equal(4, shot.ContactDamage);
        Assert.False(shot.ExplosionInitialized);
        shot.Advance(() => false, _ => throw new InvalidOperationException(), () => false, () => false, () => false, p =>
        {
            Assert.Equal(new Vector(102, 208), p);
            Assert.True(shot.ExplosionInitialized);
            calls.Add("explosion");
        });
        Assert.True(shot.RequestsExplosion);
        Assert.True(shot.RequestsDraw);
        Assert.Equal(2, shot.ContactDamage);
    }

    [Theory]
    [InlineData(0, 0x80)]
    [InlineData(6, 0x80)]
    [InlineData(1, 1)]
    [InlineData(3, 1)]
    public void HeavyReceiverRetainsItsOwnWeaponResponseRatherThanTheOrdinaryBodyDamage(int index, int expected)
    {
        Assert.Equal(expected, CannonDriver.Data.Art.OriginalAnimation.Read(0x06F68F + index, true));
    }
}
