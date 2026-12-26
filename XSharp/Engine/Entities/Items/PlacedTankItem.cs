using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Items;

/// <summary>Permanent X1 items share stage-slot motion, but each commits its upgrade on a different visit.</summary>
public abstract class PlacedTankItem : Item, IX1StageObject
{
    protected abstract bool UseOriginalTiming { get; }
    internal bool NativeTiming => SpawnOnCameraColumn && DurationFrames == 0 &&
        Engine.CurrentGame == Content.OriginalGame.X1 && Engine.UseOriginalObjectSlots && UseOriginalTiming;

    protected override bool AutomaticallyRetireOffscreen => !NativeTiming && base.AutomaticallyRetireOffscreen;

    // $86:D8BD and $86:DAA3 have identical centered geometry.
    protected override Box GetHitbox() => NativeTiming && !HasCollectionCarrier
        ? new(Vector.NULL_VECTOR, (-6, -8), (6, 8)) : base.GetHitbox();

    protected override bool CheckTouching(Entity entity) =>
        (!NativeTiming || HasCollectionCarrier || entity is not Player) && base.CheckTouching(entity);

    protected override void DoPhysics()
    {
        if (!NativeTiming)
            base.DoPhysics();
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();

        CurrentAnimationIndex = 0;
        CurrentAnimation.StartFromBegin();
        if (!NativeTiming) return;
        CurrentAnimation.Offset = (0, 8);
        Animating = Visible = false;
        if (CameraEventSlotAddress != 0)
            Velocity = SnesObjectPoolController.GetOrCreate(Engine, 0x1628, 48, 16).RetainedVelocity(this);
    }

    // Keep the two latches on their concrete owner to preserve named heart tank snapshots.
    protected void AdvanceTankMotion(ref bool floorContact, ref bool supported)
    {
        // $81:E51A and $81:E9E8 clear the old velocity one visit after admission.
        if (FrameCounter == 1)
        {
            Visible = false;
            Velocity = Vector.NULL_VECTOR;
            return;
        }

        var previous = Origin;
        bool wasSupported = supported;
        if (!supported)
        {
            // $81:E570 / $81:EA3D consume the preceding floor bit. This dispatch still
            // integrates the fall, and only then limits the stored speed.
            supported = floorContact;
            Velocity += new Vector(0, 0x37 / 256.0);
            Origin += Velocity;
            // $81:E5A6 / $81:EA58 submit the falling center before terrain resolution.
            // The supported path at $81:E5D0 / $81:EA8A reverses those two operations.
            Visible = InX1Viewport();
            if (FrameCounter == 2)
            {
                Velocity = Vector.NULL_VECTOR;
                return;
            }
            if (Velocity.Y > 5) Velocity = (0, 5);
        }

        floorContact = (ProbeRecoveryTerrain(previous, supported, 6, 8, 0).Contact & 4) != 0;
        if (wasSupported && !floorContact)
        {
            supported = false;
            Velocity = Vector.NULL_VECTOR;
            return;
        }
        if (wasSupported) Visible = InX1Viewport();
        CheckRecoveryContact();
        if (!Collected && CurrentAnimation.SequenceLength != 0)
            CurrentAnimation.CurrentFrame = (CurrentAnimation.CurrentFrame + 1) % CurrentAnimation.SequenceLength;
    }
}
