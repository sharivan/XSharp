using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies.Bosses.Bosspider;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine;

public static class X1BossFactories
{
    public static EntityReference<Bosspider> AddBosspider(this BaseEngine engine, ushort subtype, Vector origin)
    {
        return engine.CreateBoss<Bosspider>(origin);
    }
}
