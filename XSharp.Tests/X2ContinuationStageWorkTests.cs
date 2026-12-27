using XSharp.Engine.Parity;
using XSharp.Gameplay.X2;
using Xunit;

namespace XSharp.Tests;

public sealed class X2ContinuationStageWorkTests
{
    [Fact]
    public void DispatchCostsIncludeTheIndirectCallsAndUnalignedScenePage()
    {
        Assert.Equal(319404, X2ContinuationStageWork.GridReturn);
        Assert.Equal(305092, X2ContinuationStageWork.OpenGate);
    }

    [Theory]
    [InlineData(false, 102760, 70076)]
    [InlineData(true, 102768, 70080)]
    public void TheThreeFixedFillsMoveTheListStartPastTheNextVBlank(bool odd, int dmaClocks, int residual)
    {
        // Synthetic schedule. The display signal was serviced at line 225.
        // Charge no unrelated uploads, audio, IRQs or additional tasks.
        var clock = new SnesNtscCpuClock(scanline: 225, oddField: odd);
        X2OpeningWorkClock.NormalNmi(clock, [], []);
        int reset = X2OpeningListWorker.AdmitResume + X2ContinuationStageWork.GridReturn;
        Assert.True(X2OpeningWorkClock.RunUntilVBlank(clock, ref reset));
        Assert.Equal(0, reset);

        // $A3=7 at $96CE posts the three fills for the next normal NMI.
        X2OpeningWorkClock.WaitForVBlank(clock);
        Assert.NotEqual(odd, clock.OddField);
        long edge = clock.MasterCycles;
        Assert.Equal(odd ? 357364 : 357368, edge);
        // OAM and the three $219D fills halt at divider phases 2,4,0,4
        // for an even start and 6,0,4,0 for an odd start. Each phase zero
        // costs eight extra clocks for alignment on the eight-clock bus.
        X2OpeningWorkClock.NormalNmi(clock, [], [], fixedFills: true);
        Assert.Equal(62 + 32 + 8422 + dmaClocks + 84 * 40 + 52, clock.MasterCycles - edge);
        int beforeList = X2OpeningListWorker.AdmitResume + X2ContinuationStageWork.OpenGate;
        Assert.False(X2OpeningWorkClock.RunUntilVBlank(clock, ref beforeList));
        Assert.Equal(714732, clock.MasterCycles); // One even field and one odd field.
        Assert.Equal(residual, beforeList);
        Assert.Equal(225, clock.Scanline);
        X2OpeningWorkClock.BusyNmi(clock, busyPolls: 0);
        Assert.True(X2OpeningWorkClock.RunUntilVBlank(clock, ref beforeList));
        Assert.Equal(0, beforeList);
    }
}
