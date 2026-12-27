using XSharp.Engine.Parity;
using XSharp.Gameplay.X2;
using Xunit;

namespace XSharp.Tests;

public sealed class X2OpeningWorkClockTests
{
    [Fact]
    public void WordCountsIncludeTheLastShortBranchAndTheLocalReturn()
    {
        Assert.Equal(304664, X2OpeningWorkClock.ClearActorWork);
        Assert.Equal(1548488, X2OpeningWorkClock.ClearLarge);
        Assert.Equal(49352, X2OpeningWorkClock.ClearSmall);
        Assert.Equal(50332, X2OpeningWorkClock.ClearStaging);
        Assert.Equal(13160, X2OpeningWorkClock.ClearPlayer);
        Assert.Equal(598722, X2OpeningWorkClock.DirectStores);
    }

    [Theory]
    [InlineData(false, 346888)]
    [InlineData(true, 346884)]
    public void SplittingAtVBlankPreservesTheExtraWorkAfterRefresh(bool odd, int budget)
    {
        var clock = new SnesNtscCpuClock(scanline: 225, oddField: odd);
        int work = budget + 100;
        Assert.False(X2OpeningWorkClock.RunUntilVBlank(clock, ref work));
        Assert.Equal(100, work);
        Assert.Equal(225, clock.Scanline);
        Assert.Equal(0, clock.HorizontalMasterCycles);
        Assert.NotEqual(odd, clock.OddField);
        Assert.True(X2OpeningWorkClock.RunUntilVBlank(clock, ref work));
        Assert.Equal(0, work);
        Assert.Equal(100, clock.HorizontalMasterCycles);
    }

    [Fact]
    public void TheAutomaticReadLoopOnlyChargesTheGatedInterrupt()
    {
        var clock = new SnesNtscCpuClock(scanline: 225);
        var lag = new SnesNtscCpuClock(scanline: 225);
        X2OpeningWorkClock.BusyNmi(clock, 0);
        X2OpeningWorkClock.BusyNmi(lag, 10);
        var residual = clock.AdvanceCpuWork(660);
        Assert.Equal(clock.MasterCycles, lag.MasterCycles);
        Assert.Equal(0, residual.VBlankEdges);
        Assert.Throws<ArgumentOutOfRangeException>(() => X2OpeningWorkClock.BusyNmi(clock, -1));
    }

    [Fact]
    public void EachFixedFillTransfersItsOwnPagePair()
    {
        var ordinary = new SnesNtscCpuClock(scanline: 225);
        var reset = new SnesNtscCpuClock(scanline: 225);
        X2OpeningWorkClock.NormalNmi(ordinary, [], []);
        X2OpeningWorkClock.NormalNmi(reset, [], [], fixedFills: true);
        Assert.InRange(reset.MasterCycles - ordinary.MasterCycles, 3 * 4096L * 8, 104000L);
    }
}
