namespace XSharp.Gameplay.X2;

/// <summary>Component counts for the fully visible entrance sheets.
/// The group table at $0D:8000 points to three-byte entries.
/// Only the count of each frame is needed when the entire sheet fits
/// the Cx4 vertical window. No drawing or pixel data is retained.</summary>
internal static class X2EntrySpriteCounts
{
    // The hanging body can extend below the viewport while landing.
    // Vertical displacements are sorted because this path counts stores.
    internal static ReadOnlySpan<sbyte> Reploid(int frame) => frame switch
    {
        0 => [-17, -16, -8, -8, -8, 0, 0],
        1 or 2 => [-18, -14, -8, -6, -6, 1, 1, 2, 2, 9, 9, 10, 10, 17, 17],
        3 => [-18, -8, -6, -6, 1, 1, 2, 2, 9, 9, 10, 10, 17, 17],
        4 => [-9, -8, 0, 0, 8, 8],
        5 => [-17, -14, -14, -6, -6, 2, 2, 2, 10, 10, 10, 18],
        6 => [-18],
        18 => [-6, 2, 10],
        19 or 20 => [1, 9, 17],
        22 or 24 or 25 or 26 => [-4],
        23 => [-3],
        27 => [-5],
        _ => throw new NotSupportedException("Unknown X2 Reploid frame.")
    };

    internal static ReadOnlySpan<sbyte> DiskBoy(int frame) => frame switch
    {
        4 => [-24, -18, -16, -14, -12, -11, -11, -10, -10, -9, -8, -8, -7, -7, -4, -3, -2, -2, -2, 0, 4, 5, 7],
        12 or 13 => [-19, -14, -14, -11, -9, -8, -6, -6, -5, -4, -2, -2, 2, 2, 3, 3, 3],
        14 => [-20, -9, -9, -7, -7, -4, -4, -3, -3, -3, -3, 0, 2, 2, 2, 2, 4, 10, 10],
        21 => [-15, 1],
        _ => throw new NotSupportedException("Unknown X2 Disk Boy frame.")
    };

    internal static ReadOnlySpan<sbyte> Crystal(int frame) => frame switch
    {
        6 => [-8, 0],
        7 => [-16, -8, -8, -4, -4, 0, 0, 8],
        8 => [-16, -16, -16, -8, -8, 0, 0, 0, 8, 8],
        9 => [-24, -24, -8, -8, -8, -8, -8, 0, 0, 0, 0, 0, 8, 8],
        10 => [-20, -20, -17, -14, -9, -9, -7, -2, 1, 1, 4, 4],
        11 => [-20, -20, -17, -14, -10, -9, -9, -7, -6, -2, 1, 1, 1, 4, 4],
        12 => [-20, -20, -9, -9, -9, -6, -2, -1, 1, 1, 2, 4, 4, 6, 9],
        13 => [-20, -20, -9, -9, -6, -1, 1, 1, 4, 4, 6, 9],
        _ => throw new NotSupportedException("Unknown X2 Crystal Hunter pose.")
    };

    internal static ReadOnlySpan<sbyte> Scrap(int frame) => frame switch
    {
        1 => [-16, -15, -9, -9, -4, -4, 3],
        2 => [-4],
        _ => throw new NotSupportedException("Unknown X2 magnetic debris.")
    };

    internal static ReadOnlySpan<sbyte> Burner(int frame) => frame switch
    {
        0 => [-15, -15, -15, -7, 1, 1, 1, 1, 9],
        1 => [-15, -15, -15, -7, -7, -7, -7, 1, 1, 1, 1, 9, 17, 17, 17, 17],
        2 => [-64],
        _ => throw new NotSupportedException("Unknown X2 Speed Burner frame.")
    };

    internal static int Visible(byte group, int frame, int origin)
    {
        // The jump and landing sequences each fit a tighter vertical
        // envelope across both player sheets and all three armor layers.
        bool visible = frame is >= 0x17 and <= 0x1D && origin is >= 12 and <= 203 ||
            frame is >= 0x3D and <= 0x42 && origin is >= 11 and <= 214;
        ReadOnlySpan<byte> counts = group switch
        {
            0x00 when visible || origin is >= 21 and <= 201 =>
            [
                 8,  9,  9,  5,  5,  6,  9,  7,  5,  9, 10,  9, 10,  5,  7,  8,
                 6,  8,  7, 10,  7,  6,  8,  7,  8, 10,  8, 10, 11,  8,  9,  9,
                 7,  9, 11,  9, 12, 12,  8, 11, 12,  8, 10,  8, 11, 11,  8, 13,
                 8,  7,  7,  9,  9,  6,  8, 12,  8,  9, 10,  8,  6,  7,  7, 14,
                14, 21, 27,  8,  4,  5,  5,  4,  8,  5,  4,  1,  1,  6,  6, 12,
                 9,  9,  6,  6,  7,  8,  6,  7,  6,  9,  8,  4,  6,  8,  8,  6,
                 7, 10,  8,  8,  7,  4, 10, 13,  7,  4,  4,  3,  4,  1,  1,  1
            ],
            8 when origin is >= 17 and <= 227 =>
            [
                 1,  1,  1,  1,  1,  4,  4,  5,  4,  4,  4,  6,  1,  2
            ],
            0x0D when origin is >= 13 and <= 205 =>
            [
                 7, 15, 15, 14,  6, 12,  1,  2,  4,  1,  2,  2,  4,  4,  4,  4,
                 4,  3,  3,  3,  3,  1,  1,  1,  1,  1,  1,  1, 13
            ],
            0x11 when origin is >= -7 and <= 223 => [4, 4, 4, 1, 1, 1, 1],
            0x17 when origin is >= 13 and <= 203 =>
            [
                 4,  4,  4,  1,  1,  1,  1,  1,  4,  4,  6,  6,  6,  2,  2,  4,
                 6,  6,  7,  6,  2,  5, 11, 11, 11, 11, 11,  1,  1,  1,  1,  2
            ],
            0x18 when visible || origin is >= 29 and <= 201 =>
            [
                 9, 10, 10,  6,  5,  6,  9,  7,  6,  9,  8, 10, 10,  6,  7,  9,
                 6,  8,  8, 10,  8,  6,  8,  8,  6,  7,  8,  8,  9,  9,  9,  9,
                 8, 10,  8,  9, 10, 10,  9,  9, 10,  9, 11,  9, 10,  9,  9, 11,
                 9,  8,  8, 10,  9,  6,  8, 12,  9,  9, 13,  9,  6,  7,  8,  8,
                 8,  8,  8,  8,  5,  7,  7,  5,  6,  5,  4,  1,  1,  7,  7, 12,
                10, 10,  6,  6,  8,  9,  6,  8,  7, 10,  9,  5,  7,  9,  9,  6,
                 7, 10,  9, 10,  8,  5, 11, 11,  8,  5,  5,  4,  4, 13, 17, 15
            ],
            0x54 when origin is >= 1 and <= 215 =>
            [
                 1,  1,  4,  4,  4,  4,  4, 12,  4,  4,  4,  4,  4
            ],
            0x5D when visible || origin is >= 18 and <= 215 =>
            [
                 2,  2,  2,  2,  2,  2,  3,  2,  2,  2,  2,  3,  2,  4,  5,  4,
                 3,  4,  5,  4,  4,  4,  4,  4,  2,  3,  3,  3,  2,  3,  2,  2,
                 6,  4,  5,  4,  4,  4,  4,  4,  3,  3,  3,  3,  5,  5,  5,  4,
                 5,  4,  4,  2,  2,  6,  3,  3,  2,  5,  5,  5,  6,  7,  2,  2,
                 2,  2,  2,  1,  4,  2,  2,  4,  1,  1,  5,  1,  1,  4,  3,  1,
                 3,  2,  1,  1,  1,  1,  1,  1,  1,  1,  1,  1,  1,  1,  1,  1,
                 1,  1,  1,  2,  2,  2,  4,  1,  1,  1,  2,  2,  2,  1,  1,  1
            ],
            0x5E when visible || origin is >= 17 and <= 215 =>
            [
                 3,  3,  3,  2,  3,  3,  3,  3,  3,  3,  4,  3,  3,  3,  4,  1,
                 3,  3,  4,  4,  3,  4,  3,  2,  4,  1,  3,  4,  3,  3,  3,  3,
                 2,  4,  1,  3,  4,  3,  3,  3,  2,  3,  3,  3,  3,  2,  3,  3,
                 3,  3,  3,  4,  4,  6,  3,  3,  4,  3,  3,  4,  6,  7,  3,  3,
                 3,  3,  3,  3,  2,  4,  4,  2,  3,  3,  3,  1,  1,  1,  1,  1,
                 5,  3,  2,  2,  1,  3,  3,  1,  1,  3,  1,  1,  3,  1,  3,  1,
                 1,  3,  3,  1,  1,  1,  1,  1,  3,  4,  3,  1,  2,  1,  1,  1
            ],
            0x5F when visible || origin is >= 49 and <= 200 =>
            [
                 6,  6,  6,  1,  2,  6,  6,  6,  1,  1,  6,  6,  7,  1,  4,  6,
                 6,  6,  1,  1,  6,  6,  6,  4,  2,  5,  2,  4,  6,  6,  6,  6,
                 4,  2,  5,  2,  4,  6,  6,  4,  2,  3,  2,  2,  4,  2,  3,  2,
                 2,  6,  6,  3,  3,  6,  2,  2,  6,  2,  2,  6,  6,  7,  6,  6,
                 6,  6,  6,  1,  4,  4,  4,  4,  4,  3,  4,  1,  1,  2,  5,  1,
                 6,  5,  6,  6,  6,  6,  6,  6,  6,  6,  6,  2,  4,  2,  5,  2,
                 2,  4,  2,  6,  4,  2,  6,  1,  3,  3,  3,  1,  1,  1,  1,  1
            ],
            0x60 when origin is >= 3 and <= 210 =>
            [
                 3,  3,  3,  4,  2,  4,  7,  7,  7,  7,  7,  4,  4
            ],
            0x7D when origin is >= 24 and <= 213 =>
            [
                20, 17, 20, 21, 23, 23, 24, 20, 16, 22, 21, 18, 17, 17, 19, 21,
                 2,  1,  4,  4,  1,  2,  4,  4,  4,  1,  1,  1,  1,  3
            ],
            0x9E when origin is >= 1 and <= 215 =>
            [
                 6,  6, 10,  6,  8,  6,  6,  4,  4,  4,  4,  4
            ],
            _ => []
        };
        if ((uint)frame >= counts.Length)
            throw new NotSupportedException("An X2 entry component list needs its own clipping path.");
        return counts[frame];
    }
}
