using XSharp.Engine.Players;
using XSharp.Math.Fixed.Geometry;
using Xunit;
using Input = XSharp.Engine.Players.X3GravityWellControl.Input;

namespace XSharp.Tests;

public class GravityWellTests
{
    private static readonly Input Default = new((160, 120), 1, 0, 0);

    [Theory]
    [InlineData(true, 160, 32, 225.5)]
    [InlineData(false, 160, 29, 97.125)]
    [InlineData(true, 160.75, 31, 225.375)]
    [InlineData(false, 160.75, 29, 97.875)]
    public void OrdinaryDeceleratesExpandsCapturesAndReturns(bool right, double start, int travel, double stop)
    {
        var well = new X3GravityWellControl();
        well.Begin((start, 120), right, false, Default);
        Assert.Equal(5, well.Image);
        for (int i = 1; i <= travel; i++)
        {
            well.Step(Default);
            if (i < travel) Assert.Equal(0, well.Phase);
            if (i == 1) Assert.Equal(new Vector(right ? 3.875 : -3.875, 0), well.Velocity);
        }
        Assert.Equal(new Vector(stop, 120), well.Origin);
        Assert.Equal<byte?>(0x38, well.Sound);
        Assert.Equal(10, well.Image);
        for (int i = 0; i < 14; i++)
        {
            Assert.Equal(2, well.Phase);
            well.Step(Default);
        }
        Assert.Equal(15, well.Image);
        Assert.Equal(180, well.Timer);
        for (int i = 1; i <= 179; i++)
        {
            well.Step(Default);
            Assert.Equal(4, well.Phase);
            Assert.Equal(60, well.CaptureDelay);
        }
        well.Step(Default);
        Assert.Equal<byte?>(0x39, well.Sound);
        Assert.Equal(0, well.CaptureDelay);
        for (int i = 0; i < 14; i++)
        {
            Assert.Equal(6, well.Phase);
            well.Step(Default);
        }
        Assert.Equal(8, well.Phase);
        Assert.Equal(new Vector(stop, 120), well.Origin);
        Assert.Equal(new Vector(right ? -4 : 4, 0), well.Velocity);
        var above = Default with { Player = (stop + (right ? -4 : 4), 64) };
        well.Step(above);
        Assert.Equal(new Vector(right ? -4 : 4, 0), well.Velocity);
        well.Step(above with { Clock = 4 });
        Assert.Equal(new Vector(0, -4), well.Velocity);
        well.Step(Default with { TouchingPlayer = true });
        Assert.Equal(10, well.Routine);
        well.Step(Default);
        Assert.False(well.Alive);
    }

    [Theory]
    [InlineData(true, false, 158.75, 84.5)]
    [InlineData(false, true, 162.75, 76.5)]
    public void ChargeWaitsForMarkerRisesAndExtendsForPendingReceivers(bool right, bool high, double x, double y)
    {
        var well = new X3GravityWellControl();
        well.Begin((15.75, 16.5), right, true, Default);
        well.Step(Default);
        Assert.False(well.Visible);
        well.Step(Default with { ReleaseMarker = true, HighArm = high });
        Assert.Equal(new Vector(x, y), well.Origin);
        Assert.Equal(22, well.Image);
        int n = 0;
        while (well.Visible && n < 40)
        {
            well.Step(Default);
            n++;
            Assert.Equal(new Vector(x, y - n * (n + 1) / 8.0), well.Origin);
        }
        Assert.False(well.Visible);
        Assert.Equal(2, well.Phase);
        well.Step(Default);
        Assert.Equal(4, well.Phase);
        Assert.Equal(300, well.Timer);
        for (int i = 1; i <= 300; i++)
        {
            well.Step(Default with { PendingReceiver = true });
            Assert.Equal(1, well.CaptureDelay);
            Assert.Equal(i % 4 == 0, well.ParticleRequested);
            if (well.ParticleRequested) Assert.Equal(i / 4 % 2, well.ParticleHalf);
        }
        Assert.Equal(1, well.Timer);
        well.Step(Default);
        Assert.Equal(10, well.Routine);
        Assert.Equal(0, well.CaptureDelay);
        well.Step(Default);
        Assert.False(well.Alive);
    }

    [Fact]
    public void InterruptedCastNeverActivates()
    {
        var well = new X3GravityWellControl();
        well.Begin((100, 120), true, true, Default);
        well.Step(Default with { Casting = false, ReleaseMarker = true });
        Assert.Equal(10, well.Routine);
        Assert.False(well.Visible);
        well.Step(Default);
        Assert.False(well.Alive);
    }
}
