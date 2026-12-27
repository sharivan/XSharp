using XSharp.Engine;
using XSharp.Engine.Demos;
using XSharp.Engine.Levels;
using XSharp.Engine.Parity;

namespace XSharp.Gameplay.X2;

public enum X2StageEntryBoundary : byte
{
    Field, PortComparison, SpawnRequest, Faulted
}

/// <summary>
/// Optional X2 USA stage-five entry diagnostic. Begin on the display edge
/// with the selector's stage upload still pending. The scheduler admits
/// ordinary control passes and the existing graphics workers, and stops
/// for every external transfer comparison. It does not tick the player.
/// </summary>
public sealed class X2StageEntryScheduler : IX2PortTransferOwner
{
    private enum Step : byte
    {
        Begin, ClearList, PublishClear, ExtraWait, StartPlayerList, PlayerList, PublishPlayer,
        StartPoint, Point, Entrance, Transfer
    }

    // $7E:2686..272A through RTL on the idle Cx4 path. Both bit-six
    // tests fall through. $4200 uses the six-clock I/O bus.
    private const int IdleVector = 30 + 22 + 40 + 16 + 16 + 40 + 16 + 38 + 28 + 40 +
        16 + 40 + 14 + 40 + 40 + 16 + 16 + 40 + 30 + 44;
    private const int Dispatch = 248; // $9641 / $96AE / $9785
    private readonly ushort validationWord;
    private readonly X2OpeningListRequest clearList, playerList;
    private readonly X2OpeningPointLoader point;
    private readonly X2StageEntryControl control;
    private readonly X2StageReadyTasks readyTasks;
    private X2OpeningListWorker? worker;
    private X2StageEntryPort? port;
    private ushort[] uploads;
    private bool fixedFills;
    private Step step;
    private int remaining;

    public SnesNtscCpuClock Clock { get; }
    public X2OpeningPad Pad { get; private set; }
    public RNG Rng { get; }
    public ushort? PlayerListSeed { get; private set; }
    public ushort? ReadySeed { get; private set; }
    public int Admissions { get; private set; }
    public int Nmis { get; private set; }
    public X2StageEntryBoundary Boundary { get; private set; }
    public X2PortComparison? PortComparison =>
        Boundary == X2StageEntryBoundary.PortComparison ? port!.Transfer.CompareAt(Clock) : null;
    public X2PortTransferPoll? PortPoll => Boundary == X2StageEntryBoundary.PortComparison ? port!.Poll : null;
    public byte? PortSelector => Boundary == X2StageEntryBoundary.PortComparison ? port!.Selector : null;
    public bool BusyNmi => step == Step.Transfer || point.BusyNmi;
    public ReadOnlySpan<ushort> PendingUploads => step == Step.Point ? point.PendingUploads : uploads;
    public bool FixedFillsPending => fixedFills;
    public bool PalettePending => point.PendingPalette || readyTasks.PaletteRequests != 0;
    public int ReadyPaletteRequests => readyTasks.PaletteRequests;
    public ReadOnlySpan<X2StagePaletteState> Palettes => readyTasks.Palettes;
    public int TileQueueBytes => CheckpointLoaded ? readyTasks.Tiles.QueueBytes : point.TileQueueBytes;
    public ReadOnlySpan<byte> PendingTiles => CheckpointLoaded ? readyTasks.Tiles.Sizes : point.PendingTiles;
    public ushort BackgroundY => point.CameraY == 0 ? (ushort) 0 : readyTasks.BackgroundY;
    public ushort PreviousBackgroundY => point.CameraY == 0 ? (ushort) 0 : readyTasks.PreviousBackgroundY;
    public bool CamerasActive => point.CamerasActive;
    public bool ObjectActive => point.ObjectActive;
    public byte? ActiveResource => worker is { Retired: false } ? worker.Resource : point.ActiveResource;
    public bool CheckpointLoaded => step is Step.Entrance or Step.Transfer;
    public byte Submode => control.Submode;
    public byte Phase => step == Step.Begin ? (byte) 0 : control.Phase;
    public ushort CameraY => CheckpointLoaded ? control.CameraY : point.CameraY;
    public ushort PreviousY => CheckpointLoaded ? control.PreviousY : point.CameraY;
    public ReadOnlySpan<CameraEventBand> Scan => control.Scan;
    public X2StagePlayerPoint? PlayerPoint => control.PlayerPoint;
    public byte Health => step is Step.Point or Step.Entrance or Step.Transfer ? control.Health : (byte) 0;
    public X2StageOpening Ready => control.Ready;
    public int Brightness => point.DisplayResetCrossing ? 0x80 : control.Brightness;

    /// <summary>
    /// Supply the ordinary unacknowledged selector upload, clear and player
    /// lists through readList. The stage point holds caller-owned jobs for
    /// the entire load. The initial clock must be at a normal NTSC VBlank.
    /// </summary>
    public X2StageEntryScheduler(X2SelectedStage selected, X2StageEntrySource source,
        Func<byte, X2OpeningListRequest> readList, SnesNtscCpuClock clock, RNG rng, X2OpeningPad pad, ushort validationWord)
    {
        ArgumentNullException.ThrowIfNull(readList);
        ArgumentNullException.ThrowIfNull(clock);
        ArgumentNullException.ThrowIfNull(rng);
        if (clock.Scanline != 225 || clock.HorizontalMasterCycles != 0 || clock.MasterCycles < 225 * 1364 ||
            (clock.MasterCycles & 3) != 0)
            throw new ArgumentException("Expected the absolute X2 NTSC VBlank edge.", nameof(clock));
        control = new X2StageEntryControl(selected);
        CheckSource(source.Point);
        readyTasks = new(control, source);
        this.validationWord = validationWord;
        Clock = clock;
        Rng = rng;
        Pad = pad;
        uploads = [RequireList(readList(selected.Handoff.Request), 0x0C, 0x6E00).UploadBytes];
        clearList = RequireList(readList(0x20), 0x0F, 0x0A00);
        playerList = RequireList(readList(0x2A), 0x17, 0x02C0);
        var commonList = RequireList(readList(0), 0x0A, 0x1000);
        point = new X2OpeningPointLoader(selector => selector switch
        {
            0 => commonList,
            0x20 => clearList,
            _ => throw new NotSupportedException("Unknown X2 stage-five point list.")
        }, source.Point, validationWord, stageFive: true);
    }

    private static X2OpeningListRequest RequireList(X2OpeningListRequest list, byte resource, ushort bytes)
    {
        if (list.Resource != resource || list.UploadBytes != bytes || list.Source.OutputSize != bytes ||
            list.Compressed.IsEmpty)
            throw new NotSupportedException("Expected the reviewed X2 stage-five single-resource list.");
        return list;
    }

    private static void CheckSource(X2OpeningPointSource source)
    {
        ReadOnlySpan<byte> ids = [0x36, 0x6F, 0x8B, 0x59, 0x57];
        if (source.Foreground != new X2LayoutLayerCounts(31, 16, 63, 44, 77) ||
            source.Background != new X2LayoutLayerCounts(16, 10, 14, 40, 31) || source.Objects.Length != ids.Length)
            throw new NotSupportedException("Expected the X2 stage-five layout and first load set.");
        for (int i = 0; i < ids.Length; i++)
        {
            var job = source.Objects.Span[i];
            if (job.Load.Resource != ids[i] || job.Compressed.IsEmpty || job.TransferScript.IsEmpty ||
                job.PaletteRowLengths.Length != 1 || job.PaletteRowLengths.Span[0] != (i == 1 ? 32 : 16))
                throw new NotSupportedException("Unexpected X2 stage-five object descriptor.");
        }
    }

    /// <summary>Run a display interval including its NMI, ending at the next explicit boundary.</summary>
    public void AdvanceField(Keys sample, X2NmiAudioState audio = default)
    {
        if (Boundary != X2StageEntryBoundary.Field)
            throw new InvalidOperationException("Expected an X2 stage-entry display boundary.");
        Boundary = X2StageEntryBoundary.Faulted;
        if (BusyNmi)
            X2OpeningWorkClock.BusyNmi(Clock);
        else
        {
            X2OpeningWorkClock.NormalNmi(Clock, PendingUploads, PendingTiles, PalettePending, fixedFills, audio);
            readyTasks.Acknowledge();
        }
        Pad = Pad.Poll(sample);
        Nmis++;
        fixedFills = false;
        uploads = [];
        RunTask();
        if (Boundary == X2StageEntryBoundary.Faulted)
            Boundary = X2StageEntryBoundary.Field;
    }

    private void RunTask()
    {
        switch (step)
        {
            case Step.Begin:
                Admit();
                Charge(Dispatch + 344 + IdleVector + 2 * X2OpeningWorkClock.Setup); // $979A..97B7
                step = Step.ClearList;
                worker = new(clearList, validationWord);
                goto case Step.ClearList;
            case Step.ClearList:
            case Step.PlayerList:
                bool first = worker!.Admissions == 0;
                int before = worker.Admissions;
                bool retired = worker.Advance(Clock);
                if (!first && worker.Admissions != before)
                    Admissions++;
                if (retired)
                    Sleep(step == Step.ClearList ? Step.PublishClear : Step.PublishPlayer);
                break;
            case Step.PublishClear:
            case Step.PublishPlayer:
                Admit();
                uploads = [worker!.UploadBytes];
                worker = null;
                fixedFills = step == Step.PublishClear;
                Charge(X2OpeningListWorker.Publish + X2OpeningPointLoader.IdleTail +
                    (fixedFills ? X2OpeningWorkClock.Refresh : X2OpeningPointLoader.Yield));
                Sleep(fixedFills ? Step.ExtraWait : Step.StartPoint);
                break;
            case Step.ExtraWait:
                Admit();
                Charge(X2OpeningPointLoader.Yield + X2OpeningPointLoader.IdleTail); // $97BF
                Sleep(Step.StartPlayerList);
                break;
            case Step.StartPlayerList:
                Admit();
                PlayerListSeed = Rng.Value; // $97CA..97CD copy to $7F:8406, without a draw.
                Charge(188); // $97C2..97D3
                step = Step.PlayerList;
                worker = new(playerList, validationWord);
                goto case Step.PlayerList;
            case Step.StartPoint:
                Admit();
                step = Step.Point;
                goto case Step.Point;
            case Step.Point:
                bool loaded = point.Advance(Clock);
                if (point.AdmittedPass)
                    Admissions++;
                if (loaded)
                {
                    Charge(362); // $97E6..9802. The preload reuses this admission.
                    Sleep(Step.Entrance);
                }
                break;
            case Step.Entrance:
                AdvanceControl();
                break;
            case Step.Transfer:
                RunPort();
                break;
            default:
                throw new InvalidOperationException("Unknown X2 stage-entry task.");
        }
    }

    private void AdvanceControl()
    {
        Admit();
        Charge(Dispatch);
        bool preload = control.Submode == 0;
        if (!preload && control.Phase == 0)
            ReadySeed = Rng.Value; // $985C..985F copy to $70:0006, without a draw.
        var before = control.Ready;
        control.Advance();
        if (control.PendingCommand.HasValue)
        {
            step = Step.Transfer;
            port = new X2StageEntryPort();
            // $979A taken, then the overshoot path through $984C.
            remaining = 46 + 1712 + port.EntryMasterCycles;
            RunPort();
            return;
        }

        if (preload)
        {
            Charge(46 + (control.CameraY == point.CameraY ? 226 : 236)); // $9803..9816
            readyTasks.CollectPlacements();
        }
        else if (before.HasReady)
            Charge(readyTasks.Visit(before));
        // The placement search and $D25A display work remain bounded to an
        // ordinary admission. The diagnostic has no sub-field display model.
        Sleep(Step.Entrance);
        if (control.SpawnRequested)
            Boundary = X2StageEntryBoundary.SpawnRequest;
    }

    /// <summary>Resolve one receiver comparison. A failed comparison remains at its original poll.</summary>
    public void ReplyToPort(bool acknowledged)
    {
        if (Boundary != X2StageEntryBoundary.PortComparison)
            throw new InvalidOperationException("No X2 stage-entry port comparison is pending.");
        Boundary = X2StageEntryBoundary.Faulted;
        remaining = port!.Advance(acknowledged);
        RunPort();
        if (Boundary == X2StageEntryBoundary.Faulted)
            Boundary = X2StageEntryBoundary.Field;
    }

    void IX2PortTransferOwner.AdvancePort(bool acknowledged) => ReplyToPort(acknowledged);

    private void RunPort()
    {
        if (!port!.Transfer.RunUntilVBlank(Clock, ref remaining))
            return;
        if (port!.Poll != X2PortTransferPoll.Completed)
        {
            Boundary = X2StageEntryBoundary.PortComparison;
            return;
        }
        control.CompleteCommand(port.Selector);
        port = null;
        Sleep(Step.Entrance);
    }

    private void Admit()
    {
        Admissions++;
        Charge(X2OpeningListWorker.AdmitResume);
    }

    private void Charge(int work) => X2OpeningListWorker.ChargeDispatch(Clock, work);

    private void Sleep(Step next)
    {
        step = next;
        X2OpeningWorkClock.WaitForVBlank(Clock);
    }
}
