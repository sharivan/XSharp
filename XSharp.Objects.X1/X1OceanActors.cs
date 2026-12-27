using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Objects.X1;

internal enum X1OceanPool
{
    Enemy,
    Hostile,
    Object
}

/// <summary>Allocate by the child’s dispatch table. A family zero marker
/// may produce regular enemies, which can also own small effects.</summary>
internal static class X1OceanActors
{
    private static bool Available(BaseEngine engine, out SnesObjectPoolController pool, X1OceanPool kind = X1OceanPool.Enemy)
    {
        pool = null;
        if (engine.Entities.Count >= Consts.MAX_ENTITIES)
            return false;
        if (engine.UseOriginalObjectSlots)
            pool = kind switch
            {
                X1OceanPool.Hostile => SnesObjectPoolController.GetOrCreate(engine, 0x1428, 64, 8),
                X1OceanPool.Object => SnesObjectPoolController.GetOrCreate(engine, 0x1628, 48, 16),
                _ => SnesObjectPoolController.GetOrCreate(engine, 0xE68, 64, 15)
            };
        return engine.Entities.Count < Consts.MAX_ENTITIES && pool is not { Pool.HasFree: false };
    }

    private static void Start(Entity actor, Vector position, SnesObjectPoolController pool)
    {
        actor.Origin = position.RoundToFloor();
        if (pool != null)
        {
            if (!pool.TryReserveUntilDeath(actor, out var slot))
                throw new InvalidOperationException("The X1 object pool changed during allocation.");
            actor.Origin = slot.ApplyFractions(position);
        }
        actor.Spawn();
    }

    internal static EntityReference<T> Create<T>(BaseEngine engine, Vector position, object properties = null,
        X1OceanPool kind = X1OceanPool.Enemy) where T : Entity, new()
    {
        if (!Available(engine, out var pool, kind) || !engine.Entities.TryCreate<T>(out var reference, properties))
            return null;
        Start(reference.Target, position, pool);
        return reference;
    }

    internal static EntityReference<T> CreateSmall<T>(BaseEngine engine, Vector position, Func<int, object> properties)
        where T : Entity, IX1SmallPoolEffect, new()
    {
        int capacity = engine.UseOriginalObjectSlots ? 31 : Consts.MAX_ENTITIES;
        if (engine.FindFreeX1SmallEffectSlot(capacity) is not { } index ||
            !engine.Entities.TryCreate<T>(out var reference, properties(index)))
            return null;
        var actor = reference.Target;
        actor.Origin = position.RoundToFloor();
        engine.RetainX1SmallEffectPosition(actor, index);
        actor.Spawn();
        return reference;
    }

    internal static Type SkyClawType(BaseEngine engine) => engine.Content.Modules.Contains("XSharp.Enemies.X1")
        ? Type.GetType("XSharp.Enemies.X1.SkyClaw, XSharp.Enemies.X1") : null;

    internal static Type BlastType(BaseEngine engine) => engine.Content.Modules.Contains("XSharp.Enemies.X1")
        ? Type.GetType("XSharp.Enemies.X1.SkyClawBlast, XSharp.Enemies.X1") : null;

    internal static void Blast(BaseEngine engine, Vector position)
    {
        if (!Available(engine, out var pool))
            return;
        if (BlastType(engine) is { } type)
            Start(engine.Entities.Create(type, null).Target, position, pool);
        else
            engine.SpawnExplosion(position);
    }

    internal static void CreateRegistered(BaseEngine engine, ushort id, ushort subtype, Vector position)
    {
        if (!Available(engine, out var pool) ||
            !engine.Content.TryCreate(OriginalGame.X1, id, engine, subtype, position, out var actor) || actor == null)
            return;
        // Registry factories also serve authored placements. A generated
        // enemy already has its parent admission and cannot become a marker.
        actor.Unplace();
        Start(actor, position, pool);
    }
}
