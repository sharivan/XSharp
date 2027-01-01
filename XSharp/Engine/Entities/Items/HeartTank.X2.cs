using XSharp.Engine.Graphics;
using XSharp.Graphics;
using XSharp.Math.Fixed.Geometry;
using XSharp.Serialization;

namespace XSharp.Engine.Entities.Items;

public partial class HeartTank
{
    // Two opening dispatches can occur before ordinary entity age advances.
    [NamedSnapshotOnly] private byte x2HeartVisit;
    [NamedSnapshotOnly] private bool x2OpeningHeart;
    [NamedSnapshotOnly] private bool x2HeartLookAhead;

    // $01:E35F clears +$12. The camera reserves this stage slot before
    // insertion and clears its address when the pickup releases it.
    protected override int? ObjectSubmissionIndex => CameraEventSlotAddress != 0 && X2PlacedHeart
        ? X2PreEnemySubmissionOrder(CameraEventSlotAddress) : base.ObjectSubmissionIndex;
    protected override byte? OriginalObjectQueue => CameraEventSlotAddress != 0 && X2PlacedHeart
        ? (byte)0 : base.OriginalObjectQueue;

    protected override void RenderAnimation(IRenderTarget target, Animation animation)
    {
        if (X2PlacedHeart && SpriteSheet.GetFrameSequence("X2/HeartTank") is { } images &&
            (uint)animation.CurrentFrame < images.Count)
            animation.Render(target, images[animation.CurrentFrame]);
        else
            base.RenderAnimation(target, animation);
    }

    internal bool CanRestoreX2Opening => X2PlacedHeart && Alive && !MarkedToRemove && !Collected && !HasCollectionCarrier;

    internal void RestoreX2Opening(Vector origin, Vector velocity, byte flags)
    {
        Origin = origin;
        Velocity = velocity;
        ReadX2HealthContact(flags);
        floorContact = X2HealthFloorContact;
        supported = retiring = false;
        x2HeartVisit = 0;
        x2OpeningHeart = true;
        CurrentAnimation.Reset();
        Animating = Visible = false;
    }

    internal void AdvanceX2Opening()
    {
        if (x2OpeningHeart && CanRestoreX2Opening)
            AdvanceX2Heart();
    }

    private void AdvanceX2Heart()
    {
        if (x2HeartVisit == 0)
        {
            // $01:E35B..E394 selects assembly $38 and returns. The old
            // speed survives until $E3B7 on the next active visit.
            x2HeartLookAhead = false; // $01:E37B seeds +$2F with the nonzero flags.
            x2HeartVisit = 1;
            Visible = InTankViewport();
            return;
        }
        if (KillOnOffscreen && !InRecoveryWindow(64))
        {
            RetireForProximity();
            return;
        }

        // $01:E435..E447 skips submission when support has just vanished.
        Visible = false;
        // $01:E3FC clears +$2F on the transition to support. $E43F
        // returns to falling without restoring it. Until reinitialization
        // $08:CDEF therefore permits the same four-pixel floor lookahead.
        if (x2HeartVisit >= 3 && floorContact)
            x2HeartLookAhead = true;
        if (x2HeartVisit == 2 && X2HealthCeilingContact)
            Velocity = Vector.NULL_VECTOR;
        else
            AdvanceTankMotion(ref floorContact, ref supported, x2HeartVisit, x2HeartLookAhead);
        if (x2HeartVisit < 3)
            x2HeartVisit++;
        x2OpeningHeart = false;
    }
}
