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
        player.Origin += (0, target - player.Origin.Y.Floor());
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

        int dx = player.Origin.X.Floor() - center.X.Floor();
        int dy = player.Origin.Y.Floor() + (player.Dashing ? 5 : -1) - center.Y.Floor();
        int overlapX = radiusX + 6 - System.Math.Abs(dx);
        int overlapY = radiusY + (player.Dashing ? 8 : 14) - System.Math.Abs(dy);
        if (overlapX < 0 || overlapY < 0) return Direction.NONE;
        var side = dx <= 0 ? Direction.RIGHT : Direction.LEFT;
        if (overlapY >= 7)
        {
            int amount = System.Math.Min(6, overlapX);
            push = (dx <= 0 ? -amount : amount, 0);
            wall = side;
            return side;
        }

        int shift = dy < 0 ? -System.Math.Min(2, overlapY) : System.Math.Min(3, overlapY + 1);
        push = (0, shift);
        if (System.Math.Abs(shift) <= overlapY) wall = side;
        return dy < 0 ? Direction.DOWN : Direction.UP;
    }
}
