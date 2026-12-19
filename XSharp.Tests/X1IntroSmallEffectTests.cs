using XSharp.Bosses.X1;
using XSharp.Enemies.X1;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed class X1IntroSmallEffectTests
{
    [Fact]
    public void RotorLaunchKeepsItsOwnSubpixelsAndAcceleratesOnlyAfterRelease()
    {
        var ship = new BeeBladerMotion(3361 * 256 + 192) { Y = 354 * 256 + 24, Health = 0 };
        var rotor = new BeeBladerRotorMotion(new Vector(0, .625), (5, 6));
        Assert.True(rotor.Advance(ship, 3200, 256, out bool sound));
        Assert.False(sound);
        Assert.Equal(4, rotor.Phase);
        Assert.Equal(new Vector(3361, 354.625), rotor.Origin);
        Assert.Equal(new Vector(0, -2), rotor.Velocity);
        Assert.True(rotor.Advance(null, 3200, 256, out _));
        Assert.Equal(new Vector(3361, 352.5), rotor.Origin);
        // Six repeated samples in the 45 movie frames do not update the rotor.
        for (int i = 2; i <= 39; ++i)
            Assert.True(rotor.Advance(null, 3200, 256, out _));
        Assert.Equal(new Vector(3361, 179.125), rotor.Origin);
        Assert.False(rotor.Advance(null, 3200, 256, out _));
        Assert.Equal(new Vector(3361, 172.125), rotor.Origin);
    }

    [Fact]
    public void RotorSoundCountsOnlyAudibleTicksUsingThePreviousPosition()
    {
        var parent = new BeeBladerMotion(3444 * 256);
        var rotor = new BeeBladerRotorMotion((0, 0), (5, 6));
        for (int i = 1; i <= 6; ++i)
        {
            Assert.True(rotor.Advance(parent, 3200, 240, out bool early));
            Assert.False(early);
            Assert.Equal(i - 1, rotor.SoundTimer);
            Assert.Equal(i % 4, rotor.Image);
        }
        Assert.True(rotor.Advance(parent, 3124, 240, out bool outside));
        Assert.True(rotor.Visible);
        Assert.False(outside);
        Assert.Equal(5, rotor.SoundTimer);
        Assert.True(rotor.Advance(parent, 3125, 240, out bool pulse));
        Assert.True(pulse);
        Assert.Equal(0, rotor.SoundTimer);
        Assert.Equal(new Vector(5, 6), rotor.Velocity);
        Assert.False(rotor.Advance(null, 3200, 240, out _));
    }

    [Theory]
    [InlineData(7, 640, 1024)]
    [InlineData(6, -256, 1152)]
    [InlineData(2, -1056, 512)]
    [InlineData(0, -544, 512)]
    [InlineData(4, 768, 256)]
    public void AsphaltUsesEightPhasesAndAFullHiddenLifetime(int phase, int x, int up)
    {
        var chip = new CrusherDebrisMotion((1547.75, 383), 5, phase);
        Assert.False(chip.Visible);
        Assert.Equal(18, chip.Image);
        Assert.Equal(new Vector(FixedSingle.FromSubpixels(x), FixedSingle.FromSubpixels(-up)), chip.Velocity);
        Assert.True(chip.Advance(1500, 300));
        Assert.Equal(new Vector(1547.75, 383) + chip.Velocity, chip.Origin);
        Assert.True(chip.Visible);
        Assert.True(chip.Advance(1500, 300));
        Assert.False(chip.Visible);
        for (int i = 3; i <= 120; ++i)
        {
            Assert.Equal(i != 120, chip.Advance(0, 0));
            Assert.False(chip.Visible);
            Assert.Equal(120 - i, chip.Timer);
        }
        Assert.Equal(FixedSingle.FromSubpixels(120 * 64 - up), chip.Velocity.Y);
    }
}
