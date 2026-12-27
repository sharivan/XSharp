using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Items;

/// <summary>Permanent X1 items and the X2 and X3 Heart Tanks share centered stage-item motion.</summary>
public abstract class PlacedTankItem : Item, IX1StageObject
{
    protected abstract bool UseOriginalTiming { get; }
    internal bool NativeTiming => X2PlacedHeart || X3PlacedHeart || (SpawnOnCameraColumn && DurationFrames == 0 &&
        Engine.CurrentGame == Content.OriginalGame.X1 && Engine.UseOriginalObjectSlots && UseOriginalTiming);

    protected bool InTankViewport() => X2PlacedHeart || X3PlacedHeart ? InRecoveryWindow(32) : InX1Viewport();

    protected override bool AutomaticallyRetireOffscreen => !NativeTiming && base.AutomaticallyRetireOffscreen;

    // X1 $86:D8BD/$86:DAA3, X2 $06:E66D and X3 $06:D831 have identical centered geometry.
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
        if (!X3PlacedHeart && CameraEventSlotAddress != 0)
            Velocity = SnesObjectPoolController.GetOrCreate(Engine, X2PlacedHeart ? 0x1518 : 0x1628, 48, 16).RetainedVelocity(this);
    }

    // Keep the two latches on their concrete owner to preserve named heart tank snapshots.
    protected void AdvanceTankMotion(ref bool floorContact, ref bool supported, long? visit = null, bool lookAhead = false)
    {
        long age = visit ?? FrameCounter;
        // X1 $81:E51A/$81:E9E8, X2 $01:E3AF and X3 $01:E8AF clear speed one visit after admission.
        if (age == 1)
        {
            Visible = false;
            Velocity = Vector.NULL_VECTOR;
            return;
        }

        var previous = Origin;
        bool wasSupported = supported;
        if (!supported)
        {
            // X1 $81:E570/$81:EA3D and X3 $01:E8EE consume the prior floor bit. This visit
            // integrates the fall, and only then limits the stored speed.
            // X2 $01:E3C4 checks only the ceiling. The saved floor bit is
            // first consumed by $E3F6 on the following state-two visit.
            supported = floorContact && (age != 2 || !X2PlacedHeart);
            Velocity += new Vector(0, 0x37 / 256.0);
            Origin += Velocity;
            // $81:E5A6 / $81:EA58 submit the falling center before terrain resolution.
            // The supported path at $81:E5D0 / $81:EA8A reverses those two operations.
            Visible = InTankViewport();
            if (age == 2)
            {
                Velocity = Vector.NULL_VECTOR;
                return;
            }
            if (Velocity.Y > 5) Velocity = (0, 5);
        }

        byte contact = ProbeRecoveryTerrain(previous, supported || lookAhead, 6, 8, 0).Contact;
        floorContact = (contact & 4) != 0;
        if (X2PlacedHeart)
            ReadX2HealthContact(contact);
        if (wasSupported && !floorContact)
        {
            supported = false;
            Velocity = Vector.NULL_VECTOR;
            return;
        }
        if (wasSupported) Visible = InTankViewport();
        CheckRecoveryContact();
        if (!Collected && CurrentAnimation.SequenceLength != 0)
            CurrentAnimation.CurrentFrame = (CurrentAnimation.CurrentFrame + 1) % CurrentAnimation.SequenceLength;
    }
}
