using XSharp.Engine;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Objects.X1;

/// <summary>Stage-01 map programs selected by $82:D6A1, D6E6 and D757.
/// All substitutions refer to the package's existing map indices. Updates
/// are local to the affected cells, including the background page.</summary>
internal static class X1ShipTerrain
{
    private static readonly Vector Page = new(2816, 16);

    internal static void OpenRow(BaseEngine engine, int selector)
    {
        // $14..17 replace fourteen consecutive maps by open water.
        var water = engine.ResolveLevelMap("ForegroundTilemap", 330);
        var origin = new Vector(5376, 704 + 16 * (selector - 0x14));
        for (int col = 0; col < 14; col++)
            engine.World.ForegroundLayout.SetMapLocal(origin + (col * 16, 0) + Consts.WORLD_OFFSET, water);
    }

    internal static void DamageDeck(BaseEngine engine)
    {
        // Selector six changes only the top three rows of the BG page.
        var layout = engine.World.BackgroundLayout;
        for (int row = 0; row < 3; row++)
            for (int col = row == 2 ? 0 : 6; col < (row == 0 ? 9 : row == 1 ? 13 : 15); col++)
            {
                var point = Page + (col * 16, row * 16) + Consts.WORLD_OFFSET;
                int map = row == 0 ? 1 : WreckMap(row - 1, col);
                layout.SetMapLocal(point, engine.ResolveLevelMap("BackgroundTilemap", map, true));
            }
    }

    // Program one transfers the damaged deck and the accessible wreck to
    // the foreground. Program two clears the old background silhouette.
    internal static void Settle(BaseEngine engine, Vector hull)
    {
        var target = hull + (-104, 8) + Consts.WORLD_OFFSET;
        for (int row = 0; row < 4; row++)
            for (int col = row == 0 ? 6 : row == 3 ? 2 : 1; col < (row == 0 ? 13 : 15); col++)
                engine.World.ForegroundLayout.SetMapLocal(target + (col * 16, row * 16),
                    engine.ResolveLevelMap("ForegroundTilemap", WreckMap(row, col)));

        var clear = engine.ResolveLevelMap("BackgroundTilemap", 1, true);
        ReadOnlySpan<int> left = [6, 6, 0, 0, 2, 3];
        ReadOnlySpan<int> widths = [3, 7, 15, 15, 13, 6];
        for (int row = 0; row < widths.Length; row++)
            for (int col = left[row]; col < left[row] + widths[row]; col++)
                engine.World.BackgroundLayout.SetMapLocal(Page + (col * 16, row * 16) + Consts.WORLD_OFFSET, clear);
    }

    private static int WreckMap(int row, int col) => row switch
    {
        0 => col switch { 6 => 569, 7 => 570, 8 => 516, 9 => 571, _ => 572 },
        // Both deck programs repeat 531 three times. Continuing the
        // sequence at the stern would put a spike in the exit below the wall.
        1 => col switch { 3 => 573, 4 => 574, 6 => 575, 10 or 11 => 531, >= 12 => 520 + col, _ => 522 + col },
        2 => col switch { 2 => 576, 3 => 577, 10 => 578, 11 => 579, _ => 535 + col },
        _ => col == 14 ? 512 : 578 + col
    };
}
