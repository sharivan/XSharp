using XSharp.Engine;

namespace XSharp.Gameplay.X2;

/// <summary>Calls that retain slot zero until the host delivers a yield or a return.</summary>
public enum X2BootstrapService : byte
{
    None, Diagnostic, Transfer00, Transfer01, Transfer02, Selector11
}

/// <summary>
/// X2 USA cold NTSC startup from the registered $81D7 task to the jump at $835C.
/// The host supplies normal NMI entries, slot-six checkpoints, external service
/// returns and the high-WRAM header comparison. No elapsed display time is inferred.
/// </summary>
public sealed class X2BootstrapControl
{
    private bool? headerMatches;

    public X2BootstrapControl(bool headerMatches) => this.headerMatches = headerMatches;

    internal X2BootstrapControl() { } // The connected clock waits for the actual header decision.

    internal enum Resume : byte
    {
        FirstList, FirstWorker, SecondList, SecondWorker, PrepareDisplay, RefreshWait,
        DiagnosticRise, Diagnostic, DiagnosticRefresh, DiagnosticWait, ReadMarker,
        ColdRefreshWait, ColdRise, ColdHold, CheckTransfers, BeforeHeader, PrepareHeader,
        CheckHeader, QueueSetting, SelectTitle, StartRamp, PollRamp, FirstCopy, PollCopy,
        RestoreColor, NextColor, ClearLatch, Opening
    }

    // $06:8081..8086, low nibbles only. $82FB traverses the table backwards.
    private static ReadOnlySpan<byte> CopyWaits => [1, 5, 2, 4, 2, 5];

    // $06:FA01 + 5 * command. The single upload in each list covers its whole resource.
    internal static readonly X2CompressedGraphicsResource FirstSource = new(0x1CC180, 0xA00);
    internal static readonly X2CompressedGraphicsResource SecondSource = new(0x1EBD79, 0x480);

    private readonly X2OpeningBrightness brightness = new(0x80);
    private Resume next;
    private byte delay = 1;
    private int copyIndex;

    // The optional scheduler observes the same continuation as the controller.
    internal Resume Continuation => next;
    internal bool BrightnessActive => brightness.Active;
    public bool HeaderKnown => headerMatches.HasValue;
    public bool HeaderMatches => headerMatches ?? throw new InvalidOperationException("The retained header has not been compared.");

    internal void SetHeaderDecision(bool matches)
    {
        if (HeaderKnown && HeaderMatches != matches)
            throw new ArgumentException("The mismatch count disagrees with the host decision.", nameof(matches));
        headerMatches = matches;
    }

    public X2OpeningPad Pad { get; private set; }
    public byte NmiCount { get; private set; }
    public byte PassCount { get; private set; }
    public bool DisplaySignalPending { get; private set; }
    public byte SlotState => (byte) (next == Resume.FirstList ? 1 :
        Service != X2BootstrapService.None || OpeningReady ? 3 : 2);
    public byte Delay => brightness.Active ? brightness.Delay : delay;
    public byte Brightness => brightness.Value;
    public byte ColorMath { get; private set; }
    public byte FixedColor { get; private set; }
    public byte SkipMask { get; private set; }
    public byte SkipArgument { get; private set; }
    public byte? GraphicsResource { get; private set; }
    public X2CompressedGraphicsResource? GraphicsSource => GraphicsResource switch
    {
        0x0F => FirstSource,
        0x24 => SecondSource,
        _ => null
    };
    public bool GraphicsRunning { get; private set; }
    public ushort UploadBytes { get; private set; }
    public X2BootstrapService Service { get; private set; }

    /// <summary>$7E:FFFF starts at zero. Other writers can change it between the two reads.</summary>
    public byte ColdMarker { get; set; }

    /// <summary>Enter $8815 with the current pad and pass before acknowledging $09CE.</summary>
    public bool OpeningReady => next == Resume.Opening;

    /// <summary>
    /// A completed normal NMI posts $09CE even while the prior pass is busy.
    /// Supply only actual entries. A masked interrupt does not call this method.
    /// </summary>
    public void PostNmi(Keys sample, bool bypass = false)
    {
        EnsureActive();
        NmiCount = unchecked((byte) (NmiCount + 1));
        if (!DisplaySignalPending)
            UploadBytes = 0; // $7E:2303..232B processes the unblocked upload queue.
        DisplaySignalPending = true;
        Pad = Pad.Poll(sample, bypass);
    }

    /// <summary>Runs slot zero on one $8105 admission. An outstanding service owns the CPU.</summary>
    public bool TryRunPass()
    {
        EnsureActive();
        if (!DisplaySignalPending || Service != X2BootstrapService.None || GraphicsRunning)
            return false;

        PassCount = unchecked((byte) (PassCount + 1));
        if (brightness.Active)
            brightness.Advance();
        else if (next != Resume.FirstList)
            delay = unchecked((byte) (delay - 1)); // $8114 applies only to suspended tasks.
        else
            delay = 0;

        if (!brightness.Active && delay == 0)
            RunTask();
        FinishIfSuspended();
        return true;
    }

    /// <summary>$8186 saw a new display post before slot six completed. Preserve that post.</summary>
    public void YieldGraphics()
    {
        if (!GraphicsRunning || !DisplaySignalPending)
            throw new InvalidOperationException("A running graphics task needs a new display signal to yield.");
        GraphicsRunning = false;
    }

    /// <summary>$B342 retires the request. The requester cannot see this until another pass.</summary>
    public void CompleteGraphics(byte resource) => CompleteGraphics(resource, keepPost: false);

    internal void CompleteGraphics(byte resource, bool keepPost)
    {
        if (!GraphicsRunning || GraphicsResource != resource || (keepPost && !DisplaySignalPending))
            throw new InvalidOperationException("Unexpected startup graphics completion.");
        GraphicsRunning = false;
        GraphicsResource = null;
        DisplaySignalPending = keepPost; // Only a post after the $8125 clear survives.
    }

    /// <summary>The external diagnostic suspended slot zero for one ordinary pass.</summary>
    public void YieldDiagnostic()
    {
        if (Service != X2BootstrapService.Diagnostic)
            throw new InvalidOperationException("The diagnostic is not running.");
        Service = X2BootstrapService.None;
        Wait(Resume.Diagnostic);
        FinishIfSuspended();
    }

    /// <summary>
    /// Return from the outstanding call inside this pass. The diagnostic return
    /// here denotes the normal continuation into $CE63. Its internals are external.
    /// </summary>
    public void CompleteService(X2BootstrapService completed) => CompleteService(completed, markerStored: false);

    // The instruction clock can already have committed $8257 before the
    // next upload begins. The coarse service boundary performs it here.
    internal void CompleteService(X2BootstrapService completed, bool markerStored)
    {
        if (completed == X2BootstrapService.None || completed != Service)
            throw new InvalidOperationException("Unexpected startup service completion.");

        Service = X2BootstrapService.None;
        switch (completed)
        {
            case X2BootstrapService.Diagnostic:
                brightness.Fall(delay: 1);
                next = Resume.DiagnosticRefresh;
                break;
            case X2BootstrapService.Transfer00:
                if (!markerStored)
                    ColdMarker = 1; // $8257 precedes both $F9 requests.
                Service = X2BootstrapService.Transfer01;
                break;
            case X2BootstrapService.Transfer01:
                Service = X2BootstrapService.Transfer02;
                break;
            case X2BootstrapService.Transfer02:
                BeginCommonFade();
                break;
            case X2BootstrapService.Selector11:
                Wait(Resume.StartRamp, 30); // $82CD, after the $FE wrapper.
                break;
        }
        FinishIfSuspended();
    }

    private void RunTask()
    {
        switch (next)
        {
            case Resume.FirstList: // $81D7, list $20
                GraphicsResource = 0x0F;
                Wait(Resume.FirstWorker);
                break;
            case Resume.FirstWorker:
            case Resume.SecondWorker:
                // $AFD7 always yields first. $AFDA checks the busy word on resume.
                if (GraphicsResource.HasValue)
                    Wait(next);
                else if (next == Resume.FirstWorker)
                {
                    UploadBytes = FirstSource.OutputSize;
                    Wait(Resume.SecondList); // $81DC
                }
                else
                {
                    UploadBytes = SecondSource.OutputSize;
                    Wait(Resume.PrepareDisplay); // $81E4
                }
                break;
            case Resume.SecondList: // $81DF, list $2C
                GraphicsResource = 0x24;
                Wait(Resume.SecondWorker);
                break;
            case Resume.PrepareDisplay:
                brightness.Reset(); // $87F4 during the two $87AF clears.
                Wait(Resume.RefreshWait); // $86CD ends in a one-count suspension.
                break;
            case Resume.RefreshWait:
                Wait(Resume.DiagnosticRise); // $81FE, separate from the refresh.
                break;
            case Resume.DiagnosticRise: // $8206 clear, then $CE54
                brightness.Rise(delay: 1, step: 2);
                next = Resume.Diagnostic;
                break;
            case Resume.Diagnostic:
                Service = X2BootstrapService.Diagnostic;
                break;
            case Resume.DiagnosticRefresh:
                Wait(Resume.DiagnosticWait); // $CE69 refresh
                break;
            case Resume.DiagnosticWait:
                Wait(Resume.ReadMarker); // $CE6C
                break;
            case Resume.ReadMarker: // $822D
                if (ColdMarker == 0)
                    Wait(Resume.ColdRefreshWait); // $8233 refresh
                else
                    BeginCommonFade(); // $8246 reads again immediately on this path.
                break;
            case Resume.ColdRefreshWait:
                Wait(Resume.ColdRise); // $8236
                break;
            case Resume.ColdRise:
                brightness.Rise();
                next = Resume.ColdHold;
                break;
            case Resume.ColdHold:
                Wait(Resume.CheckTransfers, 120);
                break;
            case Resume.CheckTransfers: // $8246 samples the marker again after the long hold.
                if (ColdMarker == 0)
                    Service = X2BootstrapService.Transfer00;
                else
                    BeginCommonFade();
                break;
            case Resume.BeforeHeader:
                Wait(Resume.PrepareHeader, 30); // $8279
                break;
            case Resume.PrepareHeader:
                brightness.Reset();
                Wait(Resume.CheckHeader); // $8286 refresh
                break;
            case Resume.CheckHeader when !HeaderMatches:
                Wait(Resume.QueueSetting, 30); // $82B6
                break;
            case Resume.CheckHeader:
            case Resume.QueueSetting:
                Wait(Resume.SelectTitle); // $82C0
                break;
            case Resume.SelectTitle:
                Service = X2BootstrapService.Selector11;
                break;
            case Resume.StartRamp:
                brightness.Reset(15);
                ColorMath = 0xBF;
                FixedColor = 0xFF;
                Wait(Resume.PollRamp, 2);
                break;
            case Resume.PollRamp: // $82ED checks before decrementing the next level.
                if (PollSkip((byte) (FixedColor & 31)))
                    RestoreColor();
                else if (FixedColor == 0xE1)
                {
                    ColorMath = 0;
                    Wait(Resume.FirstCopy, 28);
                }
                else
                {
                    FixedColor--;
                    Wait(Resume.PollRamp, 2);
                }
                break;
            case Resume.FirstCopy:
                copyIndex = CopyWaits.Length - 1;
                Wait(Resume.PollCopy, CopyWaits[copyIndex]);
                break;
            case Resume.PollCopy:
                // $831D sees the 32-byte copy count in Y before restoring the index.
                if (PollSkip(0x20))
                    RestoreColor();
                else if (--copyIndex >= 0)
                    Wait(Resume.PollCopy, CopyWaits[copyIndex]);
                else
                    Wait(Resume.RestoreColor, 50);
                break;
            case Resume.RestoreColor:
                RestoreColor();
                break;
            case Resume.NextColor:
                RestoreColor(increment: true);
                break;
            case Resume.ClearLatch:
                ColorMath = SkipMask = SkipArgument = 0;
                FixedColor = 0xE0;
                next = Resume.Opening;
                break;
            default:
                throw new InvalidOperationException("Unexpected startup continuation.");
        }
    }

    private void BeginCommonFade()
    {
        brightness.Fall();
        next = Resume.BeforeHeader;
    }

    private bool PollSkip(byte argument)
    {
        // $8363 folds both held bytes before masking. Directions never qualify.
        Keys held = Pad.Held;
        SkipMask = (byte) ((held.HasJump() || held.HasDash() ? 0x80 : 0) |
            (held.HasShot() || held.HasWeapon() ? 0x40 : 0) |
            (held.HasSelect() || held.HasLeftWeaponSwitch() ? 0x20 : 0) |
            (held.HasStart() || held.HasRightWeaponSwitch() ? 0x10 : 0));
        if (SkipMask == 0)
            return false;
        SkipArgument = argument;
        return true;
    }

    private void RestoreColor(bool increment = false)
    {
        // $8333..8338 first repeats the current level. 31 is never published on ascent.
        ColorMath = 0xBF;
        int level = (FixedColor & 31) + (increment ? 1 : 0);
        if (level == 31)
        {
            brightness.Reset(0x80);
            Wait(Resume.ClearLatch);
        }
        else
        {
            FixedColor = (byte) (0xE0 | level);
            Wait(Resume.NextColor);
        }
    }

    private void Wait(Resume continuation, byte count = 1)
    {
        next = continuation;
        delay = count;
    }

    private void FinishIfSuspended()
    {
        if (Service != X2BootstrapService.None || OpeningReady)
            return;
        DisplaySignalPending = false; // $812B acknowledges before visiting slot six.
        GraphicsRunning = GraphicsResource.HasValue;
    }

    private void EnsureActive()
    {
        if (OpeningReady)
            throw new InvalidOperationException("Startup has already handed off to the opening task.");
    }
}
