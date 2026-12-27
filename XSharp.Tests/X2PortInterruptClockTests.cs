using XSharp.Engine;
using XSharp.Engine.Parity;
using XSharp.Gameplay.X2;
using Xunit;

namespace XSharp.Tests;

public sealed class X2PortInterruptClockTests
{
    [Theory]
    [InlineData(838, 12, 312666)] // high operand samples the pending NMI
    [InlineData(836, 32, 312598)] // one tick later, sampled during SEP
    public void AReadinessWordCannotBeInterruptedBetweenItsOperands(int start, int stop, long resubmission)
    {
        var clock = Start(224, start);
        var upload = new X2PortInterruptClock(clock, new(0, 0x8000, [3]));
        var ready = upload.Comparison;
        Assert.Equal(X2PortTransferPoll.Ready, ready.Poll);
        Assert.Equal(ready.SampleAt + 6, ready.HighSampleAt);
        upload.Advance(false);
        Assert.True(upload.AwaitingNmi);
        Assert.Equal(225, clock.Scanline);
        Assert.Equal(stop, clock.HorizontalMasterCycles);
        Assert.Throws<InvalidOperationException>(() => { _ = upload.Comparison; });
        Assert.Throws<InvalidOperationException>(() => upload.Advance(true));
        upload.ResumeInterrupt();
        Assert.Throws<InvalidOperationException>(() => upload.ResumeInterrupt());
        Assert.Equal(1, upload.Comparison.Retries);
        Assert.Equal(resubmission, upload.Comparison.Writes.Port0);
        Assert.Equal(72L, upload.Comparison.SampleAt - upload.Comparison.Writes.Port0!.Value);
    }

    [Fact]
    public void TheWholeDataStoreRetiresBeforeBusyServiceAndThePrefetchResumesAfterIt()
    {
        // $837B entry, first readiness word and first header cost 502 + 782.
        // The first word store ends 268 clocks later, including REP.
        var clock = Start(223, 1148);
        var upload = new X2PortInterruptClock(clock, new(0, 0x8000, [3]));
        upload.Advance(true);
        Assert.Equal(X2PortTransferPoll.Header, upload.Comparison.Poll);
        upload.Advance(true);
        Assert.True(upload.AwaitingNmi);
        Assert.Equal(225, clock.Scanline);
        Assert.Equal(12, clock.HorizontalMasterCycles);
        long before = clock.MasterCycles;
        upload.ResumeInterrupt();
        var first = upload.Comparison;
        Assert.Equal(X2PortTransferPoll.Data, first.Poll);
        Assert.Equal(0, first.ByteIndex);
        Assert.Equal(before - 6, first.Writes.Port0);
        Assert.Equal(before, first.Writes.Port1);
        Assert.Equal(312776, first.SampleAt);
        upload.Advance(false);
        var retry = upload.Comparison;
        Assert.Equal(first.Writes, retry.Writes);
        Assert.Equal(first.ByteIndex, retry.ByteIndex);
        Assert.Equal(1, retry.Retries);
    }

    [Fact]
    public void AHeaderCanStraddleServiceAndWrapTheSourceBetweenItsFirstTwoStores()
    {
        var clock = Start(224, 282);
        var upload = new X2PortInterruptClock(clock, new(0, 0xFFFC, [1]));
        upload.Advance(true);
        Assert.True(upload.AwaitingNmi);
        Assert.Equal(225, clock.Scanline);
        Assert.Equal(14, clock.HorizontalMasterCycles); // $842C INY discards its idle.
        long before = clock.MasterCycles;
        upload.ResumeInterrupt();
        var check = upload.Comparison;
        Assert.Equal(before - 16, check.Writes.Port3);
        Assert.Equal(new X2PortWrites(312856, 312782, 312698, 306898), check.Writes);
        Assert.Equal(0xCC, check.Token.GetValueOrDefault());
        Assert.Equal(26L, check.SampleAt - check.Writes.Port0!.Value);
    }

    [Fact]
    public void AnInterruptTooLateForTheFinalRtsReachesTheFirstCallerInstruction()
    {
        var clock = Start(223, 1228);
        var upload = new X2PortInterruptClock(clock, new(0, 0x8000, []));
        upload.Advance(true);
        Assert.Equal(0, upload.Comparison.BlockLength);
        upload.Advance(true);
        Assert.True(upload.AwaitingNmi);
        Assert.Equal(225, clock.Scanline);
        Assert.Equal(22, clock.HorizontalMasterCycles);
        upload.ResumeInterrupt();
        Assert.Equal(X2PortTransferPoll.Completed, upload.Boundary);
        Assert.Equal(16, upload.CallerWork);
        Assert.Equal(312512, clock.MasterCycles);
        Assert.Throws<InvalidOperationException>(() => upload.Advance(false));
    }

    [Theory]
    [InlineData(1164, 14, 0, X2BootstrapService.Transfer00)] // after LDA #1
    [InlineData(1124, 14, 1, X2BootstrapService.Transfer00)] // after STA $7EFFFF
    [InlineData(1062, 14, 1, X2BootstrapService.Transfer01)] // after JSR
    [InlineData(1052, 28, 1, X2BootstrapService.Transfer01)] // after the next STY
    public void TheColdMarkerAndTheNextUploadAreDistinctBusEvents(
        int horizontal, int stop, byte marker, X2BootstrapService service)
    {
        var boot = new X2BootstrapControl(headerMatches: false);
        for (int i = 0; i < 240 && boot.Service != X2BootstrapService.Transfer00; i++)
        {
            boot.PostNmi(Keys.NONE);
            Assert.True(boot.TryRunPass());
            if (boot.GraphicsResource is byte resource)
                boot.CompleteGraphics(resource);
            if (boot.Service == X2BootstrapService.Diagnostic)
                boot.CompleteService(boot.Service);
        }
        Assert.Equal(X2BootstrapService.Transfer00, boot.Service);
        byte pass = boot.PassCount;
        var clock = Start(223, horizontal);
        // Synthetic zero-length directory isolates the terminal return.
        var upload = new X2PortInterruptClock(clock, new(0, 0x8000, []), boot);
        upload.Advance(true);
        upload.Advance(true);
        Assert.True(upload.AwaitingNmi);
        Assert.Equal(225, clock.Scanline);
        Assert.Equal(stop, clock.HorizontalMasterCycles);
        Assert.Equal(marker, boot.ColdMarker);
        Assert.Equal(service, boot.Service);
        upload.ResumeInterrupt();
        Assert.Equal(1, boot.ColdMarker);
        Assert.Equal(X2BootstrapService.Transfer01, boot.Service);
        Assert.Equal(X2PortTransferPoll.Shadow, upload.Comparison.Poll);
        Assert.Equal(1, upload.Comparison.Selector);
        Assert.Equal(pass, boot.PassCount);
    }

    [Theory]
    [InlineData(0, 0xFFFB)]
    [InlineData(1, 0xFFFD)]
    [InlineData(0x11, 0xFFF8)]
    public void EveryComparisonAndStrobeMatchesTheUninterruptedOwnerAwayFromAnEdge(
        byte selector, ushort origin)
    {
        var direct = new X2PortTransferWork(selector, origin, [253, 4]);
        var expected = Start(10, 520);
        var actual = Start(10, 520);
        var upload = new X2PortInterruptClock(actual, new(selector, origin, [253, 4]));
        int work = direct.EntryMasterCycles;
        Assert.True(direct.RunUntilVBlank(expected, ref work));
        while (direct.Boundary != X2PortTransferPoll.Completed)
        {
            Assert.False(upload.AwaitingNmi);
            Assert.Equal(direct.CompareAt(expected), upload.Comparison);
            bool match = upload.Comparison.Retries > 0;
            work = direct.Advance(match);
            Assert.True(direct.RunUntilVBlank(expected, ref work));
            upload.Advance(match);
        }
        Assert.Equal(X2PortTransferPoll.Completed, upload.Boundary);
        Assert.Equal(0, upload.CallerWork);
        Assert.Equal(expected.MasterCycles, actual.MasterCycles);
    }

    private static SnesNtscCpuClock Start(int line, int horizontal) =>
        new(line * 1364 + horizontal, horizontal, line);
}
