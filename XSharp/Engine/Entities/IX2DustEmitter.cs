using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities;

/// <summary>Optional X2 gameplay owner of small dust and impact effects.</summary>
public interface IX2DustEmitter
{
    void EmitRisingDust(Vector origin);
    void EmitPillarDust(Vector surface);
    const string RabbitLandingSheet = "X2 Rabbit Landing";
    const string RabbitLinkedSheet = "X2 Rabbit Linked";
    bool EnableNativeDust { get; }
    void EmitRabbitEffect(Sprite owner, bool thrust);

    // An installed emitter owns the entire request, including a full pool.
    static bool HandlesWallSlide(Player player) => Find(player) is { EnableNativeDust: true };

    static bool RequestRabbitEffect(Sprite owner, bool thrust)
    {
        if (Find(owner) is not { EnableNativeDust: true } emitter) return false;
        emitter.EmitRabbitEffect(owner, thrust);
        return true;
    }

    void EmitRabbitBoarding(Vector origin, bool right) { }
    void EmitRabbitLanding(Vector origin, bool right = false);
    void EmitVehicleHit(Vector origin, bool right);

    static void RequestVehicleHit(Entity owner, bool right) => Find(owner)?.EmitVehicleHit(owner.Origin, right);

    static void RequestRabbitBoarding(Sprite owner) => Find(owner)?.EmitRabbitBoarding(owner.Origin, owner.Direction == Direction.RIGHT);

    static void RequestRabbitLanding(Sprite owner) => Find(owner)?.EmitRabbitLanding(owner.Origin, owner.Direction == Direction.RIGHT);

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
