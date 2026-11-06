using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine;

public static class X2EnemyFactories
{
    public static EntityReference<Scriver> AddScriver(this BaseEngine engine, ushort subtype, Vector origin)
    {
        Scriver entity = engine.Entities.Create<Scriver>(new { Origin = origin });
        entity.Place();
        return engine.Entities.GetReferenceTo(entity);
    }
}
