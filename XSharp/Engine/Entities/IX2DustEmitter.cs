using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities;

/// <summary>Optional X2 gameplay owner of small effect $10, sheet $17.</summary>
public interface IX2DustEmitter
{
    void EmitRisingDust(Vector origin);
    void EmitPillarDust(Vector surface);
    void EmitRabbitLanding(Vector origin);
    void EmitVehicleHit(Vector origin, bool right);

    static void RequestVehicleHit(Entity owner, bool right) => Find(owner)?.EmitVehicleHit(owner.Origin, right);

    static void RequestRabbitLanding(Entity owner) => Find(owner)?.EmitRabbitLanding(owner.Origin);

    static void RequestRisingDust(Entity owner) => Find(owner)?.EmitRisingDust(owner.Origin);

    static void RequestPillarDust(Entity owner, Vector surface) => Find(owner)?.EmitPillarDust(surface);

    private static IX2DustEmitter Find(Entity owner)
    {
        var engine = Entity.Engine;
        var layout = engine.EntityLayout(owner);
        foreach (var actor in engine.Entities)
        {
            if (actor is not IX2DustEmitter emitter || !actor.Alive || actor.MarkedToRemove ||
                !ReferenceEquals(layout, engine.EntityLayout(actor)))
                continue;
            return emitter;
        }
        return null;
    }
}
