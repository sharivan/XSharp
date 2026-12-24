using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed.Geometry;
using XSharp.Serialization;

namespace XSharp.Engine.Entities.Items;

public class HeartTank : Item, IX1StageObject
{
    [NamedSnapshotOnly] private bool floorContact;
    [NamedSnapshotOnly] private bool supported;
    [NamedSnapshotOnly] private bool retiring;

    internal bool NativeTiming => SpawnOnCameraColumn && DurationFrames == 0 &&
        Engine.CurrentGame == Content.OriginalGame.X1 && Engine.PlayerProfile.UseOriginalX1HeartTankTiming &&
        Engine.UseOriginalObjectSlots;

    protected override bool AutomaticallyRetireOffscreen => !NativeTiming && base.AutomaticallyRetireOffscreen;
    protected override bool RemoveAfterCollection => !NativeTiming || !Engine.AcquiringX1HeartTank;

    // $86:DAA3 uses the center for both the terrain and player probes.
    protected override Box GetHitbox() => NativeTiming && !HasCollectionCarrier
        ? new(Vector.NULL_VECTOR, (-6, -8), (6, 8)) : base.GetHitbox();

    protected override bool CheckTouching(Entity entity) =>
        (!NativeTiming || HasCollectionCarrier || entity is not Player) && base.CheckTouching(entity);

    protected override void DoPhysics()
    {
        if (!NativeTiming)
            base.DoPhysics();
    }

    #region Precache
    [Precache]
    internal static void Precache()
    {
        Engine.CallPrecacheAction<Weapon>();
    }
    #endregion

    public HeartTank()
    {
        DurationFrames = 0;
        SpriteSheetName = "X Weapons";

        SetAnimationNames("HeartTank");
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();

        CurrentAnimationIndex = 0;
        CurrentAnimation.StartFromBegin();
        if (!NativeTiming) return;
        floorContact = supported = retiring = false;
        CurrentAnimation.Offset = (0, 8);
        Animating = Visible = false;
        if (CameraEventSlotAddress != 0)
            Velocity = SnesObjectPoolController.GetOrCreate(Engine, 0x1628, 48, 16).RetainedVelocity(this);
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (!NativeTiming || HasCollectionCarrier) return;
        if (FrameCounter == 0)
        {
            Visible = InX1Viewport();
            return;
        }
        if (Collected)
        {
            // $81:EB62 changes to the release state on the restoration pass.
            Visible = false;
            if (retiring) Kill();
            retiring = true;
            return;
        }
        if (KillOnOffscreen && !IsInLiveArea(VectorKind.ORIGIN))
        {
            RetireForProximity();
            return;
        }
        // $81:E9E8 clears the old velocity one update after admission.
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
            // $81:EA3D consumes the preceding floor bit. This dispatch still
            // integrates the fall, and only then limits the stored speed.
            supported = floorContact;
            Velocity += new Vector(0, 0x37 / 256.0);
            Origin += Velocity;
            // $81:EA58 submits the falling center before terrain resolution.
            // The supported path at $81:EA8A reverses those two operations.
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

    protected override void OnCollecting(Player player)
    {
        Engine.StartHeartTankAcquiring();
    }
}