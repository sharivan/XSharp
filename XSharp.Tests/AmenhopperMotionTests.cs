using XSharp.Enemies.X1;
using XSharp.Engine;
using XSharp.Math.Fixed.Geometry;
using XSharp.Serialization;
using Xunit;

namespace XSharp.Tests;

public sealed class AmenhopperMotionTests
{
    private sealed class Rig
    {
        internal AmenhopperMotion Body = new((100.5, 200.25), Direction.LEFT);
        internal ushort PlayerX = 1000;
        internal byte Contact, Below, Obstacle, WaterOffset;
        internal ushort Random = 31;
        internal List<Vector> Splashes = [], Projectiles = [];
        internal List<string> Order = [];
        internal int RandomCalls;
        internal void Step()
        {
            Body.Advance(PlayerX, WaterOffset, q =>
        {
            Order.Add("terrain");
            return new(q.Moved, Contact, Below, Contact == 4 ? false : null);
        }, _ => Obstacle, () => { Order.Add("rng"); RandomCalls++; return Random; }, p =>
        {
            Splashes.Add(p);
            return false;
        }, p => { Order.Add("projectile"); Projectiles.Add(p); return false; });
        }

        internal void Until(Func<bool> done)
        {
            for (int i = 0; i < 500 && !done(); i++)
                Step();
            Assert.True(done());
        }
        internal void Ground()
        {
            Step();
            Contact = 4;
            Step();
            Contact = 0;
            Until(() => Body.Mode == 6);
        }
        internal void Water()
        {
            Step();
            Below = 13;
            Step();
            Below = 0;
            Until(() => Body.Mode == 4);
            Step();
            Until(() => Body.Step is 4 or 6);
        }
        internal void Burst()
        {
            for (int i = 0; i < 40; i++)
                Step();
            Assert.Equal(0, Body.Step);
            Assert.Equal(0, Body.Horizontal);
        }
    }

    [Fact]
    public void InitializerAndFallUseNativeAnimationAndGravityBeforeMotion()
    {
        var r = new Rig();
        r.Step();
        Assert.True(r.Body.InitializesHealthAndCollider);
        Assert.Equal(2, r.Body.Mode);
        Assert.Equal(0, r.Body.Step);
        Assert.Equal(new Vector(100.5, 200.25), r.Body.Origin);
        r.Step();
        Assert.False(r.Body.InitializesHealthAndCollider);
        Assert.Equal(-64, r.Body.Upward);
        Assert.Equal(64, r.Body.Gravity);
        Assert.True(r.Body.Airborne);
        Assert.Equal(new Vector(100.5, 200.5), r.Body.Origin);
        for (int i = 0; i < 50; i++)
            r.Step();
        Assert.Equal(-2048, r.Body.Upward);
        Assert.Empty(r.Splashes);
        Assert.Empty(r.Projectiles);
        Assert.Equal(0, r.RandomCalls);
    }

    [Fact]
    public void InitialGroundLandingWaitsOneUpdateBeforeItsFirstJump()
    {
        var r = new Rig();
        r.Ground();
        Assert.Equal(1, r.Body.Wait);
        Assert.False(r.Body.JumpedFromLand);
        Assert.False(r.Body.Airborne);
        r.Step();
        Assert.Equal(8, r.Body.Mode);
        Assert.True(r.Body.JumpedFromLand);
        Assert.Equal(Direction.RIGHT, r.Body.Facing);
        var origin = r.Body.Origin;
        r.Step();
        Assert.Equal(origin, r.Body.Origin);
        Assert.Equal(320, r.Body.Horizontal);
        Assert.Equal(1057, r.Body.Upward);
        Assert.Equal(2, r.Body.Step);
        r.Until(() => r.Body.Step == 4);
        Assert.Equal(origin + (0, -6), r.Body.Origin);
        r.Step();
        Assert.Equal(993, r.Body.Upward);
        Assert.Equal(origin + (1.25, -6 - 993.0 / 256), r.Body.Origin);
    }

    [Theory]
    [InlineData(13)]
    [InlineData(14)]
    public void WaterEntrySnapsWithScrollPreservesFractionAndAttemptsSplashEvenOnAllocationFailure(byte tile)
    {
        var r = new Rig { Below = tile, WaterOffset = 3 };
        r.Step();
        r.Step();
        Assert.Equal(2, r.Body.Mode);
        Assert.Equal(4, r.Body.Step);
        Assert.Equal(new Vector(100.5, 188.5), r.Body.Origin);
        Assert.Equal(new Vector(100, 192), Assert.Single(r.Splashes));
        Assert.Equal(0, r.RandomCalls);
    }

    [Fact]
    public void WaterBurstStartsAt1120AndDecelerates28BeforeEveryMove()
    {
        var r = new Rig();
        r.Water();
        Assert.Equal(1120, r.Body.Horizontal);
        Assert.Equal(6, r.Body.Step);
        Vector origin = r.Body.Origin;
        r.Step();
        Assert.Equal(1092, r.Body.Horizontal);
        Assert.Equal(origin + (1092.0 / 256, 0), r.Body.Origin);
        for (int i = 1; i < 40; i++)
            r.Step();
        Assert.Equal(0, r.Body.Horizontal);
        Assert.Equal(0, r.Body.Step);
        Assert.Equal(20, r.Body.DropClock);
        Assert.Equal(origin + (85.3125, 0), r.Body.Origin);
    }

    [Theory]
    [InlineData(2)]
    [InlineData(4)]
    public void WaterScrollKeepsTheFrameEntryOriginForNativeTerrainDirection(byte nextOffset)
    {
        var r = new Rig { WaterOffset = 3 };
        r.Water();
        var before = r.Body.Origin;
        AmenhopperTerrainQuery? query = null;
        r.Body.Advance(r.PlayerX, nextOffset, q => { query = q; return new(q.Moved, 0, 13); }, _ => 0, () => 31, _ => true, _ => true);
        Assert.NotNull(query);
        Assert.Equal(before, query.Value.Previous);
        Assert.Equal(before.Y + (nextOffset - 3), query.Value.Moved.Y);
    }

    [Theory]
    [InlineData(0, 1)]
    [InlineData(10, 1)]
    [InlineData(11, 0)]
    [InlineData(31, 0)]
    public void ProjectileRngPrecedesAllocationAndTerrainAndClockResetsOnFailure(ushort random, int effects)
    {
        var r = new Rig { Random = random };
        r.Water();
        r.Until(() => r.Body.DropClock == 1);
        r.Order.Clear();
        r.Step();
        Assert.Equal(60, r.Body.DropClock);
        Assert.Equal(1, r.RandomCalls);
        Assert.Equal(effects, r.Projectiles.Count);
        Assert.Equal(effects == 1 ? new[] { "rng", "projectile", "terrain" } : new[] { "rng", "terrain" }, r.Order);
    }

    [Theory]
    [InlineData(0x33, 8, Direction.RIGHT)]
    [InlineData(0x34, 4, Direction.LEFT)]
    public void WaterWallProbeSelectsJumpBelow34AndReflectionOtherwise(byte tile, byte mode, Direction facing)
    {
        var r = new Rig { Obstacle = tile };
        r.Water();
        r.Contact = 1;
        r.Step();
        Assert.Equal(mode, r.Body.Mode);
        Assert.Equal(facing, r.Body.Facing);
        if (mode == 8)
        {
            Assert.Equal(0, r.Body.Step);
            Assert.False(r.Body.JumpedFromLand);
        }
        else
        {
            Assert.Equal(4, r.Body.Step);
            Assert.Equal(-1092, r.Body.Horizontal);
        }
    }

    [Fact]
    public void SurfaceRunsTurnBackToTheAnchorOnceAtLeast128PixelsAway()
    {
        var r = new Rig();
        r.Water();
        r.Burst();
        r.Step();
        r.Until(() => r.Body.Step == 6);
        r.Burst();
        Assert.True(r.Body.Origin.X - r.Body.AnchorX >= 128);
        r.Step();
        Assert.Equal(Direction.LEFT, r.Body.Facing);
        Assert.Equal(-1120, r.Body.Horizontal);
    }

    [Fact]
    public void ReturningToFallResetsUpwardVelocityAndSubsequentLandingsWait120Updates()
    {
        var r = new Rig();
        r.Ground();
        r.Step();
        r.Step();
        r.Until(() => r.Body.Mode == 2);
        Assert.True(r.Body.Upward < 0);
        Assert.Equal(0, r.Body.Step);
        r.Step();
        Assert.Equal(-64, r.Body.Upward);
        r.Contact = 4;
        r.Step();
        r.Contact = 0;
        r.Until(() => r.Body.Mode == 6);
        Assert.Equal(120, r.Body.Wait);
        for (int i = 0; i < 79; i++)
            r.Step();
        Assert.Equal(0, r.RandomCalls);
        r.Step();
        Assert.Equal(40, r.Body.Wait);
        Assert.Equal(1, r.RandomCalls);
        for (int i = 0; i < 39; i++)
            r.Step();
        Assert.Equal(6, r.Body.Mode);
        r.Step();
        Assert.Equal(8, r.Body.Mode);
    }

    [Fact]
    public void SerializedSurfaceMotionRetainsTimersFractionsAnchorAndAnimation()
    {
        var a = new Rig();
        a.Water();
        for (int i = 0; i < 13; i++)
            a.Step();
        using var buffer = new MemoryStream();
        using var serializer = new BinarySerializer(buffer);
        serializer.WriteObject(a.Body);
        buffer.Position = 0;
        var b = new Rig { Body = (AmenhopperMotion) serializer.ReadObject() };
        for (int i = 0; i < 250; i++)
        {
            a.Step();
            b.Step();
            Assert.Equal((a.Body.Origin, a.Body.Mode, a.Body.Step, a.Body.Horizontal, a.Body.Upward, a.Body.AnchorX, a.Body.DropClock, a.Body.Facing),
                (b.Body.Origin, b.Body.Mode, b.Body.Step, b.Body.Horizontal, b.Body.Upward, b.Body.AnchorX, b.Body.DropClock, b.Body.Facing));
            Assert.Equal((a.Body.Animation.ScriptAddress, a.Body.Animation.Remaining, a.Body.Animation.Flags, a.Body.Animation.Frame),
                (b.Body.Animation.ScriptAddress, b.Body.Animation.Remaining, b.Body.Animation.Flags, b.Body.Animation.Frame));
        }
        Assert.Equal(a.RandomCalls, b.RandomCalls);
        Assert.Equal(a.Projectiles, b.Projectiles);
    }
}
