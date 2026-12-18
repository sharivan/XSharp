using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.Common;

public static class ContentEnemyRegistration
{
    public static void Register(EnemyContentRegistry registry, OriginalGame game, IEnumerable<EnemyDefinition> definitions)
    {
        foreach (var definition in definitions)
        {
            if (!definition.Art.Game.Equals(game.ToString(), StringComparison.OrdinalIgnoreCase))
                throw new InvalidDataException("Enemy registered against another original game.");
            registry.Register(game, (ushort) definition.Art.EventId,
                (engine, subtype, origin) => Create(engine, definition, subtype, origin), definition.ActorType);
        }
    }
    public static ContentEnemy Create(BaseEngine engine, EnemyDefinition definition, ushort subtype, Vector origin)
    {
        var enemy = (ContentEnemy) engine.Entities.Create(definition.ActorType, definition.PlacementParameters?.Invoke(subtype, origin) ?? new
        {
            Origin = origin,
            Subtype = subtype
        }).Target;
        enemy.Place();
        return enemy;
    }
}
