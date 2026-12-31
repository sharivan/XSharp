using XSharp.Engine.Parity;
using XSharp.Engine.Players;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Effects;

public partial class ChargingEffect
{
    [XSharp.Serialization.NamedSnapshotOnly] private SnesObjectSlot x3ParticleSlot;
    [XSharp.Serialization.NamedSnapshotOnly] private X3ChargeParticleState x3Particle;
    [XSharp.Serialization.NamedSnapshotOnly] private EntityReference<SnesObjectPoolController> x3ChargePool;
    [XSharp.Serialization.NamedSnapshotOnly] private bool x3Imported;

    internal bool HasX3ParticleSlot => x3ParticleSlot.Address != 0;
    internal X3ChargeParticleState X3Particle => x3Particle;
    protected override byte? OriginalObjectQueue => HasX3ParticleSlot ? (byte)2 : base.OriginalObjectQueue;
    protected override int? ObjectSubmissionIndex => HasX3ParticleSlot ? X3SubmissionOrder(x3ParticleSlot.Address) : base.ObjectSubmissionIndex;
    public override byte? OriginalObjectPriority => HasX3ParticleSlot ? (byte)2 : base.OriginalObjectPriority;
    public override byte? OriginalObjectPalette => HasX3ParticleSlot ? (byte)(x3Particle.Flags >> 1) : base.OriginalObjectPalette;

    // $01:8554..855E executes before the wall and floor pushouts. The
    // effect retains its two fraction bytes even under a health hold.
    private Vector X3ParticleOrigin => x3ParticleSlot.ApplyFractions(
        Engine.Freezing || Engine.IsPlayerUpdateHeld(Charger) ? Charger.Origin : Charger.ArmAttachmentOrigin);

    internal void BindX3Particle(SnesObjectPoolController slots, SnesObjectSlot slot,
        X3ChargeParticleState imported = default)
    {
        x3ParticleSlot = slot;
        CameraEventSlotAddress = slot.Address;
        x3ChargePool = Engine.Entities.GetReferenceTo(slots);
        x3Imported = imported.Active;
        x3Particle = x3Imported ? imported : X3ChargeParticleState.Start(slots.Pool.ReadRetainedByte(Index, 31));
        Origin = X3ParticleOrigin;
    }

    private bool BeginX3Particle()
    {
        Layer = 0;
        if (!x3Imported)
        {
            // $01:84D0 writes D+$33 on the first visit. A live neighbor
            // has a separate controller and cannot accept a retained write.
            x3ChargePool.Target.Pool.TryWriteNextVacantByte(Index, 0x13, Engine.X3ChargeSelection);
            return AdvanceX3Particle();
        }
        NativeParticleStage = x3Particle.Stage;
        x3Imported = false;
        return true;
    }

    internal void ResumeX3Particle(Vector position, Direction facing, bool submitted, int image)
    {
        Origin = x3ParticleSlot.ApplyFractions(position);
        Direction = facing;
        Visible = submitted;
        initialParticlePhase = (byte)((image + NativeChargeParticles.Images - 1) % NativeChargeParticles.Images);
    }

    private bool AdvanceX3Particle()
    {
        if (Charger is not { Alive: true, MarkedToRemove: false } owner || owner.Health <= 0)
            return false;
        var charge = owner.NativeBusterChargeState;
        x3Particle = x3Particle.Advance(owner.Health.Floor(), Engine.X3ChargeSelection, charge.Counter, charge.Phase,
            owner.HasNativeArmUpgrade, charge.SaberStored != 0);
        if (!x3Particle.Active) return false;
        NativeParticleStage = x3Particle.Stage;
        x3ChargePool.Target.Pool.WriteRetainedByte(Index, 31, x3Particle.Selection);
        return true;
    }

    private void SubmitX3Particle()
    {
        if (Engine.Camera is { } camera)
            Visible = X3VerticalLiftControl.CanDraw(Origin.X.Floor() - camera.Left.Floor(),
                Origin.Y.Floor() - camera.Top.Floor());
    }

    // The restricted scan at $00:DC31 still calls negative-status actors.
    internal void AdvanceX3RestrictedPass()
    {
        if (!HasX3ParticleSlot || !Alive || MarkedToRemove) return;
        PreThink();
        DoFrame();
        if (!MarkedToRemove) PostThink();
    }
}
