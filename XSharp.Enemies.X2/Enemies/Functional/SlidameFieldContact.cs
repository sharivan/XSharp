using XSharp.Engine;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X2;

/// <summary>The integer overlap resolver for Slidame's moving terrain fields.</summary>
internal static class SlidameFieldContact
{
    // $06:E2E2 points to three shapes with a common horizontal radius of 11.
    private static readonly int[] HeightRadii =
        [75, 75, 75, 35, 67, 67, 67, 35, 67, 35, 67, 67, 35, 67, 35, 35, 67, 67, 35, 67, 35, 35, 35];

    internal static Direction Resolve(int type, bool rightField, Vector fieldPosition, Vector playerPosition,
        Box playerHitbox, out Vector offset)
    {
        int halfHeight = HeightRadii[type];
        int fieldY = fieldPosition.Y.Floor();
        int playerY = playerPosition.Y.Floor();
        Vector centerOffset = playerHitbox.Center - playerPosition;
        int differenceX = playerHitbox.Center.X.Floor() - fieldPosition.X.Floor();
        int differenceY = playerHitbox.Center.Y.Floor() - fieldY;
        int overlapX = 12 + (playerHitbox.Width * 0.5).Floor() - System.Math.Abs(differenceX);
        int overlapY = 1 + halfHeight + (playerHitbox.Height * 0.5).Floor() - System.Math.Abs(differenceY);
        offset = Vector.NULL_VECTOR;
        if (overlapX <= 0 || overlapY <= 0)
            return Direction.NONE;

        // $01:D839: a deep horizontal overlap permits the vertical correction first.
        int y = 0;
        if (overlapX >= 8)
            y = differenceY <= 0 ? 1 - System.Math.Min(5, overlapY) : overlapY < 6 ? overlapY : 0;

        // The top edge of the wall suppresses its horizontal correction within 5 pixels.
        // $01:D888..D8B2 computes the difference with eight-bit arithmetic.
        int topDistance = halfHeight + centerOffset.Y.Floor() + (playerHitbox.Height * 0.5).Floor();
        int edge = unchecked((sbyte) (topDistance - (fieldY - playerY - y)));
        if (System.Math.Abs(edge) < 5)
        {
            offset = (0, y);
            return Direction.NONE;
        }

        int x = System.Math.Min(5, overlapX) - 1;
        offset = (differenceX > 0 ? x : -x, y);
        // At $01:D8E3 the left field always sets bit 1. The right field sets
        // bit 0 for a player on its inward side.
        return !rightField ? Direction.RIGHT : differenceX <= 0 ? Direction.LEFT : Direction.NONE;
    }

    internal static bool Crushes(Direction contacts, bool onLadder, bool leftStopped, bool rightStopped)
    {
        return !(leftStopped && rightStopped) &&
                (contacts == Direction.BOTH_HORIZONTAL || onLadder && contacts != Direction.NONE);
    }
}
