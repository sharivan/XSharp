using XSharp.Engine;
using XSharp.Engine.Parity;
using XSharp.Gameplay.X2;
using Xunit;

namespace XSharp.Tests;

public sealed class X2OpeningSchedulerTests
{
    private static X2OpeningListRequest TinyList(byte selector) =>
        new(selector, new(0x018000, 7), new byte[] { 64, 42, 24, 1 }, 4);

    private static X2OpeningScheduler Begin(Func<byte, X2OpeningListRequest> lists, bool odd = false,
        int busyPolls = 0, X2OpeningPad pad = default)
    {
        var clock = new SnesNtscCpuClock(scanline: 225, oddField: odd);
        X2OpeningWorkClock.NormalNmi(clock, [], []);
        return new(lists, clock, new RNG(), pad, validationWord: 0, busyPolls: busyPolls);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void AHeaderMatchRetainsEveryGridCellAndAMismatchAppliesTheDefaults(bool matches)
    {
        byte[] retained = Enumerable.Range(0, 16).Select(i => (byte) (i & 7)).ToArray();
        byte[] copy = retained.ToArray();
        X2OpeningScheduler.InitializeGridCells(matches, copy);
        Assert.Equal(matches ? retained : new byte[16], copy);
        Assert.Throws<ArgumentException>(() => X2OpeningScheduler.InitializeGridCells(matches, new byte[15]));
    }

    [Fact]
    public void AResetCrossingPollsWithoutReenteringTheRequester()
    {
        var scheduler = Begin(TinyList);
        Assert.Equal(X2OpeningWork.ResetOpening, scheduler.Opening.PendingWork);
        Assert.Equal(1, scheduler.Admissions);
        scheduler.AdvanceField(Keys.START);
        Assert.Equal(Keys.START, scheduler.Pad.Pressed);
        Assert.Equal(1, scheduler.Admissions);
        Assert.Equal(1, scheduler.Nmis);
        scheduler.AdvanceField(Keys.START);
        Assert.Equal(Keys.NONE, scheduler.Pad.Pressed);
        Assert.Equal(2, scheduler.Admissions);
        Assert.Equal(0, scheduler.Opening.Mode);
        scheduler.AdvanceField(Keys.NONE);
        scheduler.AdvanceField(Keys.START);
        Assert.Equal(X2OpeningWork.ResetPoint, scheduler.Opening.PendingWork);
        for (int i = 0; i < 16 && scheduler.Boundary == X2OpeningBoundary.Field; i++)
            scheduler.AdvanceField(Keys.NONE);
        Assert.Equal(X2OpeningBoundary.PointCommand, scheduler.Boundary);
        Assert.Equal(3, scheduler.Opening.Checkpoint);
        Assert.Throws<InvalidOperationException>(() => scheduler.AdvanceField(Keys.NONE));
        Assert.Throws<InvalidOperationException>(() => scheduler.ResumeChoiceCleanup());
        Assert.Throws<InvalidOperationException>(() => scheduler.ResumeGridCommand(default, new byte[16]));
    }

    [Fact]
    public void EarlySkipChainsTheDirectStoresThenWaitsForTheActualGridCommand()
    {
        List<byte> requests = [];
        var scheduler = Begin(selector =>
        {
            requests.Add(selector);
            return TinyList(selector);
        });

        scheduler.AdvanceField(Keys.NONE);
        scheduler.AdvanceField(Keys.START);
        Assert.Equal(2, scheduler.Opening.Mode);
        bool masked = false;
        for (int i = 0; i < 80 && scheduler.Opening.Menu == null; i++)
        {
            if (scheduler.Opening.PendingWork == X2OpeningWork.MenuDirectStores)
            {
                int nmis = scheduler.Nmis;
                var before = scheduler.Pad;
                scheduler.AdvanceField(Keys.START);
                Assert.Equal(nmis, scheduler.Nmis);
                Assert.Equal(before, scheduler.Pad);
                masked = true;
            }
            else
                scheduler.AdvanceField(Keys.NONE);
        }
        Assert.True(masked);
        Assert.Equal(new byte[] { 0x20, 0x26, 0x28, 0x78, 0x26 }, requests);
        var menu = Assert.IsType<X2OpeningMenuControl>(scheduler.Opening.Menu);
        Assert.Equal(4, scheduler.Opening.MenuActorVisits);
        scheduler.AdvanceField(Keys.DOWN | Keys.START);
        scheduler.AdvanceField(Keys.NONE);
        scheduler.AdvanceField(Keys.START);
        for (int i = 0; i < 40 && scheduler.Boundary == X2OpeningBoundary.Field; i++)
            scheduler.AdvanceField(Keys.NONE);
        Assert.Equal(1, menu.Choice);
        Assert.Equal(X2OpeningBoundary.ChoiceCleanup, scheduler.Boundary);
        Assert.Null(scheduler.Grid);

        scheduler.ResumeChoiceCleanup();
        for (int i = 0; i < 8 && scheduler.Boundary == X2OpeningBoundary.Field; i++)
            scheduler.AdvanceField(Keys.NONE);
        Assert.Equal(X2OpeningBoundary.GridCommand, scheduler.Boundary);
        Assert.Null(scheduler.Grid);
        Assert.Throws<InvalidOperationException>(() => scheduler.AdvanceField(Keys.NONE));

        byte[] cells = Enumerable.Range(0, 16).Select(i => (byte) (i & 7)).ToArray();
        scheduler.ResumeGridCommand(default, cells);
        for (int i = 0; i < 24 && scheduler.Boundary == X2OpeningBoundary.Field; i++)
            scheduler.AdvanceField(Keys.NONE);
        Assert.Equal(X2OpeningBoundary.GridReady, scheduler.Boundary);
        var grid = Assert.IsType<X2ContinuationGridControl>(scheduler.Grid);
        Assert.Equal(X2ContinuationGridBoundary.ActiveYield, grid.Boundary);
        Assert.Equal(cells, grid.Cells.ToArray());
        Assert.Equal(new byte[] { 0x7C, 0x4A, 0x56 }, requests.Skip(5));
        Assert.Throws<InvalidOperationException>(() => scheduler.AdvanceField(Keys.NONE));
    }

    [OpeningSourceFact]
    public void BothPortRequestsFollowTheSourceDescriptorUntilItsTerminator()
    {
        byte[] image = BootstrapGraphicsSource.ReadImage();
        var bank = image.AsSpan(6 * 0x8000, 0x8000);
        foreach (var command in new[] { X2OpeningBoundary.PointCommand, X2OpeningBoundary.GridCommand })
        {
            int selector = command == X2OpeningBoundary.PointCommand ? 0x25 : 0x1E;
            int cursor = 0x87 + bank[0x77 + selector];
            byte primary = bank[cursor++];
            Assert.NotEqual(0, primary);
            var request = new X2OpeningPortRequest(command);
            bool terminal = false;
            while (request.Poll != X2PortTransferPoll.Completed)
            {
                if (request.Poll == X2PortTransferPoll.Shadow)
                {
                    Assert.False(terminal);
                    byte dependency = bank[cursor++];
                    terminal = dependency == 255;
                    Assert.Equal(terminal ? primary : dependency, request.Selector);
                }
                request.Advance(true);
            }
            Assert.True(terminal);
        }
    }

    [OpeningSourceFact]
    public void SourceListsKeepTheMaskedFieldSeparateFromTheTwoPrefixCalls()
    {
        byte[] image = BootstrapGraphicsSource.ReadImage();
        foreach (bool odd in new[] { false, true })
        foreach (int polls in new[] { 0, 64 })
        {
            List<byte> requests = [];
            var scheduler = Begin(id =>
            {
                requests.Add(id);
                return X2OpeningListSource.Read(image, id);
            }, odd, polls);
            scheduler.AdvanceField(Keys.NONE);
            scheduler.AdvanceField(Keys.START);
            while (scheduler.Opening.PendingWork != X2OpeningWork.ResetMenu)
            {
                scheduler.AdvanceField(Keys.NONE);
                Assert.InRange(scheduler.Nmis, 1, 10);
            }
            int admitted = scheduler.Admissions, nmis = scheduler.Nmis, fields = 0;
            while (scheduler.Opening.Menu == null)
            {
                scheduler.AdvanceField(Keys.NONE);
                Assert.InRange(++fields, 1, 100);
            }
            Assert.Equal(new byte[] { 0x20, 0x26, 0x28, 0x78, 0x26 }, requests);
            Assert.Equal(1, fields - (scheduler.Nmis - nmis));
            Assert.Equal(57, scheduler.Admissions - admitted);
            Assert.Equal(63, scheduler.Nmis - nmis);
            Assert.Equal(4, scheduler.Opening.MenuActorVisits);
        }
    }

    // Find the first selected opening by state. Every subsequent call up to
    // the port command consumes one BK2 input without consulting WRAM timing.
    [OpeningSourceTheory]
    [InlineData("BSNESv115+", "637079014421563283CDED6AEAA0604597B2E33C")]
    public void OpeningPredictsTheResetAndBothListsThroughThePointRequest(string core, string revision)
    {
        using var capture = X2OpeningCapture.Open(core, revision);
        var image = BootstrapGraphicsSource.ReadImage();
        var pad = new X2OpeningPad();
        byte[] ram = capture.Ram;
        while (capture.ReadNext())
        {
            if (capture.Frame > 0)
                pad = pad.Poll(capture.Input);
            if (ram[0x38] == 0 && ram[0x39] == 2 && ram[0x3A] == 0 && ram[0xD6] == 0x3C)
                break;
        }
        int initialPass = ram[0x9CB], initialNmi = ram[0x9CF];
        var scheduler = Begin(id => X2OpeningListSource.Read(image, id), pad: pad);
        while (true)
        {
            Assert.Equal((initialPass + scheduler.Admissions - 1) & 255, ram[0x9CB]);
            Assert.Equal((initialNmi + scheduler.Nmis) & 255, ram[0x9CF]);
            Assert.Equal(scheduler.Opening.Mode, ram[0x38]);
            Assert.Equal(scheduler.Opening.Phase, ram[0x39]);
            Assert.Equal(scheduler.Opening.Scene, ram[0x3A]);
            Assert.Equal(scheduler.Opening.Checkpoint, ram[0x1FB4]);
            Assert.Equal(scheduler.Opening.Brightness, ram[0xB4]);
            Assert.Equal(scheduler.ActiveResource.HasValue ? 1 : 0, ram[0xF5]);
            if (scheduler.ActiveResource is byte resource)
                Assert.Equal(resource, ram[0x98]);
            Assert.Equal(scheduler.Pad.Pressed.HasStart() ? 0x10 : 0, ram[0xAD] & 0x10);
            if (scheduler.Boundary != X2OpeningBoundary.Field)
                break;
            Assert.True(capture.ReadNext());
            scheduler.AdvanceField(capture.Input);
        }
        Assert.Equal(X2OpeningBoundary.PointCommand, scheduler.Boundary);
        Assert.Equal(3, ram[0x30]);
        Assert.Equal(3, scheduler.Opening.Checkpoint);
    }

    // The warm-up follows the legal immediate skip and first choice-one
    // confirmation. The measured interval starts after the $1E command,
    // at the first grid list publication. Port latency is out of scope.
    [OpeningSourceTheory]
    [InlineData("BSNESv115+", "637079014421563283CDED6AEAA0604597B2E33C")]
    public void PublishedGridListsReachTheFirstPresentationWithoutCapturedBusyFlags(string core, string revision)
    {
        using var capture = X2OpeningCapture.Open(core, revision);
        var image = BootstrapGraphicsSource.ReadImage();
        var scheduler = Begin(id => X2OpeningListSource.Read(image, id));
        void PumpUntil(Func<bool> complete)
        {
            for (int i = 0; i < 150 && !complete(); i++)
                scheduler.AdvanceField(Keys.NONE);
            Assert.True(complete());
        }

        scheduler.AdvanceField(Keys.NONE);
        scheduler.AdvanceField(Keys.START);
        PumpUntil(() => scheduler.Opening.Menu != null);
        scheduler.AdvanceField(Keys.DOWN | Keys.START);
        scheduler.AdvanceField(Keys.NONE);
        scheduler.AdvanceField(Keys.START);
        PumpUntil(() => scheduler.Boundary == X2OpeningBoundary.ChoiceCleanup);
        scheduler.ResumeChoiceCleanup();
        PumpUntil(() => scheduler.Boundary == X2OpeningBoundary.GridCommand);

        // $82A7..82B2 on the cold mismatch path covers $7E:FFC0..FFDA.
        byte[] cells = Enumerable.Repeat((byte) 7, 16).ToArray();
        X2OpeningScheduler.InitializeGridCells(headerMatches: false, cells);
        Assert.Equal(image.AsSpan(6 * 0x8000 + 0x71F9 + 11, 16).ToArray(), cells);
        scheduler.ResumeGridCommand(scheduler.Pad, cells);
        PumpUntil(() => scheduler.PendingUploads.Length == 1);
        Assert.Equal(0x7C, scheduler.Grid!.SetupList);
        byte[] ram = capture.Ram;
        do
        {
            Assert.True(capture.ReadNext());
        }
        while (ram[0x1E58] != 1 || ram[0x1E59] != 2 || ram[0x98] != 0x4C || ram[0xA4] != 8);

        int passOffset = ram[0x9CB] - scheduler.Admissions;
        int nmiOffset = ram[0x9CF] - scheduler.Nmis;
        while (true)
        {
            Assert.Equal((passOffset + scheduler.Admissions) & 255, ram[0x9CB]);
            Assert.Equal((nmiOffset + scheduler.Nmis) & 255, ram[0x9CF]);
            Assert.Equal(scheduler.ActiveResource.HasValue ? 1 : 0, ram[0xF5]);
            if (scheduler.ActiveResource is byte resource)
                Assert.Equal(resource, ram[0x98]);
            Assert.Equal(scheduler.PendingUploads.Length * 8, ram[0xA4]);
            if (!scheduler.PendingUploads.IsEmpty)
                Assert.Equal(scheduler.PendingUploads[0], capture.Word(0x503));
            Assert.Equal(scheduler.PalettePending ? 1 : 0, ram[0xA1]);
            Assert.Equal(scheduler.Grid.Phase, ram[0x1E59]);
            Assert.Equal(scheduler.Grid.Brightness, ram[0xB4]);
            // $01:8257 selects D=$0D18. $825F increments the latch at D+1.
            const int cursorBase = 0xD18;
            var cursor = scheduler.Grid.Cursor;
            Assert.Equal(scheduler.Grid.HasDisplay ? 1 : 0, ram[cursorBase + 1]);
            Assert.Equal(cursor.Figure.X, capture.Word(cursorBase + 5));
            Assert.Equal(cursor.Figure.Y, capture.Word(cursorBase + 8));
            Assert.Equal(cursor.Figure.Pose, ram[cursorBase + 0xB]);
            Assert.Equal(cursor.Remaining, ram[cursorBase + 0x13]);
            Assert.Equal(cursor.ScriptAddress, capture.Word(cursorBase + 0x14));
            if (scheduler.Boundary != X2OpeningBoundary.Field)
                break;
            Assert.True(capture.ReadNext());
            scheduler.AdvanceField(capture.Input);
        }
        Assert.Equal(X2OpeningBoundary.GridReady, scheduler.Boundary);
        Assert.Equal(X2ContinuationGridBoundary.ActiveYield, scheduler.Grid.Boundary);
        Assert.Equal(scheduler.Grid.Cells.ToArray(), ram.AsSpan(0x1E74, 16).ToArray());
    }

    private sealed class OpeningSourceFactAttribute : FactAttribute
    {
        public OpeningSourceFactAttribute()
        {
            if (!BootstrapGraphicsSource.Available)
                Skip = "Set XSHARP_TEST_ROM_X2 to the X2 USA image.";
        }
    }

    private sealed class OpeningSourceTheoryAttribute : TheoryAttribute
    {
        public OpeningSourceTheoryAttribute()
        {
            if (!BootstrapGraphicsSource.Available ||
                string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable(X2OpeningCapture.Root)))
                Skip = "Set XSHARP_TEST_ROM_X2 and XSHARP_TEST_X2_OPENING for the opening window.";
        }
    }
}
