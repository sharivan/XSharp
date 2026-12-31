using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Weapons;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X3;

internal static class X3ProjectileSlots
{
    // $02:D8DE searches from $1318 for each individual request. Reserve the
    // record before Spawn so later requests in the same volley see it.
    internal static bool TryCreate<T>(Vector origin, out T shot) where T : Enemy, IEnemyProjectile, new()
    {
        shot = null;
        var engine = Entity.Engine;
        if (engine.Entities.Count >= Consts.MAX_ENTITIES - 8) return false;
        var pool = SnesObjectPoolController.X3EnemyProjectiles(engine);
        if (pool is { Pool.HasFree: false } || !engine.Entities.TryCreate<T>(out var reference))
            return false;

        shot = reference.Target;
        shot.Origin = origin;
        pool?.ReserveX3Projectile(shot);
        return true;
    }

    // Body-launched projectiles with separate mode 0 and mode 4 handlers.
    // Neither handler performs the normal movement or animation update.
    internal static bool BeginPass(Enemy shot, ushort slot, bool retiring, bool allocatedAfterSweep = false)
    {
        if (retiring)
        {
            shot.Kill();
            return false;
        }
        if (slot == 0) return true;
        int firstUpdate = allocatedAfterSweep ? 2 : 1;
        if (shot.FrameCounter < firstUpdate)
        {
            shot.Visible = false;
            return false;
        }
        if (shot.FrameCounter == firstUpdate) shot.Visible = true;
        return true;
    }

    internal static bool InDrawWindow(Vector origin, int margin = 32)
    {
        var engine = Entity.Engine;
        var camera = engine.Camera;
        return camera == null || X3WeaponArea.Contains(origin, engine.WorldCameraLeftTop,
            camera.Width.Floor(), camera.Height.Floor(), margin);
    }

    internal static void Retire(Enemy shot, ushort slot, ref bool retiring)
    {
        if (slot == 0)
        {
            shot.Kill();
            return;
        }
        // The next mode 4 dispatch frees the record through $02:D933.
        retiring = true;
        shot.Visible = shot.CheckTouchingEntities = false;
    }
}
