using XSharp.Engine;

namespace XSharp.Gameplay.X2;

/// <summary>
/// Work the caller must perform before the opening task can resume. These
/// boundaries do not specify elapsed fields or a number of worker visits.
/// </summary>
public enum X2OpeningWork : byte
{
    None,
    ResetOpening,
    ResetPoint,
    PointList20,
    PointList04,
    LoadPoint,
    ResetMenu,
    MenuList20,
    MenuList26,
    MenuList28,
    MenuDirectStores,
    MenuList78
}

/// <summary>
/// X2 USA $00:8815 through the first point and the interrupted route to
/// $00:9151. Owns the foreground control bytes and its slot-four ramp.
/// The caller owns polling, scheduling, worker execution and actor effects.
/// </summary>
public sealed class X2OpeningSequenceControl
{
    private enum Step : byte
    {
        Begin, ReturnFromReset, BeginPoint, ResetPoint, PointList20, PointList04,
        LoadPoint, Preload, Dispatch, BeginMenu, DimMenu, MenuList20, InitMenu,
        MenuList26, MenuSelector, MenuList28, RepeatPrefix, MenuActors
    }

    private readonly X2OpeningBrightness brightness = new();
    private Step next;
    private bool synchronous;
    private bool repeatedPrefix;

    public X2OpeningWork PendingWork { get; private set; }
    public byte Mode { get; private set; }
    public byte Phase { get; private set; }
    public byte Scene { get; private set; }
    public byte Checkpoint { get; private set; }
    public ushort TargetY { get; private set; }
    public ushort CameraY { get; private set; }
    public ushort PreviousCameraY { get; private set; }
    public byte SceneClock { get; private set; }
    public byte MenuActorVisits { get; private set; }
    public byte Brightness => Menu?.Brightness ?? brightness.Value;
    public bool TransitionActive => Menu?.TransitionActive ?? (!synchronous && brightness.Active);
    public byte TransitionDelay => Menu?.TransitionDelay ?? (synchronous ? (byte) 0 : brightness.Delay);
    public byte SynchronousDelay => synchronous ? brightness.Delay : (byte) 0;
    public bool NeedsNextScene => Scene == 8;
    public X2OpeningMenuControl? Menu { get; private set; }

    /// <summary>
    /// Run one admitted scheduler pass, starting in the same pass as $835C.
    /// Supply the last latched pad and the post-actor $1F36 signal for scene
    /// four. Stop at outstanding work, the next scene or a live menu.
    /// </summary>
    public void Advance(X2OpeningPad pad, byte sceneSignal = 0)
    {
        if (PendingWork != X2OpeningWork.None)
            throw new InvalidOperationException($"The opening is waiting for {PendingWork}.");
        if (Menu != null || NeedsNextScene)
            throw new InvalidOperationException("The opening has already handed off control.");

        switch (next)
        {
            case Step.Begin:
                // $8815..88C1 initializes the nested phase before the reset.
                Phase = 2;
                RequestReset(X2OpeningWork.ResetOpening, Step.ReturnFromReset);
                break;
            case Step.ReturnFromReset:
                next = Step.BeginPoint;
                FinishOpeningHandler(pad);
                break;
            case Step.BeginPoint:
                BeginDescent(Step.ResetPoint); // $88EB
                break;
            case Step.ResetPoint:
                if (DescentFinished())
                {
                    Scene = 2;
                    RequestReset(X2OpeningWork.ResetPoint, Step.PointList20);
                }
                break;
            case Step.PointList20:
                Request(X2OpeningWork.PointList20, Step.PointList04); // $A1ED
                break;
            case Step.PointList04:
                Request(X2OpeningWork.PointList04, Step.LoadPoint);   // $8905
                break;
            case Step.LoadPoint:
                Request(X2OpeningWork.LoadPoint, Step.Preload);       // $A1FE
                break;
            case Step.Preload:
                // $A201..A218 saves the target before shifting both words.
                TargetY = CameraY;
                CameraY = (ushort) (TargetY - 256);
                PreviousCameraY = (ushort) (CameraY - 32);
                next = Step.Dispatch;
                FinishOpeningHandler(pad);
                break;
            case Step.Dispatch:
                VisitScene(pad, sceneSignal);
                break;
            case Step.BeginMenu:
                // $904E..9059 cancels the old slot and starts a synchronous
                // decrease from its last published value on this same visit.
                Phase = 2;
                BeginDescent(Step.DimMenu);
                break;
            case Step.DimMenu:
                if (DescentFinished())
                    RequestReset(X2OpeningWork.ResetMenu, Step.MenuList20);
                break;
            case Step.MenuList20:
                Request(X2OpeningWork.MenuList20, Step.InitMenu);     // $90A4
                break;
            case Step.InitMenu:
                // $90A7..911C selects point zero, requests forced blank
                // and enters the first $9255 prefix through $9248.
                Checkpoint = 0;
                brightness.Reset(0x80);
                next = Step.MenuList26; // $925B
                break;
            case Step.MenuList26:
                Request(X2OpeningWork.MenuList26, Step.MenuSelector); // $9263
                break;
            case Step.MenuSelector:
                // $9266..9271 yields again. Only the first call continues
                // into $9275. The standalone $911F call returns to $9122.
                next = repeatedPrefix ? Step.MenuActors : Step.MenuList28;
                break;
            case Step.MenuList28:
                Request(X2OpeningWork.MenuList28, Step.RepeatPrefix);
                break;
            case Step.RepeatPrefix:
                repeatedPrefix = true;
                next = Step.MenuList26; // $911F -> $9255 -> $925B
                break;
            case Step.MenuActors:
                // Each $913B pass yields at $9141, including the fourth.
                if (MenuActorVisits < 4)
                    MenuActorVisits++;
                else
                    Menu = new X2OpeningMenuControl();
                break;
        }
    }

    /// <summary>
    /// Finish the outstanding service in the current pass. List $28, the
    /// NMI-masked direct stores and list $78 chain without a scheduler yield.
    /// All other returns here reach an explicit one-count suspension.
    /// </summary>
    public void CompleteWork(X2OpeningWork work)
    {
        if (work == X2OpeningWork.None || work != PendingWork)
            throw new InvalidOperationException($"Expected {PendingWork}, received {work}.");

        PendingWork = X2OpeningWork.None;
        switch (work)
        {
            case X2OpeningWork.PointList04:
                Checkpoint = 3; // $8900..8905
                break;
            case X2OpeningWork.LoadPoint:
                // Stage zero point three at $06:A5BA, camera Y from $E600.
                CameraY = PreviousCameraY = 1536;
                break;
            case X2OpeningWork.ResetMenu:
                CameraY = PreviousCameraY = 0;
                break;
            case X2OpeningWork.MenuList28:
                PendingWork = X2OpeningWork.MenuDirectStores;
                break;
            case X2OpeningWork.MenuDirectStores:
                PendingWork = X2OpeningWork.MenuList78;
                break;
        }
    }

    private void Request(X2OpeningWork work, Step resume)
    {
        PendingWork = work;
        next = resume;
    }

    private void RequestReset(X2OpeningWork work, Step resume)
    {
        // $87F4 clears the display shadow. Each $86CD tail yields at $86D4.
        brightness.Reset();
        Request(work, resume);
    }

    private void BeginDescent(Step resume)
    {
        synchronous = true;
        brightness.Fall();
        next = resume;
    }

    private bool DescentFinished()
    {
        brightness.Advance();
        synchronous = brightness.Active;
        return !synchronous;
    }

    private void VisitScene(X2OpeningPad pad, byte signal)
    {
        bool rise = false;
        bool fall = false;
        if (Scene == 2)
        {
            // $8916 streams on equality. Only overshoot synchronizes the
            // previous Y and reaches the three type-one calls before $8641.
            CameraY += 32;
            if (CameraY > TargetY)
            {
                CameraY = PreviousCameraY = TargetY;
                Scene = 4;
                rise = true;
            }
        }
        else
        {
            // $8994 sees the old shadow before $CE73. Both $897E and
            // $8994 run the object pass even on their last visit.
            if (Scene == 6 && Brightness == 0)
                Scene = 8;
            SceneClock = unchecked((byte) (SceneClock + 1));
            if (Scene == 4 && (signal & 0x80) != 0)
            {
                Scene = 6;
                fall = true;
            }
        }

        FinishOpeningHandler(pad);
        // The later slot-four visit still runs on the interrupting pass.
        if (rise)
            brightness.Rise();
        else if (fall)
            brightness.Fall();
        else
            brightness.Advance();
    }

    private void FinishOpeningHandler(X2OpeningPad pad)
    {
        // $8879..8894 only tests the latched rising edge after the nested
        // handler returns. The new mode is dispatched after $8822 yields.
        if (Phase != 0 && pad.Pressed.HasStart())
        {
            Mode = 2;
            Phase = Scene = 0;
            next = Step.BeginMenu;
        }
    }
}
