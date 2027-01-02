using System;
using System.Linq;
using XSharp.Engine.Parity;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities;

/// <summary>Optional native camera-limit transitions, driven by the engine's own level requests.</summary>
public abstract class NativeCameraBoundsController : Entity, IPlayerUpdateObserver, ICameraUpdateObserver, ICameraConstraintRequestObserver
{
    private NativeCameraBoundsControl control = new();
    private bool initialized;
    private bool nativeInitialImported;
    private Box published;
    private Box pendingRequest;
    // A Box represents a drawable viewport and normalizes its corners. Keep
    // a directed scroll destination separately when it cannot fit in a Box.
    [XSharp.Serialization.NamedSnapshotOnly] private int? pendingScrollRight;
    private bool hasPendingRequest;
    [XSharp.Serialization.NamedSnapshotOnly] private bool requestedWhileUnlocked;
    private Vector previousPlayer;
    private long observedFrame = -1;
    public override int ControllerPriority => int.MaxValue;
    public X2CameraLimits EffectiveBounds => control.Effective;
    public X2CameraLimits RequestedBounds => control.Requested;

    /// <summary>Latest destination in world coordinates, including a queued
    /// request that has not reached the camera update yet.</summary>
    public Box? RequestedSceneBounds => TraceRequestedBounds;

    // A trigger may have queued the next request while regular follow is suspended.
    internal Box? TraceRequestedBounds => hasPendingRequest ? pendingRequest :
        initialized ? ToWorldBox(control.Requested, Engine.Camera) : null;
    internal bool HasPendingBoundsRequest => hasPendingRequest;
    protected override Box GetHitbox()
    {
        return Box.EMPTY_BOX;
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        KillOnOffscreen = false;
        CheckTouchingEntities = false;
    }

    public void BeforePlayerUpdate(Player player)
    {
        // A teleport or a door can move the viewport with follow suspended.
        // The destination room must own the first player step after handoff.
        if (hasPendingRequest && CanFollow)
        {
            var camera = Engine.Camera;
            bool enteredRoom = initialized && !ContainsViewport(published, camera) && ContainsViewport(pendingRequest, camera);
            // camera_unlocked can leave the viewport a few pixels past
            // the destination. It may also have been on since level load.
            bool relock = requestedWhileUnlocked && (!initialized || !published.Contains(player.PixelOrigin)) &&
                pendingRequest.Width >= camera.Width && pendingRequest.Height >= camera.Height &&
                pendingRequest.Contains(player.PixelOrigin);
            if (enteredRoom || relock)
            {
                EnterRoom(pendingRequest, camera);
                if (pendingScrollRight.HasValue) ApplyPendingRequest(camera);
                hasPendingRequest = false;
                Publish();
            }
        }
        previousPlayer = player.Origin;
        observedFrame = Engine.FrameCounter;
    }

    private void EnterRoom(Box bounds, Camera camera)
    {
        var limits = ToLimits(bounds, camera);
        control.Initialize(limits, limits);
        if (initialized) return;
        initialized = true;
        ConfigureFocus();
    }

    private static bool ContainsViewport(Box bounds, Camera camera) =>
        bounds.Left <= camera.Left && camera.Left + camera.Width <= bounds.Right &&
        bounds.Top <= camera.Top && camera.Top + camera.Height <= bounds.Bottom;

    public void AfterPlayerMotion(Player player)
    {
    }

    public void OnCameraConstraintsRequested(Box bounds)
    {
        // A request can equal the currently published effective box, cancelling
        // an older transition. Comparing boxes alone would lose that request.
        pendingRequest = bounds;
        pendingScrollRight = null;
        hasPendingRequest = true;
        requestedWhileUnlocked = Engine.NoCameraConstraints;
        if (initialized && CanFollow)
            Publish();
    }

    public void OnCameraConstraintsRequested(CameraConstraintRequest request)
    {
        // Effective bounds may be between destinations. A partial level request
        // replaces only explicit edges, including repeated equal-edge requests.
        // Multiple requests in one update compose against the newest pending one.
        Box previous = hasPendingRequest ? pendingRequest : initialized ? ToWorldBox(control.Requested, Engine.Camera) : request.Bounds;
        var left = (request.ChangedEdges & CameraConstraintEdges.Left) != 0 ? request.Left : previous.Left;
        var camera = Engine.Camera;
        var right = (request.ChangedEdges & CameraConstraintEdges.Right) != 0 ? request.Right
            : hasPendingRequest && pendingScrollRight is int queued ? queued + camera.Width
            : !hasPendingRequest && initialized ? control.Requested.MaxX + camera.Width
            : previous.Right;
        var top = (request.ChangedEdges & CameraConstraintEdges.Top) != 0 ? request.Top : previous.Top;
        // A first request can have a directed bottom above the new
        // top. Box has already normalized it, so keep the incoming edge.
        bool keepBottom = (request.ChangedEdges & CameraConstraintEdges.Bottom) == 0 && (hasPendingRequest || initialized);
        var bottom = keepBottom ? previous.Bottom : request.Bottom;
        NormalizeFarEdges(left, top, ref right, ref bottom);
        // Relocating past a lower lock can leave the previous bottom
        // above the new top. Keep the directed horizontal word intact.
        const CameraConstraintEdges vertical = CameraConstraintEdges.Top | CameraConstraintEdges.Bottom;
        if (camera != null && (request.ChangedEdges & vertical) == CameraConstraintEdges.Top && bottom < top + camera.Height)
        {
            Engine.LogWarning($"Camera top {top} cannot use the previous bottom {bottom}. " +
                $"Using bottom {top + camera.Height} to fit one viewport.", GetType().Name);
            bottom = top + camera.Height;
        }
        // $02:EB8F can install a far destination behind the near one.
        // The camera can still show one screen. Do not replace the scroll
        // word with the projected edge or lose it on a later partial lock.
        bool crossed = camera != null && right < left + camera.Width;
        OnCameraConstraintsRequested(new Box(left, top, crossed ? camera.Width : right - left, bottom - top));
        if (crossed) pendingScrollRight = (right - camera.Width).Floor();
    }

    protected virtual void NormalizeFarEdges(FixedSingle left, FixedSingle top, ref FixedSingle right, ref FixedSingle bottom) { }

    protected override void OnThink()
    {
        base.OnThink();
        if (!CanFollow)
            return;
        var camera = Engine.Camera;
        Box incoming = Engine.CameraConstraintsBox;
        if (incoming.Width < camera.Width || incoming.Height < camera.Height)
            return;
        if (!initialized)
        {
            EnterRoom(incoming, camera);
            published = incoming;
        }
        // Player.PostThink may already have triggered a level camera lock. Treat
        // that new box as a request, retaining the effective box for this update.
        if (incoming != published)
        {
            pendingRequest = incoming;
            pendingScrollRight = null;
            requestedWhileUnlocked = false;
            hasPendingRequest = true;
        }
        if (observedFrame != Engine.FrameCounter)
            previousPlayer = Engine.Player.Origin; // Ordinary deferred-physics controller phase.
        Publish();
    }

    public void OnCameraUpdated()
    {
        if (!initialized) return;
        var camera = Engine.Camera;
        if (!CanFollow)
        {
            // X3 $01:E19F changes only horizontal limits. While the room
            // panel owns X, $00:E2E2 and $00:E3F9 still clamp and advance Y.
            if (this is X3CameraBoundsController && !Engine.NoCameraConstraints &&
                camera is { FocusOn: null } &&
                Engine.Player is { Alive: true, CrossingBossDoor: true, DoorHoldsCameraTriggers: true } player)
            {
                var top = control.Clamp(camera.Left.Floor(), camera.Top.Floor()).Y;
                if (camera.Top != top)
                    camera.SetOrigin(camera.Origin + new Vector(0, top - camera.Top), false);
                control.CompleteVerticalUpdate(top, player.Origin.Y.Floor(), previousPlayer.Y.Floor());
            }
            return;
        }
        var position = camera.LeftTop;
        var clamped = control.Clamp(position.X.Floor(), position.Y.Floor());
        // Native following is clamped before the pending boundaries advance.
        // Also cover a contracting limit that already lies beyond the follow cap.
        if (clamped.X != position.X || clamped.Y != position.Y)
            camera.SetOrigin(new Vector(clamped.X, clamped.Y) +
                new Vector(camera.Width, camera.Width) * FixedSingle.HALF, false);
        control.CompleteUpdate(clamped.X, clamped.Y, Engine.Player.Origin.X.Floor(), Engine.Player.Origin.Y.Floor(),
            previousPlayer.X.Floor(), previousPlayer.Y.Floor());
        // Native stage requests become visible after this camera update's limit
        // advancement. Keep the previous requests for CompleteUpdate (Stag 189).
        if (hasPendingRequest)
        {
            ApplyPendingRequest(camera);
            hasPendingRequest = false;
        }
        Publish();
    }

    private void ApplyPendingRequest(Camera camera)
    {
        var limits = ToLimits(pendingRequest, camera);
        if (pendingScrollRight is int right)
            control.Request(limits with { MaxX = right }, allowCrossedX: true);
        else
            control.Request(limits);
        pendingScrollRight = null;
    }

    /// <summary>Align a comparison session once with the captured camera state.</summary>
    public void ImportInitialState(ReadOnlySpan<byte> memory)
    {
        if (nativeInitialImported)
            throw new InvalidOperationException("Native camera state was already imported.");
        var imported = new NativeCameraBoundsControl();
        imported.ImportInitialState(memory);
        Restore(imported);
        nativeInitialImported = true;
    }

    // X2's optional implementation lives in the gameplay module, so the
    // engine works with its shared camera contract.
    internal static NativeCameraBoundsController FindX2(BaseEngine engine) =>
        engine.CurrentGame == Content.OriginalGame.X2
            ? engine.Entities.OfType<NativeCameraBoundsController>().FirstOrDefault(c => c is not X3CameraBoundsController && !c.MarkedToRemove)
            : null;

    internal void RestoreMovie(ReadOnlySpan<byte> memory)
    {
        var imported = new NativeCameraBoundsControl();
        // The loader installs the limits before setting up follow speed and
        // targets. Preserve their defaults during the interrupted READY.
        if (memory.Length == X2SceneMemory.BytesPerFrame && memory[0x1E59] == 0)
            imported.Initialize(X2SceneMemory.DecodeCameraLimits(memory), X2SceneMemory.DecodeRequestedCameraLimits(memory));
        else
            imported.ImportInitialState(memory);
        Restore(imported);
    }

    protected void Restore(NativeCameraBoundsControl imported)
    {
        control = imported;
        initialized = true;
        pendingScrollRight = null;
        hasPendingRequest = false;
        previousPlayer = Engine.Player.Origin;
        Engine.Camera.SmoothSpeed = control.FollowSpeed;
        ConfigureFocus();
        Publish();
    }

    protected Box FocusRegion => new(control.LeftTarget, control.TopTarget,
        control.RightTarget - control.LeftTarget, control.BottomTarget - control.TopTarget);

    protected virtual void ConfigureFocus() => Engine.Camera.NativeFocusScreenBounds = FocusRegion;

    // $01:E0BD installs the destination as the door opens. Follow is
    // suspended but $00:E166 still advances both X limits after scrolling.
    internal void AdvanceX2DoorBounds(int destination, int playerX, int previousX)
    {
        if (!initialized || Engine.NoCameraConstraints) return;
        control.Request(control.Requested with { MinX = destination, MaxX = destination });
        control.CompleteHorizontalUpdate(Engine.Camera.Left.Floor(), playerX, previousX);
    }

    // The door scroll advances while normal camera follow is suspended.
    // Once it reaches the requested edge, the old room must no longer clamp
    // the camera, even if focus resumes after BeforePlayerUpdate this frame.
    internal void CompleteDoorScroll(bool horizontalScroll)
    {
        if (!initialized) return;
        var camera = Engine.Camera;
        int edge = (horizontalScroll ? camera.Left : camera.Top).Floor();
        // The unmodified axis can still be following a directed request.
        // Queued locks enter separately through OnCameraUpdated.
        control.PinDoorAxis(horizontalScroll, edge);
        Publish();
    }

    /// <summary>A room transfer writes both the current scroll limits and
    /// their destination before the camera pass. Do not clamp the first
    /// destination frame to the room that the player has just left.</summary>
    public bool TryTransferScene(X2CameraLimits effective, X2CameraLimits requested)
    {
        if (!initialized || !CanFollow) return false;
        control.Initialize(effective, requested);
        previousPlayer = Engine.Player.Origin;
        pendingScrollRight = null;
        hasPendingRequest = false;
        Publish();
        return true;
    }

    internal bool ReleaseArrivalTop(int from, int to)
    {
        if (!initialized) return false;
        if (control.Effective.MinY == from && control.Requested.MinY == from)
        {
            control.Initialize(control.Effective with { MinY = to }, control.Requested with { MinY = to });
            Publish();
        }
        return true;
    }

    public void SetHorizontalTargets(int left, int right)
    {
        if (left < 0 || right < left || right > Engine.Camera.Width)
            throw new System.ArgumentOutOfRangeException(nameof(right));
        control.SetHorizontalTargets(left, right);
        ConfigureFocus();
    }

    // $07:EF5B writes both pairs, including the effective pair. A queued
    // approach request would lag behind the two-pixel shift of the pilot.
    public bool TryPinHorizontalScroll(int left)
    {
        if (!initialized || !CanFollow) return false;
        control.Initialize(control.Effective with { MinX = left, MaxX = left },
            control.Requested with { MinX = left, MaxX = left });
        pendingScrollRight = null;
        hasPendingRequest = false;
        Publish();
        return true;
    }

    // The actor updates one target before follow. A region already
    // queued by player motion must still run after CompleteUpdate.
    public bool TryRequestMinimumX(int left)
    {
        if (!initialized || !CanFollow) return false;
        control.Request(control.Requested with { MinX = left }, allowCrossedX: true);
        return true;
    }

    // A scene owner runs before the camera pass. Unlike a streamed trigger,
    // it writes the destination consumed by this very update.
    public bool TrySetSceneBounds(Box bounds, out Box saved)
    {
        saved = default;
        if (!initialized || !CanFollow)
            return false;
        saved = ToWorldBox(control.Requested, Engine.Camera);
        control.Request(ToLimits(bounds, Engine.Camera));
        pendingScrollRight = null;
        hasPendingRequest = false;
        return true;
    }

    // $39:C15B..C16A runs after the room rectangles and writes only Y.
    // Leave X on the normal post-follow queue, including a crossed far edge.
    public bool TrySetVerticalSceneBounds(int top, int bottom)
    {
        if (!initialized || !CanFollow) return false;
        control.Request(control.Requested with { MinY = top, MaxY = bottom }, allowCrossedX: true);
        if (hasPendingRequest)
            pendingRequest = new Box(pendingRequest.Left, top, pendingRequest.Width, bottom - top + Engine.Camera.Height);
        return true;
    }

    private bool CanFollow => Engine.Camera != null && Engine.Player != null && Engine.Player.Alive &&
        Engine.Camera.FocusOn == Engine.Player && !Engine.NoCameraConstraints && !Engine.Camera.NoConstraints;

    private void Publish()
    {
        published = ToWorldBox(control.Effective, Engine.Camera);
        Engine.CameraConstraintsBox = published;
    }

    private static Box ToWorldBox(X2CameraLimits limits, Camera camera)
    {
        return new(limits.MinX, limits.MinY, System.Math.Max(0, limits.MaxX - limits.MinX) + camera.Width,
            limits.MaxY - limits.MinY + camera.Height);
    }

    private static X2CameraLimits ToLimits(Box box, Camera camera)
    {
        return new(box.Left.Floor(), (box.Right - camera.Width).Floor(), box.Top.Floor(), (box.Bottom - camera.Height).Floor());
    }
}

/// <summary>X3 camera limits belong to the stage, independently of the equipped player profile.</summary>
public sealed class X3CameraBoundsController : NativeCameraBoundsController
{
    // $03:E297 may write a stale far edge behind the current minimum.
    protected override void NormalizeFarEdges(FixedSingle left, FixedSingle top, ref FixedSingle right, ref FixedSingle bottom)
    {
        if (right < left + Engine.Camera.Width)
            right = left + Engine.Camera.Width;
        if (bottom < top + Engine.Camera.Height)
            bottom = top + Engine.Camera.Height;
    }
}
