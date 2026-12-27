using XSharp.Engine;
using XSharp.Gameplay.X2;
using Xunit;

namespace XSharp.Tests;

public sealed class X2OpeningEntryTests
{
    private static X2OpeningListRequest TinyList(byte selector) =>
        new(selector, new(0x018000, 7), new byte[] { 64, 42, 24, 1 }, 4);

    private static X2OpeningPointSource Point()
    {
        var job = new X2ObjectGraphicsJob(new(1, 0x1100, 0, 0x40), new(0x018000, 16),
            new byte[] { 0x60, 42, 28, 1, 32, 1 }, new byte[] { 1, 128 }, new byte[] { 16 });
        return new(new(30, 8, 42, 68, 145), new(7, 10, 15, 14, 19), new[] { job });
    }

    [Fact]
    public void TheJumpUsesTheSamePassAndKeepsTheUnsentQueue()
    {
        var handoff = X2BootstrapEntryTests.Opening(headerMatches: true, keepCommands: true);
        var rng = new RNG();
        long jump = handoff.Clock.MasterCycles;
        Assert.Throws<ArgumentException>(() => new X2OpeningEntry(handoff, TinyList, Point(), rng, new byte[15]));
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            new X2OpeningEntry(handoff, TinyList, Point(), rng, Enumerable.Repeat((byte) 8, 16).ToArray()));
        Assert.Equal(jump, handoff.Clock.MasterCycles);
        var entry = new X2OpeningEntry(handoff, TinyList, Point(), rng, new byte[16]);
        Assert.Same(handoff.Clock, entry.Clock);
        Assert.Same(rng, entry.Rng);
        Assert.Equal(handoff.Control.Pad, entry.Pad);
        Assert.Equal(handoff.Control.NmiCount, entry.NmiCount);
        Assert.Equal(handoff.Control.PassCount, entry.PassCount);
        Assert.Throws<InvalidOperationException>(() =>
            new X2OpeningEntry(handoff, TinyList, Point(), rng, new byte[16]));
        Assert.Throws<InvalidOperationException>(() => entry.TakeStage());
        Assert.True(entry.Clock.MasterCycles > jump);

        for (int i = 0; i < 8 && entry.Interrupt == X2OpeningInterrupt.Gated; i++)
        {
            Assert.Null(entry.PendingCommand);
            Assert.Throws<InvalidOperationException>(() => entry.AdvanceField(Keys.NONE, true));
            Field(entry);
            Assert.Equal(handoff.Control.PassCount, entry.PassCount);
        }
        Assert.Equal(X2OpeningStop.CommandReady, entry.Stop);
        Assert.Equal((byte) 0xFE, entry.PendingCommand);
        long before = entry.Clock.MasterCycles;
        Assert.Throws<InvalidOperationException>(() => entry.AdvanceField(Keys.NONE));
        Assert.Throws<InvalidOperationException>(() => entry.AdvanceField(Keys.NONE, true, sceneSignal: 0));
        Assert.Equal(before, entry.Clock.MasterCycles);
        var pad = entry.Pad;
        entry.AdvanceField(Keys.DOWN, commandReady: false, bypass: true);
        Assert.Equal(pad, entry.Pad);
        Assert.Equal((byte) 0xFE, entry.PendingCommand);
        Field(entry);
        Assert.Equal((byte) 0xF0, entry.PendingCommand);
        Field(entry);
        Assert.Null(entry.PendingCommand);

        entry.Clock.AdvanceCpuWork(8);
        Assert.Equal(X2OpeningStop.ClockChanged, entry.Stop);
        Assert.Throws<InvalidOperationException>(() => entry.AdvanceField(Keys.NONE));
    }

    [Theory]
    [InlineData(false, X2OpeningStop.OtherChoice)]
    [InlineData(true, X2OpeningStop.Timeout)]
    public void AnEarlyStartCanLeaveBeforeEitherExternalRequest(bool wait, X2OpeningStop expected)
    {
        var handoff = X2BootstrapEntryTests.Opening(headerMatches: false);
        var retained = Enumerable.Repeat(byte.MaxValue, 16).ToArray(); // mismatch initializes these before use
        var entry = new X2OpeningEntry(handoff, TinyList, Point(), new RNG(), retained);
        Until(entry, () => entry.Interrupt == X2OpeningInterrupt.Ordinary);
        Field(entry, Keys.START);
        Assert.Equal(2, entry.Opening.Mode);
        Until(entry, () => entry.Interrupt == X2OpeningInterrupt.Masked, ready: false);
        Assert.Null(entry.PendingCommand);
        Field(entry, Keys.START);
        Until(entry, () => entry.Opening.Menu != null, ready: false);
        Assert.Equal((byte) 0xF1, entry.PendingCommand);
        Field(entry, wait ? Keys.NONE : Keys.START);
        Assert.Equal((byte) 0xF6, entry.PendingCommand);
        Until(entry, () => entry.Stop == expected);
        Assert.Null(entry.Point);
        Assert.Null(entry.Grid);
        Assert.Null(entry.Interrupt);
        Assert.Throws<InvalidOperationException>(() => entry.CompleteActors(16));
        Assert.Throws<InvalidOperationException>(() => entry.AdvanceField(Keys.NONE));
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void TheConnectedRouteRetainsControlAndRequiresTheActualServiceResults(bool openGate)
    {
        var handoff = X2BootstrapEntryTests.Opening(headerMatches: openGate);
        var requests = new List<byte>();
        var retained = Enumerable.Repeat((byte) 4, 16).ToArray();
        var entry = new X2OpeningEntry(handoff, id =>
        {
            requests.Add(id);
            return TinyList(id);
        }, Point(), new RNG(), retained);
        Array.Fill(retained, (byte) 6);
        Until(entry, () => entry.Stop == X2OpeningStop.PointActor);
        Assert.Null(entry.Point);
        Assert.Equal(3, entry.Opening.Checkpoint);
        Assert.Throws<InvalidOperationException>(() => entry.AdvancePort(true));
        Assert.Throws<InvalidOperationException>(() => entry.AdvanceField(Keys.START));
        Assert.Throws<ArgumentOutOfRangeException>(() => entry.CompleteActors(0));
        Assert.Throws<ArgumentOutOfRangeException>(() => entry.CompleteActors(7));

        // Deliberately long synthetic work exercises an interrupt inside a service.
        byte admitted = entry.PassCount;
        entry.CompleteActors(X2OpeningWorkClock.ClearLarge);
        Assert.Equal(X2OpeningInterrupt.Gated, entry.Interrupt);
        Field(entry, Keys.START);
        Assert.Equal(Keys.START, entry.Pad.Pressed);
        Assert.Equal(admitted, entry.PassCount);
        Until(entry, () => entry.Stop == X2OpeningStop.PortComparison);
        Assert.Equal(admitted, entry.PassCount);
        Port(entry, [0x4D, 0x50, 0x53, 0x56, 0x25]);
        Assert.NotNull(entry.Point);
        Assert.Equal(admitted, entry.PassCount);
        Until(entry, () => entry.SceneSignalRequired);
        Assert.True(entry.Point!.CamerasActive);
        Assert.Equal(0x600, entry.Opening.CameraY);
        long before = entry.Clock.MasterCycles;
        Assert.Throws<InvalidOperationException>(() => entry.AdvanceField(Keys.START));
        Assert.Equal(before, entry.Clock.MasterCycles);
        if (openGate)
            Field(entry, Keys.START, signal: 0);
        else
        {
            Field(entry, signal: 0x80);
            Assert.Equal(6, entry.Opening.Scene);
            Assert.False(entry.SceneSignalRequired);
            Field(entry, Keys.START);
        }
        Assert.Equal(2, entry.Opening.Mode);
        Assert.Equal((byte) 0xF1, entry.PendingCommand);

        Until(entry, () => entry.Opening.Menu != null);
        var menu = entry.Opening.Menu!;
        Assert.Equal(4, entry.Opening.MenuActorVisits);
        Field(entry, Keys.DOWN | Keys.START);
        Assert.Equal(1, menu.Choice);
        Field(entry);
        Field(entry, Keys.START);
        Until(entry, () => entry.Stop == X2OpeningStop.ChoiceActors);
        Assert.Throws<InvalidOperationException>(() => entry.RejectConfirmation(16));
        entry.CompleteActors(X2OpeningWorkClock.ClearSmall);
        Until(entry, () => entry.Stop == X2OpeningStop.PortComparison, ready: false);
        Assert.Null(entry.Grid);
        Port(entry, [0x4D, 0x4F, 0x53, 0x55, 0x1E]);
        Until(entry, () => entry.Grid?.Phase == 4);
        var grid = entry.Grid!;
        Assert.Equal(new byte[] { 0x20, 4, 0x20, 0, 0x20, 0x26, 0x28, 0x78, 0x26, 0x7C, 0x4A, 0x56 }, requests);
        Assert.Equal(openGate ? 4 : 0, grid.Cells[0]);

        Field(entry, Keys.START | Keys.SHOT);
        Assert.Equal(X2OpeningStop.Confirmation, entry.Stop);
        Assert.Equal(openGate ? 5 : 1, grid.Cells[0]);
        Assert.Equal(openGate ? 4 : 0, grid.GetCell(0).Pose);
        Assert.Throws<InvalidOperationException>(() => entry.AdvanceField(Keys.NONE));
        Assert.Throws<ArgumentException>(() => entry.AcceptConfirmation(16, new byte[1]));
        Assert.Equal(X2OpeningStop.Confirmation, entry.Stop);
        entry.RejectConfirmation(X2OpeningWorkClock.ClearSmall);
        Until(entry, () => grid.Phase == 4);
        Assert.Equal(openGate ? 5 : 1, grid.Cells[0]);
        Field(entry, Keys.START);
        Assert.Equal(X2OpeningStop.Confirmation, entry.Stop);

        // External post-entry bytes, deliberately independent of the cells.
        byte[] post = new byte[X2StageProgress.ByteCount];
        post[0x1FD2 - X2StageProgress.Address] = (byte) (openGate ? 1 : 0);
        post[0x1FB3 - X2StageProgress.Address] = 7;
        entry.AcceptConfirmation(X2OpeningWorkClock.ClearLarge, post);
        Array.Clear(post);
        Assert.Equal(X2OpeningInterrupt.Gated, entry.Interrupt);
        Assert.Equal(X2ContinuationGridBoundary.Confirmation, grid.Boundary);
        Until(entry, () => grid.Phase == 6);
        Assert.Equal(60, grid.Countdown);
        Assert.Equal(4, grid.Row);
        Assert.Equal(8, grid.FeedbackSelector);
        Until(entry, () => grid.Boundary == X2ContinuationGridBoundary.DisplayMask, ready: false);
        Assert.Equal((byte) 0xF6, entry.PendingCommand);
        Field(entry, ready: false);
        Until(entry, () => grid.Boundary == X2ContinuationGridBoundary.InactiveYield, ready: false);
        Assert.Equal(new byte[16], grid.Cells.ToArray());
        Until(entry, () => entry.Stop is X2OpeningStop.SelectorSetup or X2OpeningStop.SelectorBypass, ready: false);
        Assert.Equal(openGate ? X2OpeningStop.SelectorSetup : X2OpeningStop.SelectorBypass, entry.Stop);
        var stage = entry.TakeStage();
        Assert.Equal(X2OpeningStop.Transferred, entry.Stop);
        Assert.Throws<InvalidOperationException>(() => entry.TakeStage());
        Assert.Throws<InvalidOperationException>(() => entry.AdvanceField(Keys.NONE));
        Assert.Equal(7, stage.Progress.Lives);
        Assert.Equal(entry.PassCount, stage.PassCount);
        Assert.Equal(entry.NmiCount, stage.NmiCount);
        Assert.Equal(entry.Pad, stage.Pad);
        Assert.Same(entry.Clock, stage.Clock);
        Assert.Same(entry.Rng, stage.Rng);
        Assert.Equal(new byte[] { 0xF6 }, stage.PendingCommands.ToArray());
        if (openGate)
        {
            Assert.Equal(new X2StageWork(X2StageService.SetupCommand, 0x1D), stage.Progress.Selector.PendingWork);
            Assert.Equal(new byte[] { 0x2E, 0x72, 0x40, 0x20, 0x44, 0x42, 0x7A, 0x80 }, requests.Skip(12));
        }
        else
        {
            Assert.Equal(12, requests.Count);
            Assert.Equal(2, stage.Progress.Selector.Mode);
        }
    }

    private static void Port(X2OpeningEntry entry, byte[] expected)
    {
        var selectors = new List<byte>();
        int comparisons = 0;
        var first = entry.PortPoll;
        var point = entry.Point;
        entry.AdvancePort(false);
        Until(entry, () => entry.Stop == X2OpeningStop.PortComparison);
        Assert.Equal(first, entry.PortPoll);
        while (entry.Stop == X2OpeningStop.PortComparison ||
               (entry.Interrupt == X2OpeningInterrupt.Gated && point == entry.Point && entry.Grid == null))
        {
            if (entry.Stop == X2OpeningStop.PortComparison)
            {
                Assert.True(++comparisons < 50000);
                if (entry.PortPoll == X2PortTransferPoll.Shadow)
                    selectors.Add(entry.PortSelector!.Value);
                entry.AdvancePort(true);
            }
            else
                Field(entry);
        }
        Assert.Equal(expected, selectors);
    }

    private static void Until(X2OpeningEntry entry, Func<bool> reached, bool ready = true)
    {
        for (int i = 0; i < 300 && !reached(); i++)
            Field(entry, ready: ready);
        Assert.True(reached(), entry.Stop.ToString());
    }

    private static void Field(X2OpeningEntry entry, Keys sample = Keys.NONE, bool ready = true, byte? signal = null)
    {
        Assert.True(entry.Stop is X2OpeningStop.Field or X2OpeningStop.CommandReady, entry.Stop.ToString());
        var interrupt = entry.Interrupt;
        var pad = entry.Pad;
        byte nmis = entry.NmiCount;
        byte passes = entry.PassCount;
        long before = entry.Clock.MasterCycles;
        entry.AdvanceField(sample, entry.PendingCommand.HasValue ? ready : null, signal);
        Assert.True(entry.Clock.MasterCycles > before);
        bool masked = interrupt == X2OpeningInterrupt.Masked;
        Assert.Equal(masked ? nmis : unchecked((byte) (nmis + 1)), entry.NmiCount);
        Assert.Equal(masked ? pad : pad.Poll(sample), entry.Pad);
        if (interrupt != X2OpeningInterrupt.Ordinary)
            Assert.Equal(passes, entry.PassCount);
    }
}
