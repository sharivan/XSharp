using XSharp.Engine;
using XSharp.Gameplay.X2;
using Xunit;

namespace XSharp.Tests;

public sealed class X2BootstrapEntryTests
{
    [Fact]
    public void PowerOnDerivesTheFirstPollAndStopsForTheActualListsWithoutConsumingAControllerSample()
    {
        var entry = new X2BootstrapEntry();
        Assert.Equal(X2BootstrapStop.ResetDisplay, entry.Stop);
        Assert.Null(entry.FirstPollPhase);
        Assert.Throws<InvalidOperationException>(() => entry.AdvanceField(Keys.START));
        Assert.Equal(0, entry.Clock.MasterCycles);
        entry.AdvanceReset();
        Assert.Equal(0x1466, entry.FirstClearedAddress);
        Assert.Null(entry.Control);
        Assert.Null(entry.FirstPollPhase);
        Assert.Equal(225 * 1364, entry.Clock.MasterCycles);
        entry.AdvanceReset();
        var boot = Assert.IsType<X2BootstrapControl>(entry.Control);
        Assert.Equal(X2BootstrapStop.StartupLists, entry.Stop);
        Assert.Equal(34, entry.FirstPollPhase);
        Assert.Equal(487 * 1364, entry.Clock.MasterCycles);
        Assert.False(boot.HeaderKnown);
        Assert.Throws<InvalidOperationException>(() => boot.HeaderMatches);
        Assert.Equal(default(X2OpeningPad), boot.Pad);
        Assert.Throws<InvalidOperationException>(() => entry.AdvanceReset());
        Assert.Throws<InvalidOperationException>(() => entry.AdvanceField(Keys.START));
        Assert.Throws<ArgumentException>(() =>
            entry.SupplyLists(First with { Source = new(0x1C8100, 0xA00) }, Second, 0));
        Assert.Equal(0, boot.NmiCount);
        Assert.Equal(487 * 1364, entry.Clock.MasterCycles);

        List<byte> requests = [];
        entry.SupplyLists(selector =>
        {
            requests.Add(selector);
            return selector == 0x20 ? First : Second;
        }, 0);
        Assert.Equal(new byte[] { 0x20, 0x2C }, requests);
        Assert.Equal(X2BootstrapStop.Field, entry.Stop);
        Assert.Throws<InvalidOperationException>(() => entry.AdvanceField(Keys.START, true));
        entry.AdvanceField(Keys.START);
        Assert.Equal(664382L, entry.FirstNmiEntry);
        Assert.Equal(Keys.START, boot.Pad.Pressed);
        Assert.Equal(1, boot.NmiCount);
        Assert.Equal(1, boot.PassCount);
    }

    [Fact]
    public void FirstRequestRunsThePowerOnPollBeforeAnyListBodyOrRetainedWordIsAvailable()
    {
        var entry = new X2BootstrapEntry();
        Assert.Throws<InvalidOperationException>(() => entry.BeginLists(Keys.START));
        entry.AdvanceReset();
        entry.AdvanceReset();
        Assert.Null(entry.PendingList);
        Assert.Throws<InvalidOperationException>(() => entry.SupplyList(First, 0));

        entry.BeginLists(Keys.START | Keys.RIGHT);
        var boot = Assert.IsType<X2BootstrapControl>(entry.Control);
        Assert.Equal(664382L, entry.FirstNmiEntry);
        // First RTI at 676562, then 388 admission, 2766 request and two refresh stalls.
        Assert.Equal(679796, entry.Clock.MasterCycles);
        Assert.Equal((236, 524), (entry.Clock.Scanline, entry.Clock.HorizontalMasterCycles));
        Assert.Equal(X2BootstrapStop.ListRequest, entry.Stop);
        Assert.Equal((byte) 0x20, entry.PendingList);
        Assert.Null(entry.PendingGraphicsInterrupt);
        Assert.Equal(1, boot.NmiCount);
        Assert.Equal(1, boot.PassCount);
        Assert.Equal(new X2OpeningPad(Keys.START | Keys.RIGHT, Keys.NONE, Keys.START | Keys.RIGHT), boot.Pad);
        Assert.Equal(2, boot.SlotState);
        Assert.True(boot.GraphicsRunning);
        Assert.Equal(First.Resource, boot.GraphicsResource);
        Assert.Equal(First.Source, boot.GraphicsSource);
        Assert.Equal(0, boot.UploadBytes);
        Assert.False(boot.HeaderKnown);

        Assert.Throws<InvalidOperationException>(() => entry.BeginLists(Keys.NONE));
        Assert.Throws<InvalidOperationException>(() => entry.AdvanceField(Keys.NONE));
        Assert.Throws<InvalidOperationException>(() => entry.SupplyLists(First, Second, 0));
        Assert.Throws<ArgumentException>(() => entry.SupplyList(Second, 0));
        Assert.Throws<ArgumentException>(() => entry.SupplyList(First with { Compressed = default }, 0));
        Assert.Throws<ArgumentException>(() => entry.SupplyList(First with { UploadBytes = 1 }, 0));
        Assert.Equal((byte) 0x20, entry.PendingList);
        Assert.Equal(679796, entry.Clock.MasterCycles);
        Assert.Equal(1, boot.NmiCount);
        entry.Clock.AdvanceCpuWork(2);
        Assert.Equal(X2BootstrapStop.ClockChanged, entry.Stop);
        Assert.Null(entry.PendingList);
        Assert.Throws<InvalidOperationException>(() => entry.SupplyList(First, 0));
    }

    [Fact]
    public void SupplyingEachRequestedListResumesItsCurrentFieldAndPreservesEveryInterrupt()
    {
        var eager = new X2BootstrapEntry();
        var deferred = new X2BootstrapEntry();
        foreach (var entry in new[] { eager, deferred })
        {
            entry.AdvanceReset();
            entry.AdvanceReset();
        }
        const ushort retained = 0xA00;
        eager.SupplyLists(First, Second, retained);
        List<byte> selectors = [];
        for (int n = 0; n < 32 && eager.Stop == X2BootstrapStop.Field; n++)
        {
            Keys sample = (n & 1) == 0 ? Keys.START : Keys.JUMP;
            eager.AdvanceField(sample);
            if (deferred.Stop == X2BootstrapStop.StartupLists)
                deferred.BeginLists(sample);
            else
                deferred.AdvanceField(sample);

            if (deferred.PendingList is byte selector)
            {
                selectors.Add(selector);
                Assert.Equal(X2BootstrapStop.ListRequest, deferred.Stop);
                if (selector == 0x2C)
                {
                    long before = deferred.Clock.MasterCycles;
                    Assert.Throws<ArgumentException>(() => deferred.SupplyList(Second, 0));
                    Assert.Equal(before, deferred.Clock.MasterCycles);
                    Assert.Equal(selector, deferred.PendingList);
                }
                deferred.SupplyList(selector == 0x20 ? First : Second, retained);
                Assert.Null(deferred.PendingList);
                Assert.Throws<InvalidOperationException>(() => deferred.SupplyList(First, retained));
            }
            Assert.Equal(eager.Stop, deferred.Stop);
            Assert.Equal(eager.Clock.MasterCycles, deferred.Clock.MasterCycles);
            Assert.Equal(eager.PendingGraphicsInterrupt, deferred.PendingGraphicsInterrupt);
            Assert.Equal(eager.Control!.Pad, deferred.Control!.Pad);
            Assert.Equal(eager.Control.NmiCount, deferred.Control.NmiCount);
            Assert.Equal(eager.Control.PassCount, deferred.Control.PassCount);
            Assert.Equal(eager.Control.GraphicsResource, deferred.Control.GraphicsResource);
            Assert.Equal(eager.Control.UploadBytes, deferred.Control.UploadBytes);
        }
        Assert.Equal(new byte[] { 0x20, 0x2C }, selectors);
        Assert.Equal(X2BootstrapStop.Diagnostic, deferred.Stop);
        Assert.Equal(7109902, deferred.Clock.MasterCycles); // Literal-only test streams.
    }

    [Fact]
    public void ShortDiagnosticHoldsThePhysicalLatchAcrossAllMaskedRamWork()
    {
        var entry = Diagnostic(Keys.JUMP); // Port one B cannot select the detailed route.
        var boot = entry.Control!;
        long start = entry.Clock.MasterCycles;
        entry.BeginDiagnosticReadback(secondPadBHeld: false);
        var diagnostic = Assert.IsType<X2BootstrapDiagnosticClock>(entry.DiagnosticClock);
        Assert.Equal(start + 3520 + 2 * 40, entry.Clock.MasterCycles);
        Assert.Equal(X2BootstrapStop.Field, entry.Stop);
        Assert.Equal(19, boot.NmiCount);
        Assert.Equal(0, diagnostic.SecondaryOffset);
        Assert.Equal(2, boot.SlotState);
        Assert.False(boot.DisplaySignalPending);
        Assert.Throws<InvalidOperationException>(() => entry.BeginDiagnosticReadback(false));
        Assert.Throws<InvalidOperationException>(() => entry.AdvanceMaskedDisplay());
        Assert.Throws<InvalidOperationException>(() => entry.ResumeDiagnostic());

        Assert.Equal(Keys.JUMP, boot.Pad.Held);
        entry.AdvanceField(Keys.NONE);
        Assert.Equal((2, 0), ((int) diagnostic.SecondaryOffset, (int) diagnostic.Check));
        Assert.Equal(7472910, entry.Clock.MasterCycles);
        entry.AdvanceField(Keys.RIGHT);
        Assert.Equal((4, 1), ((int) diagnostic.SecondaryOffset, (int) diagnostic.Check));
        Assert.Equal(7916548, entry.Clock.MasterCycles);
        entry.AdvanceField(Keys.START);
        Assert.Equal(X2BootstrapStop.MaskedDisplay, entry.Stop);
        Assert.Equal((4, 2), ((int) diagnostic.SecondaryOffset, (int) diagnostic.Check));
        Assert.Equal(12660980, diagnostic.RemainingRamCycles);
        Assert.Equal(8526320, entry.Clock.MasterCycles);
        Assert.Equal(new X2OpeningPad(Keys.START, Keys.RIGHT, Keys.START), boot.Pad);
        var pad = boot.Pad;

        int masked = 0;
        while (entry.Stop == X2BootstrapStop.MaskedDisplay && masked < 40)
        {
            Assert.True(boot.DisplaySignalPending);
            Assert.Equal(3, boot.SlotState);
            Assert.Equal(X2BootstrapService.Diagnostic, boot.Service);
            Assert.Equal((225, 0), (entry.Clock.Scanline, entry.Clock.HorizontalMasterCycles));
            long clock = entry.Clock.MasterCycles;
            Assert.Throws<InvalidOperationException>(() => entry.AdvanceField(Keys.JUMP));
            Assert.Throws<InvalidOperationException>(() => entry.ResumeDiagnostic());
            Assert.Equal(clock, entry.Clock.MasterCycles);
            entry.AdvanceMaskedDisplay();
            masked++;
            Assert.Equal(22, boot.PassCount);
            Assert.Equal(22, boot.NmiCount);
            Assert.Equal(pad, boot.Pad);
        }

        Assert.Equal(37, masked);
        Assert.Equal(21572356, entry.Clock.MasterCycles);
        Assert.Equal(0, diagnostic.RemainingRamCycles);
        Assert.Equal(6, diagnostic.SecondaryOffset);
        Assert.Equal(X2BootstrapStop.Field, entry.Stop);
        Assert.False(boot.DisplaySignalPending);
        Assert.Equal(2, boot.SlotState);
        Assert.Throws<InvalidOperationException>(() => entry.AdvanceMaskedDisplay());
        entry.AdvanceField(Keys.START | Keys.RIGHT);
        Assert.Equal(23, boot.PassCount);
        Assert.Equal(23, boot.NmiCount);
        Assert.Equal(new X2OpeningPad(Keys.START | Keys.RIGHT, Keys.START, Keys.RIGHT), boot.Pad);
        Assert.Equal(21762558, entry.Clock.MasterCycles);
        Assert.Equal(X2BootstrapStop.DiagnosticCommand, entry.Stop);
        Assert.Equal(6, diagnostic.Check);
        Assert.Equal(6, diagnostic.SecondaryOffset);
        Assert.Equal((byte) 0x5C, diagnostic.PendingCommand);
        Assert.True(boot.DisplaySignalPending);
        Assert.Throws<InvalidOperationException>(() => entry.AdvanceField(Keys.NONE));
        Assert.Throws<InvalidOperationException>(() => entry.BeginDiagnosticReadback(false));
        Assert.Throws<InvalidOperationException>(() => entry.ResumeDiagnostic());
        Assert.Equal(21762558, entry.Clock.MasterCycles);

        entry.Clock.AdvanceCpuWork(2000); // Synthetic external remainder through $CE63.
        entry.ResumeDiagnostic();
        Assert.Null(entry.DiagnosticClock);
        Assert.Equal(X2BootstrapStop.Field, entry.Stop);
        Assert.Equal(23, boot.NmiCount);
    }

    [Fact]
    public void ShortDiagnosticRequiresItsOriginalPassAndExplicitOrdinaryRoute()
    {
        var entry = Diagnostic();
        long start = entry.Clock.MasterCycles;
        Assert.Throws<NotSupportedException>(() => entry.BeginDiagnosticReadback(secondPadBHeld: true));
        Assert.Equal(X2BootstrapStop.Diagnostic, entry.Stop);
        Assert.Equal(start, entry.Clock.MasterCycles);
        Assert.Null(entry.DiagnosticClock);
        entry.Clock.AdvanceCpuWork(2);
        Assert.Throws<InvalidOperationException>(() => entry.BeginDiagnosticReadback(false));
        Assert.Equal(start + 2, entry.Clock.MasterCycles);

        entry = Diagnostic();
        entry.Control!.YieldDiagnostic();
        Assert.Throws<InvalidOperationException>(() => entry.BeginDiagnosticReadback(false));
        Assert.Equal(start, entry.Clock.MasterCycles);
        entry = Diagnostic();
        entry.BeginDiagnosticReadback(false);
        entry.Clock.AdvanceCpuWork(2);
        Assert.Equal(X2BootstrapStop.ClockChanged, entry.Stop);
        Assert.Throws<InvalidOperationException>(() => entry.AdvanceField(Keys.NONE));
    }

    [Fact]
    public void OnlyTheOpaqueServiceMayAdvanceTheClockExternally()
    {
        var changed = new X2BootstrapEntry();
        changed.Clock.AdvanceCpuWork(2);
        Assert.Equal(X2BootstrapStop.ClockChanged, changed.Stop);
        Assert.Throws<InvalidOperationException>(() => changed.AdvanceReset());

        var entry = Diagnostic();
        var boot = entry.Control!;
        long start = entry.Clock.MasterCycles;
        Assert.Equal(7109902, start); // Literal-only lists and no service work.
        Assert.Equal(19, boot.PassCount);
        Assert.Equal(X2BootstrapService.Diagnostic, boot.Service);
        Assert.Throws<InvalidOperationException>(() => entry.ResumeDiagnostic());
        Assert.Throws<InvalidOperationException>(() => entry.AdvanceField(Keys.NONE));
        Assert.Throws<InvalidOperationException>(() => entry.SupplyHeader(0, 0));
        Assert.Throws<InvalidOperationException>(() => entry.TakeOpening());
        Assert.Equal(start, entry.Clock.MasterCycles);

        // The host can suspend its service. A pending suspension cannot
        // stand in for the actual return in an admitted pass.
        boot.YieldDiagnostic();
        entry.Clock.AdvanceCpuWork(2000);
        Assert.Throws<InvalidOperationException>(() => entry.ResumeDiagnostic());
        Assert.Equal(X2BootstrapStop.Diagnostic, entry.Stop);
        Assert.False(boot.DisplaySignalPending);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void BothMarkerReadsRequireAnExplicitValueAndTheWarmRouteStopsBeforeTheAdmission(bool second)
    {
        var entry = AfterDiagnostic();
        SeekMarker(entry, X2BootstrapStop.ReadMarker);
        if (second)
        {
            entry.SupplyMarker(0);
            SeekMarker(entry, X2BootstrapStop.RecheckMarker);
        }
        long before = entry.Clock.MasterCycles;
        byte count = entry.Control!.PassCount;
        Assert.Throws<InvalidOperationException>(() => entry.AdvanceField(Keys.START));
        entry.SupplyMarker(1);
        Assert.Equal(X2BootstrapStop.UnsupportedMarker, entry.Stop);
        Assert.Throws<InvalidOperationException>(() => entry.SupplyMarker(0));
        Assert.Throws<InvalidOperationException>(() => entry.AdvanceField(Keys.START));
        Assert.Equal(before, entry.Clock.MasterCycles);
        Assert.Equal(count, entry.Control.PassCount);
        Assert.Equal(1, entry.Control.ColdMarker);
        Assert.False(entry.Control.HeaderKnown);
    }

    [Fact]
    public void FirstComparisonRequiresAnOutcomeAndARetryDoesNotInventAFieldOrASecondPass()
    {
        var entry = AfterDiagnostic();
        SeekMarker(entry, X2BootstrapStop.ReadMarker);
        entry.SupplyMarker(0);
        SeekMarker(entry, X2BootstrapStop.RecheckMarker);
        entry.SupplyMarker(0);
        entry.AdvanceField(Keys.START);
        Assert.Equal(X2BootstrapStop.PortComparison, entry.Stop);
        Assert.Equal(X2PortTransferPoll.Ready, entry.PortPoll);
        Assert.Equal(X2BootstrapService.Transfer00, entry.Control!.Service);
        long before = entry.Clock.MasterCycles;
        byte count = entry.Control.PassCount;
        Assert.Throws<InvalidOperationException>(() => entry.AdvanceField(Keys.START));
        Assert.Equal(before, entry.Clock.MasterCycles);
        Assert.False(entry.TryAdvancePort(_ => null));
        Assert.Equal(before, entry.Clock.MasterCycles);
        Assert.True(entry.TryAdvancePort(check =>
        {
            Assert.Equal(0, check.Selector);
            Assert.Equal(default(X2PortWrites), check.Writes);
            return new X2PortVisibility(check.SampleAt + 2, 0);
        }));
        Assert.Equal(X2PortTransferPoll.Ready, entry.PortPoll);
        Assert.True(entry.Clock.MasterCycles > before);
        Assert.Equal(count, entry.Control.PassCount);
        entry.AdvancePort(true);
        Assert.Equal(X2PortTransferPoll.Header, entry.PortPoll);
    }

    [Theory]
    [InlineData(true, false)]
    [InlineData(false, true)]
    public void OpeningKeepsItsAdmittedPassAndAllUnsentCommands(bool headerMatches, bool keepCommands)
    {
        var opening = Opening(headerMatches, keepCommands);
        Assert.True(opening.Control.HeaderKnown);
        Assert.Equal(headerMatches, opening.Control.HeaderMatches);
        Assert.True(opening.Control.OpeningReady);
        Assert.True(opening.Control.DisplaySignalPending);
        Assert.Equal(Keys.START, opening.Control.Pad.Held);
        Assert.Equal(Keys.NONE, opening.Control.Pad.Pressed);
        Assert.Equal(keepCommands ? new byte[] { 0xFE, 0xF0 } : Array.Empty<byte>(), opening.PendingCommands.ToArray());
    }

    // Synthetic boundary inputs only. These are arbitrary host responses
    // for testing ownership, not estimates of a device's elapsed time.
    internal static X2BootstrapOpening Opening(bool headerMatches, bool keepCommands = false)
    {
        var entry = AfterDiagnostic();
        int markers = 0, headers = 0;
        List<byte> commands = [];
        for (int n = 0; entry.Stop != X2BootstrapStop.Opening && n < 40000; n++)
        {
            switch (entry.Stop)
            {
                case X2BootstrapStop.ReadMarker:
                case X2BootstrapStop.RecheckMarker:
                    markers++;
                    entry.SupplyMarker(0);
                    break;
                case X2BootstrapStop.Header:
                    headers++;
                    Assert.False(entry.Control!.HeaderKnown);
                    Assert.Throws<ArgumentOutOfRangeException>(() => entry.SupplyHeader(33, 0));
                    Assert.Throws<InvalidOperationException>(() => entry.AdvanceField(Keys.START));
                    entry.SupplyHeader(headerMatches ? 0 : 1, 0xF7);
                    break;
                case X2BootstrapStop.CommandReady:
                    commands.Add(entry.PendingCommand!.Value);
                    if (commands.Count == 1)
                    {
                        long before = entry.Clock.MasterCycles;
                        Assert.Throws<InvalidOperationException>(() => entry.AdvanceField(Keys.START));
                        Assert.Equal(before, entry.Clock.MasterCycles);
                    }
                    entry.AdvanceField(Keys.START, commandReady: !keepCommands);
                    break;
                case X2BootstrapStop.PortComparison:
                    entry.AdvancePort(true);
                    break;
                case X2BootstrapStop.Field:
                    entry.AdvanceField(Keys.START);
                    break;
                default:
                    throw new InvalidOperationException(entry.Stop.ToString());
            }
        }
        Assert.Equal(2, markers);
        Assert.Equal(1, headers);
        if (keepCommands)
        {
            Assert.Equal(0xF0, commands[0]);
            Assert.Equal(0xFE, commands[^1]); // The selector discarded the earlier pending queue.
        }
        else
            Assert.Equal(new byte[] { 0xF0, 0xF7, 0xFE, 0xF0 }, commands);
        Assert.Equal(X2BootstrapStop.Opening, entry.Stop);
        long atJump = entry.Clock.MasterCycles;
        var handoff = entry.TakeOpening();
        Assert.Same(entry.Control, handoff.Control);
        Assert.Same(entry.Clock, handoff.Clock);
        Assert.Equal(atJump, handoff.Clock.MasterCycles);
        Assert.Equal(0, handoff.ValidationWord);
        Assert.Equal(X2BootstrapStop.Transferred, entry.Stop);
        Assert.Throws<InvalidOperationException>(() => entry.TakeOpening());
        Assert.Throws<InvalidOperationException>(() => entry.AdvanceField(Keys.NONE));
        return handoff;
    }

    private static X2OpeningListRequest First => new(0x0F, new(0x1CC180, 0xA00), new byte[0xB40], 0xA00);
    private static X2OpeningListRequest Second => new(0x24, new(0x1EBD79, 0x480), new byte[0x510], 0x480);

    internal static X2BootstrapEntry WithLiteralLists()
    {
        var entry = new X2BootstrapEntry();
        entry.AdvanceReset();
        entry.AdvanceReset();
        entry.SupplyLists(First, Second, 0);
        return entry;
    }

    private static X2BootstrapEntry Diagnostic(Keys sample = Keys.NONE)
    {
        var entry = WithLiteralLists();
        for (int n = 0; entry.Stop == X2BootstrapStop.Field && n < 32; n++)
            entry.AdvanceField(sample);
        Assert.Equal(X2BootstrapStop.Diagnostic, entry.Stop);
        return entry;
    }

    private static X2BootstrapEntry AfterDiagnostic()
    {
        var entry = Diagnostic();
        entry.Clock.AdvanceCpuWork(2000); // Synthetic external return phase.
        entry.ResumeDiagnostic();
        return entry;
    }

    private static void SeekMarker(X2BootstrapEntry entry, X2BootstrapStop expected)
    {
        for (int n = 0; entry.Stop == X2BootstrapStop.Field && n < 200; n++)
            entry.AdvanceField(Keys.NONE);
        Assert.Equal(expected, entry.Stop);
        Assert.Equal(1, entry.Control!.Delay);
    }
}
