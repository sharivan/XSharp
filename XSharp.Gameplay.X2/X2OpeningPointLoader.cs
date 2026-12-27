using XSharp.Engine.Parity;

namespace XSharp.Gameplay.X2;

/// <summary>
/// Data supplied for X2 USA stage zero, point three, load set zero.
/// The tile task for this point encounters a zero-length first descriptor.
/// </summary>
public readonly record struct X2OpeningPointSource(X2LayoutLayerCounts Foreground, X2LayoutLayerCounts Background,
    ReadOnlyMemory<X2ObjectGraphicsJob> Objects);

/// <summary>
/// Optional timing model of the first opening point. Enter at $00:A1F0
/// after command $25. The caller services exactly one indicated NMI after
/// each false return. A true return resumes the caller at $A1F6.
/// </summary>
public sealed class X2OpeningPointLoader : IX2OpeningPointLoader
{
    private enum Step : byte
    {
        Clear, PublishStageList, CheckStage, StartLayout, ExpandLayout, DisplayReady,
        InstallCamera, ContinueFill, ShiftBackground, CommonPalette, PublishCommonList,
        RequestObjects, PollObjects, EmptyTileList, ActivateCameras, Return, Completed
    }

    private enum Layer : byte { Foreground, Background, ShiftedBackground }

    private const int Yield = 46 + 314; // JSR $815F and the byte-index requester save.
    private const int IdleTail = 5 * 228 + 96 + 134; // $8118..812B through the empty $8136 jump.
    private const int ClearEvents = 164 + 512 * (46 + 14 + 14 + 22) - 6 + 128; // $DB74
    private const int InitialWork = 1304 + ClearEvents + X2OpeningWorkClock.ClearStaging; // $A1F0..9DA6

    // $DB8B installs a pointer per indexed position. Stage zero ends at
    // position 229. Empty group gaps still run the $DBCB copy loop.
    private const int Groups = 46, Records = 74, Positions = 230;
    private const int EventIndex = 596 + (Groups + 1) * 206 + 6 + Groups * (110 + 110 - 6) +
        Positions * 328 + Records * (1438 + 6) + Groups * (22 - 6) + 142 + (257 - Positions) * 320 - 6 + 134;

    private readonly Func<byte, X2OpeningListRequest> readList;
    private readonly X2OpeningPointSource source;
    private readonly ushort validationWord;
    private readonly int layoutWork;
    private readonly X2CameraTileQueue tiles = new();
    private readonly X2ObjectGraphicsLoader objects = new();
    private X2OpeningListWorker? list;
    private ushort[] uploads = [];
    private int remaining = InitialWork;
    private Step step;
    private Layer layer;
    private int rows;

    public bool AdmittedPass { get; private set; }
    public bool BusyNmi { get; private set; }
    public bool DisplayResetCrossing { get; private set; }
    public ReadOnlySpan<ushort> PendingUploads => uploads;
    public ReadOnlySpan<byte> PendingTiles => tiles.Sizes;
    public bool PendingPalette { get; private set; }
    public ushort CameraY { get; private set; }
    public ushort BackgroundX { get; private set; }
    public int TileQueueBytes => tiles.QueueBytes;
    public bool ObjectActive => objects.Phase != X2ObjectGraphicsPhase.Inactive;
    public byte? ActiveResource => list is { Retired: false } ? list.Resource
        : objects.DecoderBusy ? objects.Resource : null;
    public bool CamerasActive { get; private set; }

    public X2OpeningPointLoader(Func<byte, X2OpeningListRequest> readList, X2OpeningPointSource source,
        ushort validationWord)
    {
        ArgumentNullException.ThrowIfNull(readList);
        this.readList = readList;
        this.source = source;
        this.validationWord = validationWord;
        layoutWork = X2OpeningLayoutWork.Estimate(source.Foreground, source.Background);
    }

    public bool Advance(SnesNtscCpuClock clock)
    {
        ArgumentNullException.ThrowIfNull(clock);
        if (step == Step.Completed)
            throw new InvalidOperationException("The opening point service has already returned.");

        AdmittedPass = false;
        DisplayResetCrossing = false;
        if (!BusyNmi)
        {
            uploads = [];
            tiles.Clear();
            PendingPalette = false;
            objects.Queue.Acknowledge();
        }
        BusyNmi = false;
        if (list is { Retired: false })
            return DispatchList(clock);

        switch (step)
        {
            case Step.Clear:
                // $DB74 and $ADD3 run in the original foreground admission.
                if (!RunForeground(clock))
                    return false;
                return StartList(clock, 0x20, Step.PublishStageList);
            case Step.PublishStageList:
                Publish(clock);
                return Suspend(clock, Step.CheckStage, Yield); // $9DAE
            case Step.CheckStage:
                Admit(clock);
                return Suspend(clock, Step.StartLayout, 516 + Yield); // $9DB1..9E63
            case Step.StartLayout:
                Admit(clock);
                PendingPalette = true;
                // $9E66..9E77, one 128-word descriptor at $60 then $B83A.
                remaining = 246 + 1220 + 128 * 234 + layoutWork;
                step = Step.ExpandLayout;
                goto case Step.ExpandLayout;
            case Step.ExpandLayout:
                if (!RunForeground(clock))
                    return false;
                // $9E7A..9E7C. $87AF masks NMIs during its 256 word writes.
                // A VBlank here still sees $09CE posted on re-enable.
                step = Step.DisplayReady;
                if (clock.AdvanceCpuWork(16 + 46 + X2OpeningWorkClock.Setup).VBlankEdges != 0)
                {
                    DisplayResetCrossing = BusyNmi = true;
                    return false;
                }
                goto case Step.DisplayReady;
            case Step.DisplayReady:
                return Suspend(clock, Step.InstallCamera, Yield); // $9E7F
            case Step.InstallCamera:
                Admit(clock);
                Charge(clock, 3286 + 46); // $9E82..9E85, including write list $10.
                CameraY = 0x600;
                return BeginFill(clock, Layer.Foreground);
            case Step.ContinueFill:
                Admit(clock, wide: true);
                Charge(clock, 36 + 22); // $B368 PLA / BRA
                return FillPair(clock);
            case Step.ShiftBackground:
                Admit(clock);
                Charge(clock, 330); // $9E8E..9EA9, stage and first selector zero.
                BackgroundX += 256;
                return BeginFill(clock, Layer.ShiftedBackground);
            case Step.CommonPalette:
                Admit(clock);
                BackgroundX -= 256;
                PendingPalette = true;
                Charge(clock, 406 + 2 * 5040); // $9EAF..9EFA, including both partial palettes.
                return StartList(clock, 0, Step.PublishCommonList);
            case Step.PublishCommonList:
                Publish(clock);
                PendingPalette = true;
                return Suspend(clock, Step.RequestObjects, 172 + 5040 + 4964 + Yield); // $9F03..9F11
            case Step.RequestObjects:
                Admit(clock);
                objects.Request(0, 0);
                objects.PostDisplaySignal();
                Charge(clock, 718 + Yield + 128); // $AD1C registration, then $8118 to slot one.
                return VisitObjects(clock);
            case Step.PollObjects:
                return ResumeObjects(clock);
            case Step.EmptyTileList:
                Admit(clock);
                // $9F1A..9F22. Slot two runs in this same pass. Its $B101
                // first descriptor is zero. The requester must still wait.
                const int tile = 278 + 520 + 98; // fresh entry, $B101..B1A5, $8157..815D
                return Suspend(clock, Step.ActivateCameras, 766 + Yield + tile - 100);
            case Step.ActivateCameras:
                Admit(clock);
                CamerasActive = true;
                PendingPalette = true;
                // $9F25..9F3B. $B1B2 reads two rows. $DB8B indexes the stage
                // zero stream (46 groups and 74 events). End by JMP $815F.
                return Suspend(clock, Step.Return, 318 + 9304 + EventIndex + X2OpeningWorkClock.Setup + 314);
            case Step.Return:
                Admit(clock);
                step = Step.Completed;
                return true;
            default:
                throw new InvalidOperationException("Unknown opening point phase.");
        }
    }

    private bool RunForeground(SnesNtscCpuClock clock)
    {
        BusyNmi = !X2OpeningWorkClock.RunUntilVBlank(clock, ref remaining);
        return !BusyNmi;
    }

    private bool StartList(SnesNtscCpuClock clock, byte selector, Step publish)
    {
        step = publish;
        list = new(readList(selector), validationWord);
        return DispatchList(clock);
    }

    private bool DispatchList(SnesNtscCpuClock clock)
    {
        var worker = list!;
        int before = worker.Admissions;
        bool retired = worker.Advance(clock);
        if (before != 0 && worker.Admissions != before)
            AdmittedPass = true;
        if (retired)
            X2OpeningWorkClock.WaitForVBlank(clock);
        return false;
    }

    private void Publish(SnesNtscCpuClock clock)
    {
        Admit(clock);
        Charge(clock, X2OpeningListWorker.Publish);
        uploads = [list!.UploadBytes];
        list = null;
    }

    private bool BeginFill(SnesNtscCpuClock clock, Layer nextLayer)
    {
        layer = nextLayer;
        rows = 16;
        Charge(clock, layer == Layer.Foreground ? 872 : 850); // $B347 or $B350 through $B357.
        return FillPair(clock);
    }

    private bool FillPair(SnesNtscCpuClock clock)
    {
        // $B35A..B382 emits two rows and checks the decremented offset.
        // $B441 wraps $B560, whose transfer splits are shared with scrolling.
        int build = tiles.AppendFillPair(layer == Layer.Foreground ? (ushort) 0x1000 : BackgroundX);
        Charge(clock, build + 2 * (46 + 350 + 160 + 16));
        rows -= 2;
        if (rows != 0)
            return Suspend(clock, Step.ContinueFill, 30 + Yield + 16); // PHA, wide saved indices.

        Charge(clock, 6 + 98); // taken BMI and $B36B..B36D.
        if (layer == Layer.Foreground)
        {
            Charge(clock, 46); // $9E88. No yield separates the two layers.
            return BeginFill(clock, Layer.Background);
        }
        return Suspend(clock, layer == Layer.Background ? Step.ShiftBackground : Step.CommonPalette, Yield);
    }

    private bool ResumeObjects(SnesNtscCpuClock clock)
    {
        objects.PostDisplaySignal();
        if (objects.DecoderBoundary != X2GraphicsDispatchBoundary.BetweenPasses)
        {
            while (objects.DecoderBoundary != X2GraphicsDispatchBoundary.BetweenPasses)
                Charge(clock, objects.AdvanceDecoder().IntrinsicMasterCycles);
            if (!objects.DisplaySignalPending)
            {
                // $8125 consumed a post after the last decoder checkpoint.
                X2OpeningWorkClock.WaitForVBlank(clock);
                return false;
            }
            Charge(clock, 82); // $80F8..80FE after a cooperative decoder yield.
        }
        Admit(clock);
        Charge(clock, 54 + Yield + 128); // $9F1A busy, $9F17 wait, slot transition.
        return VisitObjects(clock);
    }

    private bool VisitObjects(SnesNtscCpuClock clock)
    {
        var visit = objects.VisitPrepared(source.Objects.Span, validationWord);
        Charge(clock, visit.IntrinsicMasterCycles + X2ObjectGraphicsLoader.ScanInactiveSlotsToDecoderMasterCycles);
        var transfers = objects.Queue.Transfers;
        if (!transfers.IsEmpty)
        {
            uploads = new ushort[transfers.Length];
            for (int i = 0; i < transfers.Length; i++)
                uploads[i] = transfers[i].ByteCount;
        }
        PendingPalette = objects.Queue.PalettePending;
        step = ObjectActive ? Step.PollObjects : Step.EmptyTileList;
        Charge(clock, objects.DispatchDecoder().IntrinsicMasterCycles);
        while (objects.DecoderBoundary != X2GraphicsDispatchBoundary.BetweenPasses)
            if (clock.AdvanceCpuWork(objects.AdvanceDecoder().IntrinsicMasterCycles).VBlankEdges != 0)
                return false;
        X2OpeningWorkClock.WaitForVBlank(clock);
        return false;
    }

    private void Admit(SnesNtscCpuClock clock, bool wide = false)
    {
        AdmittedPass = true;
        Charge(clock, X2OpeningListWorker.AdmitResume + (wide ? 16 : 0));
    }

    private bool Suspend(SnesNtscCpuClock clock, Step resume, int work)
    {
        Charge(clock, work + IdleTail);
        step = resume;
        X2OpeningWorkClock.WaitForVBlank(clock);
        return false;
    }

    private static void Charge(SnesNtscCpuClock clock, int work)
    {
        if (clock.AdvanceCpuWork(work).VBlankEdges != 0)
            throw new InvalidOperationException("Unexpected display crossing in an opening point task.");
    }
}
