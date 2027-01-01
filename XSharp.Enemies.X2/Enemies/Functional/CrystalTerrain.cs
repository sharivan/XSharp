using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.World;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X2;

/// <summary>The stage 06 programs at $04:E5B2..E868 use the loaded
/// foreground atlas. Each write is local to one world cell.</summary>
internal static class CrystalTerrain
{
    private static readonly int[][] Open =
        [[55, 58, 18, 18, 18, 65], [56, 59, 61, 63, 18, 66], [57, 60, 62, 64, 65], [18, 18, 18, 18, 66]];
    private static readonly int[][] Closed =
        [[20, 24, 28, 24, 28, 34], [21, 25, 25, 25, 31, 35], [22, 26, 29, 26, 32], [23, 27, 30, 27, 33]];
    private static readonly int[][] ClosedRight =
        [[36, 40, 43, 40, 51], [37, 41, 44, 41, 52], [38, 25, 25, 25, 48, 53], [39, 42, 45, 42, 45, 54]];

    // $03:CD05 uses the current integer coordinates. Selector 2 clears
    // the footprint both on loss of support and on permanent destruction.
    internal static void Ice(BaseEngine engine, Vector anchor, byte stage)
    {
        int first = 8 + 4 * stage;
        for (int row = 0; row < 4; row++)
        {
            int left = first + (stage == 2 ? 0 : 2 * (row & 1));
            Strip(engine, anchor + (-8, -24 + row * 16), (16, 0),
                [left, stage == 2 ? 16 : left + 1], false);
        }
    }

    internal static void RemoveBlock(BaseEngine engine, Vector anchor, bool facingRight) =>
        Columns(engine, anchor - (32, 32), facingRight ? ClosedRight : Open, facingRight);

    internal static void InstallBlock(BaseEngine engine, Vector anchor, bool facingRight) =>
        Columns(engine, anchor - (32, 48), facingRight ? ClosedRight : Closed, false);

    private static void Columns(BaseEngine engine, Vector topLeft, int[][] columns, bool clear)
    {
        for (int col = 0; col < columns.Length; col++)
            Strip(engine, topLeft + (16 * col, 0), (0, 16), columns[col], clear);
    }

    internal static void BreakSection(BaseEngine engine, int section)
    {
        void Row(int x, int y, params int[] ids) => Strip(engine, (x, y), (16, 0), ids, false);
        switch (section)
        {
            case 0:
                Strip(engine, (1568, 1280), (0, 16), [16, 16, 16], false);
                break;
            case 1:
                Row(4544, 960, 18, 18, 18, 18);
                Row(4544, 976, 18, 18, 65, 66);
                Row(4544, 992, 65, 66);
                break;
            case 2:
                Row(4480, 928, 0);
                Row(4448, 944, 0, 0, 0);
                Row(4448, 960, 0, 0, 0);
                break;
            case 3:
                Row(4384, 1040, 0, 0, 0, 0);
                Row(4384, 1056, 0, 0, 75, 76);
                Row(4384, 1072, 75, 76);
                break;
        }
    }

    // $04:E7C3 and $04:E82E address seven rows of four foreground
    // maps at the crystal base. The controller rounds before adding offsets.
    private static readonly int[][] CrackedQuartz =
    [
        [0, 0, 98, 99], [0, 100, 122, 123], [103, 124, 125, 126], [107, 108, 127, 110],
        [128, 112, 113, 129], [130, 131, 132, 118], [119, 133, 134, 0]
    ];

    internal static void Quartz(BaseEngine engine, Vector anchor, bool clear)
    {
        Vector top = ((anchor.X.Floor() & ~15) - 32, (anchor.Y.Floor() & ~15) - 48);
        for (int row = 0; row < CrackedQuartz.Length; row++)
            Strip(engine, top + (0, row * 16), (16, 0), CrackedQuartz[row], clear);
    }

    // $04:E620, stage six, selector three. The replacement uses a zero anchor.
    internal static void ClearBridge(BaseEngine engine) =>
        Strip(engine, (1408, 1200), (16, 0), [0, 0, 0, 0, 0, 0, 0, 0], true);

    private static void Strip(BaseEngine engine, Vector point, Vector step, int[] ids, bool clear)
    {
        if (engine.CurrentGame != OriginalGame.X2 || engine.CurrentStage != 6 ||
            engine.World?.ForegroundLayout is not { } layout) return;
        var maps = new Map[ids.Length];
        try
        {
            // Custom levels may use a different atlas or omit the source recipes.
            if (engine.ResolveLevelMap("ForegroundTilemap", 0)?.CollisionData != CollisionData.NONE ||
                engine.ResolveLevelMap("ForegroundTilemap", 20)?.CollisionData != CollisionData.SOLID) return;
            for (int i = 0; i < ids.Length; i++)
            {
                maps[i] = engine.ResolveLevelMap("ForegroundTilemap", clear ? 0 : ids[i]);
                if (maps[i] == null) return;
            }
        }
        catch (ArgumentOutOfRangeException)
        {
            return;
        }
        // $08:CC28 selects the cell containing the source pixel. The
        // engine's world starts one pixel above the native map grid.
        point += Consts.WORLD_OFFSET;
        foreach (var map in maps)
        {
            if (layout.BoundingBox.Contains(point)) layout.SetMapLocal(point, map);
            point += step;
        }
    }
}
