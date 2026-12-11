using System;

namespace XSharp.Engine.Collision;

/// <summary>Integer surface samples used by the X1 floor dispatcher at84:96D3..9815.</summary>
public static class SnesSlopeSurface
{
    public static bool TryGetHeight(CollisionData material, int pixelX, out int height)
    {
        if ((uint)pixelX >= 16) throw new ArgumentOutOfRangeException(nameof(pixelX));
        // $84:90E6..90EC stores (X & 15) + 1 in the native sample byte.
        // The rightmost pixel therefore reaches16 before the LSR operations.
        pixelX++;
        // The upper material bits carry slippery/conveyor attributes; geometry
        // dispatch uses the low six bits. Opposite slopes round independently.
        height = ((int)material & 0x3F) switch {
            1 => 16 - (pixelX >> 1), 2 => 8 - (pixelX >> 1),
            3 => 8 + (pixelX >> 1), 4 => pixelX >> 1,
            5 => 16 - (pixelX >> 2), 6 => 12 - (pixelX >> 2),
            7 => 8 - (pixelX >> 2), 8 => 4 - (pixelX >> 2),
            9 => 12 + (pixelX >> 2), 10 => 8 + (pixelX >> 2),
            11 => 4 + (pixelX >> 2), 12 => pixelX >> 2,
            _ => -1
        };
        return height >= 0;
    }
}
