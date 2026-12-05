using XSharp.Engine.Entities.Objects;
using XSharp.Engine.IO;
using XSharp.Engine.Levels;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine;

public abstract partial class BaseEngine
{
    private Breakable AddNativeX2Breakable(Vector origin, ushort actor, ushort variant)
    {
        if (!NativeBreakableCatalog.TryGetX2(actor, out _))
            return null;
        Breakable entity = Entities.Create<Breakable>();
        var properties = System.Text.Json.JsonSerializer.SerializeToElement(NativeBreakableCatalog.GetX2Properties(actor, variant));
        entity.ApplyLevelProperties(EntitySchema.ReadProperties(EntitySchema.Describe("func_breakable", typeof(Breakable)), properties));
        entity.Origin = origin;
        entity.Place();
        return entity;
    }
}
