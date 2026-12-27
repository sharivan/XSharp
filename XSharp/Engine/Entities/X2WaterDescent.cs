using System;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Graphics;
using XSharp.Engine.Levels;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities;

/// <summary>Bubble Crab's approach drain, family 0 $10 at $2A:F533. The boss has a separate water source.</summary>
internal sealed class X2WaterDescent : Entity, IDynamicWaterSource, ICameraShakeSource
{
    private enum Phase : byte { Outside, Waiting, Descending, Finished, Rejected }

    private Phase phase;
    private int line, target;
    private FixedSingle savedRight;
    private SteppedShakeControl shake = new();

    protected override bool AutomaticallyRetireOffscreen => false;
    protected override bool ContactsEnabledByDefault => false;
    protected override Box GetHitbox() => Box.EMPTY_BOX;
    public bool CameraShakeActive => Engine.WaterDescentEnabled && shake.Active;
    public Vector CameraShakeOffset => CameraShakeActive ? (0, shake.Offset) : Vector.NULL_VECTOR;

    // The word at $1F40 outlives the placement. The player treats equality as dry.
    public int? GetSurfaceY(Vector position) => line != 0 && Engine.WaterDescentEnabled ? line : null;
    public bool IsSubmerged(Vector position) => GetSurfaceY(position) is int surface && position.Y.Floor() > surface;

    [Precache] internal static void Precache() { }

    protected override bool RestorePropertyOnSpawn(string name) =>
        !(name == nameof(Origin) && CameraEventSlotAddress != 0) && base.RestorePropertyOnSpawn(name);

    internal bool TryReserve(Vector position)
    {
        if (!Engine.UseOriginalObjectSlots) return true;
        if (!X2VerticalDoor.StageObjects(Engine).TryReserveUntilDeath(this, out var slot)) return false;
        CameraEventSlotAddress = slot.Address;
        Origin = slot.ApplyFractions(position);
        return true;
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        KillOnOffscreen = false;
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (!Engine.WaterDescentEnabled)
        {
            Cancel();
            return;
        }
        if (Engine.Paused || phase == Phase.Rejected) return;
        if (phase == Phase.Finished)
        {
            // $2A:F5BD releases the record one visit after the last write.
            // The separate room waterline and the shake continue to run.
            if (CameraEventSlotAddress != 0)
                X2VerticalDoor.StageObjects(Engine).ReleaseSlot(this, Origin);
            shake.Advance();
            return;
        }

        var camera = Engine.Camera;
        if (camera == null || Engine.Player is not { Alive: true, MarkedToRemove: false } player) return;
        int dx = Origin.X.Floor() - camera.Left.Floor(), dy = Origin.Y.Floor() - camera.Top.Floor();
        if (dx is < -64 or >= 320 || dy is < -64 or >= 288) // $00:D813
        {
            Cancel();
            RetireForProximity();
            return;
        }

        int x = player.Origin.X.Floor();
        if (phase == Phase.Outside)
        {
            // The envelope at $00:D813 is a retirement test. $2A:F544
            // reads the requested maximum only after the entering camera
            // column allocated this object, after the previous room's lock.
            savedRight = Engine.CameraConstraintsBox.Right;
            foreach (var entity in Engine.Entities)
                if (entity is NativeCameraBoundsController { Alive: true, MarkedToRemove: false } bounds &&
                    bounds.TraceRequestedBounds is Box requested)
                {
                    savedRight = requested.Right;
                    break;
                }

            phase = x < Origin.X.Floor() ? Phase.Waiting : Phase.Rejected;
            if (phase == Phase.Rejected)
            {
                Kill();
                return;
            }
        }
        if (phase == Phase.Waiting && x >= 3105) // $2A:F56B uses a constant independent of marker X.
        {
            SetHorizontal(2976 + camera.Width, CameraConstraintEdges.Left | CameraConstraintEdges.Right);
            line = camera.Top.Floor();
            target = line + 224;
            phase = Phase.Descending;
            player.WaterDescent = Engine.Entities.GetReferenceTo<X2WaterDescent>(this);
            shake.Begin(240, 2, 2);
            if (player.Health > 0) player.BeginEncounterHold(this);
        }
        else if (phase == Phase.Descending && ++line >= target)
        {
            // $2A:F5AE restores only the maximum. The minimum stays at 2976.
            SetHorizontal(savedRight, CameraConstraintEdges.Right);
            player.EndEncounterHold(this);
            phase = Phase.Finished;
        }

        // $00:E135 consumes the first duration tick on the activation update.
        shake.Advance();
    }

    private void SetHorizontal(FixedSingle right, CameraConstraintEdges edges)
    {
        var box = Engine.CameraConstraintsBox;
        foreach (var entity in Engine.Entities)
            if (entity is NativeCameraBoundsController { Alive: true, MarkedToRemove: false } bounds)
            {
                var limits = bounds.RequestedBounds;
                int left = (edges & CameraConstraintEdges.Left) != 0 ? 2976 : limits.MinX;
                if (bounds.TrySetSceneBounds(new Box(left, limits.MinY, right - left,
                    limits.MaxY - limits.MinY + Engine.Camera.Height), out _))
                    return;
            }

        Engine.SetCameraConstraints(Origin, Array.Empty<Vector>(),
            new CameraConstraintRequest(2976, right, box.Top, box.Bottom, edges));
    }

    private void Cancel()
    {
        // A custom warp or a disabled controller must never strand the owner lock.
        if (phase == Phase.Descending)
        {
            Engine.Player?.EndEncounterHold(this);
            if (Engine.Camera != null) SetHorizontal(savedRight, CameraConstraintEdges.Right);
        }
        if (phase != Phase.Outside)
        {
            phase = Phase.Outside;
            line = 0;
            shake = new();
        }
    }

    protected override void OnDeath()
    {
        Cancel();
        base.OnDeath();
    }
}
