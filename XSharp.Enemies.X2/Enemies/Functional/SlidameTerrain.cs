using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X2;

/// <summary>Foreground column mutations for the two native X2 stages that
/// contain Slidame. Reuses the placed level's maps and collision properties.</summary>
internal static class SlidameTerrain
{
    private const string SourceRevision = "637079014421563283CDED6AEAA0604597B2E33C";
    // $06:E2B4: vertical anchor distance. $06:E336 and $04:DE24 resolve
    // the stage recipe, which consists of contiguous 16-pixel map rows.
    private static readonly int[] TopOffsets =
        [64, 64, 64, 16, 48, 48, 48, 16, 48, 16, 48, 48, 16, 48, 0, 0, 48, 48, 16, 48, 16, 16, 16];

    private static readonly int[][] Columns =
    [
        [1, 2, 3, 4, 5, 2, 3, 4, 5],
        [5, 2, 3, 4, 5, 2, 3, 4, 5],
        [2, 3, 4, 5, 3, 4, 5, 3, 4],
        [11, 13, 14, 15],
        [11, 13, 14, 15, 13, 13, 14, 15],
        [13, 13, 14, 15, 13, 13, 14, 15],
        [14, 15, 13, 13, 14, 15, 13, 13],
        [11, 13, 14, 15],
        [11, 13, 14, 15, 13, 13, 14, 15],
        [13, 13, 13, 12],
        [13, 13, 14, 15, 14, 15, 13, 12],
        [11, 13, 14, 15, 13, 13, 13, 12],
        [13, 13, 13, 13],
        [11, 13, 14, 15, 14, 15, 13, 12],
        [], [],
        [14, 15, 13, 13, 14, 15, 13, 12],
        [14, 15, 14, 15, 13, 13, 14, 15],
        [14, 15, 13, 13],
        [11, 13, 14, 15, 14, 15, 13, 13],
        [11, 13, 13, 12],
        [11, 13, 13, 13],
        [14, 15, 13, 12]
    ];

    internal static bool UsesOriginalMaps(BaseEngine engine, int installedType)
    {
        var package = engine.CurrentLevelPackage;
        if (package is not { Game: OriginalGame.X2, Stage: 0 or 9 }) return false;
        if ((package.Stage == 0) != (installedType < 3)) return false;
        if (!package.Entries.TryGetValue("tilemaps/ForegroundTilemap.json", out var tilemap)
            || !tilemap.TryGetProperty("maps", out var maps)
            || maps.GetArrayLength() <= (package.Stage == 0 ? 5 : 15)) return false;
        return package.Entries["level.json"].TryGetProperty("sourceSha1", out var revision)
            && revision.ValueKind == System.Text.Json.JsonValueKind.String
            && string.Equals(revision.GetString(), SourceRevision, StringComparison.OrdinalIgnoreCase);
    }

    internal static void PlaceColumn(BaseEngine engine, int type, Vector origin)
    {
        var layout = engine.World.ForegroundLayout;
        var column = Columns[type];
        int x = origin.X.Floor() & ~15;
        int y = (origin.Y.Floor() - TopOffsets[type]) & ~15;
        if (x < 0 || x >= layout.MapColCount * 16) return;
        foreach (int id in column)
        {
            if (y >= 0 && y < layout.MapRowCount * 16)
                layout.SetMapLocal((x, y), engine.ResolveLevelMap("ForegroundTilemap", id));
            y += 16;
        }
    }
}
