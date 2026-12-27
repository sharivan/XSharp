using XSharp.Engine;
using XSharp.Gameplay.X2;
using Xunit;

namespace XSharp.Tests;

public sealed class X2BootstrapCaptureTests
{
    [BizHawkCaptureTheory(X2OpeningCapture.Root)]
    [InlineData(X2OpeningCapture.PowerOnMovieSha256)]
    public void FirstRetiredWorkerLeavesAPostCopyStatusInTheSlotSixStack(string movieSha256)
    {
        using var capture = X2OpeningCapture.OpenPowerOn(movieSha256);
        var ram = capture.Ram;
        // Find the first running decoder after registration and follow it
        // through retirement. The stack below is evidence only.
        while (capture.ReadNext() && (ram[0x90] != 3 || capture.Word(0x92) != 0xB25E))
            Assert.InRange(capture.Frame, 0, 2);
        Assert.Equal(3, capture.Frame);
        do
        {
            Assert.Equal(0x0F, ram[0x98]);
            Assert.Equal(1, capture.Word(0xF5));
            Assert.True(capture.ReadNext());
        } while (ram[0x90] == 3);
        Assert.Equal(6, capture.Frame);
        Assert.Equal(0, ram[0x90]);
        Assert.Equal(0, capture.Word(0xF5));
        Assert.Equal(0x0A00, capture.Word(0xF9));
        Assert.Equal(0, capture.Word(0xFB));

        // B288 PHB, B306 PEA / PLB, B30A PHP and B30B JSR $8184.
        // A group-start poll would leave $B292 at the return word.
        int top = capture.Word(0x96);
        Assert.Equal(0x02BF, top);
        Assert.Equal(0x06, ram[top]);
        Assert.Equal(0x7F, ram[top - 1]);
        Assert.Equal(0xB30D, capture.Word(top - 4));
        Assert.Equal(0x24, ram[top - 2]); // Saved carry clear. The compared word is outside this capture.
    }

    [BizHawkCaptureTheory(X2OpeningCapture.Root)]
    [InlineData(X2OpeningCapture.PowerOnMovieSha256)]
    public void DisplayControlPredictsTheStartupTasksWithoutListBodiesOrObservedBusyFlags(string movieSha256)
    {
        using var capture = X2OpeningCapture.OpenPowerOn(movieSha256);
        var displays = new X2BootstrapDisplayControl();
        Assert.True(capture.ReadNext());
        for (int input = 0; input < 32 && !displays.AtDiagnostic; input++)
        {
            displays.Advance(capture.Movie[input]);
            Assert.True(capture.ReadNext());
            if (displays.Control is not { } boot)
                continue;
            if (displays.AtDiagnostic)
            {
                // The observation already includes the diagnostic's first
                // wait. Only the preceding admission and pad survive it.
                Assert.Equal(boot.PassCount, capture.Ram[0x09CB]);
                Assert.Equal(boot.NmiCount, capture.Ram[0x09CF]);
                Assert.Equal(X2OpeningCapture.Joy(boot.Pad.Held), capture.Word(0xA8));
                Assert.Equal(X2OpeningCapture.Joy(boot.Pad.Previous), capture.Word(0xAA));
                Assert.Equal(X2OpeningCapture.Joy(boot.Pad.Pressed), capture.Word(0xAC));
                continue;
            }
            AssertStartupControl(capture, boot);
            Assert.Equal(displays.PalettePending ? 1 : 0, capture.Ram[0xA1]);
            Assert.Equal(displays.FixedFillMask, capture.Ram[0xA3]);
        }
        Assert.True(displays.AtDiagnostic);
        Assert.Equal(21, capture.Frame);
        Assert.False(displays.Control!.HeaderKnown);
    }

    [SourceCaptureFact]
    public void RequestedListsPreserveTheObservedAdmissionsAcrossAllRetainedWordBranches()
    {
        using var capture = X2OpeningCapture.OpenPowerOn(X2OpeningCapture.PowerOnMovieSha256);
        var image = BootstrapGraphicsSource.ReadImage();
        // B2F7 tests equality to each resource's output length. These are
        // branch representatives, never measurements of retained WRAM.
        (ushort Word, X2BootstrapEntry Entry)[] paths =
        [
            (0, new()), (0x0A00, new()), (0x0480, new()), (ushort.MaxValue, new())
        ];
        var baseline = paths[0].Entry;
        bool firstCostChanged = false, secondCostChanged = false;
        List<byte> selectors = [];
        Assert.True(capture.ReadNext());
        for (int input = 0; input < 32 && baseline.Stop != X2BootstrapStop.Diagnostic; input++)
        {
            Keys sample = capture.Movie[input];
            foreach (var (word, entry) in paths)
            {
                switch (entry.Stop)
                {
                    case X2BootstrapStop.ResetDisplay:
                        entry.AdvanceReset();
                        break;
                    case X2BootstrapStop.StartupLists:
                        entry.BeginLists(sample);
                        break;
                    case X2BootstrapStop.Field:
                        entry.AdvanceField(sample);
                        break;
                    default:
                        throw new InvalidOperationException(entry.Stop.ToString());
                }
                if (entry.PendingList is byte selector)
                {
                    if (entry == baseline)
                        selectors.Add(selector);
                    entry.SupplyList(X2OpeningListSource.Read(image, selector), word);
                }
            }

            // Only compare after all four paths have consumed the input.
            Assert.True(capture.ReadNext());
            Assert.Equal(baseline.Clock.MasterCycles, paths[3].Entry.Clock.MasterCycles);
            Assert.Equal(baseline.PendingGraphicsInterrupt, paths[3].Entry.PendingGraphicsInterrupt);
            if (selectors.Count < 2)
            {
                firstCostChanged |= baseline.Clock.MasterCycles != paths[1].Entry.Clock.MasterCycles;
                Assert.Equal(baseline.Clock.MasterCycles, paths[2].Entry.Clock.MasterCycles);
            }
            else
                secondCostChanged |= baseline.Clock.MasterCycles != paths[2].Entry.Clock.MasterCycles;
            foreach (var (_, entry) in paths)
            {
                Assert.Equal(baseline.Stop, entry.Stop);
                if (entry.Control == null)
                    continue;
                if (entry.Stop == X2BootstrapStop.Diagnostic)
                {
                    // The capture has advanced beyond $CE5B by the display
                    // edge. Compare only the admission preceding the call.
                    Assert.Equal(entry.Control.PassCount, capture.Ram[0x09CB]);
                    Assert.Equal(entry.Control.NmiCount, capture.Ram[0x09CF]);
                }
                else
                    AssertStartupControl(capture, entry.Control);
            }
        }
        Assert.Equal(new byte[] { 0x20, 0x2C }, selectors);
        Assert.True(firstCostChanged);
        Assert.True(secondCostChanged);
        Assert.Equal(21, capture.Frame);
        foreach (var (_, entry) in paths)
        {
            Assert.Equal(X2BootstrapStop.Diagnostic, entry.Stop);
            Assert.Equal(X2BootstrapService.Diagnostic, entry.Control!.Service);
            long before = entry.Clock.MasterCycles;
            Assert.Throws<InvalidOperationException>(() => entry.AdvanceField(Keys.NONE));
            Assert.Throws<InvalidOperationException>(() => entry.ResumeDiagnostic());
            Assert.Equal(before, entry.Clock.MasterCycles);
        }
        AssertShortDiagnostic(capture, paths.Select(p => p.Entry).ToArray());
    }

    [BizHawkCaptureTheory(X2OpeningCapture.Root)]
    [InlineData(X2OpeningCapture.PowerOnMovieSha256)]
    public void ShortDiagnosticWithLiteralListsReproducesTheObservedMaskInterval(string movieSha256)
    {
        // The synthetic streams reach the same admission. They are not
        // evidence of original graphics data, retained WRAM or CPU phase.
        using var capture = X2OpeningCapture.OpenPowerOn(movieSha256);
        var entry = X2BootstrapEntryTests.WithLiteralLists();
        int input = 2; // Both unpolled reset intervals have already elapsed.
        for (; input < 32 && entry.Stop == X2BootstrapStop.Field; input++)
            entry.AdvanceField(capture.Movie[input]);
        Assert.Equal(X2BootstrapStop.Diagnostic, entry.Stop);
        Assert.Equal(21, input);
        for (int n = 0; n <= input; n++)
            Assert.True(capture.ReadNext());
        AssertShortDiagnostic(capture, [entry]);
    }

    private static void AssertShortDiagnostic(X2OpeningCapture capture, X2BootstrapEntry[] paths)
    {
        foreach (var entry in paths)
            entry.BeginDiagnosticReadback(secondPadBHeld: false);
        int masked = 0;
        for (int input = capture.Frame; input < 64; input++)
        {
            foreach (var entry in paths)
            {
                AssertStartupControl(capture, entry.Control!);
                var diagnostic = entry.DiagnosticClock!;
                Assert.Equal(4, capture.Ram[0xD0]);
                Assert.Equal(diagnostic.SecondaryOffset, capture.Ram[0xD1]);
                Assert.Equal(diagnostic.Check, capture.Ram[0xD8]);
                Assert.Equal(0, capture.Ram[0xDA]);
                Assert.Equal(0, capture.Ram[0xD6]);
                Assert.Equal(entry.Stop == X2BootstrapStop.MaskedDisplay, (capture.Ram[0xC3] & 0x80) == 0);
                Assert.Equal(-1, capture.Ram.AsSpan(0x1F53, 9).IndexOfAnyExcept((byte) 0));
            }
            // Only the executing path decides which inputs reach the latch.
            Keys sample = capture.Movie[input];
            foreach (var entry in paths)
            {
                if (entry.Stop == X2BootstrapStop.MaskedDisplay)
                {
                    if (entry == paths[0])
                        masked++;
                    entry.AdvanceMaskedDisplay();
                }
                else
                    entry.AdvanceField(sample);
            }
            Assert.True(capture.ReadNext());
            if (paths[0].Stop == X2BootstrapStop.DiagnosticCommand)
                break;
        }
        Assert.Equal(37, masked);
        Assert.Equal(62, capture.Frame);
        foreach (var entry in paths)
        {
            // The device call has already returned in the observation. Only
            // compare the preceding admission, selection and pad read here.
            Assert.Equal(X2BootstrapStop.DiagnosticCommand, entry.Stop);
            Assert.Equal(entry.DiagnosticClock!.Check, capture.Ram[0xD8]);
            var boot = entry.Control!;
            Assert.Equal(boot.PassCount, capture.Ram[0x09CB]);
            Assert.Equal(boot.NmiCount, capture.Ram[0x09CF]);
            Assert.Equal(X2OpeningCapture.Joy(boot.Pad.Held), capture.Word(0xA8));
            Assert.Equal(X2OpeningCapture.Joy(boot.Pad.Previous), capture.Word(0xAA));
            Assert.Equal(X2OpeningCapture.Joy(boot.Pad.Pressed), capture.Word(0xAC));
        }

        // Passive evidence only. Every clock stays at its first command.
        // Low WRAM shows the suspensions, never the individual $7F5E reads.
        var admitted = paths[0].Control!;
        (byte Primary, byte Offset, byte Check, byte Completion)[] tail =
        [
            (4, 8, 6, 0), (4, 10, 7, 0), (4, 12, 0, 0), (4, 12, 0, 1), (0, 0, 0, 0)
        ];
        for (int i = 0; i < tail.Length; i++)
        {
            if (i != 0)
                Assert.True(capture.ReadNext());
            var ram = capture.Ram;
            Assert.Equal(tail[i], (ram[0xD0], ram[0xD1], ram[0xD8], ram[0xD6]));
            Assert.Equal(admitted.PassCount + i, ram[0x09CB]);
            Assert.Equal(admitted.NmiCount + i, ram[0x09CF]);
            Assert.Equal(0, ram[0x09CE]);
            Assert.Equal(2, ram[0x30]);
            Assert.Equal(1, ram[0x31]);
            Assert.Equal(0xB1, ram[0xC3]);
            Assert.Equal(0, ram[0xDA]);
            Assert.Equal(-1, ram.AsSpan(0x1F53, 9).IndexOfAnyExcept((byte) 0));
            Assert.Equal(tail[i].Primary == 0 ? 14 : 15, ram[0xB4]);
        }
        Assert.Equal(0xCE68, capture.Word(0x013C)); // First descending step after $CE63.
    }

    private sealed class SourceCaptureFactAttribute : FactAttribute
    {
        public SourceCaptureFactAttribute()
        {
            if (!BootstrapGraphicsSource.Available ||
                string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable(X2OpeningCapture.Root)))
                Skip = "Set XSHARP_TEST_ROM_X2 and XSHARP_TEST_X2_OPENING for the startup list comparison.";
        }
    }

    [BizHawkCaptureTheory(X2OpeningCapture.Root)]
    [InlineData("BSNESv115+", "637079014421563283CDED6AEAA0604597B2E33C")]
    public void AssistedServiceBoundariesPreserveAllOrdinaryPassesAndPadPolls(string core, string revision)
    {
        using var capture = X2OpeningCapture.Open(core, revision);
        byte[] ram = capture.Ram;
        // The initial residue is external. The reset clock predicts the first
        // cleared address and registration without importing either observation.
        Assert.True(capture.ReadNext());
        ushort retained = capture.Word(0x1FDE);
        var reset = new X2BootstrapReset(headerMatches: false); // Header is above the captured range.
        while (reset.Control == null)
        {
            reset.AdvanceToDisplay();
            Assert.True(capture.ReadNext());
            Assert.Equal(retained, capture.Word(0x1FDE));
            Assert.Equal(0x2000, capture.Word(0x1FF0));
            Assert.Equal(0x23C0, capture.Word(0x1FF4));
            if (reset.Control == null)
            {
                int first = reset.FirstClearedAddress;
                Assert.NotEqual(0, capture.Word(first - 2));
                Assert.Equal(-1, ram.AsSpan(first, 0x1FDE - first).IndexOfAnyExcept((byte) 0));
            }
        }
        Assert.Equal(2, capture.Frame);
        Assert.Equal(0x81D7, capture.Word(0x32));
        Assert.Equal(0x013F, capture.Word(0x36));
        var boot = reset.Control;
        X2BootstrapListClock? lists = null;
        if (BootstrapGraphicsSource.Available)
        {
            var image = BootstrapGraphicsSource.ReadImage();
            lists = new X2BootstrapListClock(reset, BootstrapGraphicsSource.ReadRequest(image, 0x0F),
                BootstrapGraphicsSource.ReadRequest(image, 0x24), validationWord: 0);
        }
        var displays = lists == null ? new X2BootstrapDisplayControl(reset) : null;
        for (int sample = 2; sample <= 448; sample++)
        {
            if (sample > 2)
            {
                Assert.True(capture.ReadNext());
                // External assistance is confined to the service boundaries below.
                // While the external diagnostic holds the CPU here, normal NMIs
                // are masked. Cold transfers, in contrast, still take controller polls.
                if (boot.Service != X2BootstrapService.Diagnostic)
                {
                    if (lists is { Completed: false })
                        lists.Advance(capture.Input);
                    else if (lists is { AtDiagnostic: false })
                        lists.AdvanceSetup(capture.Input);
                    else if (displays is { AtDiagnostic: false })
                        displays.Advance(capture.Input);
                    else
                    {
                        boot.PostNmi(capture.Input);
                        boot.TryRunPass();
                    }
                }
                switch (boot.Service)
                {
                    case X2BootstrapService.Diagnostic when ram[0x30] == 2:
                        if (capture.Word(0x013C) == 0xCE68)
                            boot.CompleteService(X2BootstrapService.Diagnostic);
                        else
                            boot.YieldDiagnostic();
                        break;
                    case X2BootstrapService.Transfer00 when capture.Word(0x013E) == 0x825F:
                    case X2BootstrapService.Transfer01 when capture.Word(0x013E) == 0x8266:
                    case X2BootstrapService.Transfer02 when capture.Word(0x013E) == 0x8273:
                    case X2BootstrapService.Selector11 when capture.Word(0x013E) == 0x82D1:
                        boot.CompleteService(boot.Service);
                        break;
                }
            }

            if (lists is { AtDiagnostic: false } || displays is { AtDiagnostic: false })
            {
                Assert.Equal((lists?.PalettePending ?? displays!.PalettePending) ? 1 : 0, ram[0xA1]);
                Assert.Equal(lists?.FixedFillMask ?? displays!.FixedFillMask, ram[0xA3]);
            }
            AssertStartupControl(capture, boot);
            if (boot.OpeningReady)
            {
                // $8815 has already changed $B4 by the end of this same sample.
                Assert.Equal(448, sample);
                var opening = new X2OpeningSequenceControl();
                opening.Advance(boot.Pad);
                Assert.Equal(X2OpeningWork.ResetOpening, opening.PendingWork);
                Assert.Equal(opening.Mode, ram[0x38]);
                Assert.Equal(opening.Phase, ram[0x39]);
                Assert.Equal(opening.Scene, ram[0x3A]);
                Assert.Equal(opening.Brightness, ram[0xB4]);
            }
        }
        Assert.True(boot.OpeningReady);
    }

    private static void AssertStartupControl(X2OpeningCapture capture, X2BootstrapControl boot)
    {
        byte[] ram = capture.Ram;
        Assert.Equal(boot.SlotState, ram[0x30]);
        Assert.Equal(boot.Delay, ram[0x31]);
        Assert.Equal(boot.PassCount, ram[0x09CB]);
        Assert.Equal(boot.NmiCount, ram[0x09CF]);
        Assert.Equal(boot.DisplaySignalPending ? 255 : 0, ram[0x09CE]);
        Assert.Equal(0, ram[0x09CC]);
        Assert.Equal(RNG.INITIAL_SEED, capture.Word(0x09D6));
        Assert.Equal(boot.GraphicsRunning ? 3 : 0, ram[0x90]);
        Assert.Equal(boot.GraphicsRunning ? 1 : 0, capture.Word(0xF5));
        if (boot.GraphicsResource is byte resource)
        {
            Assert.Equal(resource, ram[0x98]);
            Assert.Equal(0xB25E, capture.Word(0x92));
        }
        Assert.Equal(boot.UploadBytes == 0 ? 0 : 8, ram[0xA4]);
        if (boot.UploadBytes != 0)
            Assert.Equal(boot.UploadBytes, capture.Word(0x0503));

        Assert.Equal(0, ram[0x1F63]);
        Assert.Equal(X2OpeningCapture.Joy(boot.Pad.Held), capture.Word(0xA8));
        Assert.Equal(X2OpeningCapture.Joy(boot.Pad.Previous), capture.Word(0xAA));
        Assert.Equal(X2OpeningCapture.Joy(boot.Pad.Pressed), capture.Word(0xAC));
        Assert.Equal(boot.SkipMask, ram[0x1FAD]);
        Assert.Equal(boot.ColorMath, ram[0xCA]);
        for (int address = 0xCB; address <= 0xCD; address++)
            Assert.Equal(boot.FixedColor, ram[address]);
        if (!boot.OpeningReady)
            Assert.Equal(boot.Brightness, ram[0xB4]);
    }
}
