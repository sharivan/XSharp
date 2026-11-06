using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine;

public static class X2EnemyFactories
{
    private static void EnsureDispatcher(BaseEngine engine)
    {
        if (engine.Entities.OfType<XSharp.Enemies.X2.X2ActorDispatcher>().Any()) return;
        XSharp.Enemies.X2.X2ActorDispatcher dispatcher = engine.Entities.Create<XSharp.Enemies.X2.X2ActorDispatcher>();
        dispatcher.Spawn();
    }
    public static EntityReference<Scriver> AddScriver(this BaseEngine engine, ushort subtype, Vector origin)
    {
        EnsureDispatcher(engine);
        Scriver entity = engine.Entities.Create<Scriver>(new { Origin = origin, Subtype = (byte)subtype });
        entity.Place();
        return engine.Entities.GetReferenceTo(entity);
    }

    public static EntityReference<Aclanda> AddAclanda(this BaseEngine engine, ushort subtype, Vector origin)
    {
        EnsureDispatcher(engine);
        Aclanda entity = engine.Entities.Create<Aclanda>(new { Origin = origin, Subtype = (byte)subtype });
        entity.Place(); return engine.Entities.GetReferenceTo(entity);
    }
}
