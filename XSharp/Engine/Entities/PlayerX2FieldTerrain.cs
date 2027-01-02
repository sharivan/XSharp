using System.Collections.Generic;

using XSharp.Engine.Collision;
using XSharp.Math.Fixed;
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

    private bool X2FieldBlocksRise => x2TerrainFields is { Count: > 0 } &&
        HasSolidContact(Direction.UP) && x2TerrainFields.Exists(static terrain => terrain.BlocksRise);

    // $08:98DC dispatches Land on the floor bit. Its fresh Jump branch
    // ($08:99B3..99B9) reaches $B9C8 before the rise reads the head bit.
    // Once idle, $08:96F2 calls $D5B5 to sample the map directly.
    // The field's previous contact does not replace that geometry probe.
    private bool X2FieldGroundJump => X2FieldBlocksRise && WasLanded && UsesDeferredWorldFloorContact &&
        !WorldCollider.BlockedUp && (Landing && !SpriteCollider.BlockedUp || Standing && HasJumpHeadroom());

    // $08:9856 and $08:9B26 use the merged +$5E bit. The stationary
    // preparation portion of a kick has no such gate.
    private bool X2FieldCeilingRequest => X2FieldBlocksRise &&
        (WallJumping ? WallJumpAge >= 6 : NormalJumping || GoingUp);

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

    // Centipede's columns write the map on the actor pass, after our
    // normal sweep but before the original $08:CE4C side probes.
    public void ResolveX2MapInsertion(Vector cell)
    {
        if (Physics is not MegaManX2PhysicsProfile || !Engine.UpdatePlayerPhysicsBeforeActors ||
            Engine.CurrentGame != Content.OriginalGame.X2 || !Alive || Dying || NoClip || Static ||
            !CheckCollisionWithWorld || CrossingBossDoor || teleporting || Engine.FreezingSprites)
            return;

        int dx = Origin.X.Floor() - LastOrigin.X.Floor();
        if (dx == 0) return;
        var side = dx < 0 ? WorldCollider.LeftCollider : WorldCollider.RightCollider;
        int left = cell.X.Floor() & -MAP_SIZE;
        int top = cell.Y.Floor() & -MAP_SIZE;
        if (side.Left >= left && side.Left < left + MAP_SIZE && side.Top < top + MAP_SIZE && side.Bottom > top)
            ResolveX2FieldWall(LastOrigin);
    }

    // $08:CD3A carries X before $08:D261 checks the flat floor.
    // A moving solid can push the rider over the edge of a higher tile.
    public void ResolveX2CarriedFloor()
    {
        if (Physics is not MegaManX2PhysicsProfile || !CheckCollisionWithWorld ||
            !Engine.UpdatePlayerPhysicsBeforeActors || Velocity.Y < 0 || NoClip)
            return;

        var collider = WorldCollider;
        var original = collider.Box;
        if (collider.LandedOnBlock && collider.AdjustOnTheFloor(MAP_SIZE))
        {
            Origin += collider.Box.Origin - original.Origin;
            WasLanded = true;
        }
        else
            collider.Box = original;
    }

    // $08:FD8A changes position, not speed. The helper runs before the
    // player's sweep, so retain the old column for the $08:CE4C side test.
    // Otherwise a vertical fall can treat the side of the wall as a floor.
    public void ApplyX2StormWind()
    {
        // $08:FD4C sees velocity after gravity. On the first active
        // fall visit the engine has cleared VX but hasn't added VY yet.
        if (Velocity == Vector.NULL_VECTOR && !(x2FallInitializedThisStep &&
            !skipGroundSupportLossMotion && !Landed && Gravity > 0))
            return;

        var previous = Origin;
        Origin -= new Vector(FixedSingle.FromSubpixels(128), 0);
        if (Physics is MegaManX2PhysicsProfile && CheckCollisionWithWorld && !NoClip && !Static &&
            !CrossingBossDoor && !teleporting && Velocity.X <= 0)
        {
            ResolveX2FieldWall(previous);
            // LAND keeps the old fall velocity but requests no movement.
            // The half-pixel step can still move the center up one slope row.
            if (Landing && Origin.X.Floor() != previous.X.Floor() && WasLanded &&
                !HasSolidContact(Direction.DOWN) && !(CheckCollisionWithSolidSprites && SpriteCollider.Landed) &&
                TrySampleSlope(WorldCollider, 0, out _, out var correction) && correction != 0)
                Origin += (0, correction);
        }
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
