using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Weapons;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Bosses.X3;

internal static class X3BossProjectiles
{
    // $02:D8DE searches eight projectile slots. Account for deferred spawns too.
    internal static int FreeSlots()
    {
        var engine = BaseEngine.Engine;
        if (engine.Entities.Count >= Consts.MAX_ENTITIES) return 0;
        var pool = SnesObjectPoolController.X3EnemyProjectiles(engine)?.Pool;
        int slots = pool?.FreeCount ?? 8;
        if (slots == 0) return 0;

        // Also count unported shots and older saves without a slot owner.
        foreach (var actor in engine.Entities)
            if (actor is INativeProjectileContact { ProjectileGame: OriginalGame.X3 } &&
                (actor.Alive || actor.Spawning) && !actor.MarkedToRemove &&
                (pool == null || !pool.TryGetOwnedSlot(actor.Index, out _)) && --slots == 0)
                return 0;
        return System.Math.Min(Consts.MAX_ENTITIES - engine.Entities.Count, slots);
    }

    internal static bool TryCreate<T>(Vector origin, out T shot) where T : Enemy, INativeProjectileContact, new()
    {
        shot = null;
        if (FreeSlots() == 0 || !BaseEngine.Engine.Entities.TryCreate<T>(out var reference))
            return false;

        shot = reference.Target;
        shot.Origin = origin;
        SnesObjectPoolController.X3EnemyProjectiles(BaseEngine.Engine)?.ReserveX3Projectile(shot);
        return true;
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
