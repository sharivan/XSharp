using XSharp.Engine;
using XSharp.Gameplay.X2;
using Xunit;
using Boundary = XSharp.Gameplay.X2.X2ContinuationGridBoundary;

namespace XSharp.Tests;

public sealed class X2ContinuationGridControlTests
{
    private static X2ContinuationGridControl Setup()
    {
        var grid = new X2ContinuationGridControl(new byte[16]);
        foreach (int list in new[] { 0x7C, 0x4A, 0x56 })
        {
            Assert.Equal(Boundary.SetupList, grid.Boundary);
            Assert.Equal(list, grid.SetupList);
            Assert.Equal(2, grid.Phase);
            Assert.False(grid.HasDisplay);
            grid.ResumeAfterList();
        }
        Assert.Equal(Boundary.ActiveYield, grid.Boundary);
        Assert.True(grid.HasDisplay);
        Assert.Equal(0, grid.Brightness);
        Assert.Equal(1, grid.Delay);
        return grid;
    }

    private static X2ContinuationGridControl Ready()
    {
        var grid = Setup();
        for (int i = 0; i < 31; i++)
            grid.Advance(Keys.NONE);
        Assert.Equal(4, grid.Phase);
        return grid;
    }

    [Fact]
    public void SetupUsesAnOwnedCopyOfSixteenUiValuesAndRequiresTheListCompletions()
    {
        Assert.Throws<ArgumentException>(() => new X2ContinuationGridControl(new byte[15]));
        Assert.Throws<ArgumentException>(() => new X2ContinuationGridControl(new byte[17]));
        byte[] initial = new byte[16];
        initial[5] = 8;
        Assert.Throws<ArgumentOutOfRangeException>(() => new X2ContinuationGridControl(initial));
        initial[5] = 7;
        var grid = new X2ContinuationGridControl(initial);
        initial[5] = 0;

        Assert.Throws<InvalidOperationException>(() => grid.Advance(Keys.START));
        Assert.Throws<InvalidOperationException>(() => grid.GetCell(5));
        grid.ResumeAfterList();
        grid.ResumeAfterList();
        grid.ResumeAfterList();
        Assert.Throws<InvalidOperationException>(grid.ResumeAfterList);
        Assert.Throws<ArgumentOutOfRangeException>(() => grid.GetCell(-1));
        Assert.Throws<ArgumentOutOfRangeException>(() => grid.GetCell(16));
        Assert.Equal(7, grid.Cells[5]);
        Assert.Equal(new X2ContinuationGridFigure(104, 75, 7), grid.GetCell(5));
        Assert.Equal(new X2ContinuationGridFigure(200, 155, 0), grid.GetCell(15));
        Assert.Equal(new X2ContinuationGridFigure(78, 195, 10), grid.Marker);
    }

    [Fact]
    public void RiseFreezesDisplayAndTheCompletionPassIgnoresInput()
    {
        var grid = Setup();
        var before = grid.Cursor;
        Assert.Equal(new X2ContinuationGridFigure(56, 35, 14), before.Figure);
        Assert.Equal(0xD156, before.ScriptAddress);
        Assert.Equal(5, before.Remaining);
        for (int pass = 1; pass <= 30; pass++)
        {
            grid.Advance(Keys.START | Keys.DOWN);
            Assert.Equal(Boundary.Rise, grid.Boundary);
            Assert.Equal(2, grid.Phase);
            Assert.Equal((pass + 1) / 2, grid.Brightness);
            Assert.Equal(1 + pass % 2, grid.Delay);
            Assert.Equal(before, grid.Cursor);
        }

        var pad = new X2OpeningPad().Poll(Keys.START | Keys.RIGHT | Keys.SHOT);
        grid.Advance(pad.Pressed);
        Assert.Equal(4, grid.Phase);
        Assert.Equal(4, grid.Cursor.Remaining);
        grid.Advance(pad.Poll(pad.Held).Pressed);
        Assert.Equal(Boundary.ActiveYield, grid.Boundary);
        Assert.Equal(0, grid.Column);
        Assert.Equal(0, grid.Cells[0]);
        Assert.Equal(3, grid.Cursor.Remaining);
    }

    [Fact]
    public void HorizontalEligibilityUsesTheIntermediateRowForEveryDirectionCombination()
    {
        // Exhaust the same legal domain as test_x2_bank00_route.py.
        for (int row = 0; row < 5; row++)
        for (int column = 0; column < 4; column++)
        for (int bits = 0; bits < 16; bits++)
        {
            var grid = Ready();
            for (int x = 0; x < column; x++)
                grid.Advance(Keys.RIGHT);
            for (int y = 0; y < row; y++)
                grid.Advance(Keys.DOWN);
            var keys = (Keys) bits;
            int yStep = (keys.HasDown() ? 1 : 0) - (keys.HasUp() ? 1 : 0);
            int xStep = (keys.HasRight() ? 1 : 0) - (keys.HasLeft() ? 1 : 0);
            int target = row + yStep;
            int expectedX = target is >= 0 and < 4 ? (column + xStep + 4) % 4 : column;
            int expectedY = (target + 5) % 5;
            grid.Advance(keys);
            Assert.Equal(expectedX, grid.Column);
            Assert.Equal(expectedY, grid.Row);
            Assert.Equal(expectedY == 4 ? 48 : 56 + 48 * expectedX, grid.Cursor.Figure.X);
            Assert.Equal(expectedY == 4 ? 194 : 35 + 40 * expectedY, grid.Cursor.Figure.Y);
        }
    }

    [Theory]
    [InlineData(Keys.JUMP, 7, false)]
    [InlineData(Keys.SHOT, 1, false)]
    [InlineData(Keys.SHOT | Keys.JUMP, 7, false)]
    [InlineData(Keys.SHOT | Keys.JUMP | Keys.START, 7, true)]
    [InlineData(Keys.SHOT | Keys.START, 1, true)]
    [InlineData(Keys.START, 0, true)]
    [InlineData(Keys.SELECT | Keys.DASH | Keys.WEAPON | Keys.LWS | Keys.RWS, 0, false)]
    public void EditsUseTheMovedCellAndPrecedeStart(Keys action, int expected, bool submit)
    {
        var grid = Ready();
        grid.Advance(Keys.DOWN | Keys.LEFT | action);
        Assert.Equal(3, grid.Column);
        Assert.Equal(1, grid.Row);
        for (int i = 0; i < 16; i++)
            Assert.Equal(i == 7 ? expected : 0, grid.Cells[i]);
        Assert.Equal(submit ? Boundary.Confirmation : Boundary.ActiveYield, grid.Boundary);
    }

    [Theory]
    [InlineData(Keys.JUMP, false)]
    [InlineData(Keys.SHOT, true)]
    [InlineData(Keys.JUMP | Keys.SHOT, true)]
    [InlineData(Keys.START, true)]
    [InlineData(Keys.START | Keys.JUMP, true)]
    [InlineData(Keys.SELECT | Keys.LEFT, false)]
    public void ControlRowCanSubmitWithYOrStartAndNeverEdits(Keys action, bool submit)
    {
        var grid = Ready();
        grid.Advance(Keys.UP | action);
        Assert.Equal(4, grid.Row);
        Assert.Equal(0, grid.Column);
        Assert.Equal(new byte[16], grid.Cells.ToArray());
        Assert.Equal(submit ? Boundary.Confirmation : Boundary.ActiveYield, grid.Boundary);
    }

    [Fact]
    public void EditsWrapWithoutRepeatingOnAHeldButton()
    {
        var pad = new X2OpeningPad();
        var grid = Ready();
        for (int edit = 1; edit <= 8; edit++)
        {
            pad = pad.Poll(Keys.SHOT);
            grid.Advance(pad.Pressed);
            pad = pad.Poll(Keys.SHOT);
            grid.Advance(pad.Pressed);
            Assert.Equal(edit % 8, grid.Cells[0]);
            pad = pad.Poll(Keys.NONE);
            grid.Advance(pad.Pressed);
        }
    }

    [Fact]
    public void CursorClockLoopsAcrossGridMotionAndRestartsOnlyWhenCrossingTheControlRow()
    {
        var grid = Ready();
        for (int tick = 1; tick <= 36; tick++)
        {
            grid.Advance(tick == 1 ? Keys.DOWN : Keys.RIGHT);
            int elapsed = (tick + 2) % 36; // Setup and the completed rise each ticked once.
            Assert.Equal(0xD156 + 3 * (elapsed / 6), grid.Cursor.ScriptAddress);
            Assert.Equal(6 - elapsed % 6, grid.Cursor.Remaining);
        }
        grid.Advance(Keys.DOWN);
        grid.Advance(Keys.DOWN);
        grid.Advance(Keys.DOWN);
        Assert.Equal(new X2ContinuationGridFigure(48, 194, 13), grid.Cursor.Figure);
        Assert.Equal(0xD142, grid.Cursor.ScriptAddress);
        Assert.Equal(5, grid.Cursor.Remaining);
        grid.Advance(Keys.LEFT);
        Assert.Equal(4, grid.Cursor.Remaining);
        grid.Advance(Keys.DOWN);
        Assert.Equal(0xD156, grid.Cursor.ScriptAddress);
        Assert.Equal(5, grid.Cursor.Remaining);
    }

    [Fact]
    public void ExternalRejectionSuppressesSubmissionButKeepsTickingAndRestoresTheEditedCells()
    {
        var grid = Ready();
        Assert.Throws<InvalidOperationException>(() => grid.ResolveConfirmation(false));
        var cursor = grid.Cursor;
        grid.Advance(Keys.RIGHT | Keys.JUMP | Keys.START);
        Assert.Equal(Boundary.Confirmation, grid.Boundary);
        Assert.Equal(4, grid.Phase);
        Assert.Equal(0, grid.Countdown);
        Assert.Equal(cursor, grid.Cursor);
        Assert.Equal(7, grid.Cells[1]);
        Assert.Equal(0, grid.GetCell(1).Pose);
        Assert.Throws<InvalidOperationException>(() => grid.Advance(Keys.NONE));

        grid.ResolveConfirmation(false);
        Assert.Throws<InvalidOperationException>(() => grid.ResolveConfirmation(true));
        Assert.Equal(10, grid.Phase);
        Assert.Equal(60, grid.Countdown);
        Assert.False(grid.Cursor.RequestsDraw);
        Assert.Equal(3, grid.Cursor.Remaining);
        Assert.Equal(new X2ContinuationGridFigure(128, 195, 12), grid.Marker);
        for (int pass = 1; pass <= 59; pass++)
        {
            grid.Advance(Keys.START | Keys.RIGHT);
            Assert.Equal(10, grid.Phase);
            Assert.Equal(60 - pass, grid.Countdown);
            Assert.Equal(1, grid.Column);
            Assert.False(grid.Cursor.RequestsDraw);
            Assert.Equal(9, grid.GetCell(1).Pose);
            Assert.Equal(9, grid.GetCell(15).Pose);
        }
        grid.Advance(Keys.START | Keys.LEFT);
        Assert.Equal(4, grid.Phase);
        Assert.Equal(Boundary.ActiveYield, grid.Boundary);
        Assert.Equal(0, grid.Countdown);
        Assert.Equal(9, grid.FeedbackSelector);
        Assert.Equal(7, grid.GetCell(1).Pose);
        Assert.Equal(0, grid.GetCell(15).Pose);
        Assert.True(grid.Cursor.RequestsDraw);
        Assert.Equal(0xD156 + 3 * 4, grid.Cursor.ScriptAddress);
        Assert.Equal(new X2ContinuationGridFigure(78, 195, 10), grid.Marker);
        grid.Advance(Keys.SHOT | Keys.START);
        Assert.Equal(0, grid.Cells[1]);
        Assert.Equal(Boundary.Confirmation, grid.Boundary);
    }

    [Fact]
    public void ExternalAcceptanceMovesTheGlobalRowAfterTheDrawAndRetainsOneUntilClear()
    {
        var grid = Ready();
        grid.Advance(Keys.RIGHT | Keys.DOWN | Keys.START);
        grid.ResolveConfirmation(true);
        Assert.Equal(6, grid.Phase);
        Assert.Equal(60, grid.Countdown);
        Assert.Equal(4, grid.Row);
        Assert.Equal(1, grid.Cursor.Row);
        Assert.Equal(new X2ContinuationGridFigure(104, 75, 14), grid.Cursor.Figure);
        Assert.Equal(new X2ContinuationGridFigure(78, 195, 10), grid.Marker);
        for (int pass = 1; pass <= 60; pass++)
        {
            grid.Advance(Keys.START | Keys.UP | Keys.SHOT);
            Assert.Equal(pass == 60 ? 8 : 6, grid.Phase);
            Assert.Equal(pass == 60 ? 1 : 60 - pass, grid.Countdown);
            Assert.Equal(8, grid.GetCell(0).Pose);
            Assert.Equal(new X2ContinuationGridFigure(48, 194, 13), grid.Cursor.Figure);
            Assert.True(grid.Cursor.RequestsDraw);
        }

        var cursor = grid.Cursor;
        for (int pass = 1; pass <= 30; pass++)
        {
            grid.Advance(Keys.NONE);
            Assert.Equal(Boundary.Descent, grid.Boundary);
            Assert.Equal(15 - (pass + 1) / 2, grid.Brightness);
            Assert.Equal(1 + pass % 2, grid.Delay);
            Assert.Equal(cursor, grid.Cursor);
            Assert.Equal(1, grid.Countdown);
        }
        grid.Advance(Keys.NONE);
        Assert.Equal(0x80, grid.Brightness);
        Assert.Equal(Boundary.ForcedBlank, grid.Boundary);
        grid.Advance(Keys.NONE);
        Assert.Equal(Boundary.DisplayMask, grid.Boundary);
        Assert.Throws<InvalidOperationException>(grid.CompleteClear);
        grid.Advance(Keys.NONE);
        Assert.Equal(Boundary.Clear, grid.Boundary);
        Assert.False(grid.HasDisplay);
        Assert.Throws<InvalidOperationException>(() => grid.Advance(Keys.NONE));
        grid.CompleteClear();
        Assert.Equal(Boundary.InactiveYield, grid.Boundary);
        Assert.False(grid.HasDisplay);
        Assert.Equal(0, grid.Phase);
        Assert.Equal(0, grid.Countdown);
        Assert.Equal(0, grid.FeedbackSelector);
        Assert.Equal(new byte[16], grid.Cells.ToArray());
        grid.Advance(Keys.NONE);
        Assert.Equal(Boundary.Returned, grid.Boundary);
        Assert.Throws<InvalidOperationException>(() => grid.Advance(Keys.NONE));
    }

    // Component regression with observed external boundaries. Setup-list
    // completion, the result of $F163, the post-entry inventory and the end
    // of $DA55 are supplied. The stage gate resumes after the reset wait.
    // All controller input comes from the BK2. Between those boundaries we
    // require consecutive scheduler passes, with no clock or state correction.
    [BizHawkCaptureTheory(X2OpeningCapture.Root)]
    [InlineData("BSNESv115+", "637079014421563283CDED6AEAA0604597B2E33C")]
    public void CapturedGridMatchesWithObservedListResultAndClearBoundaries(string core, string revision)
    {
        using var capture = X2OpeningCapture.Open(core, revision);
        var grid = new X2ContinuationGridControl(new byte[16]);
        var pad = new X2OpeningPad();
        int previousPass = -1;
        bool resumeList = false;
        X2ContinuationStageTransition? transition = null;
        while (capture.ReadNext())
        {
            byte[] ram = capture.Ram;
            pad = pad.Poll(capture.Input);
            if (previousPass < 0)
            {
                if (ram[0x3C] != 1 || capture.Word(0x1E58) != 0x201 || capture.Word(0x1F22) != 0x404 || ram[0xD19] != 0)
                    continue;
            }
            else if (grid.Boundary == Boundary.SetupList)
            {
                if (resumeList)
                    grid.ResumeAfterList();
            }
            else if (grid.Boundary == Boundary.Clear)
            {
                // The clear crosses an interrupt without another task pass.
                Assert.Equal(previousPass, ram[0x9CB]);
                Assert.Equal(0, ram[0x1E58]);
                grid.CompleteClear();
            }
            else
            {
                Assert.Equal((previousPass + 1) & 255, ram[0x9CB]);
                if (transition == null)
                    grid.Advance(pad.Pressed);
                else
                    transition.Advance();
                if (grid.Boundary == Boundary.Confirmation)
                {
                    Assert.Equal(grid.Cells.ToArray(), ram.AsSpan(0x1E74, 16).ToArray());
                    Assert.True(ram[0x1E98] is 8 or 9);
                    bool accepted = ram[0x1E98] == 8;
                    grid.ResolveConfirmation(accepted);
                    if (accepted)
                        transition = new(grid, ram.AsSpan(X2StageProgress.Address, X2StageProgress.ByteCount));
                }
            }
            previousPass = ram[0x9CB];
            CheckPad(pad, ram);
            if (transition != null)
                Assert.Equal(transition.EntryBytes.ToArray(), ram[0x1FAD..0x1FDA]);
            if (transition?.Handoff is { } progress)
            {
                Assert.Equal(progress.Selector.Mode, ram[0xD1]);
                Assert.Equal(progress.Selector.Submode, ram[0xD2]);
                Assert.Equal(new X2StageWork(X2StageService.DisplayList, 0x2E),
                    Assert.IsType<X2StageWork>(progress.Selector.PendingWork));
                Assert.Equal(0x40, progress.Route.Gate);
                Assert.Equal(0x21, progress.Route.WeaponMask);
                Assert.Equal(2, progress.Lives);
                Assert.Equal(0x42, progress.Armor);
                Assert.Equal(18, progress.MaxHealth);
                Assert.Equal(new byte[] { 0x80, 0, 0, 0 }, progress.SubTanks.ToArray());
                CheckSelectorSetup(progress, capture, pad);
                break;
            }
            if (grid.Boundary == Boundary.Returned)
            {
                CheckPostGridSetup(Assert.IsType<X2ContinuationStageTransition>(transition), capture);
                continue;
            }

            Assert.Equal(grid.Phase == 0 ? 0 : 1, ram[0x1E58]);
            Assert.Equal(grid.Phase, ram[0x1E59]);
            Assert.Equal(grid.Column, ram[0x1E5C]);
            Assert.Equal(grid.Row, ram[0x1E5F]);
            Assert.Equal(grid.FeedbackSelector, ram[0x1E98]);
            Assert.Equal(grid.Countdown, ram[0x1E99]);
            Assert.Equal(grid.Brightness, ram[0xB4]);
            Assert.Equal(grid.Cells.ToArray(), ram.AsSpan(0x1E74, 16).ToArray());
            if (grid.Boundary == Boundary.SetupList)
            {
                // Saved return PC after the three explicit waits at $EE38,
                // $EE40 and $EE48. Nested list work has its own suspensions.
                int listReturn = grid.SetupList switch { 0x7C => 0xEE3A, 0x4A => 0xEE42, 0x56 => 0xEE4A, _ => -1 };
                resumeList = ram[0x30] == 2 && capture.Word(capture.Word(0x34) + 4) == listReturn;
                Assert.Equal(0, ram[0xD19]);
                continue;
            }
            if (grid.Boundary == Boundary.Clear)
            {
                Assert.Equal(3, ram[0x30]);
                Assert.False(grid.HasDisplay);
                Assert.Equal(0, ram[0xD19]); // Record cleared before the higher grid page.
                continue;
            }

            int expectedReturn = grid.Boundary switch
            {
                Boundary.ActiveYield => 0xEDF7,
                Boundary.Rise => 0x8615,
                Boundary.Descent => 0x8637,
                Boundary.ForcedBlank => 0xEF2A,
                Boundary.DisplayMask => 0xEF32,
                Boundary.InactiveYield => 0xEE03,
                _ => throw new InvalidOperationException($"Unexpected wait at {grid.Boundary}.")
            };
            Assert.Equal(2, ram[0x30]);
            Assert.Equal(grid.Delay, ram[0x31]);
            Assert.Equal(expectedReturn, capture.Word(capture.Word(0x34) + 4));
            if (grid.Boundary == Boundary.DisplayMask)
                Assert.Equal(7, ram[0xA3] & 7);
            Assert.Equal(grid.HasDisplay ? 1 : 0, ram[0xD19]);
            if (grid.HasDisplay)
                CheckDisplay(grid, capture);
        }
        Assert.NotNull(transition?.Handoff);
        Assert.Equal(Boundary.Returned, grid.Boundary);
    }

    private static void CheckPostGridSetup(X2ContinuationStageTransition transition, X2OpeningCapture capture)
    {
        byte[] ram = capture.Ram;
        Assert.Equal(2, ram[0x30]);
        Assert.Equal(transition.SetupDelay, ram[0x31]);
        Assert.Equal(0x96D0, capture.Word(capture.Word(0x34) + 4));

        var expected = new byte[8192];
        transition.ApplySetup(expected);
        Assert.Equal(expected[0xD0..0xD3], ram[0xD0..0xD3]);
        Assert.Equal(expected[0xB5..0xC3], ram[0xB5..0xC3]);
        Assert.Equal(expected[0xC5..0xC7], ram[0xC5..0xC7]);
        Assert.Equal(expected[0xC9..0xCF], ram[0xC9..0xCF]);
        Assert.Equal(expected[0x9D8..0x1F76], ram[0x9D8..0x1F76]);
        foreach (int address in new[] { 0xA3, 0xE4, 0xE6, 0x1FA8, 0x1FA9 })
            Assert.Equal(expected[address], ram[address]);
        for (int address = 0x8D1; address <= 0x8FB; address += 7)
            Assert.Equal(expected[address], ram[address]);
    }

    private static void CheckPad(X2OpeningPad pad, byte[] ram)
    {
        Assert.Equal(0, ram[0x1F63]);
        Assert.Equal(HighByte(pad.Held), ram[0xA9]);
        Assert.Equal(HighByte(pad.Previous), ram[0xAB]);
        Assert.Equal(HighByte(pad.Pressed), ram[0xAD]);
    }

    // The service boundaries come from the observed task returns. This
    // covers the gap up to the selector's first phase-two observation,
    // including every field inside long-running commands.
    private static void CheckSelectorSetup(X2StageProgress progress, X2OpeningCapture capture, X2OpeningPad pad)
    {
        ReadOnlySpan<byte> lists = [0x2E, 0x72, 0x40, 0x20, 0x44, 0x42, 0x7A, 0x80];
        byte[] ram = capture.Ram;
        var selector = progress.Selector;
        int completed = 0;
        bool resume = false;
        while (selector.PendingWork.HasValue)
        {
            // $8105 advances on a new scheduler pass. A running slot
            // can span multiple observations without another admission.
            int expectedPass = ram[0x9CB] + (ram[0x30] == 3 ? 0 : 1);
            Assert.True(capture.ReadNext());
            pad = pad.Poll(capture.Input);
            CheckPad(pad, ram);
            Assert.Equal(expectedPass & 255, ram[0x9CB]);
            Assert.Equal(progress.Bytes.ToArray(), ram[0x1FAD..0x1FDA]);
            if (resume)
            {
                selector.CompleteWork(selector.PendingWork.Value);
                completed++;
                resume = false;
            }

            var work = Assert.IsType<X2StageWork>(selector.PendingWork);
            bool suspended = ram[0x30] == 2;
            Assert.True(suspended || ram[0x30] == 3);
            int savedReturn = suspended ? capture.Word(capture.Word(0x34) + 4) : 0;
            if (completed < lists.Length)
            {
                Assert.Equal(new X2StageWork(X2StageService.DisplayList, lists[completed]), work);
                if (suspended && savedReturn != 0xAFD9)
                {
                    // $BCA9..BCE1 yields once after each $AFB6 list.
                    Assert.Equal(0xBCAB + 8 * completed, savedReturn);
                    resume = true;
                }
            }
            else
            {
                Assert.Equal(new X2StageWork(X2StageService.SetupCommand, 0x1D), work);
                if (suspended)
                {
                    Assert.Equal(0x9640, savedReturn);
                    selector.CompleteWork(work);
                }
            }
            Assert.Equal(selector.Mode, ram[0xD1]);
            Assert.Equal(selector.Submode, ram[0xD2]);
            Assert.Equal(selector.Phase, ram[0x1E59]);
            Assert.Equal(selector.Cursor, ram[0x1E81]);
            Assert.Equal(selector.PreviousCursor, ram[0x1E82]);
            Assert.Equal(selector.WeaponCount, ram[0x1E84]);
        }
        Assert.Equal(lists.Length, completed);
        Assert.Equal(2, selector.Phase);
    }

    private static int HighByte(Keys keys) =>
        (keys.HasRight() ? 1 : 0) | (keys.HasLeft() ? 2 : 0) |
        (keys.HasDown() ? 4 : 0) | (keys.HasUp() ? 8 : 0) |
        (keys.HasStart() ? 16 : 0) | (keys.HasSelect() ? 32 : 0) |
        (keys.HasShot() ? 64 : 0) | (keys.HasJump() ? 128 : 0);

    private static void CheckDisplay(X2ContinuationGridControl grid, X2OpeningCapture capture)
    {
        byte[] ram = capture.Ram;
        var cursor = grid.Cursor;
        Assert.Equal(cursor.Column, ram[0xD1C]);
        Assert.Equal(cursor.Row, ram[0xD1F]);
        Assert.Equal(cursor.Figure.X, capture.Word(0xD1D));
        Assert.Equal(cursor.Figure.Y, capture.Word(0xD20));
        Assert.Equal(cursor.Figure.Pose, ram[0xD23]);
        Assert.Equal(cursor.Remaining, ram[0xD2B]);
        Assert.Equal(cursor.ScriptAddress, capture.Word(0xD2C));

        for (int i = 0; i <= 16; i++)
        {
            int slot = 0x1818 + i * 32;
            var figure = i == 16 ? grid.Marker : grid.GetCell(i);
            Assert.Equal(1, ram[slot + 1]);
            Assert.Equal(figure.X, capture.Word(slot + 5));
            Assert.Equal(figure.Y, capture.Word(slot + 8));
            Assert.Equal(0x55, ram[slot + 0x16]);
            Assert.Equal(0x80 | figure.Pose, ram[slot + 0x17]);
            if (i != 16)
            {
                Assert.Equal(i, ram[slot + 0xB]);
                Assert.Equal(i / 4, ram[slot + 7]);
            }
        }
    }
}
