using XSharp.Engine;

namespace XSharp.Gameplay.X2;

/// <summary>$08:CC7F resolves physical contact. Callers which also run
/// $08:D651 use the separate wall result after applying that correction.</summary>
public static class X2SolidCollision
{
    public static (Direction Side, int X, int Y) Resolve(int dx, int dy, int radiusX, int radiusY,
        bool dash, out Direction wall)
    {
        wall = Direction.NONE;
        dy += dash ? 5 : -1;
        int overlapX = radiusX + 6 - System.Math.Abs(dx);
        int overlapY = radiusY + (dash ? 8 : 14) - System.Math.Abs(dy);
        if (overlapX < 0 || overlapY < 0) return default;

        var side = dx <= 0 ? Direction.RIGHT : Direction.LEFT;
        if (overlapY >= 7)
        {
            int amount = System.Math.Min(6, overlapX);
            wall = side;
            return (side, dx <= 0 ? -amount : amount, 0);
        }

        int shift = dy < 0 ? -System.Math.Min(2, overlapY) : System.Math.Min(3, overlapY + 1);
        if (System.Math.Abs(shift) <= overlapY) wall = side;
        return (dy < 0 ? Direction.DOWN : Direction.UP, 0, shift);
    }
}
