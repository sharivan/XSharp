using XSharp.Enemies.Common.Native;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Bosses.X3;

internal static class X3BossProjectiles
{
    // X3 $04:D308/D323 selects a direction from $06:B42C.
    internal static int Aim(Vector origin, Vector target) => NativeAim32.Select(
        (ushort) origin.X.Floor(), (ushort) origin.Y.Floor(), (ushort) target.X.Floor(), (ushort) target.Y.Floor(),
        static index => Octants[index]);

    private static ReadOnlySpan<byte> Octants =>
    [
        0, 1, 2, 3, 4, 0, 0, 0, 8, 7, 6, 5, 4, 0, 0, 0,
        16, 15, 14, 13, 12, 0, 0, 0, 8, 9, 10, 11, 12, 0, 0, 0,
        0, 31, 30, 29, 28, 0, 0, 0, 24, 25, 26, 27, 28, 0, 0, 0,
        16, 17, 18, 19, 20, 0, 0, 0, 24, 23, 22, 21, 20, 0, 0, 0
    ];

    internal static Vector DirectionVector(int angle) =>
        new(PressDisposerControl.Component(angle), -PressDisposerControl.Component(angle + 8));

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
}
