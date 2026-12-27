using XSharp.Engine;
using XSharp.Gameplay.X2;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;
namespace XSharp.Tests;

public sealed class X2WallSlideDustTests
{
    [Fact]
    public void AllOriginalSlideWindowsProduceOnlyTheRecordedParticle()
    {
        var control = new X2WallSlideDustControl();
        var rng = new RNG(35201);
        int draws = 0, emitted = 0;
        var rows = File.ReadLines(Path.Combine(AppContext.BaseDirectory, "Fixtures", "X2", "wall-slide-dust-gap.csv"))
            .Skip(1).Select(line => line.Split(',').Select(int.Parse).ToArray());
        foreach (var r in rows)
        {
            var origin = control.Step(r[1] != 0, r[2] != 0, (byte) r[3],
                new Vector(FixedSingle.FromSubpixels(r[4] + r[8]), FixedSingle.FromSubpixels(r[5] - r[9])), r[6] != 0, true,
                () => { draws++; return rng.NextValue(); });
            Assert.True(origin.HasValue == (r[7] != 0), $"Native dust emission frame {r[0]}.");
            if (origin is { } emission)
            {
                Assert.Equal(1442, r[0]);
                Assert.Equal(new Vector(5674, 132), emission.Origin);
                Assert.True(emission.FacingRight); // Native slot 1978 + 11 = 44 at this birth.
                emitted++;
            }
        }
        Assert.Equal(1, draws);
        Assert.Equal(1, emitted);
    }

    [Theory]
    [InlineData(false, 89)]
    [InlineData(true, 113)]
    public void DustKeepsTheRetainedWallSideThroughEmission(bool wallOnRight, int expectedX)
    {
        var control = new X2WallSlideDustControl();
        for (int age = 0; age < 8; age++)
            Assert.Null(control.Step(true, false, 0, (100, 100), wallOnRight, true, () => 1));
        var emission = Assert.IsType<X2WallSlideDustEmission>(control.Step(true, false, 0, (100, 100), wallOnRight, true, () => 1));
        Assert.Equal(!wallOnRight, emission.FacingRight);
        Assert.Equal(new Vector(expectedX, 112), emission.Origin);
    }

    [Fact]
    public void SharedDispatcherDoesNotIdentifyEverySmallObjectAsWallDust()
    {
        var slot = new byte[32];
        slot[0] = 1;
        slot[10] = 0x10;
        slot[22] = 0x32; // Both persistent Stag slots use a different animation sheet.
        Assert.False(NativeWallSlideDust.SupportsOriginalSlot(slot));
        slot[22] = 0x17;
        Assert.True(NativeWallSlideDust.SupportsOriginalSlot(slot));
        slot[10] = 0x31;
        Assert.False(NativeWallSlideDust.SupportsOriginalSlot(slot));
        slot[10] = 0x10;
        slot[0] = 0;
        Assert.False(NativeWallSlideDust.SupportsOriginalSlot(slot));
    }

    [Fact]
    public void PendingDustAlreadyExposesAValidNativeAnimationState()
    {
        var pending = new NativeWallSlideDust();
        Assert.Equal(new X2WallDustOriginalState(6, 0, 3, 0xC69B), pending.OriginalState);
    }

    [Theory]
    [InlineData(true, true)]
    [InlineData(false, false)]
    public void WaterAndPoolExhaustionSuppressTheRandomDraw(bool submerged, bool freeSlot)
    {
        var control = new X2WallSlideDustControl();
        int draws = 0;
        for (int i = 0; i < 20; i++)
            Assert.Null(control.Step(true, submerged, 0, (100, 100), true, freeSlot, () => { draws++; return 0; }));
        Assert.Equal(0, draws);
    }
}
