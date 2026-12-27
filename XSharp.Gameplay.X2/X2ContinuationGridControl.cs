using XSharp.Engine;

namespace XSharp.Gameplay.X2;

/// <summary>Suspension or external call reached by the route-one task.</summary>
public enum X2ContinuationGridBoundary : byte
{
    SetupList, ActiveYield, Rise, Confirmation, Descent, ForcedBlank, DisplayMask, Clear, InactiveYield, Returned
}

/// <summary>Integer position and group $55 selector, before culling.</summary>
public readonly record struct X2ContinuationGridFigure(byte X, byte Y, byte Pose)
{
    internal static X2ContinuationGridFigure At(int column, int row, byte pose) =>
        new((byte) (56 + 48 * column), (byte) (35 + 40 * row), pose);
}

/// <summary>Cursor record $0D18. The cached row can differ from the scene row.</summary>
public readonly record struct X2ContinuationGridCursor(byte Column, byte Row, X2ContinuationGridFigure Figure,
    ushort ScriptAddress, byte Remaining, bool RequestsDraw)
{
    // $01:8256 and $08:C673. Both group $55 cursor scripts have six
    // six-tick records and loop to their own first entry. A changed pose
    // starts before the same visit's tick, including on hidden visits.
    internal X2ContinuationGridCursor Tick(byte column, byte row, bool requestsDraw)
    {
        bool control = row == 4;
        var figure = control ? new X2ContinuationGridFigure(48, 194, 13)
            : X2ContinuationGridFigure.At(column, row, 14);
        int start = control ? 0xD142 : 0xD156;
        int address = ScriptAddress;
        int remaining = Remaining;
        if (Figure.Pose != figure.Pose)
        {
            address = start;
            remaining = 6;
        }
        if (--remaining == 0)
        {
            remaining = 6;
            address += 3;
            if (address == start + 18)
                address = start;
        }
        return new(control ? Column : column, row, figure, (ushort) address, (byte) remaining, requestsDraw);
    }
}

/// <summary>
/// X2 USA $00:EDCB, opening choice one. The caller supplies the initial
/// sixteen UI ordinals, completion of the setup lists, admitted scheduler
/// passes, any external confirmation result and completion of the WRAM clear.
/// The grid neither interprets progress nor grants entry to a stage.
/// </summary>
public sealed class X2ContinuationGridControl
{
    public const int CellCount = 16;
    private readonly byte[] cells;
    private readonly byte[] displayed = new byte[CellCount];
    public X2ContinuationGridBoundary Boundary { get; private set; } = X2ContinuationGridBoundary.SetupList;
    public byte SetupList { get; private set; } = 0x7C;
    public byte Phase { get; private set; } = 2;
    public byte Delay { get; private set; }
    public byte Brightness { get; private set; }
    public byte Column { get; private set; }
    public byte Row { get; private set; }
    public byte FeedbackSelector { get; private set; }
    public byte Countdown { get; private set; }
    public ReadOnlySpan<byte> Cells => cells;
    public bool HasDisplay => Cursor.Remaining != 0 && Boundary != X2ContinuationGridBoundary.Clear;
    public X2ContinuationGridCursor Cursor { get; private set; }
    public X2ContinuationGridFigure Marker { get; private set; }

    /// <param name="initialCells">UI values for the $EE66 copy from $7E:FFCB, in row order.</param>
    public X2ContinuationGridControl(ReadOnlySpan<byte> initialCells)
    {
        if (initialCells.Length != CellCount)
            throw new ArgumentException("Expected sixteen continuation grid cells.", nameof(initialCells));
        foreach (byte value in initialCells)
            if (value > 7)
                throw new ArgumentOutOfRangeException(nameof(initialCells), "Cell values must be between zero and seven.");
        cells = initialCells.ToArray();
    }

    /// <summary>
    /// Resume after a complete $AFB6 list and its following $815F wait.
    /// Work inside a list may span many scheduler passes and video fields.
    /// </summary>
    public void ResumeAfterList()
    {
        // $EE33..EE72. Only the final return enables the first presentation.
        SetupList = SetupList switch
        {
            0x7C => 0x4A,
            0x4A => 0x56,
            0x56 => 0,
            _ => throw new InvalidOperationException("No grid setup list is pending.")
        };
        if (SetupList == 0)
            Present();
    }

    /// <summary>
    /// One ordinary scheduler pass. Supply the rising edges from the latest
    /// pad poll. A confirmation stops inside this pass until resolved.
    /// </summary>
    public void Advance(Keys pressed)
    {
        if (Delay == 0)
            throw new InvalidOperationException($"No scheduler wait is pending at {Boundary}.");
        if (--Delay != 0)
            return;

        switch (Boundary)
        {
            case X2ContinuationGridBoundary.InactiveYield:
                Boundary = X2ContinuationGridBoundary.Returned; // $EE06
                return;
            case X2ContinuationGridBoundary.ForcedBlank:
                // $EF2B..EF30 sets the three low bits in $A3, then waits again.
                Wait(X2ContinuationGridBoundary.DisplayMask);
                return;
            case X2ContinuationGridBoundary.DisplayMask:
                // $EF34 enters $DA55. The owner schedules the non-atomic clear.
                Boundary = X2ContinuationGridBoundary.Clear;
                return;
        }

        switch (Phase)
        {
            case 2: // $EE73 calls $85F7 synchronously. Hold the display throughout.
                if (Brightness < 15)
                {
                    Brightness++;
                    Wait(X2ContinuationGridBoundary.Rise, 2);
                    return;
                }
                Phase = 4;
                break;
            case 4:
                if (Navigate(pressed))
                {
                    Boundary = X2ContinuationGridBoundary.Confirmation;
                    return;
                }
                break;
            case 6: // $EF13 leaves one so the override survives the descent.
                if (--Countdown == 0)
                {
                    Countdown = 1;
                    Phase = 8;
                }
                break;
            case 8: // $EF1E enters $8619 on the visit after switching phase.
                if (Brightness != 0)
                {
                    Brightness--;
                    Wait(X2ContinuationGridBoundary.Descent, 2);
                }
                else
                {
                    Brightness = 0x80;
                    Wait(X2ContinuationGridBoundary.ForcedBlank);
                }
                return;
            case 10: // $EF38 retains selector nine but lets its count expire.
                if (--Countdown == 0)
                    Phase = 4;
                break;
        }
        Present();
    }

    /// <summary>
    /// Finish the interrupted visit with the result supplied by the owner of
    /// $00:F163. No result is inferred from the input, cells or elapsed time.
    /// </summary>
    public void ResolveConfirmation(bool accepted)
    {
        if (Boundary != X2ContinuationGridBoundary.Confirmation)
            throw new InvalidOperationException("No grid confirmation is pending.");
        FeedbackSelector = (byte) (accepted ? 8 : 9);
        Countdown = 60;
        Phase = (byte) (accepted ? 6 : 10);
        Present();
    }

    /// <summary>Finish $DA55 and schedule the inactive path's final $EE01 yield.</summary>
    public void CompleteClear()
    {
        if (Boundary != X2ContinuationGridBoundary.Clear)
            throw new InvalidOperationException("The grid has not requested its clear.");
        Array.Clear(cells);
        Array.Clear(displayed);
        Phase = Column = Row = FeedbackSelector = Countdown = 0;
        Cursor = default;
        Marker = default;
        Wait(X2ContinuationGridBoundary.InactiveYield);
    }

    /// <summary>Return a logical cell figure. The common feedback override never changes the edited values.</summary>
    public X2ContinuationGridFigure GetCell(int index)
    {
        if (!HasDisplay)
            throw new InvalidOperationException("The continuation grid has no display.");
        if ((uint) index >= CellCount)
            throw new ArgumentOutOfRangeException(nameof(index));
        return X2ContinuationGridFigure.At(index & 3, index >> 2, displayed[index]);
    }

    private bool Navigate(Keys pressed)
    {
        // $F542 tests the row after both vertical edges, before $EE81 wraps
        // either axis. A simultaneous move off the grid ignores both X bits.
        int row = Row;
        if (pressed.HasUp())
            row--;
        if (pressed.HasDown())
            row++;
        if (row is >= 0 and < 4)
        {
            int column = Column;
            if (pressed.HasLeft())
                column--;
            if (pressed.HasRight())
                column++;
            Column = (byte) (column & 3);
        }
        Row = (byte) (row < 0 ? 4 : row == 5 ? 0 : row);

        // $EE9A..EEE2 tests B before Y only on a cell. On row four, B
        // falls through to the Y test. Start still sees any just-made edit.
        if (Row == 4)
            return pressed.HasShot() || pressed.HasStart();
        int index = Row * 4 + Column;
        if (pressed.HasJump())
            cells[index] = (byte) ((cells[index] - 1) & 7);
        else if (pressed.HasShot())
            cells[index] = (byte) ((cells[index] + 1) & 7);
        return pressed.HasStart();
    }

    private void Present()
    {
        // $EDDB..EDF5. $01:82EA forces the *next* row only after the cursor
        // has ticked. $F418 and $F4F5 reassign cell and marker poses each pass.
        bool alternate = Countdown != 0 && FeedbackSelector != 8;
        Cursor = Cursor.Tick(Column, Row, !alternate);
        if (FeedbackSelector == 8)
            Row = 4;
        if (Countdown == 0)
            cells.CopyTo(displayed, 0);
        else
            Array.Fill(displayed, FeedbackSelector);
        Marker = alternate ? new(128, 195, 12) : new(78, 195, 10);
        Wait(X2ContinuationGridBoundary.ActiveYield);
    }

    private void Wait(X2ContinuationGridBoundary boundary, byte delay = 1)
    {
        Boundary = boundary;
        Delay = delay;
    }
}
