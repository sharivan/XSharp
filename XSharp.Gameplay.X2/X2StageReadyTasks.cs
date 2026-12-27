using XSharp.Engine.Demos;

namespace XSharp.Gameplay.X2;

/// <summary>Caller-owned load jobs and the two metadata banks needed by the $33 tasks.</summary>
public readonly record struct X2StageEntrySource(X2OpeningPointSource Point, ReadOnlyMemory<byte> Bank05,
    ReadOnlyMemory<byte> Bank06);

public readonly record struct X2StagePaletteState(byte Selector, byte Routine, ushort Instruction, byte Remaining);

/// <summary>
/// $98B9..98C1 on the reviewed first stage-five entry. The small pool has
/// the two distinct $33 placements followed by the allocated READY task.
/// Camera and palette producers share the scheduler's normal NMI.
/// </summary>
internal sealed class X2StageReadyTasks
{
    private readonly X2StageEntryControl control;
    private readonly ReadOnlyMemory<byte> bank05, bank06;
    private readonly X2GraphicsTransferQueue graphics = new();
    private X2PaletteUploadTask[] tasks = [];
    private X2StagePaletteState[] states = [];
    private bool initialized;

    public X2CameraTileQueue Tiles { get; } = new();
    public int PaletteRequests { get; private set; }
    public ReadOnlySpan<X2StagePaletteState> Palettes => states;
    public ushort BackgroundY { get; private set; }
    public ushort PreviousBackgroundY { get; private set; }

    public X2StageReadyTasks(X2StageEntryControl control, X2StageEntrySource source)
    {
        if (source.Bank05.Length != 0x8000 || source.Bank06.Length != 0x8000)
            throw new ArgumentException("Supply X2 banks 05 and 06 for the stage-five READY tasks.", nameof(source));
        this.control = control;
        bank05 = source.Bank05;
        bank06 = source.Bank06;
        PreviousBackgroundY = BackgroundY = control.BackgroundStart;
    }

    public void CollectPlacements()
    {
        var selectors = control.PaletteSelectors;
        if (tasks.Length == selectors.Length)
            return;
        if (tasks.Length != 0 || selectors.Length != 2 || selectors[0] == selectors[1])
            throw new NotSupportedException("Unexpected small-pool occupancy during the X2 stage-five preload.");
        tasks = [new(selectors[0]), new(selectors[1])];
        states = [new(selectors[0], 0, 0, 0), new(selectors[1], 0, 0, 0)];
    }

    public void Acknowledge()
    {
        Tiles.Clear();
        graphics.Acknowledge();
        PaletteRequests = 0;
    }

    public int Visit(X2StageOpening before)
    {
        if (!before.HasReady || tasks.Length != 2 || control.PlayerPoint is not { } player)
            throw new InvalidOperationException("Uninitialized X2 READY pool.");

        Span<int> handlers = stackalloc int[3];
        for (int i = 0; i < tasks.Length; i++)
        {
            var task = tasks[i];
            if (!initialized)
            {
                // $01:F1C6..F1F9. Forty visits, one self and two other
                // occupied slots. Both other keys differ from this one.
                handlers[i] = 76 + 46 + 40 * 180 - 6 + 110 + 2 * 210 + 172;
            }
            else
            {
                var work = task.Visit(graphics, bank05.Span, bank06.Span, 5, player.X, player.Y, control.Health);
                handlers[i] = work.IntrinsicMasterCycles;
                if (work.Posted)
                    PaletteRequests++;
            }
            states[i] = new(task.Selector, task.Instruction == 0 ? (byte) 2 : (byte) 4, task.Instruction, task.Remaining);
        }
        handlers[2] = ReadyWork(before);
        int clocks = X2SmallObjectWorkPlanner.ScanNormal(handlers);

        ushort y = control.CameraY;
        if (!initialized)
        {
            // $DE1A copies both axes and applies the default follow speeds.
            // $E166 has four equal limits. There is no shake or movement.
            clocks += 250 + 668 + 1002 + Tiles.AppendLayer(0, y, 0, y);
            initialized = true;
        }
        else
        {
            var foreground = X2TrackingCameraWorkPlanner.AppendForeground(Tiles, control.Bounds,
                0, y, player.X, player.Y, player.X, player.Y);
            if (foreground.X != 0 || foreground.Y != y || foreground.PlayerX != player.X)
                throw new NotSupportedException("Unexpected X2 camera motion before the player request.");
            clocks += foreground.IntrinsicMasterCycles;
            control.Bounds.CompleteUpdate(0, y, player.X, player.Y, player.X, player.Y);
        }

        PreviousBackgroundY = BackgroundY;
        var background = Tiles.AppendHalfSpeedBackground(0, BackgroundY, 0, y, offsetY: control.BackgroundOffset);
        BackgroundY = background.Y;
        return clocks + background.IntrinsicMasterCycles;
    }

    private static int ReadyWork(X2StageOpening before)
    {
        // $01:EABF..EB0C and the same $08:C690 / $08:C673 / $00:D859
        // paths as X2SmallObjectWorkPlanner. READY is the only submission.
        if (before.Script == 0)
            return 636 + 1178;
        if (before.DisplayDelay != 0)
            return 186;
        if (before.Remaining == 1)
            return 182 + 202; // $DB5C release
        int low = (before.Script + 3) & 255;
        int animation = before.Ticks > 1 ? 232 : 806 + (low == 255 ? 12 : low == 254 ? 6 : 0);
        return 250 + animation + 842;
    }
}
