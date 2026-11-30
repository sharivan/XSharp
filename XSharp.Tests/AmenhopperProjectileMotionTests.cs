using XSharp.Enemies.X1;
using XSharp.Math.Fixed.Geometry;
using XSharp.Serialization;
using Xunit;

namespace XSharp.Tests;

public sealed class AmenhopperProjectileMotionTests
{
    private sealed class Rig
    {
        internal AmenhopperProjectileMotion Shot = new((100.5, 200.25));
        internal ushort Random;
        internal byte Contact, Below;
        internal bool PlayerHit, InWindow = true;
        internal byte? WeaponRow;
        internal List<string> Order = [];
        internal List<byte> Drops = [];
        internal void Step()
        {
            Shot.Advance(() => { Order.Add("rng"); return Random; }, q =>
        {
            Order.Add("terrain");
            return new(q.Moved, Contact, Below);
        }, () => { Order.Add("player"); return PlayerHit; },
            () => { Order.Add("weapon"); return WeaponRow; }, row => { Order.Add("drop"); Drops.Add(row); },
            () => { Order.Add("draw"); return InWindow; });
        }
    }

    [Theory]
    [InlineData(0, 24)]
    [InlineData(1, 48)]
    [InlineData(2, 80)]
    [InlineData(3, 128)]
    public void BornOnTerrainUsesItsRandomFuseAndExplodesAfterExactlyThatManyLaterUpdates(ushort random, byte fuse)
    {
        var r = new Rig { Random = random, Contact = 4 };
        r.Step();
        Assert.True(r.Shot.InitializesHealthAndCollider);
        Assert.Equal(6, r.Shot.Mode);
        Assert.Equal(0, r.Shot.Contact);
        Assert.Equal(fuse, r.Shot.Remaining);
        Assert.True(r.Shot.RequestsDraw);
        Assert.False(r.Shot.RequestsExplosion);
        Assert.Equal(new[] { "rng", "terrain", "player", "weapon", "draw" }, r.Order);
        var origin = r.Shot.Origin;
        for (int i = 0; i < fuse - 1; i++)
        {
            r.Step();
            Assert.False(r.Shot.Finished);
            Assert.Equal(origin, r.Shot.Origin);
        }
        r.Order.Clear();
        r.Step();
        Assert.True(r.Shot.Finished);
        Assert.True(r.Shot.RequestsExplosion);
        Assert.Empty(r.Order);
        Assert.False(r.Shot.RequestsDraw);
        r.Step();
        Assert.False(r.Shot.RequestsExplosion);
    }

    [Fact]
    public void AirborneFlightAdvancesGravityBeforeMotionButFreezesTheAnimationUntilWaterEntry()
    {
        var r = new Rig { Random = 3 };
        r.Step();
        byte duration = r.Shot.Animation.Remaining;
        Assert.Equal(2, r.Shot.Mode);
        Assert.Equal(0, r.Shot.Upward);
        r.Step();
        Assert.Equal(-64, r.Shot.Upward);
        Assert.Equal(new Vector(100.5, 200.5), r.Shot.Origin);
        Assert.Equal(duration, r.Shot.Animation.Remaining);
        r.Below = 13;
        r.Step();
        Assert.Equal(4, r.Shot.Mode);
        Assert.Equal(32, r.Shot.Gravity);
        r.Step();
        Assert.Equal(-160, r.Shot.Upward);
        Assert.Equal(duration - 1, r.Shot.Animation.Remaining);
        for (int i = 0; i < 20; i++)
            r.Step();
        Assert.Equal(-512, r.Shot.Upward);
        Assert.False(r.Shot.Finished);
    }

    [Fact]
    public void AirborneDepthLimitTriggersWithoutCallingTheLaterReceivers()
    {
        var r = new Rig();
        r.Step();
        for (int i = 0; i < 13; i++)
            r.Step();
        Assert.False(r.Shot.Finished);
        r.Order.Clear();
        r.Step();
        Assert.True(r.Shot.Finished);
        Assert.True(r.Shot.RequestsExplosion);
        Assert.Equal(new[] { "terrain" }, r.Order);
        Assert.Equal(0, r.Shot.Remaining);
    }

    [Fact]
    public void InFlightTerrainContactPrecedesPlayerWeaponAndDrawReceivers()
    {
        var r = new Rig();
        r.Step();
        r.Order.Clear();
        r.Contact = 4;
        r.Step();
        Assert.True(r.Shot.RequestsExplosion);
        Assert.True(r.Shot.Finished);
        Assert.Equal(new[] { "terrain" }, r.Order);
    }

    [Fact]
    public void PlayerContactShortCircuitsWeaponDropAndDraw()
    {
        var r = new Rig { PlayerHit = true, WeaponRow = 1 };
        r.Step();
        Assert.Equal(new[] { "rng", "terrain", "player" }, r.Order);
        Assert.Empty(r.Drops);
        Assert.True(r.Shot.RequestsExplosion);
    }

    [Fact]
    public void AcceptedWeaponReceiverRequestsItsDropRowBeforeExplosionAndSkipsDrawing()
    {
        var r = new Rig { WeaponRow = 2 };
        r.Step();
        Assert.Equal(new[] { "rng", "terrain", "player", "weapon", "drop" }, r.Order);
        Assert.Equal(new byte[] { 2 }, r.Drops);
        Assert.True(r.Shot.RequestsExplosion);
        Assert.False(r.Shot.RequestsDraw);
    }

    [Fact]
    public void LeavingTheNativeDrawWindowRemovesSilently()
    {
        var r = new Rig { InWindow = false };
        r.Step();
        Assert.True(r.Shot.Finished);
        Assert.False(r.Shot.RequestsExplosion);
        Assert.Empty(r.Drops);
    }

    [Fact]
    public void DepthComparisonUsesTheNativeEightBitIntegerDifference()
    {
        var r = new Rig();
        r.Step();
        r.Shot.Advance(() => throw new InvalidOperationException(), q => new((q.Moved.X, 466.25), 0, 0),
            () => false, () => null, _ => Assert.Fail("Unexpected drop."), () => true);
        Assert.Equal(24, r.Shot.Remaining);
        Assert.False(r.Shot.Finished);
    }

    [Fact]
    public void SerializedWaterFlightRetainsDepthAnchorVelocityAndAnimation()
    {
        var a = new Rig { Random = 3, Below = 14 };
        a.Step();
        for (int i = 0; i < 5; i++)
            a.Step();
        using var buffer = new MemoryStream();
        using var serializer = new BinarySerializer(buffer);
        serializer.WriteObject(a.Shot);
        buffer.Position = 0;
        var b = new Rig { Shot = (AmenhopperProjectileMotion) serializer.ReadObject(), Random = 3, Below = 14 };
        for (int i = 0; i < 30; i++)
        {
            a.Step();
            b.Step();
            Assert.Equal((a.Shot.Origin, a.Shot.AnchorY, a.Shot.Mode, a.Shot.Upward, a.Shot.Gravity, a.Shot.Remaining, a.Shot.RequestsExplosion, a.Shot.RequestsDraw, a.Shot.Finished),
                (b.Shot.Origin, b.Shot.AnchorY, b.Shot.Mode, b.Shot.Upward, b.Shot.Gravity, b.Shot.Remaining, b.Shot.RequestsExplosion, b.Shot.RequestsDraw, b.Shot.Finished));
            Assert.Equal((a.Shot.Animation.ScriptAddress, a.Shot.Animation.Remaining, a.Shot.Animation.Flags, a.Shot.Animation.Frame),
                (b.Shot.Animation.ScriptAddress, b.Shot.Animation.Remaining, b.Shot.Animation.Flags, b.Shot.Animation.Frame));
        }
    }
}
