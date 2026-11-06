using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine;

public static class X2EnemyFactories
{
    public static EntityReference<Scriver> AddScriver(this BaseEngine engine, ushort subtype, Vector origin)
    {
        if (!engine.Entities.OfType<XSharp.Enemies.X2.X2ActorDispatcher>().Any())
        {
            XSharp.Enemies.X2.X2ActorDispatcher activation = engine.Entities.Create<XSharp.Enemies.X2.X2ActorDispatcher>();
            activation.Spawn();
        }
        Scriver entity = engine.Entities.Create<Scriver>(new { Origin = origin, Subtype = (byte)subtype });
        entity.Place();
        return engine.Entities.GetReferenceTo(entity);
    }
}
