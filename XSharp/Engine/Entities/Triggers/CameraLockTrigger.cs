using System.Collections.Generic;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Triggers;

[Entity("trigger_camera_lock")]
public class CameraLockTrigger : BaseTrigger
{
    protected override bool TracksMountedPlayer => true;

    private List<Vector> constraints;

    /// <summary>Offset from the region origin to its camera-band activation point.
    /// Null keeps an authored lock permanently resident.</summary>
    [Property] public Vector? CameraEntryOffset { get; set; }

    // Index into the stage's camera region table, for restoring a live
    // controller after its position bytes have become a table pointer.
    internal byte? X1RegionIndex { get; set; }

    internal bool UsesNativeEventSlot => SpawnOnNear && SpawnOnCameraColumn && CameraEntryOffset.HasValue &&
        Engine.UseOriginalObjectSlots && Engine.CurrentGame is (Content.OriginalGame.X2 or Content.OriginalGame.X3) &&
        CameraEventSlotAddress is >= 0x1D18 and < 0x1E18;

    protected override void OnThink()
    {
        base.OnThink();
        if (!SpawnOnNear || !SpawnOnCameraColumn || !CameraEntryOffset.HasValue || X1RegionIndex.HasValue ||
            UsesNativeEventSlot || Engine.IsInterfaceEntity(this)) return;
        // X2 02:EB99 and X3 03:DDF3 run after the player test. Both axes use 384 pixels,
        // including the bottom edge of the original 256-pixel scroll page.
        if (OutsideCameraRegion(Engine.Camera.Left.Floor(), Engine.Camera.Top.Floor()))
            RetireForProximity();
    }

    internal bool OutsideCameraRegion(int x, int y) => OutsideCameraScroll(x, y).HasValue;

    internal int? OutsideCameraScroll(int x, int y)
    {
        // X1 $81:F722 stops at the first failed axis. The last pair of
        // comparison words survives the event's release.
        var box = Hitbox;
        if (box.Right < x - 64 || box.Left >= x + 320)
            return x;
        if (box.Bottom < y - 64 || box.Top >= y + 320)
            return y;
        return null;
    }

    internal bool TryRetireForCamera()
    {
        // X1 $81:F722 uses the newly scrolled position, including shake.
        // X2 $02:EB99 and X3 $03:DDF3 compare against the published event scroll.
        if ((!X1RegionIndex.HasValue && !UsesNativeEventSlot) || !Alive || MarkedToRemove)
            return false;
        var scroll = X1RegionIndex.HasValue ? Engine.WorldCameraLeftTop : Engine.Camera.EventScroll;
        if (!OutsideCameraRegion(scroll.X.Floor(), scroll.Y.Floor()))
            return false;
        RetireForProximity();
        return true;
    }

    public IEnumerable<Vector> Constraints => constraints;

    /// <summary>Absolute left world boundary. Null preserves the existing or legacy-extension value.</summary>
    [Property] public FixedSingle? MinimumX { get; set; }
    /// <summary>Absolute right world boundary, including the viewport width in native imports.</summary>
    [Property] public FixedSingle? MaximumX { get; set; }
    /// <summary>Absolute top world boundary. Null leaves this edge unchanged.</summary>
    [Property] public FixedSingle? MinimumY { get; set; }
    /// <summary>Absolute bottom world boundary, including the viewport height in native imports.</summary>
    [Property] public FixedSingle? MaximumY { get; set; }

    /// <summary>Reapply bounds while the player remains inside. Disable for entry only.</summary>
    [Property] public bool ReapplyWhileTouching { get; set; } = true;

    /// <summary>Raised for the player on entry and each permitted reapplication.</summary>
    [Output("OnApplyLimits")]
    public event TriggerEvent ApplyLimitsEvent;

    // X3 $00:DA23 skips ordinary camera slots under the door hold.
    // X2's next room also requests a different scroll from the hatch.
    private bool CanApplyLimits(Player player, bool requireContact) =>
        CanContinueTrigger(player, requireContact) && CanAffectGameplay(player) &&
        !(player.CrossingBossDoor && player.DoorHoldsCameraTriggers) && !Engine.HoldsX1DoorEvent(this);

    internal void ReleaseFloorPanel(Player player)
    {
        // The contact began under the hatch hold. Sample this native
        // region before the first free camera update, without entering
        // the trigger a second time.
        if (UsesNativeEventSlot && ReapplyWhileTouching && Alive && Hitbox.Contains(player.PixelOrigin))
            ApplyLimits(player, requireContact: true);
    }

    private void ApplyLimits(Player player, bool requireContact)
    {
        if (!CanApplyLimits(player, requireContact)) return;
        if (ApplyLimitsEvent != null)
        {
            ApplyLimitsEvent(this, player);
            if (!CanApplyLimits(player, requireContact)) return;
        }
        var edges = (MinimumX.HasValue ? CameraConstraintEdges.Left : 0) |
            (MaximumX.HasValue ? CameraConstraintEdges.Right : 0) |
            (MinimumY.HasValue ? CameraConstraintEdges.Top : 0) |
            (MaximumY.HasValue ? CameraConstraintEdges.Bottom : 0);
        var previous = Engine.CameraConstraintsBox;
        Engine.SetCameraConstraints(ConstraintOrigin, constraints,
            new CameraConstraintRequest(MinimumX ?? 0, MaximumX ?? 0, MinimumY ?? 0, MaximumY ?? 0, edges));
        if (X1RegionIndex.HasValue)
            Engine.Camera?.RecordX1RegionWindow(previous, Engine.CameraConstraintsBox);
    }

    public Vector ConstraintOrigin => Hitbox.Center;

    public int ConstraintCount => constraints.Count;

    public CameraLockTrigger()
    {
        TouchingKind = TouchingKind.VECTOR;

        constraints = [];
    }

    protected override void OnStartTrigger(Entity obj)
    {
        bool contact = IsTouching(obj);
        base.OnStartTrigger(obj);
        if (obj is Player player)
            ApplyLimits(player, contact);
    }

    protected override void OnTrigger(Entity obj)
    {
        bool contact = IsTouching(obj);
        base.OnTrigger(obj);

        if (ReapplyWhileTouching && obj is Player player)
            ApplyLimits(player, contact);
    }

    public void AddConstraint(Vector constraint)
    {
        constraints.Add(constraint);
    }

    public void AddConstraints(IEnumerable<Vector> constraints)
    {
        this.constraints.AddRange(constraints);
    }

    public void AddConstraints(params Vector[] constraints)
    {
        this.constraints.AddRange(constraints);
    }

    public Vector GetConstraint(int index)
    {
        return constraints[index];
    }

    public bool ContainsConstraint(Vector constraint)
    {
        return constraints.Contains(constraint);
    }

    public void ClearConstraints()
    {
        constraints.Clear();
    }
}
