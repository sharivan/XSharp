using System;
using System.IO;

namespace XSharp.Engine.Demos;

/// <summary>Coordinates state restoration and input replay without depending on a renderer or audio device.</summary>
public sealed partial class DemoController
{
    private readonly IDemoStateHost host;
    private readonly DemoSession session = new();
    private string recordingPath;
    private bool snapshotPlayback;
    internal bool PlayingSnapshot => snapshotPlayback && Mode == DemoMode.Playback;
    private PairedMovieClock captureClock;
    internal X3StageTaskClock X3Clock { get; private set; }
    internal X3StageTaskClock.Work? X3TaskWork => X3Clock?.LastWork;
    internal IX2StageAdmission? X2StageAdmission { get; private set; }
    public bool TaskHeld => captureClock?.IsHeld(Position) == true || X3Clock?.Held == true ||
        X2StageAdmission?.Held == true;
    public int CapturedHolds => captureClock?.HoldCount ?? 0;
    public int CapturedScriptedInputs => captureClock?.ScriptedInputs ?? 0;
    private int readyFrames;
    internal IX2ReadyAdmission? X2ReadyAdmission { get; private set; }
    internal bool? X2DisplayPost => X2StageAdmission is { } stage ? stage.DisplayPostPending :
        X2ReadyAdmission is { PlayerRequested: false, InitialPostRelease: int release } ? Position < release : null;
    internal byte? X2TaskCounter => X2StageAdmission is { } stage ? stage.TaskCounter :
        X2ReadyAdmission is { PlayerRequested: false } ready ? ready.TaskCounter : null;
    private int openingScroll;
    internal BizHawkStart ImportedStart
    {
        get;
        private set
        {
            field = value;
            x3PauseReturn = ReadX3PauseReturn(value);
            PresentedX3PauseReturnBrightness = x3PauseReturn?.Brightness;
        }
    }

    // $80:80A6 increments the task scan before dispatching any actor.
    // Input acceptance, a suspended task's return and the gameplay clock
    // are independent events. Only partial imports provide a starting byte.
    internal byte? X1TaskCounter { get; private set; }

    internal void AlignX1TaskClock(BizHawkStart start) =>
        X1TaskCounter = start.Game == Content.OriginalGame.X1 ? start.LowRam.Span[0xB9B] : null;

    internal void AdvanceX1TaskClock()
    {
        if (X1TaskCounter is byte counter && Opening is not { ContinuesTask: true } &&
            host is not BaseEngine { Player.WaitingForX1VictoryCue: true })
            X1TaskCounter = unchecked((byte)(counter + 1));
    }

    internal void EndReady()
    {
        if (ImportingX1Ready && host is BaseEngine engine)
            engine.EndHighwayOpening();
        SetOpeningScroll(0);
        // Cancelling the fill returns directly to the full checkpoint view.
        if (X3Opening is { AwaitingCameraFill: true } && host is BaseEngine game)
            game.ScanX3OpeningPalettes();
        readyFrames = 0;
        X2ReadyAdmission = null;
    }

    // $80:99C0 fills the map above the checkpoint during forced blank.
    // Apply a delta so stopping midway can immediately restore the camera.
    private void SetOpeningScroll(int offset)
    {
        if (offset == openingScroll)
            return;
        if (host is BaseEngine { Camera: { } camera })
            camera.SetOrigin(camera.Origin + (0, offset - openingScroll), false);
        openingScroll = offset;
    }

    internal bool ImportingReady => readyFrames > 0;
    internal int ReadyRemaining => readyFrames == 0 ? -1 : readyFrames - Position;
    internal bool ShowPlayer => ReadyRemaining < 0;
    public bool PlayerDispatched => ShowPlayer && x3PauseReturn == null;
    internal bool ImportingX1Ready => ImportingReady && ImportedStart?.Game == Content.OriginalGame.X1;
    internal bool ImportingX2Ready => ImportingReady && ImportedStart?.Game == Content.OriginalGame.X2;
    internal bool ImportingX3Ready => ImportingReady && ImportedStart?.Game == Content.OriginalGame.X3;
    public X2StageOpening? X2Opening => ImportingX2Ready && ReadyRemaining >= 0 ? new X2StageOpening(ReadyRemaining) : null;
    internal X2StageOpening? PresentedX2Opening => X2Opening.HasValue ? new X2StageOpening(ReadyRemaining + 1) : null;
    public X3StageOpening? X3Opening => ImportingX3Ready && ReadyRemaining >= 0 ? new X3StageOpening(ReadyRemaining) : null;
    internal X3StageOpening? PresentedX3Opening => X3Opening.HasValue ? new X3StageOpening(ReadyRemaining + 1) : null;
    public X1StageOpening? Opening => ImportingX1Ready && ReadyRemaining >= 0 ? new X1StageOpening(ReadyRemaining) : null;
    // OAM and brightness are presented one video update after the controller.
    internal X1StageOpening? PresentedOpening => Opening.HasValue ? new X1StageOpening(ReadyRemaining + 1) : null;
    public DemoMode Mode => session.Mode;
    public int Position => session.Position;
    public int FrameCount => session.FrameCount;
    public bool Active => session.Active;
    public bool RestoringState
    {
        get; private set;
    }

    public DemoController(IDemoStateHost host) => this.host = host ?? throw new ArgumentNullException(nameof(host));

    public void StartRecording(string path)
    {
        EnsureIdle();
        string fullPath = Path.GetFullPath(path);
        var metadata = host.DemoMetadata;
        byte[] state = host.CaptureDemoState();
        session.BeginRecording(state, host.BuildId, host.FrameCounter, metadata);
        recordingPath = fullPath;
    }

    /// <summary>Stops only after an atomic save succeeds, allowing an I/O failure to be retried.</summary>
    public DemoMovie StopRecording()
    {
        var movie = session.GetRecording();
        Bk2MovieFile.Save(recordingPath, movie);
        session.Stop();
        recordingPath = null;
        return movie;
    }

    public void StartPartialPlayback(DemoMovie movie) => StartPartialPlayback(movie, null);

    /// <summary>Optionally use paired X2/X3 video timing. Capture validation finishes
    /// before changing the host. The caller retains ownership of the stream.</summary>
    public void StartPartialPlayback(DemoMovie movie, Stream capture) => StartPartialPlayback(movie, capture, null);

    /// <summary>Limit playback to an explicit number of inputs when only a prefix
    /// is usable. The optional capture must still correspond to the full recording.</summary>
    public void StartPartialPlayback(DemoMovie movie, Stream capture, int? inputCount)
    {
        EnsureIdle();
        ArgumentNullException.ThrowIfNull(movie);
        if (movie.Source != DemoSource.BizHawk || movie.BizHawk == null || host is not BaseEngine engine)
            throw new InvalidDataException("No supported BizHawk player state in this movie.");
        var playback = inputCount.HasValue ? movie.TakeBizHawkInputs(inputCount.Value) : movie;
        var clock = capture == null ? null : PairedMovieClock.Read(movie, capture, inputCount);
        var position = engine.ValidateBizHawkStart(movie.BizHawk);
        // Resolve the input-independent transfer before mutating the host.
        // Paired playback retains its own clock.
        var admission = clock == null && movie.BizHawk.Game == Content.OriginalGame.X2 && movie.BizHawk.LoadingCheckpoint
            ? engine.Content.X2ReadyAdmission?.Invoke(movie.BizHawk) : null;
        byte[] rollback = host.CaptureDemoState();
        RestoringState = true;
        try
        {
            // Stage variants and camera events consult the recording while the
            // world is being restored, before playback consumes the first row.
            ImportedStart = movie.BizHawk;
            engine.ApplyBizHawkStart(movie.BizHawk, position);
            if (x3PauseReturn != null)
                engine.HoldX3PauseRecords(movie.BizHawk);
        }
        catch (Exception original)
        {
            ImportedStart = null;
            try { host.RestoreDemoState(rollback); }
            catch (Exception recovery) { throw new AggregateException("Movie import and rollback both failed.", original, recovery); }
            throw;
        }
        finally { RestoringState = false; }
        X2ReadyAdmission = admission;
        readyFrames = admission == null ? movie.BizHawk.ReadyFrames
            : admission.FirstPost + X2StageOpening.BeginReady().Remaining;
        session.BeginPlayback(playback, inputsOnly: true);
        captureClock = clock;
        X3Clock = clock == null ? X3StageTaskClock.Start(engine, movie.BizHawk) : null;
        AlignX1TaskClock(movie.BizHawk);
    }

    internal const string IncompatibleBuildMessage =
        "The demo snapshot belongs to a different engine build. Use the matching build or align the starting state and use playinputs <movie.bk2>.";
    internal bool IsBuildMismatch(DemoMovie movie) =>
        movie.Source != DemoSource.BizHawk && movie.HasInitialState && movie.EngineBuild != host.BuildId;

    public void StartPlayback(string path)
    {
        StartPlayback(Bk2MovieFile.Read(path));
    }

    /// <summary>Restores an XSharp snapshot from the same engine build, with rollback on invalid state.</summary>
    public void StartPlayback(DemoMovie movie)
    {
        EnsureIdle();
        ArgumentNullException.ThrowIfNull(movie);
        if (movie.Source == DemoSource.BizHawk)
            throw new InvalidDataException($"{movie.Description}. Full BizHawk startup is not supported. Use playdemo <movie.bk2> partial for supported player states. " +
                "For controller input only, align the scene and use playinputs <movie.bk2> [startFrame].");
        if (!movie.HasInitialState)
            throw new InvalidDataException("This movie contains inputs only. Align the starting state and use playinputs <movie.bk2> [startFrame].");
        if (IsBuildMismatch(movie))
            throw new InvalidDataException(IncompatibleBuildMessage);
        var metadata = host.DemoMetadata;
        foreach (string key in new[] { "SHA1", "XSharpEngine", "XSharpPhysics", "XSharpOriginalObjectSlots", "XSharpX1TransferTiming" })
            if (metadata.TryGetValue(key, out string current) &&
                (!movie.Headers.TryGetValue(key, out string recorded) || !string.Equals(current, recorded, StringComparison.OrdinalIgnoreCase)))
                throw new InvalidDataException($"The demo has incompatible {key} metadata.");

        byte[] rollback = host.CaptureDemoState();
        RestoringState = true;
        try
        {
            try
            {
                host.RestoreDemoState(movie.InitialState);
                if (host.FrameCounter != movie.InitialFrame)
                    throw new InvalidDataException("The demo snapshot and starting frame do not agree.");
                // Only a valid native movie owns the pending commands through
                // its recorded timeline. Rollback must retain the host queue.
                if (host is BaseEngine engine)
                    engine.ClearPendingDemoCommands();
            }
            catch (Exception original)
            {
                try
                {
                    host.RestoreDemoState(rollback);
                }
                catch (Exception recovery) { throw new AggregateException("Demo restoration and rollback both failed.", original, recovery); }
                throw;
            }
        }
        finally { RestoringState = false; }
        session.BeginPlayback(movie);
        snapshotPlayback = true;
    }

    /// <summary>Plays inputs against the current state. The caller aligns ROM, checkpoint, RNG and frame offset.</summary>
    public void StartInputPlayback(DemoMovie movie, int startFrame = 0)
    {
        EnsureIdle();
        session.BeginPlayback(movie, startFrame, inputsOnly: true);
    }

    public void StartInputPlayback(string path, int startFrame = 0)
    {
        StartInputPlayback(Bk2MovieFile.Read(path), startFrame);
    }

    public void StopPlayback()
    {
        if (Mode is not (DemoMode.Playback or DemoMode.Completed))
            throw new InvalidOperationException("No demo is playing.");
        // A cancelled READY must not leave the player suspended at the top of the map.
        if (ImportingReady && ReadyRemaining >= -1 && host is BaseEngine { Player: { Alive: true } player })
            player.BeginImportedTeleport();
        if (x3PauseReturn != null && host is BaseEngine engine)
            engine.ReleaseX3PauseRecords();
        EndReady();
        ImportedStart = null;
        captureClock = null;
        X3Clock = null;
        if (host is BaseEngine game)
            game.ReleaseX2StagePresentation();
        X2StageAdmission = null;
        X1TaskCounter = null;
        snapshotPlayback = false;
        session.Stop();
    }

    /// <summary>Consumes one input row only when the host accepts a simulation tick.</summary>
    public bool TryResolveInput(Keys liveInput, out Keys input)
    {
        if (!session.TryResolveInput(liveInput, out input))
            return false;
        X3Clock?.BeginDisplay(input);
        if (X2StageAdmission?.Advance(input) == false)
            X2StageAdmission = null;
        if (X2ReadyAdmission is { PlayerRequested: false } admission && Position >= admission.FirstPost)
        {
            // $9851 runs on the admission display itself. The last READY
            // release precedes the first $CEA4 call by one scheduler post.
            admission.Advance();
            if (admission.PlayerRequested)
                X2StageAdmission = admission.DispatchPlayer((BaseEngine)host, ImportedStart, input);
            readyFrames = Position + (admission.PlayerRequested ? -1 : admission.Ready.Remaining);
        }
        if (Opening is { } opening)
            SetOpeningScroll(opening.ScrollOffset);
        else if (X3Opening is { } third)
            SetOpeningScroll(third.ScrollOffset);
        return true;
    }

    public void RecordConsoleCommand(string command)
    {
        session.RecordConsoleCommand(command);
    }

    public System.Collections.Generic.IEnumerable<string> TakeConsoleCommands()
    {
        return session.TakeConsoleCommands();
    }

    private void EnsureIdle()
    {
        if (Active)
            throw new InvalidOperationException("Stop the active demo before starting another session.");
    }
}
