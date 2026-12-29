using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities;

/// <summary>Small dispatch $31 copies an actor's direction and position.
/// It shares the player's smoke pool and spends no random draws.</summary>
public interface IX2DashDustEmitter
{
    bool TryEmitDashDust(Vector position, bool right);

    public static bool Emit(Entity owner, Vector position, bool right)
    {
        var engine = Entity.Engine;
        var layout = engine.EntityLayout(owner);
        foreach (var actor in engine.Entities)
            if (actor is IX2DashDustEmitter source && actor.Alive && !actor.MarkedToRemove &&
                ReferenceEquals(layout, engine.EntityLayout(actor)))
                return source.TryEmitDashDust(position, right);
        return false;
    }
}
