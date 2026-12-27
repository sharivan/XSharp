using XSharp.Engine;
using XSharp.Engine.Parity;
using Resume = XSharp.Gameplay.X2.X2BootstrapControl.Resume;

namespace XSharp.Gameplay.X2;

public enum X2BootstrapBoundary : byte
{
    Field, Port, Opening
}

/// <summary>
/// Cold X2 USA continuation from an external diagnostic return at $CE63 to
/// the jump at $835C. Port comparisons and pending command readiness are
/// required inputs. Each interrupted comparison resumes its remaining CPU
/// work without admitting a second slot-zero pass.
/// </summary>
public sealed class X2BootstrapColdClock : IX2PortTransferOwner
{
    private enum Step : byte { Ordinary, Compare, Return }

    // Empty ordinary slots, the $812B acknowledgement, then empty slot six.
    private const int Acknowledge = 1236 + 32;
    private const int AfterPost = 134 - 32;
    private const int EmptyTail = Acknowledge + AfterPost;
    private const int Decrement = 110 + 30 + 4 * 16 + 44 + 16; // $8100..8116, delay > 1
    private const int Wait = 46 + 314;
    private const int CountedWait = 16 + 46 + 304;
    private const int FallStep = 22 + 24 + 16 + 16 + 24 + 24 + 14 + 24 + 22 + 24 + 14 + 46 + 304;
    private const int FallRelease = 22 + 24 + 16 + 22 + 16 + 24 + 24 + 314;
    private const int QueueTail = 32 + 38 + 14 + 38 + 14 + 14 + 14 + 16 + 32 + 42; // $850B..851D
    private const int Wrapper = 46 + 22 + 16 + 22 + QueueTail; // $84E9 or $84F5
    private const int Ramp = 14 + 16 + 14 + 16 + 3 * 24 + CountedWait;
    private const int Restore = 16 + 24 + 24 + 16 + 14 + 14; // $832B..8334
    private const int Copy = 22 + 32 + 24 + 16 + 14 + 16
        + 32 * (32 + 38 + 14 + 14 + 16 + 22) - 6 + 24 + 24 + 16 + 46 + 304;

    private readonly X2BootstrapControl boot;
    private readonly SnesNtscCpuClock clock;
    private int headerDifferences;
    private byte settingCommand;
    private readonly Queue<byte> commands = new();
    private X2PortInterruptClock? transfer;
    private Step step;
    private int remaining;
    private bool crossedInTail;
    private byte[] tiles = [];

    public X2BootstrapBoundary Boundary { get; private set; }
    public X2PortComparison? PortComparison =>
        Boundary == X2BootstrapBoundary.Port ? transfer!.Comparison : null;
    public X2PortTransferPoll? PortPoll => Boundary == X2BootstrapBoundary.Port ? transfer!.Boundary : null;
    public byte? PendingCommand => step == Step.Ordinary && commands.TryPeek(out byte command) ? command : null;
    public bool FixedFillsPending { get; private set; }
    public bool PalettePending { get; private set; }
    public ReadOnlySpan<byte> PendingTiles => tiles;

    internal bool WillResume(Resume continuation) => Boundary == X2BootstrapBoundary.Field &&
        step == Step.Ordinary && !boot.BrightnessActive && boot.Delay == 1 && boot.Continuation == continuation;

    internal byte[] SnapshotCommands() => commands.ToArray();

    /// <summary>
    /// Supply the absolute clock at the normal diagnostic return, the number
    /// of unequal bytes in the retained 32-byte header, and the resulting
    /// setting used at $82B9. This path assumes an initially clear cold marker.
    /// </summary>
    public X2BootstrapColdClock(X2BootstrapControl boot, SnesNtscCpuClock clock, int headerDifferences,
        byte settingCommand) : this(boot, clock, (headerDifferences, settingCommand))
    {
    }

    internal X2BootstrapColdClock(X2BootstrapControl boot, SnesNtscCpuClock clock,
        (int Differences, byte Command)? header)
    {
        ArgumentNullException.ThrowIfNull(boot);
        ArgumentNullException.ThrowIfNull(clock);
        long origin = clock.MasterCycles - clock.HorizontalMasterCycles;
        if ((clock.MasterCycles & 1) != 0 || (origin & 3) != 0 || origin < clock.Scanline * 1364)
            throw new ArgumentException("Expected an aligned power-relative NTSC clock.", nameof(clock));
        if (boot.Service != X2BootstrapService.Diagnostic || boot.ColdMarker != 0)
            throw new InvalidOperationException("Expected the cold return to $CE63.");
        this.boot = boot;
        this.clock = clock;
        if (header is { } known)
            SupplyHeader(known.Differences, known.Command);
        else if (boot.HeaderKnown)
            throw new ArgumentException("Supply the difference count and command for the known header.", nameof(header));
        // $CE63 LDX #1, TXY and JSR $861F. The last display post still
        // belongs to this pass until the first fade step has suspended.
        RunBusy(16 + 14 + 46 + FallStep + Acknowledge, Step.Return);
    }

    internal void SupplyHeader(int headerDifferences, byte settingCommand)
    {
        if (headerDifferences is < 0 or > 32)
            throw new ArgumentOutOfRangeException(nameof(headerDifferences));
        boot.SetHeaderDecision(headerDifferences == 0);
        this.headerDifferences = headerDifferences;
        this.settingCommand = settingCommand;
    }

    /// <summary>Supply the result of the pending port comparison exactly once.</summary>
    public void AdvancePort(bool acknowledged)
    {
        if (Boundary != X2BootstrapBoundary.Port)
            throw new InvalidOperationException("No port comparison is pending.");
        transfer!.Advance(acknowledged);
        RunBusy(0, Step.Compare);
    }

    /// <summary>Supply readiness only for an ordinary NMI with a pending command.</summary>
    public void AdvanceField(Keys sample, bool? commandReady = null)
    {
        if (Boundary != X2BootstrapBoundary.Field || commandReady.HasValue != PendingCommand.HasValue)
            throw new InvalidOperationException("Expected a display and the requested command status.");
        if (step != Step.Ordinary)
        {
            if (transfer is { AwaitingNmi: true })
                transfer.ResumeInterrupt();
            else
                X2OpeningWorkClock.BusyNmi(clock);
            boot.PostNmi(sample);
            RunBusy(remaining, step);
            return;
        }

        if (boot.ColdMarker != 0 && (WillResume(Resume.ReadMarker) || WillResume(Resume.CheckTransfers)))
            throw new InvalidOperationException("A changed cold marker requires the alternate startup path.");
        if (!boot.HeaderKnown && WillResume(Resume.CheckHeader))
            throw new InvalidOperationException("The next admission needs the retained header comparison.");

        int residual = crossedInTail ? 0 : X2BootstrapListClock.WaitForDisplay(clock);
        crossedInTail = false;
        var audio = new X2NmiAudioState(commandReady.HasValue, commandReady == true, PendingCommand.GetValueOrDefault());
        X2OpeningWorkClock.NormalNmi(clock, [], tiles, PalettePending, FixedFillsPending, audio);
        clock.AdvanceCpuWork(residual);
        if (commandReady == true)
            commands.Dequeue();
        tiles = [];
        FixedFillsPending = PalettePending = false;
        boot.PostNmi(sample);
        Admit();
    }

    private void Admit()
    {
        var next = boot.Continuation;
        byte delay = boot.Delay;
        byte previous = boot.Brightness;
        bool fading = boot.BrightnessActive;
        if (!boot.TryRunPass())
            throw new InvalidOperationException("Expected an ordinary startup pass.");

        if (delay > 1)
        {
            Charge(Decrement + EmptyTail);
            return;
        }

        int work = X2OpeningListWorker.AdmitResume;
        if (fading && next == Resume.ColdHold)
        {
            work += 22; // $8616
            if (boot.BrightnessActive)
            {
                Charge(work + X2BootstrapListClock.RiseStep + (boot.Brightness == 15 ? 10 : 0) + EmptyTail);
                return;
            }
            work += X2BootstrapListClock.RiseReturn;
        }
        else if (fading && previous != 0x80)
        {
            Charge(work + 22 + (previous == 0 ? FallRelease : FallStep) + EmptyTail);
            return;
        }

        work += Body(next);
        if (boot.OpeningReady)
        {
            Charge(work);
            Boundary = X2BootstrapBoundary.Opening;
        }
        else if (boot.Service != X2BootstrapService.None)
        {
            RunBusy(work, Step.Compare);
        }
        else
            Charge(work + EmptyTail);
    }

    private int Body(Resume next)
    {
        switch (next)
        {
            case Resume.DiagnosticRefresh:
                return Refresh();
            case Resume.DiagnosticWait:
                return 24 + 314; // $CE6C tail-jumps to $815F
            case Resume.ReadMarker:
                return 40 + 16 + Refresh();
            case Resume.ColdRefreshWait:
                return Wait;
            case Resume.ColdRise:
                tiles = [42, 2, 42, 2, 40];
                return TileList(5, 64, 65) + 46 + 22 + 16 + 16 + X2BootstrapListClock.RiseStep;
            case Resume.ColdHold:
                return CountedWait;
            case Resume.CheckTransfers:
                return 40 + 16 + 46; // $8246..824C
            case Resume.BeforeHeader:
                commands.Enqueue(0xF0);
                return Wrapper + CountedWait;
            case Resume.PrepareHeader:
                return 2 * (16 + 46 + X2OpeningWorkClock.Setup) + Refresh();
            case Resume.CheckHeader:
                tiles = [24, 24, 24];
                return TileList(3, 36, 0) + Header();
            case Resume.QueueSetting:
                return QueueSetting();
            case Resume.SelectTitle:
                // The $11 entry at index $24 has a nonzero head and no dependents.
                return 16 + 46 + X2PortSelectorWork.StartNonzeroHead(0x11, 0x24)
                    + X2PortSelectorWork.Visit(0x24, terminal: true);
            case Resume.StartRamp:
                return 16 + 24 + 16 + 24 + 16 + Ramp;
            case Resume.PollRamp:
                if (boot.SkipMask != 0)
                    return Skip() + Restore + Ascent();
                return Poll + 16 + 22 + (boot.ColorMath == 0 ? 14 + 22 + 24 + CountedWait : Ramp);
            case Resume.FirstCopy:
                PalettePending = true;
                return 16 + Copy;
            case Resume.PollCopy:
                if (boot.SkipMask != 0)
                    return Skip() + Restore + Ascent();
                PalettePending = boot.Continuation == Resume.PollCopy;
                return Poll + 16 + 28 + 14 + (PalettePending ? 22 + Copy : 16 + CountedWait);
            case Resume.RestoreColor:
                return Restore + Ascent();
            case Resume.NextColor:
                return 22 + Ascent();
            case Resume.ClearLatch:
                return 24 + 16 + 3 * 24 + 32 + 24;
            default:
                throw new InvalidOperationException("Unexpected cold startup continuation.");
        }
    }

    private int Refresh()
    {
        FixedFillsPending = true;
        return X2OpeningWorkClock.Refresh;
    }

    // $8669..86B9, positive selector. One indirect read per source byte.
    // $06 starts at $8DEC, so its last 65 reads take the page penalty.
    private static int TileList(int count, int words, int crossings) =>
        16 + 46 + 242 + count * (558 - 6 + 22) + 242 * words + 6 * crossings + 128;

    private int Header()
    {
        // $828E..82A5 visits all 32 bytes. An inequality adds INY and
        // replaces a taken BEQ with a shorter untaken branch.
        const int scan = 16 + 16 + 32 * (40 + 40 + 40 + 22 + 14 + 22) - 6 + 14;
        const int defaults = 16 + 16 + 27 * (40 + 40 + 14 + 22) - 6;
        return scan + 8 * headerDifferences + (headerDifferences == 0
            ? 22 + QueueSetting() : defaults + CountedWait);
    }

    private int QueueSetting()
    {
        commands.Enqueue(settingCommand);
        return 40 + 46 + 22 + 16 + QueueTail + Wait;
    }

    private const int Poll = 46 + 32 + 16 + 32 + 32 + 16 + 22 + 42;

    private int Skip()
    {
        commands.Enqueue(0xF0);
        return Poll - 6 + 32 + Wrapper + 16 + 22;
    }

    private int Ascent() => 14 + 16 + (boot.Brightness == 0x80
        ? 22 + 16 + 24 : 16 + 14 + 16 + 3 * 24) + Wait;

    private void RunBusy(int work, Step resume)
    {
        while (true)
        {
            step = resume;
            if (!X2OpeningWorkClock.RunUntilVBlank(clock, ref work))
            {
                remaining = work;
                Boundary = X2BootstrapBoundary.Field;
                return;
            }

            if (step == Step.Compare)
            {
                transfer ??= new(clock, X2PortTransferWork.ForBootstrapService(boot.Service), boot);
                if (transfer.AwaitingNmi)
                {
                    // The uploader owns the unexecuted instructions. Resume
                    // them after the next busy NMI before exposing a new poll.
                    remaining = 0;
                    Boundary = X2BootstrapBoundary.Field;
                    return;
                }
                if (transfer.Boundary != X2PortTransferPoll.Completed)
                {
                    if (transfer.Boundary == X2PortTransferPoll.Shadow)
                        commands.Clear(); // Nonzero $837B entry clears both cursors.
                    Boundary = X2BootstrapBoundary.Port;
                    return;
                }
                work = boot.Service switch
                {
                    X2BootstrapService.Transfer02 => 16 + 40 + 40 + 46 + 22 + 16 + 16 + FallStep + Acknowledge,
                    X2BootstrapService.Selector11 => 16 + Wrapper + CountedWait + Acknowledge,
                    _ => throw new InvalidOperationException("Unexpected port return.")
                };
                work -= transfer.CallerWork;
                transfer = null;
                resume = Step.Return;
                continue;
            }

            if (boot.Service == X2BootstrapService.Selector11)
                commands.Enqueue(0xFE);
            boot.CompleteService(boot.Service);
            if (boot.Service != X2BootstrapService.None)
                throw new InvalidOperationException("Expected the last request of this cold transfer.");
            step = Step.Ordinary;
            crossedInTail = clock.AdvanceCpuWork(AfterPost).VBlankEdges != 0;
            Boundary = X2BootstrapBoundary.Field;
            return;
        }
    }

    private void Charge(int work)
    {
        if (clock.AdvanceCpuWork(work).VBlankEdges != 0)
            throw new InvalidOperationException("Unexpected display edge in a short foreground visit.");
    }
}
