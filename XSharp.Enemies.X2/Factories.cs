using XSharp.Enemies.X2;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine;

public static class X2EnemyFactories
{
    internal static X2ActorDispatcher EnsureDispatcher(BaseEngine engine)
    {
        if (engine.Entities.OfType<X2ActorDispatcher>().FirstOrDefault() is { } existing)
            return existing;
        X2ActorDispatcher dispatcher = engine.Entities.Create<X2ActorDispatcher>();
        dispatcher.Spawn();
        return dispatcher;
    }
    public static EntityReference<Scriver> AddScriver(this BaseEngine engine, ushort subtype, Vector origin)
    {
        EnsureDispatcher(engine);
        Scriver entity = engine.Entities.Create<Scriver>(new
        {
            Origin = origin,
            FacesRight = (subtype & 0x40) != 0,
            WaitForProximity = (subtype & 15) != 0
        });
        entity.Place();
        return engine.Entities.GetReferenceTo(entity);
    }

    public static EntityReference<Aclanda> AddAclanda(this BaseEngine engine, ushort subtype, Vector origin)
    {
        EnsureDispatcher(engine);
        Aclanda entity = engine.Entities.Create<Aclanda>(new
        {
            Origin = origin,
            FacesRight = (subtype & 0x40) != 0
        });
        entity.Place();
        return engine.Entities.GetReferenceTo(entity);
    }
}
