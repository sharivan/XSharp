using XSharp.Engine.Parity;
using XSharp.Engine.Players;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Effects;

public partial class ChargingEffect
{
    [XSharp.Serialization.NamedSnapshotOnly] private SnesObjectSlot x2ParticleSlot;
    [XSharp.Serialization.NamedSnapshotOnly] private byte initialParticlePhase;

    internal bool HasX2ParticleSlot => x2ParticleSlot.Address != 0;

    // $80:D107 scans the twelve player effects in address order.
    public override int ControllerPriority => HasX2ParticleSlot
        ? 1000 + (x2ParticleSlot.Address - 0x0B48) / 32 : base.ControllerPriority;

    private Vector X2ParticleOrigin => x2ParticleSlot.ApplyFractions(
        Engine.Freezing || Engine.IsPlayerUpdateHeld(Charger) ? Charger.Origin : Charger.ArmAttachmentOrigin);

    // $80:D12C admits negative-status effects during the $1F25 pass.
    // The particle owns this update even when the player cannot move.
    internal void AdvanceX2RestrictedPass()
    {
        if (!HasX2ParticleSlot || !Alive || MarkedToRemove) return;
        PreThink();
        DoFrame();
        if (!MarkedToRemove) PostThink();
    }

    internal void BindX2Particle(SnesObjectSlot slot)
    {
        x2ParticleSlot = slot;
        CameraEventSlotAddress = slot.Address;
        Origin = X2ParticleOrigin;
    }

    internal void ResumeX2Particle(Vector position, Direction facing, int stage, int image)
    {
        Origin = x2ParticleSlot.ApplyFractions(position);
        Direction = facing;
        NativeParticleStage = stage;
        // Initialization already stepped the loop once. Restore only the
        // observed cycle phase, without inferring age from the charge counter.
        initialParticlePhase = (byte)((image + NativeChargeParticles.Images - 1) % NativeChargeParticles.Images);
    }
}
