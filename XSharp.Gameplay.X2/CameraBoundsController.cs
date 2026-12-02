using XSharp.Engine.Entities;
using XSharp.Engine.Parity;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Gameplay.X2;

/// <summary>Optional native camera-limit transitions, driven by the engine's own level requests.</summary>
public sealed class CameraBoundsController : Entity, IPlayerUpdateObserver, ICameraUpdateObserver, ICameraConstraintRequestObserver
{
    private X2CameraBoundsControl control = new();
    private bool initialized;
    private bool nativeInitialImported;
    private Box published;
    private Box pendingRequest;
    private bool hasPendingRequest;
    private Vector previousPlayer;
    private long observedFrame = -1;
    public override int ControllerPriority => int.MaxValue;
    public X2CameraLimits EffectiveBounds => control.Effective;
    public X2CameraLimits RequestedBounds => control.Requested;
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
        previousPlayer = player.Origin;
        observedFrame = Engine.FrameCounter;
    }

    public void AfterPlayerMotion(Player player)
    {
    }

    public void OnCameraConstraintsRequested(Box bounds)
    {
        // A request can equal the currently published effective box, cancelling
        // an older transition. Comparing boxes alone would lose that request.
        pendingRequest = bounds;
        hasPendingRequest = true;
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
        var right = (request.ChangedEdges & CameraConstraintEdges.Right) != 0 ? request.Right : previous.Right;
        var top = (request.ChangedEdges & CameraConstraintEdges.Top) != 0 ? request.Top : previous.Top;
        var bottom = (request.ChangedEdges & CameraConstraintEdges.Bottom) != 0 ? request.Bottom : previous.Bottom;
        OnCameraConstraintsRequested(new Box(left, top, right - left, bottom - top));
    }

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
            var limits = ToLimits(incoming, camera);
            control.Initialize(limits, limits);
            initialized = true;
            published = incoming;
        }
        // Player.PostThink may already have triggered a level camera lock. Treat
        // that new box as a request, retaining the effective box for this update.
        if (incoming != published)
        {
            pendingRequest = incoming;
            hasPendingRequest = true;
        }
        if (observedFrame != Engine.FrameCounter)
            previousPlayer = Engine.Player.Origin; // Ordinary deferred-physics controller phase.
        Publish();
    }

    public void OnCameraUpdated()
    {
        if (!initialized || !CanFollow)
            return;
        var camera = Engine.Camera;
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
            control.Request(ToLimits(pendingRequest, camera));
            hasPendingRequest = false;
        }
        Publish();
    }

    /// <summary>Import pending limits once alongside the movie's other explicit initial state.</summary>
    public void ImportInitialState(ReadOnlySpan<byte> memory)
    {
        if (nativeInitialImported)
            throw new InvalidOperationException("Native camera state was already imported.");
        control.ImportInitialState(memory);
        nativeInitialImported = true;
        initialized = true;
        hasPendingRequest = false;
        previousPlayer = Engine.Player.Origin;
        Engine.Camera.SmoothSpeed = control.FollowSpeed;
        Engine.CameraFocusScreenBounds = (control.LeftTarget, control.TopTarget,
            control.RightTarget - control.LeftTarget, control.BottomTarget - control.TopTarget);
        Publish();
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
        return new(limits.MinX, limits.MinY, limits.MaxX - limits.MinX + camera.Width,
            limits.MaxY - limits.MinY + camera.Height);
    }

    private static X2CameraLimits ToLimits(Box box, Camera camera)
    {
        return new(box.Left.Floor(), (box.Right - camera.Width).Floor(), box.Top.Floor(), (box.Bottom - camera.Height).Floor());
    }
}
