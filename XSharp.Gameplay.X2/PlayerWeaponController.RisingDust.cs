using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Gameplay.X2;

public sealed partial class PlayerWeaponController : IX2DustEmitter
{
    void IX2DustEmitter.EmitRisingDust(Vector origin) => EmitRisingDust(origin, pillar: false);
    void IX2DustEmitter.EmitPillarDust(Vector surface) => EmitRisingDust(surface, pillar: true);

    void IX2DustEmitter.EmitRabbitEffect(Sprite owner, bool thrust)
    {
        if (!EnableNativeDust || Engine.Entities.Count >= Consts.MAX_ENTITIES) return;
        var pool = SnesObjectPoolController.GetOrCreate(Engine, 0x1818, 32, 40).Pool;
        if (!pool.HasFree) return;
        var effect = Engine.Entities.Create<RabbitLinkedEffect>().Target;
        if (!pool.TryAllocate(effect.Index, out var slot))
            throw new InvalidOperationException("Rabbit effect slot lost during emission.");
        // $03:8BF7 leaves the link in +0C when the slot is reused by debris.
        pool.WriteRetainedWord(effect.Index, 0x0C, 0x0CC8);
        effect.Slot = slot.Address;
        effect.Owner = owner;
        effect.Origin = slot.ApplyFractions(owner.Origin.RoundToFloor());
        effect.FacingRight = owner.Direction == Direction.RIGHT;
        effect.Thrust = thrust;
        effect.Spawn();
    }

    void IX2DustEmitter.EmitRabbitBoarding(Vector origin, bool right) =>
        EmitRabbitImpact(origin, right, clouds: false);

    void IX2DustEmitter.EmitRabbitLanding(Vector origin, bool right) =>
        EmitRabbitImpact(origin, right, clouds: true);

    private void EmitRabbitImpact(Vector origin, bool right, bool clouds)
    {
        if (!EnableNativeDust) return;
        // $03:8C03 reserves preset $13 first, then tries two small $09
        // effects. Only a successful allocation reaches $08:CB42.
        var pool = SnesObjectPoolController.GetOrCreate(Engine, 0x1818, 32, 40).Pool;
        if (!pool.HasFree || Engine.Entities.Count >= Consts.MAX_ENTITIES) return;
        var landing = Engine.Entities.Create<RabbitLandingSlot>().Target;
        if (!pool.TryAllocate(landing.Index, out var slot))
            throw new InvalidOperationException("Rabbit landing slot lost during emission.");
        landing.Origin = slot.ApplyFractions(origin.RoundToFloor());
        landing.Slot = slot.Address;
        landing.FacingRight = right;
        landing.Spawn();
        // Boarding stops after $03:8BFF. Only landing requests the
        // two extra clouds and consumes their random offsets.
        if (!clouds) return;
        for (int side = 1; side >= -1; side -= 2)
        {
            if (!pool.HasFree || Engine.Entities.Count >= Consts.MAX_ENTITIES) return;
            var dust = Engine.Entities.Create<NativeLandingDust>().Target;
            if (!pool.TryAllocate(dust.Index, out slot))
                throw new InvalidOperationException("Rabbit dust slot lost during emission.");
            int offset = 8 + (Engine.RNG.NextValue() & 7);
            dust.Origin = origin.RoundToFloor() + (side * offset, 28);
            dust.AssignSlot(slot);
            dust.Spawn();
        }
    }

    private void EmitRisingDust(Vector origin, bool pillar)
    {
        if (!EnableNativeDust || Engine.Entities.Count >= Consts.MAX_ENTITIES)
            return;

        // $07:AB7F calls $00:DA97 before either $08:CB42. A rejected
        // allocation leaves the random stream untouched.
        var pool = SnesObjectPoolController.GetOrCreate(Engine, 0x1818, 32, 40).Pool;
        if (!pool.HasFree || Engine.Entities.Count >= Consts.MAX_ENTITIES)
            return;
        NativeWallSlideDust dust = Engine.Entities.Create<NativeWallSlideDust>();
        if (!pool.TryAllocate(dust.Index, out var slot))
            throw new InvalidOperationException("Small object allocation changed during rising dust emission.");
        // $02:E097 draws once for a 32-pixel span. The pillar supplies
        // its surface height independently of the current sinking anchor.
        int radius = pillar ? 16 : 8;
        int x = origin.X.Floor() + (Engine.RNG.NextValue() & (2 * radius - 1)) - radius;
        int y = origin.Y.Floor() + (pillar ? 0 : (Engine.RNG.NextAccumulatorValue() & 31) - 16);
        dust.Origin = (x, y);
        dust.AssignSlot(slot, rising: true);
        dust.Spawn();
    }
}
