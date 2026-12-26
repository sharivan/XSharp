using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;
using Control = XSharp.Engine.Players.X1ShotgunIceControl;

namespace XSharp.Tests;

public class ShotgunIceTests
{
    private static readonly Control.View View = new(0, 0);
    private static Control.Terrain Air(Vector p, Box _) => new(p, 0);
    private static Control.Terrain Floor(Vector p, Box _) => new(p, 4);

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void OrdinaryTravelsAtEightPixelsWithFourTickTrailAndTerrainBreak(bool right)
    {
        int sign = right ? 1 : -1;
        var ice = new Control();
        var gun = Control.Muzzle((128.5, 96.75), 2, right);
        Assert.Equal(new Vector(128 + 25 * sign, 88), gun);
        ice.Begin(gun, right, false, View, new(0x1000, 128, 64));
        Assert.Equal(10, ice.Hitbox.Width.Floor());
        Assert.Equal(12, ice.Hitbox.Height.Floor());
        for (int i = 1; i <= 10; i++)
        {
            ice.Step(View, Air);
            Assert.Equal(new Vector(128.5 + (25 + 8 * i) * sign, 88.25), ice.Origin);
            Assert.Equal(new Vector(8 * sign, 0), ice.Velocity);
            Assert.Equal(i % 4 == 1, ice.TrailRequested);
            Assert.Equal(0, ice.Image);
        }
        ice.Step(View, (p, box) => new(p, 2));
        Assert.Equal(5, ice.FragmentsRequested);
        Assert.Null(ice.Sound);
        Assert.Equal(0, ice.Routine);
        ice.Step(View, Air);
        Assert.Equal(0, ice.FragmentsRequested);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void EnemyImpactEmitsReflectedFanWithoutRecursiveSplits(bool right)
    {
        var ice = new Control();
        ice.Begin((128, 96), right, false, View);
        ice.ContactTarget();
        ice.Step(View, Air);
        Assert.Equal((byte?)0x78, ice.Sound);
        Assert.Equal(5, ice.FragmentsRequested);
        int[] xs = [1444, 1828, 2048, 1828, 1444];
        int[] ys = [1444, 912, 0, -912, -1444];
        for (int i = 0; i < 5; i++)
        {
            var shard = new Control();
            shard.BeginFragment(ice.Origin, right, i, View);
            Assert.Equal(FixedSingle.FromSubpixels(xs[i] * (right ? -1 : 1)), shard.Velocity.X);
            Assert.Equal(FixedSingle.FromSubpixels(ys[i]), shard.Velocity.Y);
            Assert.Equal(6, shard.Image);
            Assert.Equal(6, shard.Hitbox.Width.Floor());
            shard.Step(View, (_, _) => throw new InvalidOperationException("Shard queried terrain."));
            Assert.Equal(ice.Origin + shard.Velocity, shard.Origin);
            shard.ContactTarget();
            shard.Step(View, Air);
            Assert.Equal(0, shard.FragmentsRequested);
            Assert.Null(shard.Sound);
        }
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void SledFormsDropsWaitsAcceleratesLeavesLedgeAndBreaksOnWall(bool right)
    {
        int sign = right ? 1 : -1;
        var ice = new Control();
        ice.Begin((128, 80), right, true, View);
        Assert.Equal(38, ice.Hitbox.Width.Floor());
        for (int tick = 1; tick <= 50; tick++)
        {
            ice.Step(View, Air);
            Assert.Equal(tick < 18 ? 0 : tick < 26 ? 1 : tick < 34 ? 2 : tick < 42 ? 3 : tick < 50 ? 4 : 5, ice.Image);
            Assert.Equal(tick < 50 ? 0 : 2, ice.Phase);
            Assert.False(ice.SupportsRider);
        }
        ice.Step(View, Air);
        Assert.Equal(new Vector(128, 80.25), ice.Origin);
        ice.Step(View, Floor);
        Assert.Equal(30, ice.Timer);
        Assert.Equal(4, ice.Phase);
        Assert.Equal(Vector.NULL_VECTOR, ice.Velocity);
        for (int i = 0; i < 30; i++)
        {
            ice.Step(View, Floor);
            Assert.True(ice.SupportsRider);
            Assert.Equal(128, ice.Origin.X.Floor());
        }
        var wide = new Control.View(-256, 0, 768);
        for (int i = 1; i <= 70; i++)
        {
            var old = ice.Origin;
            ice.Step(wide, Floor);
            int delta = !right && i == 65 ? -1040 : System.Math.Min(i, 64) * 16 * sign;
            Assert.Equal(FixedSingle.FromSubpixels(delta), ice.Origin.X - old.X);
            Assert.Equal(FixedSingle.FromSubpixels(System.Math.Min(i, 64) * 16 * sign), ice.Velocity.X);
            Assert.Equal(5 + i / 3 % 4, ice.Image);
        }
        var edge = ice.Origin;
        ice.Step(wide, Air);
        Assert.Equal(8, ice.Phase);
        Assert.Equal(4 * sign, ice.Origin.X - edge.X);
        ice.Step(wide, Air);
        Assert.Equal(new Vector(4 * sign, .25), ice.Velocity);
        ice.Step(wide, Floor);
        Assert.Equal(6, ice.Phase);
        Assert.Equal(new Vector(4 * sign, 0), ice.Velocity);
        // $83:A4E6 rearms acceleration even when the stored speed is at the cap.
        var landing = ice.Origin;
        ice.Step(wide, Floor);
        Assert.Equal(FixedSingle.FromSubpixels(1040 * sign), ice.Origin.X - landing.X);
        Assert.Equal(new Vector(4 * sign, 0), ice.Velocity);
        ice.Step(wide, Floor);
        Assert.Equal(FixedSingle.FromSubpixels(2064 * sign), ice.Origin.X - landing.X);
        ice.Step(wide, (p, _) => new(p, 6));
        Assert.Equal(4, ice.Routine);
        Assert.Equal(0, ice.FragmentsRequested);
        ice.Step(wide, Air);
        Assert.Equal(6, ice.FragmentsRequested);
        Assert.Equal((byte?)0x4C, ice.Sound);
        Assert.False(ice.SupportsRider);
    }

    [Fact]
    public void TrailChangesFrameEveryFourTicksAndRetiresBeforeThirtiethMotion()
    {
        var trail = new X1ShotgunIceParticle();
        trail.BeginTrail((128, 96), View, new(0xC98, 128, 64));
        for (int i = 0; i < 30; i++)
        {
            Assert.Equal(1 + i / 4 % 4, trail.Image);
            Assert.Equal(new Vector(128.5, 96.25 + (8 * i * (i + 1) - 160 * i) / 256.0), trail.Origin);
            Assert.True(trail.Visible);
            trail.Step(View);
        }
        Assert.False(trail.Visible);
        Assert.Equal(0, trail.Routine);
    }

    [Fact]
    public void SledDebrisAlternatesFacingAndConsumesTwoDrawsPerFragment()
    {
        var rng = new XSharp.Engine.RNG(0);
        int draws = 0;
        rng.Advanced += (_, _) => draws++;
        for (int i = 0; i < 6; i++)
        {
            var particle = new X1ShotgunIceParticle();
            particle.BeginDebris((128, 96), true, i, rng, View);
            Assert.Equal(i < 4 ? 5 : 7, particle.Image);
            Assert.Equal(new Vector(i % 2 == 0 ? .5 : -.5, -2), particle.Velocity);
            particle.Step(View);
            Assert.Equal(new Vector(i % 2 == 0 ? 128.5 : 127.5, 94.1875), particle.Origin);
            for (int j = 0; j < 90; j++) particle.Step(View);
            Assert.Equal(0, particle.Routine);
        }
        Assert.Equal(12, draws);
    }

    [Fact]
    public void SledHasLargerRetirementMarginThanItsDrawWindow()
    {
        var ice = new Control();
        ice.Begin((-64, 96), true, true, View);
        ice.Step(View, Air);
        Assert.False(ice.Visible);
        Assert.Equal(2, ice.Routine);
        ice.Step(new(1, 0), Air);
        Assert.Equal(0, ice.Routine);
        Assert.Equal(0, ice.FragmentsRequested);
    }
}
