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
    public void OnlyTheOpaqueServiceMayAdvanceTheClockExternally()
    {
        var changed = new X2BootstrapEntry();
        changed.Clock.AdvanceCpuWork(2);
        Assert.Equal(X2BootstrapStop.ClockChanged, changed.Stop);
        Assert.Throws<InvalidOperationException>(() => changed.AdvanceReset());

        var entry = Diagnostic();
        var boot = entry.Control!;
        long start = entry.Clock.MasterCycles;
        Assert.Equal(7109878, start); // Literal-only lists and no service work.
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

    private static X2BootstrapEntry Diagnostic()
    {
        var entry = new X2BootstrapEntry();
        entry.AdvanceReset();
        entry.AdvanceReset();
        entry.SupplyLists(First, Second, 0);
        for (int n = 0; entry.Stop == X2BootstrapStop.Field && n < 32; n++)
            entry.AdvanceField(Keys.NONE);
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
