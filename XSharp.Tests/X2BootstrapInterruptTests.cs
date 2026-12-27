using XSharp.Engine;
using XSharp.Engine.Parity;
using XSharp.Gameplay.X2;
using Xunit;

namespace XSharp.Tests;

public sealed class X2BootstrapInterruptTests
{
    [Fact]
    public void ResetListsStopAtTheInterruptingInstructionsBeforeReadingTheNextPad()
    {
        var entry = Start(new byte[0xB40], new byte[0x510], 0);
        // First three interrupts within $20, publication, then one within
        // $2C. The master origins come from NTSC line 225 plus the calculated
        // synthetic instruction offsets 26, 14, 12 and 30 respectively.
        long[] stops = [1021658, 1379014, 1736376, 1966550, 2109942, 2808494, 3063088, 3182000];
        for (int i = 0; i < stops.Length; i++)
        {
            var sample = (i & 1) == 0 ? Keys.START : Keys.SHOT;
            Assert.Equal(X2BootstrapStop.Field, entry.Stop);
            entry.AdvanceField(sample);
            Assert.Equal(stops[i], entry.Clock.MasterCycles);
            Assert.Equal(i + 1, entry.Control!.NmiCount);
            Assert.Equal(i + 1, entry.Control.PassCount);
            Assert.Equal(sample, entry.Control.Pad.Pressed);
            if (i is 0 or 1 or 2 or 5)
            {
                Assert.Equal(new X2BootstrapInterrupt(stops[i], false), entry.PendingGraphicsInterrupt);
                Assert.True(entry.Control.GraphicsRunning);
                Assert.False(entry.Control.DisplaySignalPending);
            }
            else
                Assert.Null(entry.PendingGraphicsInterrupt);
        }
        Assert.Equal(0x480, entry.Control!.UploadBytes);
    }

    [Theory]
    [InlineData(0, 1021666, 1379032, 2451116, false)]
    [InlineData(0xFFFF, 1021666, 1379032, 2451116, false)]
    [InlineData(0xA00, 1021674, 1379042, 2451112, true)]
    [InlineData(0x480, 1021666, 1379032, 2451120, false)]
    public void MatchingOnlyOneRetainedWordCanMoveAnInterruptOntoAnImpliedInstruction(
        int validation, int first, int second, int third, bool replacesIdle)
    {
        // Each 64-byte group consists of a literal and seven overlapping
        // nine-byte back-references. No original stream or image is needed.
        static byte[] Groups(int count)
        {
            List<byte> stream = [];
            for (int group = 0; group < count; group++)
            {
                stream.Add(0x7F);
                stream.Add(0);
                for (int i = 0; i < 7; i++)
                {
                    stream.Add(9 << 2);
                    stream.Add(1);
                }
            }
            return stream.ToArray();
        }

        var entry = Start(Groups(40), Groups(18), (ushort) validation);
        entry.AdvanceField(Keys.NONE);
        Assert.Equal(new X2BootstrapInterrupt(first, false), entry.PendingGraphicsInterrupt);
        entry.AdvanceField(Keys.NONE);
        Assert.Equal(new X2BootstrapInterrupt(second, false), entry.PendingGraphicsInterrupt);
        entry.AdvanceField(Keys.NONE);
        Assert.Null(entry.PendingGraphicsInterrupt);
        entry.AdvanceField(Keys.NONE);
        Assert.Equal(0xA00, entry.Control!.UploadBytes);
        entry.AdvanceField(Keys.START);
        Assert.Equal(new X2BootstrapInterrupt(third, replacesIdle), entry.PendingGraphicsInterrupt);
        Assert.Equal(Keys.START, entry.Control.Pad.Pressed);
    }

    [Theory]
    [InlineData(222, 1218, false)]
    [InlineData(220, 496, true)]
    public void PausingBeforeVectorEntryMatchesContinuousExecutionIncludingTheFinalClear(
        int line, int horizontal, bool discarded)
    {
        (X2GraphicsDecodeDispatcher Slot, X2GraphicsDecodeClock Timing, SnesNtscCpuClock Clock) Create()
        {
            var slot = new X2GraphicsDecodeDispatcher();
            slot.Register(new(0x008000, 21), [0x60, 42, 40, 1, 40, 1]);
            slot.PostDisplaySignal();
            var clock = new SnesNtscCpuClock(line * 1364 + horizontal, horizontal, line);
            var timing = new X2GraphicsDecodeClock(clock, slot);
            timing.Dispatch();
            return (slot, timing, clock);
        }

        var reference = Create();
        while (reference.Slot.Boundary != X2GraphicsDispatchBoundary.BetweenPasses)
            reference.Timing.Advance();

        var split = Create();
        Assert.True(split.Timing.RunToInterrupt());
        Assert.Equal(0, split.Timing.NmiCount);
        Assert.Equal(reference.Timing.LastNmiEntry - 94, split.Clock.MasterCycles);
        Assert.Throws<InvalidOperationException>(() => split.Timing.RunToInterrupt());
        Assert.Throws<InvalidOperationException>(() => split.Timing.Advance());
        split.Timing.ResumeInterrupt();
        Assert.Throws<InvalidOperationException>(() => split.Timing.ResumeInterrupt());
        Assert.False(split.Timing.RunToInterrupt());
        Assert.Equal(reference.Clock.MasterCycles, split.Clock.MasterCycles);
        Assert.Equal(reference.Timing.LastHandler, split.Timing.LastHandler);
        Assert.Equal(reference.Timing.LastNmiEntry, split.Timing.LastNmiEntry);
        Assert.Equal(reference.Slot.State, split.Slot.State);
        Assert.Equal(!discarded, split.Slot.DisplaySignalPending);
    }

    [Fact]
    public void AnExternalClockChangeInvalidatesAnOutstandingInterrupt()
    {
        var entry = Start(new byte[0xB40], new byte[0x510], 0);
        entry.AdvanceField(Keys.START);
        Assert.NotNull(entry.PendingGraphicsInterrupt);
        entry.Clock.AdvanceCpuWork(2);
        Assert.Equal(X2BootstrapStop.ClockChanged, entry.Stop);
        Assert.Null(entry.PendingGraphicsInterrupt);
        Assert.Throws<InvalidOperationException>(() => entry.AdvanceField(Keys.NONE));
        Assert.Equal(1, entry.Control!.NmiCount);
    }

    [Theory]
    [InlineData(1346, 14)] // after $8125 STZ
    [InlineData(1344, 36)] // after $8128 JMP
    public void APostAfterTheLastClearSurvivesToAdmitTheRequester(int horizontal, int stop)
    {
        var (slot, timing, clock) = AtLastClear(horizontal);
        Assert.True(timing.RunToInterrupt());
        Assert.Equal(225, clock.Scanline);
        Assert.Equal(stop, clock.HorizontalMasterCycles);
        Assert.False(slot.DisplaySignalPending);
        timing.ResumeInterrupt();
        Assert.False(timing.RunToInterrupt());
        Assert.True(slot.DisplaySignalPending);
        Assert.Equal(1, timing.NmiCount);
        Assert.Equal(X2GraphicsSlotState.Inactive, slot.State);
        Assert.Throws<InvalidOperationException>(() => timing.WaitAfterRelease());
    }

    [Theory]
    [InlineData(1314, 28, 60)] // NMI pending across JMP, first sampled by REP
    [InlineData(1290, 28, 36)] // LDX
    [InlineData(1270, 24, 22)] // TXS replaces its idle
    [InlineData(1250, 24, 0)]  // SEP
    [InlineData(1220, 26, 22)] // LDA loaded zero
    [InlineData(1200, 28, 0)]  // BEQ was already taken
    public void AnEdgeTooLateForTheJumpSurvivesIntoTheRestart(
        int horizontal, int stop, int residual)
    {
        var (slot, timing, clock) = AtLastClear(horizontal);
        Assert.False(timing.RunToInterrupt());
        Assert.False(slot.DisplaySignalPending);
        Assert.Equal(residual, timing.WaitAfterRelease());
        Assert.Equal(225, clock.Scanline);
        Assert.Equal(stop, clock.HorizontalMasterCycles);
        Assert.Equal(horizontal == 1270, timing.LastNmiReplacedIdle);
        Assert.Equal(0, timing.NmiCount); // The caller now owns vector entry.
    }

    private static (X2GraphicsDecodeDispatcher, X2GraphicsDecodeClock, SnesNtscCpuClock)
        AtLastClear(int horizontal)
    {
        var slot = new X2GraphicsDecodeDispatcher();
        slot.Register(new(0x008000, 1), [0, 42]);
        slot.PostDisplaySignal();
        slot.Dispatch();
        while (slot.Boundary != X2GraphicsDispatchBoundary.ClearSignal)
            slot.Advance();
        var clock = new SnesNtscCpuClock(224 * 1364 + horizontal, horizontal, 224);
        return (slot, new X2GraphicsDecodeClock(clock, slot), clock);
    }

    private static X2BootstrapEntry Start(byte[] first, byte[] second, ushort retained)
    {
        var entry = new X2BootstrapEntry();
        entry.AdvanceReset();
        entry.AdvanceReset();
        entry.SupplyLists(new(0x0F, new(0x1CC180, 0xA00), first, 0xA00),
            new(0x24, new(0x1EBD79, 0x480), second, 0x480), retained);
        return entry;
    }
}
