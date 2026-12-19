using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X1;

/// <summary>X1 $83:C0D7..C386. The six drill cells are already open when the edge pass runs.</summary>
internal static class MoleBorerTerrain
{
    // $86:CE9B, indexed by solid neighbors (left, right, above, below).
    private static ReadOnlySpan<ushort> Edges =>
        [0, 0x344, 0x340, 0, 0x342, 0x343, 0x341, 0, 0x346, 0x347, 0x345, 0, 0, 0, 0, 0];

    internal static int Cut(Vector origin, int pose, Func<Vector, byte> sample,
        Action<Vector> fracture, Action<Vector, int> replace)
    {
        // $86:CE93. Use the centers of the sampled 16-pixel maps for both local writes and chips.
        (int dx, int dy) = pose switch
        {
            0 => (8, -30),
            1 => (8, -46),
            2 => (0, -78),
            3 => (-32, -94),
            _ => throw new ArgumentOutOfRangeException(nameof(pose))
        };
        int firstX = ((origin.X.Floor() + dx) & ~15) + 8;
        int firstY = ((origin.Y.Floor() + dy) & ~15) + 8;
        Vector Cell(int col, int row) => new(firstX + 16 * col, firstY + 16 * row);

        // The source caches each tile on first use. The punch itself marks all six
        // cells as open, including the solid ones, before any replacement lookup.
        var solid = new bool?[48];
        Span<bool> touched = stackalloc bool[48];
        touched.Clear();
        int broken = 0;
        for (int row = 2; row <= 3; row++)
            for (int col = 2; col <= 4; col++)
            {
                int index = 8 * row + col;
                var point = Cell(col, row);
                solid[index] = false;
                if (sample(point) < 0x34)
                    continue;
                touched[index] = touched[index - 1] = touched[index + 1] = true;
                touched[index - 8] = touched[index + 8] = true;
                fracture(point);
                broken++;
            }
        if (broken == 0)
            return 0;

        bool Solid(int col, int row) => solid[8 * row + col] ??= sample(Cell(col, row)) >= 0x34;
        for (int row = 4; row >= 1; row--)
            for (int col = 5; col >= 1; col--)
            {
                if (!touched[8 * row + col] || Solid(col, row))
                    continue;
                int mask = (Solid(col - 1, row) ? 8 : 0) | (Solid(col + 1, row) ? 4 : 0) |
                    (Solid(col, row - 1) ? 2 : 0) | (Solid(col, row + 1) ? 1 : 0);
                replace(Cell(col, row), Edges[mask]);
            }
        return broken;
    }

    // $86:CEBB. One draw precedes the first allocation, even if the pool is full.
    private static ReadOnlySpan<byte> Variants =>
    [
        0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15,
        0, 2, 4, 6, 8, 10, 12, 14, 1, 3, 5, 7, 9, 11, 13, 15,
        0, 4, 8, 12, 1, 5, 6, 9, 2, 6, 10, 14, 3, 7, 11, 15,
        0, 5, 10, 15, 1, 6, 11, 12, 2, 7, 8, 13, 3, 4, 9, 14
    ];

    internal static void Burst(Func<ushort> nextRandom, Func<byte, bool> allocate)
    {
        int start = nextRandom() & 0x3C;
        for (int piece = 3; piece >= 0; piece--)
            if (!allocate((byte) (0x80 | Variants[start + piece])))
                break;
    }
}
