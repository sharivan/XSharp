using XSharp.Engine.Parity;
using XSharp.Gameplay.X2;
using Xunit;

namespace XSharp.Tests;

public sealed class X2GraphicsDecodeClockTests
{
    [Theory]
    [InlineData(1346, 108)]
    [InlineData(1344, 136)]
    public void SamplingBeforeTheLastStoreCycleCanSelectThatStoreOrTheNextLoad(int horizontal, int handler)
    {
        var slot = new X2GraphicsDecodeDispatcher();
        slot.PostDisplaySignal();
        var clock = Start(224, horizontal);
        var timing = new X2GraphicsDecodeClock(clock, slot);
        Assert.Equal(134, timing.Dispatch().IntrinsicMasterCycles);
        Assert.Equal(225 * 1364 + handler, timing.LastNmiEntry);
        Assert.Equal(1, timing.NmiCount);
        Assert.True(slot.DisplaySignalPending);
        Assert.Equal(X2GraphicsDispatchBoundary.BetweenPasses, slot.Boundary);
    }

    [Theory]
    [InlineData(236, 106, true)]
    [InlineData(234, 136, false)]
    public void SepCanExposeTheNewPostToBitButAnInterruptAfterBitCannotChangeItsResult(
        int horizontal, int handler, bool beforeBit)
    {
        var slot = new X2GraphicsDecodeDispatcher();
        slot.Register(new(0x1D8000, 1), [0, 17]);
        slot.PostDisplaySignal();
        var clock = Start(224, horizontal);
        var timing = new X2GraphicsDecodeClock(clock, slot);
        timing.Dispatch();
        timing.Advance(); // $B25E..B290
        Assert.Equal(horizontal + 1118, clock.HorizontalMasterCycles);
        timing.Advance(); // $8184 SEP
        Assert.Equal(beforeBit, slot.DisplaySignalPending);
        timing.Advance(); // Probe $09CE and yield or consume the literal.
        Assert.Equal(225 * 1364 + handler, timing.LastNmiEntry);
        Assert.Equal(1, timing.NmiCount);
        Assert.Equal(beforeBit ? 1 : 0, slot.RemainingBytes);
        if (beforeBit)
        {
            Assert.Equal(X2GraphicsSlotState.Suspended, slot.State);
            Assert.True(slot.DisplaySignalPending);
            timing.Dispatch();
            timing.Advance();
        }
        Assert.Equal(X2GraphicsDispatchBoundary.Release, slot.Boundary);
        timing.Advance();
        Assert.Equal(!beforeBit, timing.Advance().DiscardedDisplaySignal);
        Assert.False(slot.DisplaySignalPending);
    }

    [Theory]
    [InlineData(0x1D8000, 0)]
    [InlineData(0x1DFFFF, 10)]
    [InlineData(0x1DFFF8, 0)]
    [InlineData(0x1DFFF7, 10)]
    [InlineData(0x1DFFF6, 0)]
    public void EmptyEighthTokenPollBankRolloversAndValidationKeepTheExistingCpuTotal(int address, int word)
    {
        var slot = new X2GraphicsDecodeDispatcher();
        slot.Register(new(address, 10), [1, 1, 2, 3, 4, 5, 6, 7, 8, 1, 0, 99], validationWord: (ushort) word);
        slot.PostDisplaySignal();
        var clock = Start(100, 0);
        var timing = new X2GraphicsDecodeClock(clock, slot);
        long work = timing.Dispatch().IntrinsicMasterCycles;
        while (slot.Boundary != X2GraphicsDispatchBoundary.BetweenPasses)
            work += timing.Advance().IntrinsicMasterCycles;
        var reference = Start(100, 0);
        reference.AdvanceCpuWork(work);
        Assert.Equal(reference.MasterCycles, clock.MasterCycles);
        Assert.Equal(0, timing.NmiCount);
        Assert.Equal(0, slot.RemainingBytes);
    }

    [Fact]
    public void LoaderDispatchClearsTheRealQueueOnlyWhenTheNmiRuns()
    {
        var loader = new X2ObjectGraphicsLoader();
        loader.Queue.RequestPalette();
        loader.PostDisplaySignal();
        var timing = new X2GraphicsDecodeClock(Start(224, 1346), loader);
        Assert.Throws<InvalidOperationException>(() => timing.Dispatch());
        Assert.True(loader.Queue.PalettePending);
        loader.Visit([]);
        timing.Dispatch();
        Assert.False(loader.Queue.PalettePending);
        Assert.Equal(2, timing.LastHandler.DmaTransfers);
        Assert.True(loader.DisplaySignalPending);
    }

    private static SnesNtscCpuClock Start(int line, int horizontal) =>
        new(line * 1364 + horizontal, horizontal, line);
}
