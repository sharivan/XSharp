using XSharp.Engine.Entities;

namespace XSharp.Engine;

public abstract partial class BaseEngine
{
    internal PlayerSolidContact GetPlayerSolidContact(Player player, EntitySet<Sprite> resolvedSolids)
    {
        Direction sides = Direction.NONE, wall = Direction.NONE;
        bool carriesUp = false;
        if (Entities == null) return default;
        foreach (var entity in Entities)
        {
            if (!entity.Alive || entity.MarkedToRemove)
                continue;
            if (entity is IX2PlayerTerrainField field && CanUpdateGameplayEntity(entity))
                player.QueueX2TerrainField(field);
            if (entity is not IPlayerSolidContactSource source)
                continue;
            var contact = source.GetPlayerSolidContact(player);
            source.AddResolvedSolids(player, resolvedSolids);
            sides |= contact.BlockingSides & Direction.BOTH;
            carriesUp |= contact.CarriesUp && (contact.BlockingSides & Direction.DOWN) != 0;
            if (contact.WallJumpSide is Direction.LEFT or Direction.RIGHT)
                wall = contact.WallJumpSide;
        }
        return new(sides, wall) { CarriesUp = carriesUp };
    }
}
