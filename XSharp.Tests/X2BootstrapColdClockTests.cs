using System.Buffers.Binary;
using XSharp.Engine;
using XSharp.Engine.Parity;
using XSharp.Gameplay.X2;
using Xunit;

namespace XSharp.Tests;

public sealed class X2BootstrapColdClockTests
{
    [Theory]
    [InlineData(0, false)]
    [InlineData(1, true)]
    [InlineData(32, false)]
    public void SyntheticImmediateEchoesSeparateOrdinaryAdmissionsFromInterruptedCalls(
        int mismatchCount, bool holdStart)
    {
        var boot = AtDiagnostic(headerMatches: mismatchCount == 0);
        var clock = new SnesNtscCpuClock(306994, 94, 225);
        byte startPass = boot.PassCount, startNmi = boot.NmiCount;
        var cold = new X2BootstrapColdClock(boot, clock, mismatchCount, settingCommand: 0xF7);
        int admissions = 0, interrupts = 0, echoes = 0, fills = 0, copies = 0;
        List<byte[]> tiles = [];
        List<byte> commands = [];
        List<X2BootstrapService> services = [];
        List<long> interrupted = [];

        for (int limit = 40000; limit > 0 && cold.Boundary != X2BootstrapBoundary.Opening; limit--)
        {
            byte before = boot.PassCount;
            if (cold.Boundary == X2BootstrapBoundary.Port)
            {
                if (services.Count == 0 || services[^1] != boot.Service)
                    services.Add(boot.Service);
                if (cold.PortPoll == X2PortTransferPoll.Data)
                    echoes++;
                cold.AdvancePort(acknowledged: true);
                Assert.Equal(before, boot.PassCount);
            }
            else
            {
                if (cold.FixedFillsPending)
                    fills++;
                if (cold.PalettePending)
                    copies++;
                if (!cold.PendingTiles.IsEmpty)
                    tiles.Add(cold.PendingTiles.ToArray());
                bool? ready = null;
                if (cold.PendingCommand is byte command)
                {
                    commands.Add(command);
                    ready = true;
                }
                long beforeEntry = clock.MasterCycles;
                cold.AdvanceField(holdStart ? Keys.START : Keys.NONE, ready);
                interrupts++;
                if (boot.PassCount != before)
                    admissions++;
                else
                    interrupted.Add(beforeEntry);
            }
        }

        Assert.Equal(X2BootstrapBoundary.Opening, cold.Boundary);
        Assert.Equal(new[] { X2BootstrapService.Transfer00, X2BootstrapService.Transfer01,
            X2BootstrapService.Transfer02, X2BootstrapService.Selector11 }, services);
        Assert.Equal(2803 + 7054 + 24244 + 356, echoes);
        Assert.Equal(3, fills);
        Assert.Equal(holdStart ? 0 : 6, copies);
        Assert.Equal(2, tiles.Count);
        Assert.Equal(new byte[] { 42, 2, 42, 2, 40 }, tiles[0]);
        Assert.Equal(new byte[] { 24, 24, 24 }, tiles[1]);
        Assert.Equal(holdStart ? new byte[] { 0xF0, 0xF7, 0xFE, 0xF0 } :
            new byte[] { 0xF0, 0xF7, 0xFE }, commands);
        Assert.Equal(168 + (mismatchCount == 0 ? 63 : 93) + (holdStart ? 33 : 220), admissions);
        // Under this synthetic immediate-response policy the cold uploads
        // still span 30 display interrupts. No ordinary slot is admitted by them.
        Assert.Equal(30, interrupts - admissions);
        Assert.Equal(30, interrupted.Count);
        // Accepted at H=28, 18 and 26 respectively. The last instruction
        // replaces its implied idle with a slow read of the program counter.
        Assert.Equal(60701784, interrupted[0]);
        Assert.Equal(61059138, interrupted[1]);
        Assert.Equal(71065394, interrupted[^1]);
        if (mismatchCount == 1 && holdStart)
            Assert.Equal(116107042, clock.MasterCycles);
        if (mismatchCount == 32 && !holdStart)
            Assert.Equal(182933976, clock.MasterCycles);
        Assert.Equal((startPass + admissions) & 255, boot.PassCount);
        Assert.Equal((startNmi + interrupts) & 255, boot.NmiCount);
        Assert.True(boot.OpeningReady);
        Assert.True(boot.DisplaySignalPending);
        Assert.Equal(holdStart ? Keys.START : Keys.NONE, boot.Pad.Held);
        Assert.Throws<InvalidOperationException>(() => cold.AdvanceField(Keys.NONE));
        Assert.Throws<InvalidOperationException>(() => cold.AdvancePort(true));
    }

    [Fact]
    public void DiagnosticReturnStillOwnsTheSlotUntilItsFirstYield()
    {
        var boot = AtDiagnostic(false);
        var clock = new SnesNtscCpuClock(224 * 1364 + 1300, 1300, 224);
        byte previous = boot.PassCount;
        var cold = new X2BootstrapColdClock(boot, clock, 1, 0xF7);
        Assert.Equal(225, clock.Scanline);
        Assert.Equal(0, clock.HorizontalMasterCycles);
        Assert.True(boot.DisplaySignalPending);
        Assert.Throws<InvalidOperationException>(() => cold.AdvancePort(true));
        cold.AdvanceField(Keys.START);
        Assert.Equal(previous, boot.PassCount);
        Assert.Equal(Keys.START, boot.Pad.Pressed);
        Assert.Equal(14, boot.Brightness);
        Assert.False(boot.DisplaySignalPending);
        cold.AdvanceField(Keys.START);
        Assert.Equal(previous + 1, boot.PassCount);
        Assert.Equal(Keys.NONE, boot.Pad.Pressed);
    }

    [Fact]
    public void NegativeReadyComparisonsCanHoldTheSamePortAcrossMultipleInterrupts()
    {
        var boot = AtDiagnostic(false);
        var clock = new SnesNtscCpuClock(306994, 94, 225);
        var cold = new X2BootstrapColdClock(boot, clock, 32, 0xF7);
        for (int i = 0; i < 168; i++)
            cold.AdvanceField(Keys.NONE);
        Assert.Equal(X2BootstrapBoundary.Port, cold.Boundary);
        Assert.Throws<InvalidOperationException>(() => cold.AdvanceField(Keys.NONE));
        byte before = boot.PassCount;
        for (int i = 0; i < 2; i++)
        {
            for (int checks = 0; cold.Boundary == X2BootstrapBoundary.Port && checks < 2000; checks++)
            {
                Assert.Equal(X2PortTransferPoll.Ready, cold.PortPoll);
                cold.AdvancePort(false);
            }
            Assert.Equal(X2BootstrapBoundary.Field, cold.Boundary);
            Assert.Null(cold.PortPoll);
            cold.AdvanceField(i == 0 ? Keys.START : Keys.SHOT);
            Assert.Equal(before, boot.PassCount);
            Assert.Equal(X2BootstrapService.Transfer00, boot.Service);
            Assert.Equal(0, boot.ColdMarker);
            Assert.Equal(X2PortTransferPoll.Ready, cold.PortPoll);
        }
        Assert.Equal(Keys.SHOT, boot.Pad.Pressed);
        Assert.Equal(Keys.START, boot.Pad.Previous);
        cold.AdvancePort(true);
        Assert.Equal(X2PortTransferPoll.Header, cold.PortPoll);
    }

    [Fact]
    public void CommandReadinessIsAnExplicitInputAndARetryPreservesThePendingCommand()
    {
        var boot = AtDiagnostic(false);
        var clock = new SnesNtscCpuClock(306994, 94, 225);
        var cold = new X2BootstrapColdClock(boot, clock, 1, 0xF7);
        for (int remaining = 40000; cold.PendingCommand == null && remaining > 0; remaining--)
        {
            if (cold.Boundary == X2BootstrapBoundary.Port)
                cold.AdvancePort(true);
            else
                cold.AdvanceField(Keys.NONE);
        }
        Assert.Equal((byte) 0xF0, cold.PendingCommand);
        long before = clock.MasterCycles;
        Assert.Throws<InvalidOperationException>(() => cold.AdvanceField(Keys.NONE));
        Assert.Equal(before, clock.MasterCycles);
        cold.AdvanceField(Keys.NONE, commandReady: false);
        Assert.Equal((byte) 0xF0, cold.PendingCommand);
        cold.AdvanceField(Keys.NONE, commandReady: true);
        Assert.Null(cold.PendingCommand);
    }

    [Fact]
    public void ColdEntryRequiresAConsistentHostHeaderDecisionAndARealDiagnosticReturn()
    {
        var clock = new SnesNtscCpuClock(306994, 94, 225);
        Assert.Throws<InvalidOperationException>(() =>
            new X2BootstrapColdClock(new X2BootstrapControl(true), clock, 0, 0));
        var boot = AtDiagnostic(false);
        Assert.Throws<ArgumentOutOfRangeException>(() => new X2BootstrapColdClock(boot, clock, 33, 0));
        Assert.Throws<ArgumentException>(() => new X2BootstrapColdClock(boot, clock, 0, 0));
        boot.ColdMarker = 1;
        Assert.Throws<InvalidOperationException>(() => new X2BootstrapColdClock(boot, clock, 1, 0));
        Assert.Equal(306994, clock.MasterCycles);
    }

    [SourceRomFact]
    public void TileSizesPageCrossingsAndTheTerminalSelectorComeFromTheSuppliedImage()
    {
        byte[] image = BootstrapGraphicsSource.ReadImage();
        ReadOnlySpan<byte> bank = image.AsSpan(6 * 0x8000, 0x8000);
        CheckTiles(bank, 6, [21, 1, 21, 1, 20], 65);
        CheckTiles(bank, 5, [12, 12, 12], 0);
        byte index = bank[0x77 + 0x11];
        Assert.Equal(0x24, index);
        Assert.Equal(0x11, bank[0x87 + index]);
        Assert.Equal(0xFF, bank[0x88 + index]);
    }

    private static void CheckTiles(ReadOnlySpan<byte> bank, int selector, ReadOnlySpan<byte> counts, int pageCrossings)
    {
        int first = BinaryPrimitives.ReadUInt16LittleEndian(bank[(0xC6F + selector * 2)..]) - 0x8000;
        int cursor = first;
        foreach (byte count in counts)
        {
            Assert.Equal(count, bank[cursor]);
            cursor += 4 + count;
        }
        Assert.Equal(0, bank[cursor]);
        Assert.Equal(pageCrossings, System.Math.Max((first & 255) + (cursor - first) + 1 - 256, 0));
    }

    private sealed class SourceRomFactAttribute : FactAttribute
    {
        public SourceRomFactAttribute()
        {
            if (!BootstrapGraphicsSource.Available)
                Skip = "Set XSHARP_TEST_ROM_X2 to the X2 USA image.";
        }
    }

    private static X2BootstrapControl AtDiagnostic(bool headerMatches)
    {
        var boot = new X2BootstrapControl(headerMatches);
        for (int i = 0; i < 15; i++)
        {
            boot.PostNmi(Keys.NONE);
            Assert.True(boot.TryRunPass());
            if (boot.GraphicsResource is byte resource)
                boot.CompleteGraphics(resource);
        }
        Assert.Equal(X2BootstrapService.Diagnostic, boot.Service);
        return boot;
    }
}
