using XSharp.Engine;
using XSharp.Engine.Parity;

namespace XSharp.Gameplay.X2;

/// <summary>Only Field accepts a new controller sample.</summary>
public enum X2OpeningBoundary : byte
{
    Field, PointCommand, ChoiceCleanup, GridCommand, GridReady, NextScene, OtherChoice, Timeout, PortPoll
}

/// <summary>
/// Nominal scheduler for the first X2 USA opening. The caller retains the
/// live CPU clock, RNG, list metadata and port owner. An admitted pass, an
/// NMI and a field boundary are three different events. This component does
/// not set the host pace or derive task timing from recorded observations.
/// </summary>
public sealed class X2OpeningScheduler : IX2PortTransferOwner
{
    private enum TaskStep : byte
    {
        Foreground, Reset, ClearMenu, DirectStores, Worker, Publish,
        PointLoader, ChoiceReset, BeginGrid, GridReset, NextGridList, PortTransfer
    }

    private readonly Func<byte, X2OpeningListRequest> readList;
    private readonly SnesNtscCpuClock clock;
    private readonly RNG rng;
    private readonly ushort validationWord;
    private readonly int? busyPolls;
    private TaskStep task;
    private int remaining;
    private X2OpeningListWorker? worker;
    private IX2OpeningPointLoader? loader;
    private X2OpeningPortRequest? port;
    private ushort[] uploads = [];
    private byte[] tiles = [];
    private bool fixedFills;
    private bool palette;
    private bool menuPrefix;
    private bool menuSelector;

    public X2OpeningSequenceControl Opening { get; } = new();
    public X2ContinuationGridControl? Grid { get; private set; }
    public X2OpeningPad Pad { get; private set; }
    public X2OpeningBoundary Boundary { get; private set; }
    public byte? ActiveResource => worker is { Retired: false } ? worker.Resource : null;
    public X2PortComparison? PortComparison =>
        Boundary == X2OpeningBoundary.PortPoll ? port!.Transfer.CompareAt(clock) : null;
    public X2PortTransferPoll? PortPoll => Boundary == X2OpeningBoundary.PortPoll ? port!.Poll : null;
    public byte? PortSelector => Boundary == X2OpeningBoundary.PortPoll ? port!.Selector : null;
    public int Admissions { get; private set; }
    public int Nmis { get; private set; }
    public ReadOnlySpan<ushort> PendingUploads => uploads;
    public bool PalettePending => palette;

    internal X2OpeningInterrupt Interrupt => task switch
    {
        TaskStep.DirectStores => X2OpeningInterrupt.Masked,
        TaskStep.Reset or TaskStep.ClearMenu or TaskStep.ChoiceReset or
            TaskStep.GridReset or TaskStep.PortTransfer => X2OpeningInterrupt.Gated,
        TaskStep.PointLoader when loader!.BusyNmi => X2OpeningInterrupt.Gated,
        _ => X2OpeningInterrupt.Ordinary
    };

    internal bool PortStarted => port != null;
    internal byte? PostedCommand { get; private set; }
    internal bool SceneSignalRequired => task == TaskStep.Foreground && Opening.Scene == 4;

    /// <summary>
    /// Apply the initial grid portion of the header decision at $82A5.
    /// The mismatch copy of $06:F1F9..F213 to $7E:FFC0..FFDA contains
    /// sixteen zero ordinals at indices 11..26. A match retains all cells.
    /// Caller-owned writes after startup still reach the later $EE66 copy.
    /// </summary>
    public static void InitializeGridCells(bool headerMatches, Span<byte> cells)
    {
        if (cells.Length != X2ContinuationGridControl.CellCount)
            throw new ArgumentException("Expected sixteen retained grid cells.", nameof(cells));
        if (!headerMatches)
            cells.Clear();
    }

    /// <summary>
    /// Enter in the pass already admitted at $835C. The pad has already
    /// been polled. Nmis counts only interrupts handled by this component.
    /// Omit busyPolls for an absolute clock, or pass a diagnostic number
    /// of taken automatic-read branches when testing a relative clock.
    /// </summary>
    public X2OpeningScheduler(Func<byte, X2OpeningListRequest> readList, SnesNtscCpuClock clock,
        RNG rng, X2OpeningPad pad, ushort validationWord, int? busyPolls = null)
    {
        ArgumentNullException.ThrowIfNull(readList);
        ArgumentNullException.ThrowIfNull(clock);
        ArgumentNullException.ThrowIfNull(rng);
        if (busyPolls < 0)
            throw new ArgumentOutOfRangeException(nameof(busyPolls));
        this.readList = readList;
        this.clock = clock;
        this.rng = rng;
        this.validationWord = validationWord;
        this.busyPolls = busyPolls;
        Pad = pad;
        Admissions = 1;
        RunForeground(0);
    }

    /// <summary>
    /// Own one display edge and work to the next edge or external handoff.
    /// Supply the scene signal after actor execution when scene four runs.
    /// </summary>
    public void AdvanceField(Keys sample, byte sceneSignal = 0, bool bypass = false) =>
        AdvanceField(sample, sceneSignal, bypass, default);

    internal void AdvanceField(Keys sample, byte sceneSignal, bool bypass, X2NmiAudioState audio)
    {
        Require(X2OpeningBoundary.Field);
        PostedCommand = null;
        if (Interrupt != X2OpeningInterrupt.Masked)
        {
            if (Interrupt == X2OpeningInterrupt.Gated)
            {
                if (busyPolls is int polls)
                    X2OpeningWorkClock.BusyNmi(clock, polls);
                else
                    X2OpeningWorkClock.BusyNmi(clock);
            }
            else
            {
                X2OpeningWorkClock.NormalNmi(clock, uploads, tiles, palette, fixedFills, audio);
                uploads = [];
                tiles = [];
                palette = fixedFills = false;
            }
            Pad = Pad.Poll(sample, bypass);
            Nmis++;
        }

        switch (task)
        {
            case TaskStep.Worker:
                RunWorker(first: false);
                break;
            case TaskStep.PointLoader:
                RunPointLoader();
                break;
            case TaskStep.Reset:
            case TaskStep.ChoiceReset:
            case TaskStep.ClearMenu:
            case TaskStep.GridReset:
            case TaskStep.DirectStores:
            case TaskStep.PortTransfer:
                RunBlock();
                break;
            default:
                Admissions++;
                Charge(X2OpeningListWorker.AdmitResume);
                switch (task)
                {
                    case TaskStep.Publish:
                        Publish();
                        break;
                    case TaskStep.BeginGrid:
                        // $922C..EE13 enters a second $DA55 with the scene D.
                        // $EE16..EE26 then prepares the grid before $EE28.
                        StartBlock(TaskStep.GridReset, 288 + 46 + X2OpeningWorkClock.ClearActorWork + 230);
                        break;
                    case TaskStep.NextGridList:
                        Grid!.ResumeAfterList();
                        if (Grid.SetupList == 0)
                        {
                            palette = true; // $EE4B..EE59
                            Boundary = X2OpeningBoundary.GridReady;
                        }
                        else
                            StartList(Grid.SetupList);
                        break;
                    default:
                        RunForeground(sceneSignal);
                        break;
                }
                break;
        }
    }

    /// <summary>
    /// Optionally clock the port request locally, beginning at $890E after
    /// the actor request or at $EE28. The owner still supplies every reply.
    /// At completion the original command boundary resumes on this clock.
    /// </summary>
    public void StartPortRequest() => StartPortRequest(Pad);

    internal void StartPortRequest(X2OpeningPad latestPad)
    {
        if (port != null || Boundary is not (X2OpeningBoundary.PointCommand or X2OpeningBoundary.GridCommand))
            throw new InvalidOperationException("Expected a fresh point or grid command.");
        Pad = latestPad;
        port = new X2OpeningPortRequest(Boundary);
        Boundary = X2OpeningBoundary.Field;
        StartBlock(TaskStep.PortTransfer, port.EntryMasterCycles);
    }

    /// <summary>Resolve exactly one receiver comparison, preserving failed polls.</summary>
    public void ReplyToPort(bool acknowledged)
    {
        Require(X2OpeningBoundary.PortPoll);
        Boundary = X2OpeningBoundary.Field;
        StartBlock(TaskStep.PortTransfer, port!.Advance(acknowledged));
    }

    /// <summary>
    /// $8908 actor request and $8910 selector $25 have completed. Use the
    /// shared clock and latest physical latch after the real port service.
    /// The loader starts in the same pass as the return from $8465.
    /// </summary>
    public void ResumePointCommand(X2OpeningPad pad, IX2OpeningPointLoader pointLoader)
    {
        Require(X2OpeningBoundary.PointCommand);
        ArgumentNullException.ThrowIfNull(pointLoader);
        Pad = pad;
        port = null;
        loader = pointLoader;
        Boundary = X2OpeningBoundary.Field;
        task = TaskStep.PointLoader;
        RunPointLoader();
    }

    /// <summary>
    /// The owner has accounted for the menu actor and finalizer work in
    /// the selection pass. Continue at $91F5 on the same live CPU clock.
    /// Pass the new latch if the external work serviced a controller poll.
    /// </summary>
    public void ResumeChoiceCleanup(X2OpeningPad? latestPad = null)
    {
        Require(X2OpeningBoundary.ChoiceCleanup);
        Pad = latestPad ?? Pad;
        Boundary = X2OpeningBoundary.Field;
        // $91F8..9201 submits the argument pair, then indexes choice one.
        const int route = 16 + 46 + 314 + 24 + 14 + 14 + 46;
        StartBlock(TaskStep.ChoiceReset, 46 + X2OpeningWorkClock.ClearPlayer +
            route + X2OpeningWorkClock.ResetDisplayAndWork);
    }

    /// <summary>
    /// Resume at $EE33 after selector $1E has completed. The supplied UI
    /// ordinals are the caller's buffer for the eventual $EE66 copy.
    /// </summary>
    public void ResumeGridCommand(X2OpeningPad pad, ReadOnlySpan<byte> initialCells)
    {
        Require(X2OpeningBoundary.GridCommand);
        Grid = new X2ContinuationGridControl(initialCells);
        port = null;
        Pad = pad;
        Boundary = X2OpeningBoundary.Field;
        StartList(Grid.SetupList);
    }

    private void RunForeground(byte signal)
    {
        if (Opening.Menu is { } menu)
        {
            menu.Advance(Pad.Pressed, rng);
            if (menu.Exit != X2OpeningMenuExit.None)
            {
                Boundary = menu.Exit == X2OpeningMenuExit.Timeout ? X2OpeningBoundary.Timeout :
                    menu.Choice == 1 ? X2OpeningBoundary.ChoiceCleanup : X2OpeningBoundary.OtherChoice;
                return;
            }
            Sleep();
            return;
        }

        byte oldMode = Opening.Mode;
        Opening.Advance(Pad, signal);
        if (oldMode == 0 && Opening.Mode == 2)
            PostedCommand = 0xF1; // $8883, first Start interruption
        else if (Opening.PendingWork == X2OpeningWork.ResetMenu)
            PostedCommand = 0xF6; // $905E before the display reset
        if (Opening.NeedsNextScene)
        {
            Boundary = X2OpeningBoundary.NextScene;
            return;
        }
        if (menuPrefix)
        {
            palette = true; // $9255
            menuPrefix = false;
        }
        if (menuSelector)
        {
            palette = true; // $9266
            uploads = [0x800]; // $926C selector $12, one $06:9664 list entry
            menuSelector = false;
        }

        switch (Opening.PendingWork)
        {
            case X2OpeningWork.None:
                Sleep();
                break;
            case X2OpeningWork.ResetOpening:
            case X2OpeningWork.ResetPoint:
            case X2OpeningWork.ResetMenu:
                StartBlock(TaskStep.Reset, X2OpeningWorkClock.ResetDisplayAndWork);
                break;
            case X2OpeningWork.PointList20:
                palette = true;
                StartList(0x20);
                break;
            case X2OpeningWork.PointList04:
                Charge(32 + 32); // $88F5..88F8
                StartList(0x04);
                break;
            case X2OpeningWork.LoadPoint:
                Boundary = X2OpeningBoundary.PointCommand;
                break;
            case X2OpeningWork.MenuList20:
                StartBlock(TaskStep.ClearMenu, 32 + 3 * 46 + X2OpeningWorkClock.ClearStaging +
                    X2OpeningWorkClock.ClearSmall + X2OpeningWorkClock.ClearLarge);
                break;
            case X2OpeningWork.MenuList26:
                StartList(0x26);
                break;
            case X2OpeningWork.MenuList28:
                StartList(0x28);
                break;
            default:
                throw new InvalidOperationException("Expected the direct-store chain during list publication.");
        }
    }

    private void RunPointLoader()
    {
        var point = loader!;
        bool finished = point.Advance(clock);
        if (point.AdmittedPass)
            Admissions++;
        uploads = point.PendingUploads.ToArray();
        tiles = point.PendingTiles.ToArray();
        palette = point.PendingPalette;
        if (!finished)
            return;
        Opening.CompleteWork(X2OpeningWork.LoadPoint);
        if (point.CameraY != Opening.CameraY)
            throw new InvalidOperationException("The loader did not produce the opening point's camera.");
        loader = null;
        Sleep();
    }

    private void StartBlock(TaskStep step, int cycles)
    {
        task = step;
        remaining = cycles;
        RunBlock();
    }

    void IX2PortTransferOwner.AdvancePort(bool acknowledged) => ReplyToPort(acknowledged);

    private void RunBlock()
    {
        bool done = task == TaskStep.PortTransfer
            ? port!.Transfer.RunUntilVBlank(clock, ref remaining)
            : X2OpeningWorkClock.RunUntilVBlank(clock, ref remaining);
        if (!done)
            return;

        switch (task)
        {
            case TaskStep.Reset:
                Opening.CompleteWork(Opening.PendingWork);
                fixedFills = true; // $86D2 posts the request before the yield.
                Sleep();
                break;
            case TaskStep.ClearMenu:
                palette = true;
                StartList(0x20);
                break;
            case TaskStep.DirectStores:
                Opening.CompleteWork(X2OpeningWork.MenuDirectStores);
                StartList(0x78);
                break;
            case TaskStep.ChoiceReset:
                fixedFills = true;
                Sleep(TaskStep.BeginGrid);
                break;
            case TaskStep.GridReset:
                Boundary = X2OpeningBoundary.GridCommand;
                break;
            case TaskStep.PortTransfer:
                Boundary = port!.Poll == X2PortTransferPoll.Completed
                    ? port.Command : X2OpeningBoundary.PortPoll;
                break;
        }
    }

    private void StartList(byte selector)
    {
        worker = new X2OpeningListWorker(readList(selector), validationWord);
        task = TaskStep.Worker;
        RunWorker(first: true);
    }

    private void RunWorker(bool first)
    {
        var current = worker!;
        int before = current.Admissions;
        bool retired = current.Advance(clock);
        if (!first && current.Admissions != before)
            Admissions++;
        if (retired)
            Sleep(TaskStep.Publish);
    }

    private void Publish()
    {
        Charge(X2OpeningListWorker.Publish);
        ushort bytes = worker!.UploadBytes;
        worker = null;
        if (Grid != null)
        {
            uploads = [bytes];
            Sleep(TaskStep.NextGridList);
            return;
        }

        var work = Opening.PendingWork;
        Opening.CompleteWork(work);
        if (work == X2OpeningWork.MenuList28)
        {
            // $927A rewinds the newly published entry. The masked stores
            // have no intervening sleep, so the next list shares this pass.
            StartBlock(TaskStep.DirectStores, X2OpeningWorkClock.DirectStores);
            return;
        }
        uploads = [bytes];
        menuPrefix = work is X2OpeningWork.MenuList20 or X2OpeningWork.MenuList78;
        menuSelector = work == X2OpeningWork.MenuList26;
        Sleep();
    }

    private void Sleep(TaskStep resume = TaskStep.Foreground)
    {
        task = resume;
        X2OpeningWorkClock.WaitForVBlank(clock);
    }

    private void Charge(int cycles)
    {
        if (clock.AdvanceCpuWork(cycles).VBlankEdges != 0)
            throw new InvalidOperationException("A foreground dispatch crossed a display edge.");
    }

    private void Require(X2OpeningBoundary boundary)
    {
        if (Boundary != boundary)
            throw new InvalidOperationException($"Expected {boundary}, reached {Boundary}.");
    }
}
