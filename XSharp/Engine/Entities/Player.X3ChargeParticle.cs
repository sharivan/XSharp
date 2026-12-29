using XSharp.Engine.Content;
using XSharp.Engine.Entities.Effects;

namespace XSharp.Engine.Entities;

public partial class Player
{
    private bool UsesX3ChargeSlots => Engine.UseOriginalObjectSlots &&
        Engine.CurrentGame == OriginalGame.X3 && NativeChargeSoundGame == OriginalGame.X3;

    private static SnesObjectPoolController X3ChargeSlots =>
        SnesObjectPoolController.GetOrCreate(Engine, 0x0B48, 32, 12);

    // X3 $04:AC0C and $04:B691 reserve status FF, ID 1 at the phase edge.
    // A full bank consumes the request even if a release occurs later.
    private void AdmitNativeChargeParticle(byte previousPhase)
    {
        if (!UsesX3ChargeSlots)
        {
            AdmitX2ChargeParticle(previousPhase);
            return;
        }
        if (previousPhase != 2 || NativeBusterChargeState.Phase != 4 || ChargingEffect != null ||
            Engine.NativeHyperChargeSelected || !SnesObjectPoolController.TryGetEffectPool(Engine, 0x0B48, 32, 12, out _) ||
            !Engine.Entities.TryCreate<ChargingEffect>(out var reference, new { Charger = this }))
            return;
        var slots = X3ChargeSlots;
        var effect = reference.Target;
        if (!slots.TryReserveUntilDeath(effect, out var slot))
            throw new System.InvalidOperationException("Expected a free X3 player effect slot.");
        effect.BindX3Particle(slots, slot);
        chargingEffect = reference;
        effect.Spawn();
    }
}
