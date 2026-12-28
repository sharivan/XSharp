namespace XSharp.Gameplay.X2;

/// <summary>Bank $06 contact geometry at the $08:D865 miss path.</summary>
internal readonly record struct X2ContactBox(ushort X, ushort Y, int OffsetX, int OffsetY,
    int HalfWidth, int HalfHeight, bool Right)
{
    internal static X2ContactBox Player(ushort x, ushort y, ushort descriptor, byte flags) =>
        descriptor switch
        {
            0xA153 => new(x, y, 0, -1, 6, 14, (flags & 64) != 0),
            0xB045 => new(x, y, 0, 5, 6, 8, (flags & 64) != 0),
            _ => throw new NotSupportedException("Expected an ordinary X2 player contact box.")
        };

    private int CenterX => X + (Right ? -OffsetX : OffsetX);

    internal int Miss(X2ContactBox other, bool horizontalOnly = false)
    {
        int dx = unchecked((short)(CenterX - other.CenterX));
        int clocks = 2200 + (Right ? 32 : 0) + (other.Right ? 32 : 0)
            + (OffsetX < 0 ? 18 : 0) + (other.OffsetX < 0 ? 18 : 0) + (dx < 0 ? 54 : 0);
        if (System.Math.Abs(dx) > HalfWidth + other.HalfWidth) return clocks;

        if (horizontalOnly)
            throw new NotSupportedException("This contact needs the vertical positions.");

        // $D911 falls through on equality. The two centers are
        // sign-extended before the facing adjustment on X only.
        int dy = unchecked((short)(Y + OffsetY - other.Y - other.OffsetY));
        if (System.Math.Abs(dy) <= HalfHeight + other.HalfHeight)
            throw new NotSupportedException("Contact requires an impact handler.");
        return clocks + 724 + (OffsetY < 0 ? 18 : 0) + (other.OffsetY < 0 ? 18 : 0) + (dy < 0 ? 54 : 0);
    }
}
