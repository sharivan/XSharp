using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Weapons;

namespace XSharp.Bosses.X3;

internal static class X3BossProjectiles
{
    // $02:D8DE searches eight projectile slots. Account for deferred spawns too.
    internal static int FreeSlots()
    {
        int slots = 8;
        foreach (var actor in BaseEngine.Engine.Entities)
            if (actor is INativeProjectileContact { ProjectileGame: OriginalGame.X3 } &&
                (actor.Alive || actor.Spawning) && !actor.MarkedToRemove && --slots == 0)
                return 0;
        return System.Math.Clamp(Consts.MAX_ENTITIES - BaseEngine.Engine.Entities.Count, 0, slots);
    }

    internal static void OfferFirstShot(Enemy target, bool skipColumn12 = false)
    {
        var engine = BaseEngine.Engine;
        foreach (var actor in engine.Entities)
        {
            if (actor is not Weapon { Alive: true, MarkedToRemove: false } shot || shot.Shooter != engine.Player)
                continue;
            if (shot is INativeWeaponAttack { WeaponGame: OriginalGame.X3 } native)
            {
                if (native.NativeWeaponIndex is 0x0C or 0x15) break;
                if (skipColumn12 && native.NativeWeaponIndex == 0x12) continue;
            }
            if (!shot.CanHit(target)) continue;
            shot.Hit(target);
            break;
        }
    }
}
