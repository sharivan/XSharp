using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X2;

/// <summary>Foreground column mutations for the two native X2 stages that
/// contain Slidame. Reuses the placed level's maps and collision properties.</summary>
internal static class SlidameTerrain
{
    private const string SourceRevision = "637079014421563283CDED6AEAA0604597B2E33C";
    private sealed record ExitProgram(int Stage, MapWrite[][] Groups);
    private readonly record struct MapWrite(int X, int Y, int Map);
    private static readonly Lazy<ExitProgram[]> ExitPrograms = new(() =>
    {
        using var stream = typeof(Slidame).Assembly.GetManifestResourceStream("XSharp.Enemies.X2.Assets.Enemies.Slidame.exit.json")
            ?? throw new InvalidOperationException("Missing Slidame exit terrain data.");
        return JsonSerializer.Deserialize<ExitProgram[]>(stream)
            ?? throw new InvalidDataException("Invalid Slidame exit terrain data.");
    });

    private static readonly Vector[] NativePlacements = [(6528, 688), (1408, 3744), (896, 2928), (640, 1904), (1920, 816)];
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
        return HasNativeMapAtlas(engine, installedType < 3 ? 0 : 9, installedType < 3 ? 5 : 15);
    }

    internal static void PrecacheExit()
    {
        _ = ExitPrograms.Value;
    }

    internal static bool UsesNativeExit(BaseEngine engine, int variant, Vector placement)
    {
        return variant < NativePlacements.Length && placement == NativePlacements[variant]
                && HasNativeMapAtlas(engine, ExitPrograms.Value[variant].Stage, variant == 0 ? 21 : 137);
    }

    // $01:B051 performs one group per update, even if the affected cells are offscreen.
    internal static bool RestoreNextGroup(BaseEngine engine, int variant, int index)
    {
        var groups = ExitPrograms.Value[variant].Groups;
        if (index >= groups.Length)
            return false;

        var layout = engine.World.ForegroundLayout;
        foreach (var write in groups[index])
            if (write.X < layout.MapColCount * 16 && write.Y < layout.MapRowCount * 16)
                layout.SetMapLocal((write.X, write.Y), engine.ResolveLevelMap("ForegroundTilemap", write.Map));
        return true;
    }

    private static bool HasNativeMapAtlas(BaseEngine engine, int stage, int highestMap)
    {
        var package = engine.CurrentLevelPackage;
        if (package is not { Game: OriginalGame.X2 } || package.Stage != stage)
            return false;
        if (!package.Entries.TryGetValue("tilemaps/ForegroundTilemap.json", out var tilemap)
            || !tilemap.TryGetProperty("maps", out var maps)
            || maps.GetArrayLength() <= highestMap)
            return false;
        return package.Entries["level.json"].TryGetProperty("sourceSha1", out var revision)
            && revision.ValueKind == System.Text.Json.JsonValueKind.String
            && string.Equals(revision.GetString(), SourceRevision, StringComparison.OrdinalIgnoreCase);
    }

    internal static void PlaceColumn(BaseEngine engine, int type, Vector origin, bool repeated)
    {
        var layout = engine.World.ForegroundLayout;
        var column = Columns[type];
        int x = origin.X.Floor() & ~15;
        int y = (origin.Y.Floor() - TopOffsets[type]) & ~15;
        if (x < 0 || x >= layout.MapColCount * 16)
            return;
        foreach (int id in column)
        {
            if (y >= 0 && y < layout.MapRowCount * 16)
            {
                var map = engine.ResolveLevelMap("ForegroundTilemap", id);
                // The first write claims the cell even if its template already
                // matches. Half-pixel motion can request it twice in succession.
                if (!repeated || !ReferenceEquals(layout.GetMapFrom((x, y)), map))
                    layout.SetMapLocal((x, y), map);
            }
            y += 16;
        }
    }
}
