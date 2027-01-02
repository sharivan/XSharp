using XSharp.Engine.Entities.Items;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using static XSharp.Engine.Consts;

using MMXWorld = XSharp.Engine.World.World;

namespace XSharp.Engine.Entities;

/// <summary>The X2 scanner suspends camera tracking and the player's hit timer.</summary>
public interface IX2ScannerCapture { }

public class Camera : Entity
{
    private EntityReference focusOn = null;
    private Vector moveDistance;
    internal Box? NativeFocusScreenBounds { get; set; }
    private Box? FocusBounds => Engine.CameraFocusScreenBounds ?? NativeFocusScreenBounds;
    private (int ScreenX, int MaxStep)? IntroductionFocus =>
        Engine.BossIntroducing && FocusOn is Player { NoClip: false } &&
        Engine.Boss is { Alive: true, MarkedToRemove: false } boss
            ? boss.IntroductionCameraFocus : null;
    private FixedSingle? focusReturnSpeed;
    private FixedSingle previousVerticalPulse;
    private FixedSingle currentVerticalPulse;
    private int x1FocusOffset;

    /// <summary>Include the preceding vertical pulse in this update's X1 follow calculation.</summary>
    public void CarryVerticalShake(FixedSingle offset) => CarryVerticalShake(offset, 0);

    public void CarryVerticalShake(FixedSingle previous, FixedSingle current)
    {
        previousVerticalPulse = previous;
        currentVerticalPulse = current;
    }

    // A world shake is added after clamping. Preserve that preceding
    // scroll for $80:DE42/46 without applying the pulse to tracking again.
    [XSharp.Serialization.NamedSnapshotOnly]
    private Vector previousX1ScrollPulse;

    public void CarryX1ScrollPulse(Vector previous) => previousX1ScrollPulse = previous;

    /// <summary>Store both effective edges of a moving pin after the
    /// camera pass. The new limits affect movement on the next update.</summary>
    public void PublishX1HorizontalPin(IHorizontalCameraPin owner)
    {
        if (!followLeft.HasValue || owner.RequestedCameraLeft == null ||
            FocusOn is not Player player || !UsesX1HorizontalFollow(player))
            return;
        var effective = Engine.CameraConstraintsBox;
        if (effective.Width == Width)
            followLeft = followRight = effective.Left.Floor();
    }

    /// <summary>Apply an actor's pre-scroll request, retaining the current
    /// limits until this update has followed and clipped the player.</summary>
    public void RequestX1FollowWindow(Box bounds, int upperFocus)
    {
        if (FocusOn is not Player player || !UsesX1HorizontalFollow(player) || Height != 224)
            return;
        var active = Engine.CameraConstraintsBox;
        if (followLeft == null)
        {
            followLeft = active.Left.Floor();
            followRight = active.Right.Floor() - 256;
        }
        followTop ??= active.Top;
        followBottom ??= active.Bottom;
        // $87:AE44/AE4A and $87:AEC2/AEC8 keep the two bands 32 pixels apart.
        x1FocusOffset = upperFocus - 96;
        Engine.CameraConstraintsBox = bounds;
        requestedTop = bounds.Top;
        requestedBottom = bounds.Bottom;
    }
    private FixedSingle? requestedTop;
    private FixedSingle? followTop;
    private FixedSingle? requestedBottom;
    private FixedSingle? followBottom;
    private int? followLeft;
    private int followRight;
    private int previousFocusX;
    private int? previousFocusY;
    private Vector previousX1Impact;
    private (FixedSingle Previous, FixedSingle Requested)? x1RegionBottom;
    [XSharp.Serialization.NotSerializable] private (Box Previous, Box Requested)? x1RegionWindow;

    /// <summary>Current X1 edge, which can lag behind an actor's new request.</summary>
    public int EffectiveX1Left => followLeft ?? Engine.CameraConstraintsBox.Left.Floor();

    // Preserve both limits while X1 moves the effective edge toward a request.
    internal (FixedSingle? RequestedTop, FixedSingle? RequestedBottom, FixedSingle? Top, FixedSingle? Bottom,
        int? Left, int? Right, Vector Distance, FixedSingle Pulse) FollowSnapshot =>
        (requestedTop, requestedBottom, followTop, followBottom, followLeft, followLeft.HasValue ? followRight : null,
            moveDistance, previousVerticalPulse);

    // $80:E1CB..E2D1. Each edge already at its request stays there. A
    // closing edge steps from the published scroll. An opening edge follows
    // player motion until the focus subtraction and carry release it.
    internal static int X1ScrollEdge(int prior, int request, bool minimum, int scroll, int excess, int delta)
    {
        if (prior == request) return prior;
        if (minimum && request >= scroll) return System.Math.Min(request, scroll + 2);
        if (!minimum && request < scroll) return System.Math.Max(request, scroll - 2);
        if (excess is >= -2 and <= 0) return request;
        return minimum
            ? System.Math.Max(request, scroll - 2 + System.Math.Min(delta, 0))
            : System.Math.Min(request, scroll + 2 + System.Math.Max(delta, 0));
    }

    internal Box? CaptureX1PanLimits()
    {
        if (FocusOn is not Player player || !UsesX1HorizontalFollow(player) || Height != 224)
            return null;
        // A previous region can still be opening when the new request arrives.
        var request = Engine.CameraConstraintsBox;
        int left = followLeft ?? request.Left.Floor();
        int right = followLeft.HasValue ? followRight + 256 : request.Right.Floor();
        var top = followTop ?? request.Top;
        return new Box(left, top, right - left, (followBottom ?? request.Bottom) - top);
    }

    // The capsule temporarily owns camera movement. Keep the four limits
    // advancing even with no follow target, including the handoff frame.
    internal Box PublishX1PanLimits(Player player, Box previous)
    {
        var request = Engine.CameraConstraintsBox;
        int left = Left.Floor(), top = Top.Floor();
        int x = player.Origin.X.Floor(), y = player.Origin.Y.Floor();
        int dx = x - player.LastOrigin.X.Floor(), dy = y - player.LastOrigin.Y.Floor();
        int minX = X1ScrollEdge(previous.Left.Floor(), request.Left.Floor(), true, left, x - left - 128, dx);
        int maxX = X1ScrollEdge(previous.Right.Floor() - 256, request.Right.Floor() - 256, false, left, x - left - 128, dx);
        int minY = X1ScrollEdge(previous.Top.Floor(), request.Top.Floor(), true, top, y - top - 96, dy);
        int maxY = X1ScrollEdge(previous.Bottom.Floor() - 224, request.Bottom.Floor() - 224, false, top, y - top - 128, dy);
        followLeft = minX;
        followRight = maxX;
        followTop = minY;
        followBottom = maxY + 224;
        requestedTop = request.Top;
        requestedBottom = request.Bottom;
        previousFocusX = x;
        previousFocusY = y;
        return new(minX, minY, maxX + 256 - minX, maxY + 224 - minY);
    }

    public bool NoConstraints
    {
        get;
        set;
    }

    public FixedSingle Width
    {
        get => Size.X;
        set => Size = (value, Height);
    }

    public FixedSingle Height
    {
        get => Size.Y;
        set => Size = (Width, value);
    }

    public Vector Size
    {
        get;
        set;
    }

    public static MMXWorld World => BaseEngine.Engine.World;

    public FixedSingle SmoothSpeed
    {
        get;
        set;
    } = CAMERA_SMOOTH_SPEED;

    public Vector Velocity
    {
        get;
        private set;
    } = Vector.NULL_VECTOR;

    public Vector LeftTop
    {
        get => Center - Size * FixedSingle.HALF;
        set => Center = value + Size * FixedSingle.HALF;
    }

    public FixedSingle Left
    {
        get => LeftTop.X;
        set => LeftTop = (value, LeftTop.Y);
    }

    public FixedSingle Top
    {
        get => LeftTop.Y;
        set => LeftTop = (LeftTop.X, value);
    }

    public Vector LeftMiddle
    {
        get => (Center.X - Width * FixedSingle.HALF, Center.Y);
        set => Center = (value.X + Width * FixedSingle.HALF, value.Y);
    }

    public Vector LeftBottom
    {
        get => (Center.X - Width * FixedSingle.HALF, Center.Y + Height * FixedSingle.HALF);
        set => Center = (value.X + Width * FixedSingle.HALF, value.Y - Height * FixedSingle.HALF);
    }

    public Vector MiddleTop
    {
        get => (Center.X, Center.Y - Height * FixedSingle.HALF);
        set => Center = (value.X, value.Y + Height * FixedSingle.HALF);
    }

    public Vector Center
    {
        get => (Origin.X, Origin.Y - (Width - Height) * FixedSingle.HALF);
        set => Origin = (value.X, value.Y + (Width - Height) * FixedSingle.HALF);
    }

    new public Vector Origin
    {
        get => base.Origin;
        set
        {
            if (FocusOn != null)
                return;

            SetOrigin(value);
        }
    }

    public Vector MiddleBottom
    {
        get => (Center.X, Center.Y + Height * FixedSingle.HALF);
        set => Center = (value.X, value.Y - Height * FixedSingle.HALF);
    }

    public Vector RightTop
    {
        get => (Center.X + Width * FixedSingle.HALF, Center.Y - Height * FixedSingle.HALF);
        set => Center = (value.X - Width * FixedSingle.HALF, value.Y + Height * FixedSingle.HALF);
    }

    public Vector RightMiddle
    {
        get => (Center.X + Width * FixedSingle.HALF, Center.Y);
        set => Center = (value.X - Width * FixedSingle.HALF, value.Y);
    }

    public Vector RightBottom
    {
        get => Center + Size * FixedSingle.HALF;
        set => Center = value - Size * FixedSingle.HALF;
    }

    public FixedSingle Right
    {
        get => RightBottom.X;
        set => RightBottom = (value, RightBottom.Y);
    }

    public FixedSingle Bottom
    {
        get => RightBottom.Y;
        set => RightBottom = (RightBottom.X, value);
    }

    public Entity FocusOn
    {
        get => focusOn;
        set
        {
            if (FocusOn != value)
                followLeft = null;
            focusOn = value;
            focusReturnSpeed = null;
            if (FocusOn != null)
                MoveToFocus();
        }
    }

    public Box BoundingBox
    {
        get
        {
            Vector sv2 = Size * FixedSingle.HALF;
            return new Box(Center, -sv2, sv2);
        }
    }

    public Box LiveBoundingBox
    {
        get
        {
            Vector sv2 = Size * FixedSingle.HALF + EXTENDED_BORDER_LIVE_SCREEN_OFFSET;
            return new Box(Center, -sv2, sv2);
        }
    }

    public Box SpawnBoundingBox
    {
        get
        {
            Vector sv2 = Size * FixedSingle.HALF + EXTENDED_BORDER_SPAWN_SCREEN_OFFSET;
            return new Box(Center, -sv2, sv2);
        }
    }

    public bool Moving => moveDistance.X >= STEP_SIZE || moveDistance.Y >= STEP_SIZE;

    public Camera()
    {
        TouchingKind = TouchingKind.VECTOR;
        Respawnable = true;
    }

    protected override Box GetHitbox()
    {
        var box = SpawnBoundingBox;
        return box - Origin;
    }

    public void SetOrigin(Vector v, bool clamp = true)
    {
        SetOrigin(v.X, v.Y, clamp);
    }

    public Vector ClampToBounds(Vector origin)
    {
        return ClampToBounds(origin.X, origin.Y);
    }

    public Vector ClampToBounds(FixedSingle x, FixedSingle y) => ClampToBounds(x, y, null);

    private Vector ClampToBounds(FixedSingle x, FixedSingle y, FixedSingle? bottom, FixedSingle? top = null)
    {
        y -= (Width - Height) * FixedSingle.HALF;

        Vector minCameraPos = Engine.MinCameraPos;
        Vector maxCameraPos = Engine.MaxCameraPos;

        FixedDouble w2 = Width * 0.5;
        FixedDouble h2 = Height * 0.5;

        // $80:DEBC follows inside the effective pair. A region can already
        // have published a narrower request for the next controller visit.
        bool usePair = top.HasValue && followLeft.HasValue;
        FixedDouble minX = (FixedDouble) (usePair ? (FixedSingle) followLeft.Value : minCameraPos.X) + w2;
        FixedDouble minY = (FixedDouble) (top ?? minCameraPos.Y) + h2;
        FixedDouble maxX = FixedDouble.Min(usePair ? followRight + Width : maxCameraPos.X,
            World.ForegroundLayout.Width) - w2;
        FixedDouble maxY = FixedDouble.Min(bottom ?? maxCameraPos.Y, World.ForegroundLayout.Height) - h2;

        if (x < minX)
            x = (FixedSingle) minX;
        else if (x > maxX)
            x = (FixedSingle) maxX;

        if (y < minY)
            y = (FixedSingle) minY;
        else if (y > maxY)
            y = (FixedSingle) maxY;

        return (x, y + (Width - Height) * FixedSingle.HALF);
    }

    public void SetOrigin(FixedSingle x, FixedSingle y, bool clamp = true)
    {
        base.Origin = (clamp ? ClampToBounds(x, y) : new Vector(x, y)).TruncFracPart();
    }

    private Vector GetSmoothVelocity()
    {
        return Engine.Player != null && FocusOn == Engine.Player && Engine.Player.NoClip
            ? (NO_CLIP_SPEED_BOOST, NO_CLIP_SPEED_BOOST)
            : (SmoothSpeed, SmoothSpeed);
    }

    public void MoveToLeftTop(Vector dest)
    {
        MoveToOrigin(dest + new Vector(Width, Width) * FixedSingle.HALF, GetSmoothVelocity());
    }

    public void MoveToLeftTop(Vector dest, Vector velocity)
    {
        MoveToOrigin(dest + new Vector(Width, Width) * FixedSingle.HALF, velocity);
    }

    public void MoveToOrigin(Vector dest)
    {
        MoveToOrigin(dest, GetSmoothVelocity());
    }

    public void MoveToOrigin(Vector origin, Vector velocity)
    {
        focusReturnSpeed = null;
        focusOn = null;
        MoveToOriginInternal(origin, velocity);
    }

    internal void RestoreFocus(Entity target, FixedSingle speed)
    {
        FocusOn = target;
        if (target != null)
            focusReturnSpeed = speed;
    }

    private bool MoveToOriginInternal(Vector origin, Vector velocity)
    {
        if (velocity.X < STEP_SIZE && velocity.Y < STEP_SIZE)
            return false;

        var target = origin.RoundToFloor();
        var moveTo = ClampToBounds(target.X, target.Y, FocusOn != null ? followBottom : null, FocusOn != null ? followTop : null);
        // A 31-pixel camera trigger can put a bound on a half pixel.
        // Resolve the destination on X1's integer grid before testing STEP_SIZE.
        if (FocusOn is Player { Physics: StrictMegaManXPhysicsProfile })
            moveTo = moveTo.RoundToFloor();
        var dx = moveTo.X - Origin.X;
        var dy = moveTo.Y - Origin.Y;
        Vector moveDistance = (dx.Abs, dy.Abs);

        bool moveX = true;
        bool moveY = true;

        if (moveDistance.X < STEP_SIZE)
        {
            moveX = false;
            moveDistance = moveDistance.YVector;
            velocity = velocity.YVector;
        }

        if (moveDistance.Y < STEP_SIZE)
        {
            moveY = false;
            moveDistance = moveDistance.XVector;
            velocity = velocity.XVector;
        }

        if (!moveX && !moveY)
            return false;

        Velocity = (velocity.X.TruncFracPart() * dx.Signal, velocity.Y.TruncFracPart() * dy.Signal);
        this.moveDistance = moveDistance;
        return true;
    }

    private void MoveToFocus(Vector velocity)
    {
        if (FocusOn == null)
            return;

        Vector dest = FocusOn.Origin;
        if (FocusBounds == null && IntroductionFocus is { } focus)
        {
            dest = (dest.X + Width * FixedSingle.HALF - focus.ScreenX, dest.Y);
            velocity = (focus.MaxStep, velocity.Y);
        }
        if (FocusBounds is Box screenBounds)
        {
            Vector screenPosition = dest - LeftTop;
            FixedSingle dx = screenPosition.X < screenBounds.Left ? screenPosition.X - screenBounds.Left :
                screenPosition.X > screenBounds.Right ? screenPosition.X - screenBounds.Right : 0;
            FixedSingle dy = screenPosition.Y < screenBounds.Top ? screenPosition.Y - screenBounds.Top :
                screenPosition.Y > screenBounds.Bottom ? screenPosition.Y - screenBounds.Bottom : 0;
            dest = Origin + new Vector(dx, dy);
        }
        else if (FocusOn is Player { Physics: MegaManX2PhysicsProfile, NoClip: false } &&
            Engine.CurrentGame == Content.OriginalGame.X2)
        {
            // $00:DEBD follows between screen Y 96 and 128 at 224p, even
            // without the optional interpolated camera limit controller.
            var offset = dest.Y - Center.Y;
            dest = (dest.X, Origin.Y + offset - offset.Clamp(-16, 16));
        }
        else if (FocusOn is Player { Physics: StrictMegaManXPhysicsProfile, NoClip: false })
        {
            // X1 cave: the player can rise to screen Y 96 before scrolling
            // up, then descend to 128 before scrolling back down at 224p.
            // $80:DE40 saves the scroll written by $80:E184, then $80:DEBC
            // follows from that position before the next shake pulse is added.
            var previousCenter = Center.Y + previousVerticalPulse;
            var offset = dest.Y - previousCenter - x1FocusOffset;
            var dy = offset < -16 ? offset + 16 : offset > 16 ? offset - 16 : 0;
            dest = (dest.X, Origin.Y + previousVerticalPulse + dy);
            if (followLeft is int left)
                dest = (dest.X.Clamp(left + 128, followRight + 128), dest.Y);
        }
        if (!MoveToOriginInternal(dest, velocity))
        {
            // A moving focus can meet the camera before the previous return
            // segment is exhausted. Discard that segment once aligned.
            StopMoving();
            Velocity = Vector.NULL_VECTOR;
        }
    }

    private void MoveToFocus()
    {
        if (focusReturnSpeed is not { } speed)
        {
            MoveToFocus(GetSmoothVelocity());
            return;
        }
        MoveToFocus((speed, speed));
        if (moveDistance.X <= speed && moveDistance.Y <= speed)
            focusReturnSpeed = null;
    }

    public void StopMoving()
    {
        moveDistance = Vector.NULL_VECTOR;
    }

    public Box VisibleBox(Box box)
    {
        return BoundingBox & box;
    }

    public bool IsVisible(Box box)
    {
        return VisibleBox(box).IsValid();
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();

        CheckTouchingEntities = true;
        CheckTouchingWithDeadEntities = true;
    }

    internal Vector PreviousScroll { get; private set; }

    [XSharp.Serialization.NamedSnapshotOnly]
    private Vector x2EventPulse;
    // The camera survives the player during the X2 death wait. Carry the
    // final $09CC sample across the checkpoint reload and through READY.
    [XSharp.Serialization.NamedSnapshotOnly] internal byte X2RetryClock;

    /// <summary>Published origin used by native event columns. Ordinary
    /// presentation effects stay separate from this register.</summary>
    public Vector EventScroll => LeftTop + x2EventPulse;

    internal void RestoreX2Scroll(Vector? previous, Vector pulse)
    {
        if (previous.HasValue) PreviousScroll = previous.Value;
        x2EventPulse = pulse;
    }

    private bool DoMoving()
    {
        // X2 $00:DE41 saves the preceding published scroll. The next
        // $00:E104 pulse follows clamping, before $00:DC59 scans columns.
        PreviousScroll = EventScroll;
        // X2 $00:DE45 saves the Y already written by $00:E135..E15C.
        // Both the focus window and the speed cap start at that scroll.
        // Consume the preceding pulse once, before sampling the new one.
        if (x2EventPulse.Y != 0 && Engine.CurrentGame == Content.OriginalGame.X2 &&
            FocusOn is Player { Physics: MegaManX2PhysicsProfile, NoClip: false, CrossingBossDoor: false })
            SetOrigin(Origin + x2EventPulse.YVector, false);
        x2EventPulse = Engine.X2EventCameraPulse();
        if (Engine.CurrentGame == Content.OriginalGame.X1)
        {
            // $80:DE42/DE46 save the preceding foreground scroll. Impact
            // clocks have already advanced. The ride supplies its prior
            // offset separately for the follow calculation below.
            PreviousScroll += previousX1Impact + previousX1ScrollPulse + new Vector(0, previousVerticalPulse);
            previousX1Impact = Engine.HeadImpactShakeOffset;
        }
        if (FocusOn is Player { CaptureOwner: IX2ScannerCapture })
        {
            StopMoving();
            Velocity = Vector.NULL_VECTOR;
        }
        else if (FocusOn != null)
            MoveToFocus();
        previousVerticalPulse = 0;
        previousX1ScrollPulse = Vector.NULL_VECTOR;

        Vector velocity = Velocity;
        moveDistance -= (velocity.X.Abs, velocity.Y.Abs);

        if (moveDistance.X < STEP_SIZE)
        {
            Velocity = Velocity.YVector;
            velocity = ((moveDistance.X + velocity.X.Abs) * velocity.X.Signal, velocity.Y);
            moveDistance = moveDistance.YVector;
        }

        if (moveDistance.Y < STEP_SIZE)
        {
            Velocity = Velocity.XVector;
            velocity = (velocity.X, (moveDistance.Y + velocity.Y.Abs) * velocity.Y.Signal);
            moveDistance = moveDistance.XVector;
        }

        if (velocity != Vector.NULL_VECTOR)
        {
            Vector oldOrigin = Origin;
            Vector newOrigin = oldOrigin + velocity;
            SetOrigin(newOrigin, false);

            if ((Origin.X - oldOrigin.X).Abs < STEP_SIZE)
            {
                Velocity = Velocity.YVector;
                moveDistance = moveDistance.YVector;
            }

            if ((Origin.Y - oldOrigin.Y).Abs < STEP_SIZE)
            {
                Velocity = Velocity.XVector;
                moveDistance = moveDistance.XVector;
            }

            return true;
        }

        return false;
    }

    internal bool UsesX2HorizontalClip(Player player) =>
        Engine.CurrentGame == Content.OriginalGame.X2 && Width == 256 && FocusOn == player &&
        player is { Physics: MegaManX2PhysicsProfile, NoClip: false, CrossingBossDoor: false, CanGoOutOfCameraBounds: false } &&
        // A native follow region still clips X after the weapon pass.
        // Only a different, caller-supplied focus replaces that policy.
        !NoConstraints && !Engine.NoCameraConstraints && FocusBounds == NativeFocusScreenBounds;

    internal bool UsesX1HorizontalFollow(Player player) =>
        Engine.CurrentGame == Content.OriginalGame.X1 && Width == 256 && FocusOn == player &&
        player is { Physics: StrictMegaManXPhysicsProfile, NoClip: false, CrossingBossDoor: false, CanGoOutOfCameraBounds: false } &&
        !NoConstraints && !Engine.NoCameraConstraints && Engine.CameraFocusScreenBounds == null;

    internal void RestoreX1Follow(int? left, int right, int focusX, Vector? previousScroll,
        (int Top, int Bottom, int? FocusY)? vertical)
    {
        followLeft = left;
        followRight = right;
        previousFocusX = focusX;
        previousFocusY = vertical?.FocusY;
        x1RegionBottom = null;
        x1RegionWindow = null;
        x1FocusOffset = 0;
        currentVerticalPulse = previousVerticalPulse = 0;
        previousX1ScrollPulse = Vector.NULL_VECTOR;
        previousX1Impact = Engine.HeadImpactShakeOffset;
        if (previousScroll is Vector saved)
            PreviousScroll = saved;
        if (vertical is { } limits)
        {
            requestedTop = Engine.CameraConstraintsBox.Top;
            requestedBottom = Engine.CameraConstraintsBox.Bottom;
            followTop = limits.Top;
            followBottom = limits.Bottom + Height;
        }
    }

    // Rev 1 $80:D274 scrolls before $80:D294 dispatches type-2 regions.
    // Contacts can run earlier in the engine. Keep the request in force
    // before the first such write, including overlapping regions.
    internal void RecordX1RegionWindow(Box previous, Box requested)
    {
        RecordX1RegionBottom(previous.Bottom, requested.Bottom);
        if (previous.Left == requested.Left && previous.Right == requested.Right)
            return;
        if (x1RegionWindow is { } prior && prior.Requested.Left == previous.Left && prior.Requested.Right == previous.Right)
            previous = prior.Previous;
        x1RegionWindow = (previous, requested);
    }

    internal void RecordX1RegionBottom(FixedSingle previous, FixedSingle requested)
    {
        if (previous == requested)
            return;
        if (x1RegionBottom is { } prior && prior.Requested == previous)
            previous = prior.Previous;
        x1RegionBottom = (previous, requested);
    }

    // Only a fixed-height room already at its right edge supplies
    // the stationary incoming pair used by this horizontal handoff.
    internal bool CanBeginX1DoorScroll
    {
        get
        {
            var bounds = Engine.CameraConstraintsBox;
            return Width == 256 && Height == 224 && NoConstraints && !Engine.NoCameraConstraints &&
                FocusOn == null && FocusBounds == null && bounds.Right == Left + Width &&
                bounds.Left <= Left && bounds.Top == Top && bounds.Height == Height;
        }
    }

    [field: XSharp.Serialization.NamedSnapshotOnly]
    internal bool X1DoorScrollActive { get; private set; }

    internal void BeginX1DoorScroll(Player player)
    {
        // The item writes a new request before the camera consumes the
        // incoming pair. The door suspended FocusOn when opening began.
        var incoming = Engine.CameraConstraintsBox;
        followLeft = incoming.Left.Floor();
        followRight = incoming.Right.Floor() - 256;
        requestedTop = followTop = incoming.Top;
        requestedBottom = followBottom = incoming.Bottom;
        previousFocusX = player.Origin.X.Floor();
        X1DoorScrollActive = true;
    }

    private void FollowX1Door(Player player, int min)
    {
        // Rev 1 $80:DE42 saves the previous scroll before following X.
        // Limit the tentative focus step first, then clamp to the pair
        // from the preceding camera visit. Vertical motion stays locked.
        DoMoving();
        int left = Left.Floor();
        int target = System.Math.Clamp(player.Origin.X.Floor() - 128, left - 8, left + 8);
        left = System.Math.Max(min, System.Math.Min(followRight, target));
        SetOrigin(left + 128, Origin.Y, false);
        int x = ClipPlayerIntegerX(player, min, followRight);

        // $80:E1B5/$80:E1F5 publish both limits for the next visit.
        // The trailing edge advances by two. The leading edge can also
        // include rightward movement until the focus band releases it.
        int destination = Engine.CameraConstraintsBox.Left.Floor();
        followLeft = System.Math.Min(destination, left + 2);
        if (followRight != destination)
            followRight = x - left - 128 is >= -2 and <= 0 ? destination :
                System.Math.Min(destination, left + 2 + System.Math.Max(0, x - previousFocusX));
        previousFocusX = x;
    }

    private void FollowX1HorizontalBounds(Player player, Box? beforeRegion)
    {
        // Region contacts may run before scrolling. X1 reads their new
        // limits on the next visit. The elevator writes before scrolling.
        int min = (beforeRegion?.Left ?? Engine.MinCameraPos.X).Floor();
        int max = (beforeRegion?.Right ?? Engine.MaxCameraPos.X).Floor() - 256;
        if (beforeRegion.HasValue && !followLeft.HasValue)
        {
            followLeft = min;
            followRight = max;
        }
        bool closingLeft = min == max && followLeft is int active && active < min &&
            (x1FocusOffset != 0 || followRight == max);
        bool closingRight = min == max && followLeft == min && followRight > max;
        if (min == max && !closingLeft && !closingRight)
            followLeft = followRight = min;
        else if (!closingLeft && !closingRight && followLeft is int prior &&
            (min > prior || max < followRight || Left < prior || Left > followRight))
            followLeft = null;

        DoMoving();

        int left = Left.Floor();
        int bounded = ClipPlayerIntegerX(player, followLeft ?? min, followLeft.HasValue ? followRight : max);

        // $80:E1B5/$80:E1F5 publish the next effective limits after the
        // clamp. $80:E220 uses the active focus position, normally 128.
        if (closingLeft || closingRight)
        {
            followLeft = closingLeft ? System.Math.Min(min, left + 2) : min;
            followRight = closingRight ? System.Math.Max(max, left - 2) : max;
        }
        else if (followLeft.HasValue && min != max)
        {
            int delta = bounded - previousFocusX;
            int focusX = IntroductionFocus?.ScreenX ?? 128;
            if (bounded - left - focusX is >= -2 and <= 0)
                followLeft = null;
            else
            {
                // Rev 1 $80:E1B5 and $80:E1F5 skip each equal edge
                // independently. Opening one side cannot drag the other.
                if (followLeft != min)
                    followLeft = System.Math.Max(min, left - 2 + System.Math.Min(delta, 0));
                if (followRight != max)
                    followRight = System.Math.Min(max, left + 2 + System.Math.Max(delta, 0));
            }
        }
        if (beforeRegion.HasValue && !followLeft.HasValue)
        {
            followLeft = min;
            followRight = max;
        }
        previousFocusX = bounded;
    }

    // X1 $80:E0DE and X2 $00:E08F..E0CE clip only integer X after scrolling.
    // Preserve the fraction, the movement registers and the pre-move origin.
    private int ClipPlayerIntegerX(Player player, int minLeft, int maxLeft)
    {
        int left = Left.Floor();
        int x = player.Origin.X.Floor();
        int bounded = x;
        if (left == minLeft)
            bounded = System.Math.Max(bounded, left + 8);
        if (left == maxLeft)
            bounded = System.Math.Min(bounded, left + 248);
        if (bounded != x)
        {
            var previous = player.LastOrigin;
            player.Origin += (bounded - x, 0);
            player.LastOrigin = previous;
        }
        return bounded;
    }

    protected override void OnPostThink()
    {
        base.OnPostThink();
        var regionBottom = x1RegionBottom;
        var regionWindow = x1RegionWindow;
        x1RegionWindow = null;
        var pulse = currentVerticalPulse;
        currentVerticalPulse = 0;
        x1RegionBottom = null;

        if (X1DoorScrollActive)
        {
            if (NoConstraints && FocusOn == null && followLeft is int minimum &&
                Engine.Player is { CrossingBossDoor: true } crossing)
            {
                FollowX1Door(crossing, minimum);
                return;
            }
            X1DoorScrollActive = false;
        }

        if (FocusOn is not Player { Physics: StrictMegaManXPhysicsProfile, NoClip: false } player
            || NoConstraints || Engine.NoCameraConstraints || FocusBounds != null)
        {
            followLeft = null;
            requestedTop = followTop = requestedBottom = followBottom = null;
            previousFocusY = null;
            DoMoving();
            if (FocusOn is Player target && UsesX2HorizontalClip(target))
                ClipPlayerIntegerX(target, Engine.MinCameraPos.X.Floor(), Engine.MaxCameraPos.X.Floor() - 256);
            return;
        }

        // X1 uses the previous effective lower edge for scrolling. A new
        // request is latched first, then closes from the visible bottom
        // after the next follow update (Penguin capsule, 1563..1578).
        // The upper edge ($1E5A) also takes effect after scrolling. While
        // releasing a lock, retreat by two pixels until the focus catches up.
        var top = Engine.MinCameraPos.Y;
        bool topChanged = requestedTop.HasValue && requestedTop != top;
        // A restored camera may already be above a previous warm-up lock.
        if (followTop == null || topChanged && followTop > Top)
            followTop = top;
        requestedTop = top;
        var request = Engine.MaxCameraPos.Y;
        bool followX1 = UsesX1HorizontalFollow(player);
        var bottom = followX1 && Height == 224 && regionBottom is { } region && region.Requested == request
            ? region.Previous : request;
        bool opening = followX1 && Height == 224 && followBottom is { } oldBottom &&
            oldBottom < bottom && Top + Height <= oldBottom;
        bool tightening = requestedBottom is { } previous && bottom < previous && bottom < Top + Height;
        if (!opening && (requestedBottom == null || bottom > requestedBottom.Value || Top + Height <= bottom))
            followBottom = bottom;
        requestedBottom = request;
        if (followX1)
        {
            var bounds = Engine.CameraConstraintsBox;
            FollowX1HorizontalBounds(player, regionWindow is { } change &&
                change.Requested.Left == bounds.Left && change.Requested.Right == bounds.Right ? change.Previous : null);
        }
        else
        {
            followLeft = null;
            DoMoving();
        }
        int playerY = player.Origin.Y.Floor();
        if (!topChanged && followTop != top)
        {
            // $80:E24A..E276 retains carry from the upper focus subtraction.
            // Only -2 through zero release immediately. Otherwise include
            // the player's integer ascent in the two-pixel opening step.
            var visibleY = Top + pulse + Engine.HeadImpactShakeOffset.Y;
            int excess = playerY - visibleY.Floor() - (Height.Floor() / 2 - 16 + x1FocusOffset);
            int rise = System.Math.Min(0, playerY - (previousFocusY ?? playerY));
            followTop = top >= visibleY ? FixedSingle.Min(top, visibleY + 2)
                : excess is >= -2 and <= 0 ? top : FixedSingle.Max(top, visibleY + rise - 2);
        }
        if (opening)
        {
            // Rev 1 $80:E28D runs after the pulse. Carry into ADC narrows
            // immediate release to offsets -2..0 around the lower band.
            int visibleY = Top.Floor() + Engine.HeadImpactShakeOffset.Y.Floor();
            int descent = System.Math.Max(0, playerY - (previousFocusY ?? playerY));
            followBottom = playerY - visibleY - 128 is >= -2 and <= 0
                ? bottom
                : FixedSingle.Min(bottom, visibleY + Height + 2 + descent);
        }
        else if (!tightening)
            followBottom = FixedSingle.Max(bottom, Top + pulse + Height - 2);
        previousFocusY = playerY;
    }

    protected override void OnStartTouch(Entity entity)
    {
        base.OnStartTouch(entity);

        if (entity.Alive || entity.Spawning || !entity.SpawnOnNear || entity.SpawnOnCameraColumn || !entity.CanSpawnFromProximity())
            return;

        if ((!entity.Dead || Engine.FrameCounter - entity.DeathFrame >= entity.MinimumIntervalToRespawn) && entity.IsInSpawnArea(VectorKind.ORIGIN))
        {
            // TODO : This needs a special check for Heart Tanks and Sub-Tanks
            if (entity is Item item && item.Collected)
                return;

            if (entity is Sprite sprite)
                sprite.Visible = true;

            entity.Spawn();
        }
    }
}
