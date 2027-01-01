using XSharp.Engine.Content;
using XSharp.Engine.Entities.Effects;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities;

public partial class Player
{
    // $01:8F8E moves X after the gun request. $2A:C1C5 sees that
    // correction before terrain pushout, even with early player physics.
    [XSharp.Serialization.NotSerializable]
    private Vector x2CrystalCorrection;

    internal Vector X2ChargeParticleOrigin =>
        armMotionIntegrated && !NoClip ? RequestedPhysicsOrigin + x2CrystalCorrection : Origin;

    internal void ApplyX2CrystalContact(Vector correction)
    {
        Origin += correction;
        if (armMotionIntegrated)
            x2CrystalCorrection += correction;
    }

    private bool UsesX2ChargeSlots => Engine.UseOriginalObjectSlots &&
        Engine.CurrentGame == OriginalGame.X2 && NativeChargeSoundGame == OriginalGame.X2;

    private static SnesObjectPoolController X2ChargeSlots =>
        SnesObjectPoolController.GetOrCreate(Engine, 0x0B48, 32, 12);

    // X2 $08:BC45..BC57 and $08:C3EF. The phase transition makes one
    // request. A full shared effect bank consumes it even if a slot opens
    // while this charge is still held.
    private void AdmitX2ChargeParticle(byte previousPhase)
    {
        if (previousPhase != 2 || NativeBusterChargeState.Phase != 4 || !UsesX2ChargeSlots ||
            ChargingEffect != null)
            return;
        var effects = X2ChargeSlots;
        if (!effects.Pool.HasFree ||
            !Engine.Entities.TryCreate<ChargingEffect>(out var reference, new { Charger = this }))
            return;
        var effect = reference.Target;
        if (!effects.TryReserveUntilDeath(effect, out var slot))
            throw new System.InvalidOperationException("Expected a free X2 player effect slot.");
        effect.BindX2Particle(slot);
        chargingEffect = reference;
        effect.Spawn();
    }
}
