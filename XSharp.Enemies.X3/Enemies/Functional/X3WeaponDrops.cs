using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Items;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X3;

internal static class X3WeaponDrops
{
    // $07:C580 and $07:E7C4 select forced health or ammo through $06:BC26.
    internal static byte SelectRow(Sprite attacker, byte defaultRow)
    {
        if (attacker is not INativeWeaponAttack
            { UsesOriginalWeaponDamage: true, WeaponGame: OriginalGame.X3, NativeWeaponIndex: var column })
            return defaultRow;
        return column switch { 13 or 22 or 33 => 7, 7 or 16 => 8, _ => defaultRow };
    }

    // $04:D5E5 subtracts weights starting at $06:B473 + row * 8.
    internal static void Roll(BaseEngine engine, Vector origin, byte row)
    {
        int roll = engine.RNG.NextValue() & 255;
        Type type = row switch
        {
            // $06:B47B: Hotareeca always leaves an item after the room sequence.
            1 when roll < 60 => typeof(SmallHealthRecover),
            1 when roll < 145 => typeof(BigHealthRecover),
            1 when roll < 195 => typeof(SmallAmmoRecover),
            1 when roll < 240 => typeof(BigAmmoRecover),
            1 => typeof(LifeUp),
            2 when roll < 190 => null,
            2 => roll < 232 ? typeof(SmallHealthRecover) : typeof(BigHealthRecover),
            // $06:B48B: 220 empty, 24 small ammo, 12 large ammo.
            3 when roll < 220 => null,
            3 => roll < 244 ? typeof(SmallAmmoRecover) : typeof(BigAmmoRecover),
            4 when roll < 128 => null,
            4 => roll < 216 ? typeof(SmallHealthRecover) : typeof(BigHealthRecover),
            5 when roll < 178 => null,
            5 => roll < 226 ? typeof(SmallAmmoRecover) : typeof(BigAmmoRecover),
            // Wall Cancer uses row 0A at $06:B4C3 independent of the lethal weapon.
            10 when roll < 190 => null,
            10 => roll < 223 ? typeof(SmallHealthRecover) : typeof(SmallAmmoRecover),
            // $06:B4A3: thrown mines drop a life on the upper 96 rolls.
            6 => roll < 160 ? null : typeof(LifeUp),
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
                throw new InvalidOperationException("X3 enemy item allocation changed.");
            item.Origin = slot.ApplyFractions(origin);
        }
        item.DurationFrames = Consts.ITEM_DURATION_FRAMES;
        item.Spawn();
    }
}
