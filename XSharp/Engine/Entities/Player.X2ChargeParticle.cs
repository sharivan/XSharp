using XSharp.Engine.Content;
using XSharp.Engine.Entities.Effects;

namespace XSharp.Engine.Entities;

public partial class Player
{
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
