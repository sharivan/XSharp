namespace XSharp.Gameplay.X2;

/// <summary>$08:CD5E..CD7D with no horizontal displacement and a downward
/// check. Includes the return, excludes the caller's JSL. For ordinary
/// non-player rectangles centered horizontally on the actor.</summary>
internal readonly record struct X2ActorFloorWork(int IntrinsicMasterCycles, ushort Y, bool Landed)
{
    internal static X2ActorFloorWork Measure(ushort x, ushort y, int halfWidth, int bottom,
        bool right, bool sameY, bool stationary, byte floorState, Func<ushort, ushort, byte> readTile)
    {
        // $CD91, $CD85 and $CD7E distinguish an unchanged pixel from
        // zero velocity. At +$2F = 0 actors get four extra pixels.
        int reach = floorState == 0 ? 4 : 0;
        int direction = !sameY ? 114 : stationary ? 212 : 190;
        int clocks = 526 + 252 + direction + (reach == 4 ? 530 : 548) + 64;
        ushort foot = unchecked((ushort)(y + bottom + reach));
        for (int probe = 0; probe < 3; probe++)
        {
            int dx = probe == 0 ? 0 : probe == 1 ? -halfWidth : halfWidth;
            int tile = readTile(unchecked((ushort)(x + dx)), foot) & 63;
            // $CB6F sign-extends a negative X. Each lookup mirrors the
            // horizontal offset independently, including the center.
            clocks += (right ? 24 : 0) + 3238 + (probe == 0 ? 0 : probe == 1 ? 352 : 256);
            if (tile is 0x13 or >= 0x33 and <= 0x36 or >= 0x3B and <= 0x3D)
            {
                clocks += 884 + (probe == 2 ? 0 : 22);
                return new(clocks, unchecked((ushort)(y + reach - (foot & 15) - 1)), true);
            }
            if (tile is not (0 or 0x0F or 0x10))
                throw new NotSupportedException("Unreviewed X2 actor floor handler.");
            clocks += 254 + (probe == 2 ? 0 : 16);
        }
        return new(clocks, y, false);
    }
}
