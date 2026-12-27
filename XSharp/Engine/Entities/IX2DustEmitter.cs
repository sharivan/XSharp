using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities;

/// <summary>Optional X2 gameplay owner of small effect $10, sheet $17.</summary>
public interface IX2DustEmitter
{
    void EmitRisingDust(Vector origin);

    static void RequestRisingDust(Entity owner)
    {
        var engine = Entity.Engine;
        var layout = engine.EntityLayout(owner);
        foreach (var actor in engine.Entities)
        {
            if (actor is not IX2DustEmitter emitter || !actor.Alive || actor.MarkedToRemove ||
                !ReferenceEquals(layout, engine.EntityLayout(actor)))
                continue;
            emitter.EmitRisingDust(owner.Origin);
            return;
        }
    }
}
