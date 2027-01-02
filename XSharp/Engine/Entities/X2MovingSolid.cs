using XSharp.Gameplay.X2;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities;

/// <summary>The shared $08:CC7F correction, followed by the optional
/// $08:D651 wall test. Physics uses integer centers but retains subpixels.</summary>
public static class X2MovingSolid
{
    /// <summary>$29:9965..9968 writes both integer Y words, leaving
    /// horizontal movement and the rider's subpixels untouched.</summary>
    public static void SnapRampY(Player player, int target)
    {
        var previous = player.LastOrigin;
        // $29:9962 writes both words. The later $08:D261 floor probe
        // restores the current Y at the flat lip, keeping the saved Y.
        int rise = player.Origin.Y.Floor() - target;
        bool onLip = rise is > 0 and <= 4 && player.CheckCollisionWithWorld &&
            player.WorldCollider.LandedOnBlock && !player.WorldCollider.LandedOnSlope;
        if (!onLip)
            player.Origin -= (0, rise);
        player.LastOrigin = previous + (0, target - previous.Y.Floor());
    }

    public static Direction Probe(Player? player, Vector center, int radiusX, int radiusY,
        out Vector push, out Direction wall)
    {
        push = Vector.NULL_VECTOR;
        wall = Direction.NONE;
        if (player is not { Alive: true, MarkedToRemove: false, Dying: false, NoClip: false } ||
            player.PlayerSpawning || player.IsCaptured || player.MountedVehicle != null ||
            !player.CheckCollisionWithSolidSprites)
            return Direction.NONE;

        var hit = X2SolidCollision.Resolve(player.Origin.X.Floor() - center.X.Floor(),
            player.Origin.Y.Floor() - center.Y.Floor(), radiusX, radiusY, player.Dashing, out wall);
        push = (hit.X, hit.Y);
        return hit.Side;
    }
}
