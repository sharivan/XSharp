using XSharp.Enemies.X1;

using Xunit;

namespace XSharp.Tests;

public sealed class X1CarrierEngineTimerTests
{
    private static void Tick(RoadCarrierMotion flight) =>
        flight.Advance(7105, false, () => 0, _ => { }, 0, _ => 0);

    [Fact]
    public void FirstPulseIsDueOnTheThirtiethFlightDispatch()
    {
        var flight = new RoadCarrierMotion(7040, 256);
        Assert.Equal(30, flight.EngineTimer);
        for (int n = 1; n < 30; n++)
        {
            Tick(flight);
            Assert.Equal(30 - n, flight.EngineTimer);
            Assert.False(flight.EnginePulseRequested);
        }
        Tick(flight);
        Assert.Equal(30, flight.EngineTimer);
        Assert.True(flight.EnginePulseRequested);
        Tick(flight);
        Assert.False(flight.EnginePulseRequested);
    }

    [Theory]
    [InlineData(255, 128, false)]
    [InlineData(256, 0, true)]
    public void ImportChecksBeforeMovingAndAlwaysReloadsTheCounter(int y, int fraction, bool enabled)
    {
        var slot = new byte[64];
        slot[2] = 2;
        slot[6] = 28;
        slot[7] = (byte)fraction;
        slot[8] = (byte)y;
        slot[9] = (byte)(y >> 8);
        slot[0x39] = 1;
        var flight = RoadCarrierMotion.FromFlightRecord(slot, -1);
        Tick(flight);
        Assert.Equal(enabled, flight.EnginePulseRequested);
        Assert.Equal(30, flight.EngineTimer);
        Assert.Equal(256, flight.Position.Y.Floor());
    }

    [Fact]
    public void RetainedHullDoesNotRequestTheLastPulseAgain()
    {
        var flight = new RoadCarrierMotion(7300, 320) { Phase = 10, Step = 24, EngineTimer = 1 };
        flight.Advance(7300, false, () => 0, _ => { }, 2, _ => 0,
            signals: new CarrierSignals(null, false, false, true));
        Assert.True(flight.Finished);
        Assert.True(flight.EnginePulseRequested);
        Tick(flight);
        Assert.False(flight.EnginePulseRequested);
        Assert.Equal(30, flight.EngineTimer);
    }
}
