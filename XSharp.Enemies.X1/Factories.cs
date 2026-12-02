using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine;

public static class X1EnemyFactories
{
    public static EntityReference<SineFaller> AddSineFaller(this BaseEngine engine, Vector origin)
    {
        SineFaller entity = engine.Entities.Create<SineFaller>(new
        {
            Origin = origin
        });
        entity.Place();
        return engine.Entities.GetReferenceTo(entity);
    }
}
