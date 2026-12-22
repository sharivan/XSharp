using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Items;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X3;

internal static class HeadGunnerDrops
{
    // $04:D5E5 subtracts the weights of rows 00, 07 or 08 at $06:B473.
    internal static void Roll(BaseEngine engine, Vector origin, byte row)
    {
        int roll = engine.RNG.NextValue() & 255;
        Type type = row switch
        {
            7 => roll < 128 ? typeof(SmallHealthRecover) : typeof(BigHealthRecover),
            8 => roll < 128 ? typeof(SmallAmmoRecover) : typeof(BigAmmoRecover),
            _ when roll < 191 => null,
            _ when roll < 231 => typeof(SmallHealthRecover),
            _ when roll < 255 => typeof(SmallAmmoRecover),
            _ => typeof(LifeUp)
        };
        if (type == null || engine.Entities.Count >= Consts.MAX_ENTITIES) return;
        var slots = SnesObjectPoolController.X3StageObjects(engine);
        if (slots is { Pool.HasFree: false }) return;
        var item = (Item)engine.Entities.Create(type, null).Target;
        item.Origin = origin.RoundToFloor();
        if (slots != null)
        {
            if (!slots.TryReserveUntilDeath(item, out var slot))
                throw new InvalidOperationException("Head Gunner item allocation changed.");
            item.Origin = slot.ApplyFractions(origin);
        }
        item.DurationFrames = Consts.ITEM_DURATION_FRAMES;
        item.Spawn();
    }
}
