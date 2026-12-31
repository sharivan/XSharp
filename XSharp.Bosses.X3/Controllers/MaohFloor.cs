namespace XSharp.Bosses.X3;

/// <summary>$02:EDBC. Read both five-cell runs before committing a crater.
/// An eleventh native write resolves to padding in the zero scene, outside the level.</summary>
public static class MaohFloor
{
    public static void Break(int center, int y, Func<int, int, int> read, Action<int, int, int> write)
    {
        Span<int> cells = stackalloc int[10];
        for (int i = 0; i < 5; i++)
        {
            cells[i] = read(center + 32 - i * 16, y + 20);
            int top = read(center - 32 + i * 16, y + 4);
            cells[i + 5] = top is 291 or 292 ? 0 : top;
        }

        // $02:EE3E preserves gaps already opened by a prior punch.
        static bool Ground(int id) => id is not (0 or 240 or 241);
        if (Ground(cells[2]))
        {
            bool even = cells[2] is 295 or 25 or 176;
            int hole = even ? 240 : 241;
            if (Ground(cells[1])) cells[1] = cells[0] == hole ? 77 : even ? 24 : 176;
            if (Ground(cells[3])) cells[3] = cells[4] == hole ? 77 : even ? 175 : 25;
            cells[2] = hole;
        }
        for (int i = 0; i < 5; i++) write(center + 32 - i * 16, y + 20, cells[i]);
        for (int i = 0; i < 5; i++) write(center - 32 + i * 16, y + 4, cells[i + 5]);
    }
}
