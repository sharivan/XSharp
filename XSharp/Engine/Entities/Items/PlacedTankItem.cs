using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Items;

/// <summary>Permanent tanks share centered stage-item motion.</summary>
public abstract class PlacedTankItem : Item, IX1StageObject
{
    protected abstract bool UseOriginalTiming { get; }
    internal bool NativeTiming => X2PlacedTank || X3PlacedTank || (SpawnOnCameraColumn && DurationFrames == 0 &&
        Engine.CurrentGame == Content.OriginalGame.X1 && (this is SubTankItem || Engine.UseOriginalObjectSlots) && UseOriginalTiming);

    protected bool InTankViewport() => X2PlacedTank || X3PlacedTank ? InRecoveryWindow(32) : InX1Viewport();

    protected override bool AutomaticallyRetireOffscreen => !NativeTiming && base.AutomaticallyRetireOffscreen;

    // X1 $86:D8BD/$86:DAA3, X2 $06:E357/$06:E66D and X3 $06:D50B/$06:D831 have identical centered geometry.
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
        if (!X3PlacedTank && CameraEventSlotAddress != 0)
            Velocity = SnesObjectPoolController.GetOrCreate(Engine, X2PlacedTank ? 0x1518 : 0x1628, 48, 16).RetainedVelocity(this);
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
            // X2 $01:DB1C/$01:E3C4 and the X1/X3 sub-tanks consume the
            // previous floor bit only after launch. Preserve the X1/X3
            // Heart Tank start. The falling visit still integrates speed.
            supported = floorContact && (age != 2 || this is HeartTank && !X2PlacedHeart);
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
        if (X2PlacedTank)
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
