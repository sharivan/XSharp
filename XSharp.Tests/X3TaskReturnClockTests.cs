using XSharp.Engine.Parity;
using Xunit;

namespace XSharp.Tests;

public sealed class X3TaskReturnClockTests
{
    private const int VBlank = 225 * 1364;

    private static SnesNtscCpuClock Start(int line, int horizontal) =>
        new(line * 1364 + horizontal, horizontal, line);

    private static byte[] Task()
    {
        var memory = new byte[8192];
        memory[0x30] = 3;
        memory[0x36] = 0x3F;
        memory[0x37] = 1;
        memory[0xC3] = 0xB1;
        memory[0x9CE] = memory[0x9CF] = 0xFF;
        memory[0x9FF] = 0x90;
        Convert.FromHexString("EF8D0324345CDD005C9C8B99").CopyTo(memory, 0x132);
        return memory;
    }

    [Theory]
    [InlineData(224, 1192, 0x038DF0, 0x134, 14)]
    [InlineData(224, 1190, 0x04DA7E, 0x131, 74)]
    [InlineData(224, 1130, 0x04DA7E, 0x131, 14)]
    [InlineData(224, 1128, 0x04DA81, 0x131, 44)]
    [InlineData(224, 10, 0x00817F, 0x138, 48)]
    [InlineData(225, 0, 0x038DF0, 0x134, 186)]
    public void FinalPollRestoresNmiBeforeRtlAndKeepsTheActualReturnAddress(
        int line, int horizontal, int resume, int stack, int accepted)
    {
        var memory = Task();
        var original = memory.ToArray();
        var clock = Start(line, horizontal);
        var result = X3TaskReturnClock.FromFinalCommandPoll(clock, memory);
        var nmi = Assert.IsType<X3TaskInterrupt>(result.Interrupt);
        Assert.Equal((resume, stack, (long)VBlank + accepted), (nmi.ResumePc, nmi.StackPointer, nmi.AcceptedAt));
        Assert.NotNull(nmi.BlockedHandler);
        Assert.False(nmi.ReplacedIdle);
        Assert.False(result.AwaitingSample);
        Assert.Equal((2674, 0x8131, 0x60), (result.CpuMasterCycles, result.NextPc, result.DescriptorOffset));
        Assert.Equal(original, memory);
    }

    // $998C through the TSC, STA, SEP and BRA take 278, 316, 338 and 360
    // clocks. The poll sees the edge at H6 before each final instruction cycle.
    [Theory]
    [InlineData(1098, 0x817D, 14, true)]
    [InlineData(1096, 0x817F, 48, false)]
    [InlineData(1062, 0x817F, 14, false)]
    [InlineData(1060, 0x8181, 34, false)]
    [InlineData(1038, 0x8181, 12, false)]
    [InlineData(1036, 0x811B, 32, false)]
    [InlineData(1014, 0x811C, 26, true)]
    public void DispatchCanBeInterruptedOnEitherSideOfTheSavedStackWrite(
        int horizontal, int resume, int accepted, bool idle)
    {
        var result = X3TaskReturnClock.FromYield(Start(224, horizontal), Task(), 0x13D);
        var nmi = Assert.IsType<X3TaskInterrupt>(result.Interrupt);
        Assert.Equal((resume, 0x138, (long)VBlank + accepted, idle),
            (nmi.ResumePc, nmi.StackPointer, nmi.AcceptedAt, nmi.ReplacedIdle));
        Assert.NotNull(nmi.BlockedHandler);
        Assert.Equal(1628, result.CpuMasterCycles);
        Assert.True(result.PostCleared);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(2)]
    [InlineData(4)]
    [InlineData(6)]
    public void TheFirstYieldInstructionCanBeginAtTheUnsampledVBlankEdge(int horizontal)
    {
        var result = X3TaskReturnClock.FromYield(Start(225, horizontal), Task(), 0x13D);
        var nmi = Assert.IsType<X3TaskInterrupt>(result.Interrupt);
        Assert.Equal((0x8162, 0x13B, (long)VBlank + horizontal + 46),
            (nmi.ResumePc, nmi.StackPointer, nmi.AcceptedAt));
        Assert.NotNull(nmi.BlockedHandler);
        Assert.True(result.PostCleared);
    }

    [Theory]
    [InlineData(1104, 0x812E, 12, true)]
    [InlineData(1102, 0x8131, 42, false)]
    [InlineData(1074, 0x8131, 14, false)]
    public void TheFinalStoreClearsThePostBeforeAnInterruptTakenOnThatInstruction(
        int horizontal, int resume, int accepted, bool blocked)
    {
        var clock = Start(223, horizontal);
        var result = X3TaskReturnClock.FromYield(clock, Task(), 0x13D);
        var nmi = Assert.IsType<X3TaskInterrupt>(result.Interrupt);
        Assert.Equal((resume, (long)VBlank + accepted, blocked), (nmi.ResumePc, nmi.AcceptedAt, nmi.BlockedHandler.HasValue));
        Assert.True(result.PostCleared);
        Assert.False(result.AwaitingSample);
        if (!blocked) Assert.Equal(nmi.AcceptedAt, clock.MasterCycles); // Normal DMA needs separate planning.
    }

    [Theory]
    [InlineData(1072, true)]
    [InlineData(1060, true)]
    [InlineData(1058, false)]
    public void AnEdgeOnTheLastCycleIsLeftForTheNextInstruction(int horizontal, bool awaiting)
    {
        var clock = Start(223, horizontal);
        long start = clock.MasterCycles;
        var result = X3TaskReturnClock.FromYield(clock, Task(), 0x13D);
        Assert.Null(result.Interrupt);
        Assert.Equal(awaiting, result.AwaitingSample);
        Assert.True(result.PostCleared);
        Assert.Equal(start + 1628 + 40, clock.MasterCycles);
    }

    [Theory]
    [InlineData(0, 0, 45, 5514)]
    [InlineData(2, 0, 46, 5494)]
    [InlineData(0, 1, 45, 5218)]
    public void TheBlockedHandlerStillPollsPadsAndAdvancesTheVideoCounter(
        byte display, byte inhibit, int retries, int handlerCycles)
    {
        var memory = Task();
        memory[0x9D1] = display;
        memory[0x1F63] = inhibit;
        memory[0xA9] = 0x40;
        memory[0xAB] = 0x20;
        memory[0xAD] = 0x10;
        memory[0xAF] = 0x80;
        var clock = Start(224, 1192);
        long start = clock.MasterCycles;
        var result = X3TaskReturnClock.FromFinalCommandPoll(clock, memory, 0x4100, 0x4001);
        var handler = Assert.IsType<X3BlockedNmi>(result.Interrupt?.BlockedHandler);
        Assert.Equal((retries, handlerCycles, (byte)0), (handler.BusyReads, handler.CpuMasterCycles, handler.VideoCounter));
        Assert.Equal(inhibit == 0 ? new X3Pad(0x4100, 0x4000, 0x0100) : new X3Pad(0x4000, 0x2000, 0x1000), handler.First);
        Assert.Equal(new X3Pad(0, 0x8000, 0), handler.Second); // Invalid low nibble discards the full word.
        long elapsed = clock.MasterCycles - start;
        Assert.Equal(result.CpuMasterCycles + handlerCycles + 6 * 40L, elapsed);
    }

    [Theory]
    [InlineData(0, 1, 1628, 0x60, 0x8131)]
    [InlineData(1, 1, 556, 0x10, 0x813C)]
    [InlineData(2, 1, 648, 0x10, 0x814B)]
    [InlineData(2, 0, 1682, 0x60, 0x8131)]
    [InlineData(2, 2, 1682, 0x60, 0x8131)]
    [InlineData(3, 1, 1628, 0x60, 0x8131)]
    public void ScanStopsAtInterveningWorkOrAtTheAcknowledgement(
        byte status, byte count, int intrinsic, int offset, int pc)
    {
        var memory = Task();
        memory[0x40] = status;
        memory[0x41] = count;
        memory[0x90] = 1; // Read only after the acknowledgement.
        var clock = Start(200, 0);
        long start = clock.MasterCycles;
        var result = X3TaskReturnClock.FromYield(clock, memory, 0x13D);
        Assert.Null(result.Interrupt);
        Assert.Equal((intrinsic, offset, pc), (result.CpuMasterCycles, result.DescriptorOffset, result.NextPc));
        Assert.Equal(pc == 0x8131, result.PostCleared);
        Assert.Equal(count, memory[0x41]);
        Assert.Equal(start + intrinsic + 40, clock.MasterCycles);
    }

    [Fact]
    public void AllEvenPhasesDistinguishMaskedReturnSavedStackAndPostClear()
    {
        var memory = Task();
        for (int h = 0; h < 1364; h += 2)
        {
            var command = X3TaskReturnClock.FromFinalCommandPoll(Start(224, h), memory);
            Assert.Equal(h >= 1192, command.Interrupt?.ResumePc == 0x038DF0);
            Assert.NotNull(command.Interrupt?.BlockedHandler);
            var saved = X3TaskReturnClock.FromYield(Start(224, h), memory, 0x13D);
            Assert.Equal(h is >= 1062 and <= 1096, saved.Interrupt?.ResumePc == 0x817F);
            Assert.NotNull(saved.Interrupt?.BlockedHandler);
            var scan = X3TaskReturnClock.FromYield(Start(223, h), memory, 0x13D);
            Assert.Equal(h >= 1104, scan.Interrupt?.BlockedHandler.HasValue == true);
            Assert.Equal(h is >= 1074 and <= 1102, scan.Interrupt?.ResumePc == 0x8131);
            Assert.Equal(h is >= 1060 and <= 1072, scan.AwaitingSample);
        }
    }

    [Fact]
    public void TheUninterruptedPathIgnoresTransferCountsAndStaleStackWordsAfterYield()
    {
        var memory = Task();
        var clock = Start(200, 0);
        long start = clock.MasterCycles;
        var command = X3TaskReturnClock.FromFinalCommandPoll(clock, memory);
        Assert.Equal(start + 2674 + 2 * 40, clock.MasterCycles);
        Assert.Null(command.Interrupt);
        Assert.True(command.PostCleared);
        memory[0xA6] = 0x88;
        memory[0xA7] = 2;
        memory[0xE8] = 19;
        Assert.Equal(command, X3TaskReturnClock.FromFinalCommandPoll(Start(200, 0), memory));
        var normal = X3TaskReturnClock.FromYield(Start(224, 1062), memory, 0x13D);
        memory.AsSpan(0x132, 12).Clear();
        Assert.Equal(normal, X3TaskReturnClock.FromYield(Start(224, 1062), memory, 0x13D));
    }

    [Fact]
    public void ADirectEntryWithoutTheOuterCallSavesADifferentStackPointer()
    {
        var memory = Task();
        memory[0x34] = 0x38;
        memory[0x35] = 1;
        var result = X3TaskReturnClock.FromYield(Start(224, 1062), memory, 0x13F);
        var nmi = Assert.IsType<X3TaskInterrupt>(result.Interrupt);
        Assert.Equal((0x817F, 0x13A), (nmi.ResumePc, nmi.StackPointer));
    }

    [Fact]
    public void RejectUnknownWorkBeforeAdvancingTheClock()
    {
        var clock = Start(224, 0);
        foreach (int offset in new[] { 0x30, 0x36, 0x37, 0xA0, 0xC3, 0xC4, 0x9CE, 0x9D0, 0x9D1, 0x9D5,
                                      0x132, 0x134, 0x135, 0x136, 0x137, 0x13D, 0x9FF, 0x1F36, 0x1F69, 0x1F6A, 0x1F6C })
        {
            var memory = Task();
            memory[offset] = (byte)(memory[offset] == 0 ? 1 : 0);
            Assert.Throws<NotSupportedException>(() => X3TaskReturnClock.FromFinalCommandPoll(clock, memory));
        }
        Assert.Throws<ArgumentException>(() => X3TaskReturnClock.FromYield(clock, new byte[8191], 0x13D));
        Assert.Throws<ArgumentException>(() => X3TaskReturnClock.FromYield(Start(224, 11), Task(), 0x13D));
        Assert.Throws<ArgumentException>(() => X3TaskReturnClock.FromYield(Start(225, 12), Task(), 0x13D));
        Assert.Throws<ArgumentOutOfRangeException>(() => X3TaskReturnClock.FromYield(clock, Task(), 0x112));
        Assert.Throws<ArgumentOutOfRangeException>(() => X3TaskReturnClock.FromYield(clock, Task(), 0x140));
        Assert.Equal(224L * 1364, clock.MasterCycles);
    }
}
