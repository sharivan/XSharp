using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Items;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X2;

internal static class X2RowZeroDrop
{
    // $06:B096 row zero, cumulative exclusive bounds BF, E7, E7, FF, FF, 100.
    internal static int Select(byte value) => value switch
    {
        < 0xBF => 0,
        < 0xE7 => 1,
        < 0xFF => 3,
        _ => 5
    };

    // $08:DFF5 consumes the roll before the slot search. Preserve the
    // occupied-bank and fractional-coordinate behavior of ordinary pickups.
    internal static void SpawnItem(BaseEngine engine, Vector origin, int kind)
    {
        if (kind == 0 || engine.Entities.Count >= Consts.MAX_ENTITIES)
            return;
        var slots = engine.UseOriginalObjectSlots
            ? SnesObjectPoolController.GetOrCreate(engine, 0x1518, 48, 16) : null;
        if (slots is { Pool.HasFree: false } || engine.Entities.Count >= Consts.MAX_ENTITIES)
            return;
        Item drop = kind switch
        {
            1 => engine.DropSmallHealthRecover(origin, Consts.ITEM_DURATION_FRAMES),
            3 => engine.DropSmallAmmoRecover(origin, Consts.ITEM_DURATION_FRAMES),
            _ => engine.DropLifeUp(origin, Consts.ITEM_DURATION_FRAMES)
        };
        if (slots == null)
            return;
        if (slots.TryReserveUntilDeath(drop, out var slot))
            drop.Origin = slot.ApplyFractions(origin);
        else
            drop.Kill();
    }
}
