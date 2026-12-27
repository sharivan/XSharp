using XSharp.Engine;
using XSharp.Engine.Parity;

namespace XSharp.Gameplay.X2;

/// <summary>The next input, service or terminal branch of the first X2 USA opening.</summary>
public enum X2OpeningStop : byte
{
    Field, CommandReady, PointActor, PortComparison, ChoiceActors, Confirmation,
    SelectorSetup, SelectorBypass, NextScene, OtherChoice, Timeout, Transferred, ClockChanged
}

/// <summary>A display edge can service the ordinary NMI, preserve $09CE or leave the latch untouched.</summary>
public enum X2OpeningInterrupt : byte
{
    Ordinary, Gated, Masked
}

/// <summary>
/// One connected, nominal opening from the cold jump through the first
/// continuation gate. Services with external results stop the clock until
/// the owner replies. This diagnostic does not pace or run the game host.
/// </summary>
public sealed class X2OpeningEntry : IX2PortTransferOwner
{
    private enum Work : byte
    {
        None, PointActor, PointJump, ChoiceActors, GridPage, Confirmation, Clear, Return
    }

    private readonly Func<byte, X2OpeningListRequest> readList;
    private readonly X2OpeningScheduler opening;
    private readonly X2OpeningPointLoader point;
    private readonly Queue<byte> commands;
    private readonly byte[] cells;
    private readonly ushort validationWord;
    private readonly byte initialPass;
    private readonly byte initialNmi;
    private X2ContinuationStageTransition? transition;
    private X2ContinuationStageScheduler? selector;
    private X2StageProgress? accepted;
    private bool gridRunning;
    private bool gridPalette;
    private int extraNmis;
    private int gridPasses;
    private int remaining;
    private Work work;
    private long expectedClock;
    private X2OpeningStop stop;

    public SnesNtscCpuClock Clock { get; }
    public RNG Rng { get; }
    public X2OpeningPad Pad { get; private set; }
    public X2OpeningSequenceControl Opening => opening.Opening;
    public X2OpeningPointLoader? Point { get; private set; }
    public X2ContinuationGridControl? Grid => opening.Grid;
    public byte? ActiveResource => selector?.ActiveResource ?? Point?.ActiveResource ?? opening.ActiveResource;
    public X2PortComparison? PortComparison =>
        Stop == X2OpeningStop.PortComparison ? opening.PortComparison : null;
    public X2PortTransferPoll? PortPoll => Stop == X2OpeningStop.PortComparison ? opening.PortPoll : null;
    public byte? PortSelector => Stop == X2OpeningStop.PortComparison ? opening.PortSelector : null;
    public byte? PendingCommand => Stop == X2OpeningStop.CommandReady ? commands.Peek() : null;
    public bool SceneSignalRequired => Interrupt == X2OpeningInterrupt.Ordinary && !gridRunning &&
        opening.SceneSignalRequired;
    public byte NmiCount => unchecked((byte) (initialNmi + opening.Nmis + extraNmis + (selector?.Nmis ?? 0)));
    public byte PassCount => unchecked((byte) (initialPass + opening.Admissions - 1 + gridPasses +
        (selector == null ? 0 : selector.Admissions - 1)));

    public X2OpeningStop Stop => stop != X2OpeningStop.Transferred && Clock.MasterCycles != expectedClock
        ? X2OpeningStop.ClockChanged : stop;
    public X2OpeningInterrupt? Interrupt => Stop is X2OpeningStop.Field or X2OpeningStop.CommandReady
        ? CurrentInterrupt : null;

    private X2OpeningInterrupt CurrentInterrupt => work != Work.None || selector?.Step == X2ContinuationStageStep.Gate
        ? X2OpeningInterrupt.Gated : gridRunning ? X2OpeningInterrupt.Ordinary : opening.Interrupt;

    /// <summary>
    /// Claim the pass at $835C once. Supply the original retained grid, the live
    /// RNG and bounded resource metadata. Keep source buffers stable through use.
    /// </summary>
    public X2OpeningEntry(X2BootstrapOpening handoff, Func<byte, X2OpeningListRequest> readList,
        X2OpeningPointSource pointSource, RNG rng, ReadOnlySpan<byte> retainedCells)
    {
        ArgumentNullException.ThrowIfNull(handoff);
        ArgumentNullException.ThrowIfNull(readList);
        ArgumentNullException.ThrowIfNull(rng);
        cells = retainedCells.ToArray();
        X2OpeningScheduler.InitializeGridCells(handoff.Control.HeaderMatches, cells);
        foreach (byte value in cells)
            if (value > 7)
                throw new ArgumentOutOfRangeException(nameof(retainedCells), "Expected grid ordinals zero to seven.");

        validationWord = handoff.ValidationWord;
        point = new X2OpeningPointLoader(readList, pointSource, validationWord);
        handoff.Claim();
        this.readList = readList;
        Clock = handoff.Clock;
        Rng = rng;
        Pad = handoff.Control.Pad;
        initialPass = handoff.Control.PassCount;
        initialNmi = handoff.Control.NmiCount;
        commands = new Queue<byte>(handoff.PendingCommands.ToArray());
        opening = new X2OpeningScheduler(readList, Clock, Rng, Pad, validationWord);
        ContinueOpening();
    }

    /// <summary>
    /// Service one edge. Supply readiness only for CommandReady and a post-actor
    /// $1F36 byte only when requested. Masked edges do not poll the controller.
    /// </summary>
    public void AdvanceField(Keys sample, bool? commandReady = null, byte? sceneSignal = null, bool bypass = false)
    {
        if (Interrupt == null || commandReady.HasValue != PendingCommand.HasValue ||
            sceneSignal.HasValue != SceneSignalRequired)
            throw new InvalidOperationException("Expected one field with its requested command and scene inputs.");

        var audio = new X2NmiAudioState(commandReady.HasValue, commandReady == true, PendingCommand.GetValueOrDefault());
        if (commandReady == true)
            commands.Dequeue();

        if (work != Work.None)
        {
            X2OpeningWorkClock.BusyNmi(Clock);
            Pad = Pad.Poll(sample, bypass);
            extraNmis++;
            RunWork();
        }
        else if (selector != null)
        {
            selector.AdvanceField(sample, bypass, audio);
            Pad = selector.Pad;
            ContinueSelector();
        }
        else if (gridRunning)
        {
            bool fills = Grid!.Boundary == X2ContinuationGridBoundary.DisplayMask || transition?.SetupDelay == 1;
            X2OpeningWorkClock.NormalNmi(Clock, [], [], gridPalette, fills, audio);
            gridPalette = false;
            Pad = Pad.Poll(sample, bypass);
            extraNmis++;
            AdvanceGrid();
        }
        else
        {
            opening.AdvanceField(sample, sceneSignal.GetValueOrDefault(), bypass, audio);
            Pad = opening.Pad;
            if (opening.PostedCommand is byte command)
                commands.Enqueue(command);
            ContinueOpening();
        }
    }

    /// <summary>Answer one actual receiver comparison. A negative result executes the retry.</summary>
    public void AdvancePort(bool acknowledged)
    {
        Require(X2OpeningStop.PortComparison);
        opening.ReplyToPort(acknowledged);
        ContinueOpening();
    }

    /// <summary>
    /// Supply the actual CPU work at $8908 through the return to $890E,
    /// or the final selection pass through $91F5. Intrinsic master clocks
    /// exclude refresh and interrupts. Crossings require real pad samples.
    /// </summary>
    public void CompleteActors(int intrinsicMasterCycles)
    {
        var next = Stop switch
        {
            X2OpeningStop.PointActor => Work.PointActor,
            X2OpeningStop.ChoiceActors => Work.ChoiceActors,
            _ => throw new InvalidOperationException("No opening actor service is pending.")
        };
        CheckWork(intrinsicMasterCycles);
        StartWork(next, intrinsicMasterCycles);
    }

    /// <summary>Finish the external $F163 decision with a rejected result.</summary>
    public void RejectConfirmation(int intrinsicMasterCycles)
    {
        Require(X2OpeningStop.Confirmation);
        CheckWork(intrinsicMasterCycles);
        StartWork(Work.Confirmation, intrinsicMasterCycles);
    }

    /// <summary>
    /// Finish $F163 with an externally accepted result and its post-entry state.
    /// No progression bytes are inferred from the edited cells or controller.
    /// </summary>
    public void AcceptConfirmation(int intrinsicMasterCycles, ReadOnlySpan<byte> postEntry)
    {
        Require(X2OpeningStop.Confirmation);
        CheckWork(intrinsicMasterCycles);
        accepted = X2StageProgress.Read(postEntry);
        StartWork(Work.Confirmation, intrinsicMasterCycles);
    }

    /// <summary>Transfer the admitted selector pass or bypass once, with the live clock and controls.</summary>
    public X2OpeningStageHandoff TakeStage()
    {
        if (Stop is not (X2OpeningStop.SelectorSetup or X2OpeningStop.SelectorBypass))
            throw new InvalidOperationException("No stage handoff is pending.");
        var result = new X2OpeningStageHandoff(Clock, Rng, Pad, PassCount, NmiCount, validationWord,
            transition!.Handoff!, commands.ToArray());
        stop = X2OpeningStop.Transferred;
        return result;
    }

    private void ContinueOpening()
    {
        switch (opening.Boundary)
        {
            case X2OpeningBoundary.Field:
                Field();
                break;
            case X2OpeningBoundary.PointCommand:
                if (!opening.PortStarted)
                    StopAt(X2OpeningStop.PointActor);
                else
                    StartWork(Work.PointJump, 24); // $8913 JMP $A1F0
                break;
            case X2OpeningBoundary.ChoiceCleanup:
                StopAt(X2OpeningStop.ChoiceActors);
                break;
            case X2OpeningBoundary.GridCommand:
                if (!opening.PortStarted)
                    StartPort();
                else
                    StartWork(Work.GridPage, 30 + 40 + 36); // $EE2E..EE32 PHD, PEA, PLD
                break;
            case X2OpeningBoundary.PortPoll:
                if (opening.PortPoll == X2PortTransferPoll.Shadow)
                    commands.Clear(); // $83AC..83AF has cleared both cursors before this comparison.
                StopAt(X2OpeningStop.PortComparison);
                break;
            case X2OpeningBoundary.GridReady:
                gridRunning = true;
                gridPalette = opening.PalettePending;
                Sleep();
                break;
            case X2OpeningBoundary.NextScene:
                StopAt(X2OpeningStop.NextScene);
                break;
            case X2OpeningBoundary.OtherChoice:
                StopAt(X2OpeningStop.OtherChoice);
                break;
            case X2OpeningBoundary.Timeout:
                StopAt(X2OpeningStop.Timeout);
                break;
        }
    }

    private void StartPort()
    {
        opening.StartPortRequest(Pad);
        ContinueOpening();
    }

    private void StartWork(Work next, int cycles)
    {
        work = next;
        remaining = cycles;
        RunWork();
    }

    private void RunWork()
    {
        if (!X2OpeningWorkClock.RunUntilVBlank(Clock, ref remaining))
        {
            Field();
            return;
        }
        Work completed = work;
        work = Work.None;
        switch (completed)
        {
            case Work.PointActor:
                StartPort();
                break;
            case Work.PointJump:
                Point = point;
                opening.ResumePointCommand(Pad, point);
                ContinueOpening();
                break;
            case Work.ChoiceActors:
                commands.Enqueue(0xF6); // $91FA, argument two
                opening.ResumeChoiceCleanup(Pad);
                ContinueOpening();
                break;
            case Work.GridPage:
                opening.ResumeGridCommand(Pad, cells);
                ContinueOpening();
                break;
            case Work.Confirmation:
                Grid!.ResolveConfirmation(accepted != null);
                if (accepted != null)
                    transition = new X2ContinuationStageTransition(Grid, accepted.Bytes);
                accepted = null;
                Sleep();
                break;
            case Work.Clear:
                Grid!.CompleteClear();
                Sleep();
                break;
            case Work.Return:
                Sleep();
                break;
        }
    }

    private void AdvanceGrid()
    {
        var grid = Grid!;
        const int decrement = 110 + 30 + 4 * 16 + 44 + 16; // $8100..8116, delay > 1
        X2OpeningListWorker.ChargeDispatch(Clock, grid.Delay > 1 ? decrement : X2OpeningListWorker.AdmitResume);
        gridPasses++;
        if (grid.Phase == 8 && grid.Boundary == X2ContinuationGridBoundary.ActiveYield)
            commands.Enqueue(0xF6); // $EF1E..EF20, argument four, once before descent

        if (transition == null)
            grid.Advance(Pad.Pressed);
        else
            transition.Advance();

        if (transition?.Handoff is { } progress)
        {
            if (progress.Route.Gate == 0)
            {
                StopAt(X2OpeningStop.SelectorBypass);
                return;
            }
            selector = new X2ContinuationStageScheduler(progress.Selector, readList, Clock, Pad, validationWord);
            ContinueSelector();
            return;
        }

        switch (grid.Boundary)
        {
            case X2ContinuationGridBoundary.Confirmation:
                StopAt(X2OpeningStop.Confirmation);
                break;
            case X2ContinuationGridBoundary.Clear:
                StartWork(Work.Clear, 36 + 46 + X2OpeningWorkClock.ClearActorWork); // $EF33..EF34
                break;
            case X2ContinuationGridBoundary.Returned:
                StartWork(Work.Return, X2ContinuationStageWork.GridReturn);
                break;
            default:
                Sleep();
                break;
        }
    }

    private void ContinueSelector()
    {
        if (selector!.Step == X2ContinuationStageStep.SetupCommand)
            StopAt(X2OpeningStop.SelectorSetup);
        else
            Field();
    }

    private void Sleep()
    {
        X2OpeningWorkClock.WaitForVBlank(Clock);
        Field();
    }

    private void Field() => StopAt(CurrentInterrupt == X2OpeningInterrupt.Ordinary && commands.Count != 0
        ? X2OpeningStop.CommandReady : X2OpeningStop.Field);

    private void StopAt(X2OpeningStop next)
    {
        expectedClock = Clock.MasterCycles;
        stop = next;
    }

    private void Require(X2OpeningStop expected)
    {
        if (Stop != expected)
            throw new InvalidOperationException($"Expected {expected}, reached {Stop}.");
    }

    private static void CheckWork(int intrinsicMasterCycles)
    {
        if (intrinsicMasterCycles <= 0 || (intrinsicMasterCycles & 1) != 0)
            throw new ArgumentOutOfRangeException(nameof(intrinsicMasterCycles), "Expected positive, even CPU work.");
    }
}

/// <summary>
/// The $96D1 bypass or the selector's unresolved setup command. No additional
/// field or slot admission belongs between TakeStage and the next service.
/// </summary>
public sealed class X2OpeningStageHandoff
{
    public SnesNtscCpuClock Clock { get; }
    public RNG Rng { get; }
    public X2OpeningPad Pad { get; }
    public byte PassCount { get; }
    public byte NmiCount { get; }
    public ushort ValidationWord { get; }
    public X2StageProgress Progress { get; }
    public ReadOnlyMemory<byte> PendingCommands { get; }

    internal X2OpeningStageHandoff(SnesNtscCpuClock clock, RNG rng, X2OpeningPad pad, byte passCount,
        byte nmiCount, ushort validationWord, X2StageProgress progress, ReadOnlyMemory<byte> pendingCommands)
    {
        Clock = clock;
        Rng = rng;
        Pad = pad;
        PassCount = passCount;
        NmiCount = nmiCount;
        ValidationWord = validationWord;
        Progress = progress;
        PendingCommands = pendingCommands;
    }
}
