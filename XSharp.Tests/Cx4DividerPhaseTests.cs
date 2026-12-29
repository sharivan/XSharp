using XSharp.Engine.Parity;
using Xunit;

namespace XSharp.Tests;

public sealed class Cx4DividerPhaseTests
{
    private const long Origin = 3_617_066_332;

    [Theory]
    [InlineData(0, 1, 1)]
    [InlineData(21_477_272, 42_954_544, 20_000_000)]
    [InlineData(Origin + 2, Origin + 9548, 8890)]
    [InlineData(Origin + 4, Origin + 9550, 8889)]
    [InlineData(long.MaxValue - 21_477_272, long.MaxValue, 20_000_000)]
    public void DeviceStepsCarryTheFractionBetweenSuccessiveSynchronizations(long first, long last, long ticks)
    {
        Assert.Equal(ticks, Cx4DeviceTiming.ElapsedTicks(first, last));
        long mid = first + (last - first) / 2;
        Assert.Equal(ticks, Cx4DeviceTiming.ElapsedTicks(first, mid) + Cx4DeviceTiming.ElapsedTicks(mid, last));
    }

    [Theory]
    [InlineData(8888, 7)]
    [InlineData(8889, 7)]
    [InlineData(8890, 8)]
    public void KnownDevicePhaseSeparatesTheLastBusyReadFromTheFirstFreeOne(int work, int lines)
    {
        var clock = SnesNtscCpuClock.FromNonInterlacedPowerOn(Origin + 138);
        Assert.Equal(121, clock.Scanline);
        Assert.Equal(138, clock.HorizontalMasterCycles);
        Assert.Equal(Origin + lines * 1364, Cx4DeviceTiming.Completion(clock, work, followsPageRead: true));
    }

    [Fact]
    public void RelativeCoordinatesCannotResolveTheDividerEvenWithTheSameBeamAndCounter()
    {
        var relative = new SnesNtscCpuClock(Origin + 138, 138, 121);
        Assert.Equal(Origin + 7 * 1364, Cx4DeviceTiming.Completion(relative, 8888, followsPageRead: true));
        Assert.Throws<NotSupportedException>(() => Cx4DeviceTiming.Completion(relative, 8889, followsPageRead: true));
        Assert.Equal(Origin + 8 * 1364, Cx4DeviceTiming.Completion(relative, 8890, followsPageRead: true));
    }
}
