using XSharp.Engine.Collision;
using XSharp.Math.Fixed.Geometry;

using static XSharp.Engine.Consts;

namespace XSharp.Engine.Entities;

public partial class Player
{
    /// <summary>Test the material on a side resolved during movement, excluding mere adjacency.</summary>
    public bool ResolvedWallContactWith(CollisionData material)
    {
        if (originalWallContact == Direction.NONE || NoClip || !CheckCollisionWithWorld)
            return false;

        // Match PixelCollisionChecker.GetTouchingFlags without changing
        // the player's physics mask or treating every spike as $33.
        bool Matches(Box box)
        {
            foreach (var placement in Engine.World.GetCollisionPlacements(box, CollisionFlags.TOP_LADDER, true, false, this))
                if (placement.CollisionData == material)
                    return true;
            return false;
        }

        return (originalWallContact & Direction.LEFT) != 0 && Matches(worldCollider.LeftCollider + STEP_LEFT_VECTOR) ||
               (originalWallContact & Direction.RIGHT) != 0 && Matches(worldCollider.RightCollider + STEP_RIGHT_VECTOR);
    }
}
