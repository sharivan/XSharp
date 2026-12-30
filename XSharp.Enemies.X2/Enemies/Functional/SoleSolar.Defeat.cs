using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Serialization;

namespace XSharp.Enemies.X2;

public sealed partial class SoleSolar
{
    [NamedSnapshotOnly] private long defeatFrame;
    [NamedSnapshotOnly] private byte defeatTicks;
    [NamedSnapshotOnly] private ushort chargeAddress;

    private void ResetDefeat()
    {
        defeatFrame = 0;
        defeatTicks = 0;
        chargeAddress = 0;
        CheckTouchingEntities = true;
        HitResponse = HitResponse.ACCEPT;
    }

    // The enemy stays in the main bank through $07:B2A8. Neither the
    // explosion nor the item draw belongs to the lethal contact itself.
    protected override void OnExplode() { }
    protected override void DropItems() { }

    public override void Kill()
    {
        if (Broke && Alive && !MarkedToRemove && Phase != SoleSolarPhase.Collapsing)
        {
            Phase = SoleSolarPhase.Collapsing;
            defeatFrame = SimulationFrame;
            chargeAddress = spark?.Target?.NativeSlotAddress ?? 0;
            // The lethal visit omits the head from the draw list even
            // though the two late attachments still advance and submit.
            Visible = false;
            CheckTouchingEntities = false;
            HitResponse = HitResponse.IGNORE;
            contact = Direction.NONE;
            lifted = false;
            stem?.Target?.Detach();
            spark?.Target?.Detach();
            return;
        }
        base.Kill();
    }

    private bool AdvanceCameraDeparture()
    {
        if (Phase == SoleSolarPhase.LeavingRange)
        {
            // $07:B2A8..B2CA skips the burst and descent. The pickup
            // roll still precedes the release of the placement marker.
            stem?.Target?.Kill();
            stem = null;
            StopCharge();
            X2RowThreeDrop.Spawn(Engine, Origin);
            if (SpawnOnNear)
                RetireForProximity();
            else
                base.Kill();
            return true;
        }

        if (!KillOnOffscreen || ControllerPriority == 0 ||
            !X2ActorCulling.IsOutsideCamera(PixelOrigin.X.Floor(), PixelOrigin.Y.Floor(),
                Engine.Camera.Left.Floor(), Engine.Camera.Top.Floor()))
            return false;

        // The outer window changes the routine before the pose or any
        // contact can advance. Both links stay allocated until next time.
        Phase = SoleSolarPhase.LeavingRange;
        Visible = CheckTouchingEntities = false;
        HitResponse = HitResponse.IGNORE;
        contact = Direction.NONE;
        lifted = false;
        return true;
    }

    private void AdvanceDefeat()
    {
        if (SimulationFrame == defeatFrame)
            return;

        switch (++defeatTicks)
        {
            case 1: // $07:B225. Leave the old slot address in the parent.
                StopCharge();
                return;
            case 2: // $07:B247
                BreakHead();
                Velocity = (0, 1);
                return;
        }

        Origin += Velocity;
        if (defeatTicks == 66)
        {
            // $07:B2A8 skips the final follow write. The pickup uses the
            // position just reached, even if no recovery slot is available.
            stem?.Target?.Kill();
            stem = null;
            ChargeOccupant()?.Kill();
            X2RowThreeDrop.Spawn(Engine, Origin);
            base.Kill();
            return;
        }

        // $07:B357..B374 copies just the two integer words to whatever
        // now occupies the former charge slot, before the small-object pass.
        var linked = ChargeOccupant();
        if (linked is X2EnemyDebris debris)
            debris.ReplacePositionWords(Origin);
        else if (linked != null)
            linked.Origin = Origin.RoundToFloor() + (linked.Origin - linked.Origin.RoundToFloor());
    }

    private Entity? ChargeOccupant()
    {
        if (chargeAddress == 0)
            return null;
        var pool = SnesObjectPoolController.GetOrCreate(Engine, 0x1818, 32, 40).Pool;
        return pool.TryGetOwner(chargeAddress, out int owner) && owner < Engine.Entities.Items.Count &&
            Engine.Entities[owner] is { MarkedToRemove: false } actor ? actor : null;
    }

    private void BreakHead()
    {
        var position = Origin.RoundToFloor();
        var pool = SnesObjectPoolController.GetOrCreate(Engine, 0x1818, 32, 40).Pool;
        int first = HomingBurst ? 0xAF : 0xAE;
        for (int part = 4; part >= 0 && pool.HasFree && Engine.Entities.TryCreate<X2EnemyDebris>(out var result); part--)
        {
            var chip = result.Target;
            if (!pool.TryAllocate(chip.Index, out var slot))
                throw new InvalidOperationException("Sole Solar fragment allocation changed during fracture.");
            chip.AssignNativeSlot(slot);
            if (slot.Address != 0) pool.WriteRetainedWord(chip.Index, 0x0C, 0);
            chip.FragmentSubtype = (byte)(first + part);
            chip.Layer = Layer;
            chip.Direction = Direction;
            chip.Origin = position;
            chip.Spawn();
        }

        X2EnemyFactories.EnsureDispatcher(Engine).SpawnExplosion(position);
    }
}
