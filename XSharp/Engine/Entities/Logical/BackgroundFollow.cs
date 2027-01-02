using System;
using System.Linq;
using XSharp.Serialization;
using XSharp.Engine.Entities.Enemies.Minibosses.ThunderSlimer;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Logical;

public enum BackgroundFollowMode { Unchanged, Half, Full, HalfX, HalfY, Hold }

[Entity("env_background_follow")]
public sealed class BackgroundFollow : LogicalEntity, IBackgroundScrollSource
{
    [Property] public string CheckpointModes { get; set; } = "";
    [Property] public bool RepeatHorizontally { get; set; }
    [field: NamedSnapshotOnly] internal bool X2CheckpointTracking { get; private set; }
    [NamedSnapshotOnly] private bool hidden;
    [NamedSnapshotOnly] private int riseRemaining;
    [NamedSnapshotOnly] private int riseStep;
    [NamedSnapshotOnly] private bool interruptedRise;
    [NamedSnapshotOnly] private EntityReference heldAnchor;
    [NamedSnapshotOnly] private Vector? pendingPivot;
    // X2 $00:E01D starts a rise without clearing $1EAA. A hidden page can
    // retain an earlier hold after a crossing rejected by $04:DD40.
    [NamedSnapshotOnly] internal bool TransitionHeld;
    internal bool Rising => riseRemaining != 0;
    public bool BackgroundVisible => !hidden;
    public bool ControlsBackground => Enabled;
    [field: NamedSnapshotOnly] public int? RepeatingSceneRow { get; private set; }
    internal ThunderSlimer HeldSlimer => Enabled && !Rising && !interruptedRise && Mode == BackgroundFollowMode.Hold &&
        heldAnchor?.Target is ThunderSlimer { Alive: true, MarkedToRemove: false } body ? body : null;
    public bool UpperBackgroundOverTerrain => RepeatingSceneRow.HasValue || HeldSlimer != null;
    public Vector BackgroundCameraPosition { get; private set; }
    public BackgroundFollowMode Mode { get; private set; }
    public Vector Offset { get; private set; }
    public override bool UpdateAfterCamera => true;

    // X1 $80:DEF1 and X2 $00:E5E9 use mode two with selector zero.
    // The initial BG2 page and the signed offsets from $00:E645..E64D
    // have separate lifetimes. A fixed parallax origin only suffices when
    // every point agrees with its half-speed target. A later marker changes
    // the respawn index without reloading the tracking registers.
    internal static void PlaceHalfSpeedCheckpoint(BaseEngine engine, Checkpoint point)
    {
        static bool Displaced(EntityReference<Checkpoint> reference) =>
            reference.Target is { Scroll: 0 } row &&
            row.BackgroundPos != row.CameraPos.Scale(0.5f).RoundToFloor() + row.ForceBackground;

        if (point.Scroll != 0 || !engine.Checkpoints.Any(Displaced) ||
            engine.Entities.Any(e => (e is BackgroundFollow or BackgroundScroll) && !engine.IsInterfaceEntity(e)))
            return;

        var follow = engine.Entities.Create<BackgroundFollow>().Target;
        follow.X2CheckpointTracking = engine.CurrentGame == Content.OriginalGame.X2;
        follow.Spawn();
    }

    internal void RestoreX2Tracking(Vector position, Vector offset)
    {
        if (!Enabled || Mode != BackgroundFollowMode.Half || Rising || interruptedRise) return;
        BackgroundCameraPosition = position;
        Offset = offset;
    }

    internal void AdvanceX2ReadyCamera()
    {
        if (X2CheckpointTracking && Enabled && Mode == BackgroundFollowMode.Half && !Rising &&
            !interruptedRise && Engine.Camera != null)
            TrackCamera();
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        KillOnOffscreen = false;
        Reset();
    }

    [Input]
    public void Reset()
    {
        ClearHeldAnchor();
        hidden = false;
        TransitionHeld = false;
        riseRemaining = 0;
        interruptedRise = false;
        var checkpoint = Engine.CurrentCheckpoint;
        BackgroundCameraPosition = checkpoint?.BackgroundPos ?? default;
        Offset = checkpoint?.ForceBackground ?? default;
        int point = checkpoint?.Point ?? 0;
        // Legacy desert exports inferred Hold from the displaced initial page.
        // $00:E5E2 installs mode 2 for selector zero even on a displaced page.
        if (checkpoint?.Scroll == 0 && TargetName == "desert_background" &&
            Engine.CurrentLevelPackage is { Game: Content.OriginalGame.X2, Stage: 7, NativeControllersEnabled: true } package)
        {
            if (CheckpointModes == "Half,Half,Hold" && IO.JsonLevelLoader.HasLegacyOstrichArena(package))
                CheckpointModes = "Half,Half,Half";
            X2CheckpointTracking = true;
        }
        var modes = CheckpointModes?.Split(',') ?? [];
        // Earlier exports end before the controller-selected arena point.
        // X2 $00:E64E reads selector $10, whose $06:A4BF program sets
        // $1E99 to $0C. An authored mode still takes precedence.
        if (point >= modes.Length && checkpoint?.Scroll == 0x10 &&
            Engine.CurrentGame == Content.OriginalGame.X2 && Engine.CurrentLevelPackage?.NativeControllersEnabled != false)
        {
            Mode = BackgroundFollowMode.Hold;
            return;
        }
        Mode = point < modes.Length && Enum.TryParse<BackgroundFollowMode>(modes[point], true, out var mode)
            && Enum.IsDefined(mode) && mode != BackgroundFollowMode.Unchanged ? mode : BackgroundFollowMode.Half;
    }

    [Input] public void Hide() => hidden = true;
    [Input] public void Show() => hidden = false;

    public void RiseTo(Vector page, int distance, int step)
    {
        ClearHeldAnchor();
        Mode = BackgroundFollowMode.Hold;
        interruptedRise = false;
        BackgroundCameraPosition = page;
        // A negative distance schedules the initial jump on the next camera update.
        riseRemaining = -System.Math.Max(0, distance);
        riseStep = System.Math.Max(1, step);
    }

    public void Change(Vector offset, BackgroundFollowMode mode) => Change(offset, mode, clearPendingRise: false);

    public void Change(Vector offset, BackgroundFollowMode mode, bool clearPendingRise)
    {
        ClearHeldAnchor();
        // X2 $04:DCC3 and $03:F734 change the tracking mode without clearing
        // $1F3A. $03:F66A explicitly clears it, even after an interruption.
        interruptedRise = !clearPendingRise && (interruptedRise || Rising);
        riseRemaining = 0;
        Offset = offset;
        if (mode != BackgroundFollowMode.Unchanged) Mode = mode;
    }

    // Applied after camera motion and before normal background tracking.
    public void ApplyCameraAnchor(Vector offset)
    {
        if (Enabled && !Rising && !interruptedRise && Engine.Camera != null)
            BackgroundCameraPosition = Engine.Camera.LeftTop.RoundToFloor() + offset;
    }

    // X1 $84:B3F3 publishes an actor slot only while the page is held
    // and no rise is in progress. $80:D55D consumes one publication
    // after the foreground camera has moved.
    public void PublishHeldAnchor(Entity body, Vector pivot)
    {
        if (!Enabled || Rising || interruptedRise || Mode != BackgroundFollowMode.Hold) return;
        heldAnchor = Engine.Entities.GetReferenceTo(body);
        pendingPivot = pivot;
    }

    internal void ReleaseHeldAnchor(Entity body)
    {
        if (heldAnchor?.Target != body) return;
        TransitionHeld = false;
        Change(Offset, BackgroundFollowMode.Half);
    }

    private void ClearHeldAnchor()
    {
        RepeatingSceneRow = null;
        heldAnchor = null;
        pendingPivot = null;
    }

    // $00:D228 writes full scroll words. The PPU keeps sampling the same
    // loaded pair of screens as the platform crosses a page edge.
    public void ApplyPlatformAnchor(Vector offset, int row)
    {
        ApplyCameraAnchor(offset);
        if (Enabled && Mode == BackgroundFollowMode.Hold && !Rising && !interruptedRise)
            RepeatingSceneRow = row;
    }

    // $80:DF1E. X1 modes $02, $04, $0C and $0E are the checkpoint and
    // ordinary tracking modes. Mode $06 also needs the page-rise program.
    internal void RestoreX1Tracking(byte sourceMode, Vector position, Vector offset)
    {
        if (!Enabled || Rising || interruptedRise) return;
        var mode = sourceMode switch
        {
            0x02 => BackgroundFollowMode.Half,
            0x04 => BackgroundFollowMode.Full,
            0x0C => BackgroundFollowMode.Hold,
            0x0E => BackgroundFollowMode.HalfX,
            _ => BackgroundFollowMode.Unchanged
        };
        if (mode == BackgroundFollowMode.Unchanged) return;
        ClearHeldAnchor();
        Mode = mode;
        Offset = offset;
        BackgroundCameraPosition = position;
    }

    // The acquisition pass can still consume camera motion while the
    // entity dispatcher is held. Leave transition clocks alone.
    internal void ApplyX1TankCamera()
    {
        if (Enabled && !Rising && !interruptedRise && Engine.Camera != null &&
            Mode is BackgroundFollowMode.Half or BackgroundFollowMode.Full or BackgroundFollowMode.HalfX)
            TrackCamera();
    }

    private void TrackCamera() =>
        BackgroundCameraPosition = Advance(BackgroundCameraPosition, Engine.Camera.LeftTop, Offset, Mode);

    protected override void OnThink()
    {
        base.OnThink();
        var pivot = pendingPivot;
        pendingPivot = null;
        if (!Enabled || Engine.Camera == null) return;
        if (Rising)
        {
            int dy = riseRemaining < 0 ? riseRemaining : System.Math.Min(riseRemaining, riseStep);
            riseRemaining = riseRemaining < 0 ? -riseRemaining : riseRemaining - dy;
            BackgroundCameraPosition -= new Vector(0, dy);
            return;
        }
        if (pivot.HasValue && Mode == BackgroundFollowMode.Hold &&
            heldAnchor?.Target is { Alive: true, MarkedToRemove: false } body)
            ApplyCameraAnchor(pivot.Value - body.Origin.RoundToFloor());
        TrackCamera();
    }

    public static Vector Advance(Vector previous, Vector camera, Vector offset, BackgroundFollowMode mode)
    {
        if (mode == BackgroundFollowMode.Hold) return previous;
        int x = camera.X.Floor(), y = camera.Y.Floor();
        if (mode is BackgroundFollowMode.Half or BackgroundFollowMode.HalfX) x >>= 1;
        if (mode is BackgroundFollowMode.Half or BackgroundFollowMode.HalfY) y >>= 1;
        return new Vector(Track(previous.X.Floor(), x + offset.X.Floor(), 16, 256),
            Track(previous.Y.Floor(), y + offset.Y.Floor(), 16, 256));
    }

    internal static int Track(int previous, int target, int maxStep, int page)
    {
        if (maxStep <= 0) return target;
        int delta = target - previous;
        int distance = System.Math.Abs(delta);
        if (distance < maxStep) return target;
        if (page > 0 && distance >= page + maxStep / 2)
            return target - System.Math.Sign(delta) * page;
        return previous + System.Math.Sign(delta) * maxStep;
    }
}
