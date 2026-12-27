using System.Collections.Generic;

using XSharp.Engine.Collision;
using XSharp.Math.Fixed.Geometry;

using static XSharp.Engine.Consts;

namespace XSharp.Engine.Entities;

/// <summary>Stationary X2 fields can still displace X on the large-object
/// pass. The final map probe follows all of those contacts.</summary>
public interface IX2PlayerTerrainField
{
    bool ActiveBeforeTerrain { get; }
    bool BlocksRise { get; }
    void AdvanceBeforeTerrain(Player player);
}

public partial class Player
{
    [XSharp.Serialization.NotSerializable] private List<IX2PlayerTerrainField> x2TerrainFields;

    internal void QueueX2TerrainField(IX2PlayerTerrainField field)
    {
        if (Physics is MegaManX2PhysicsProfile && Engine.UpdatePlayerPhysicsBeforeActors &&
            Engine.CurrentGame == Content.OriginalGame.X2 && CheckCollisionWithWorld && !Static &&
            !CrossingBossDoor && !teleporting && !Engine.FreezingSprites && field.ActiveBeforeTerrain)
            (x2TerrainFields ??= []).Add(field);
    }

    // $08:9856 and $08:9B26 use the merged +$5E bit. The stationary
    // preparation portion of a kick has no such gate.
    private bool X2FieldCeilingRequest => x2TerrainFields is { Count: > 0 } &&
        HasSolidContact(Direction.UP) && (WallJumping ? WallJumpAge >= 6 : NormalJumping || GoingUp) &&
        x2TerrainFields.Exists(static terrain => terrain.BlocksRise);

    private bool ApplyX2TerrainFields(Vector previous)
    {
        if (x2TerrainFields is not { Count: > 0 } || !CanUseSolidContacts || !CheckCollisionWithWorld ||
            Engine.Paused || Engine.FreezingSprites || CrossingBossDoor || teleporting || Static)
            return false;

        var integrated = Origin;
        foreach (var field in x2TerrainFields)
            field.AdvanceBeforeTerrain(this);

        if (Origin.X.Floor() != integrated.X.Floor())
            ResolveX2FieldWall(previous);

        // $08:CD8D uses the final integer displacement, even if the
        // controller held motion or X was at rest before a field lifted him.
        return Origin.Y < integrated.Y && Origin.Y.Floor() < previous.Y.Floor();
    }

    private void ResolveX2FieldWall(Vector previous)
    {
        // $08:CE4C skips lateral probes when the fields have collectively
        // returned X to the saved integer column. The last push alone does
        // not select a side.
        int dx = Origin.X.Floor() - previous.X.Floor();
        if (dx == 0)
            return;

        var direction = dx < 0 ? Direction.LEFT : Direction.RIGHT;
        var side = dx < 0 ? WorldCollider.LeftCollider : WorldCollider.RightCollider;
        if (!Engine.World.GetCollisionFlags(side, CollisionFlags.TOP_LADDER | CollisionFlags.SLOPE,
                true, false, this).CanBlockTheMove(direction))
            return;

        // $08:CF7D..CF9A corrects only the integer X word by 17 - u
        // on the left and -u on the right for one-based column u.
        int column = side.Left.Floor() & (MAP_SIZE - 1);
        Origin += (dx < 0 ? MAP_SIZE - column : -column - 1, 0);
        originalWallContact |= direction;
    }
}
