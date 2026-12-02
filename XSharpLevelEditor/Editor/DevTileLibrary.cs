using System.Text.Json;
using XSharp.LevelEditing;

namespace XSharp.Editor;

/// <summary>Reproducible adaptation of the pinned MegaManLove prototype sheet; no game assets/ROM are read.</summary>
internal static class DevTileLibrary
{
    internal static void Build(string png, string output)
    {
        using var bitmap = new Bitmap(png);
        if (bitmap.Width != 64 || bitmap.Height != 64)
            throw new InvalidDataException("Expected the upstream 64x64, sixteen-cell prototype sheet.");
        var pixels = new uint[bitmap.Width * bitmap.Height];
        for (int y = 0; y < bitmap.Height; y++)
            for (int x = 0; x < bitmap.Width; x++)
                pixels[y * bitmap.Width + x] = unchecked((uint) bitmap.GetPixel(x, y).ToArgb());
        var imported = IndexedTilesheet.Import(pixels, bitmap.Width, bitmap.Height, "DevTiles");
        var assets = imported.Assets.ToDictionary(a => a.Key, a => a.Value);
        string sourceRoot = Path.GetDirectoryName(Path.GetFullPath(png))!;
        assets["images/MegaManLove-dev-tiles.png"] = File.ReadAllBytes(png);
        assets["licenses/MegaManLove-MIT.txt"] = File.ReadAllBytes(Path.Combine(sourceRoot, "LICENSE"));
        assets["licenses/MegaManLove-CREDITS.md"] = File.ReadAllBytes(Path.Combine(sourceRoot, "CREDITS.md"));
        var preview = new TilemapPreview(assets, imported.Tilemap);
        // Upstream uses separate object colliders. These assignments are XSharp's documented adaptation.
        int[] collisions = [0x3B, 0, 0, 0, 0x12, 1, 2, 0, 0x3B, 4, 3, 0x0E, 0x53, 0, 0x0D, 0];
        for (int i = 0; i < collisions.Length; i++)
            preview.Maps[i]!["collision"] = collisions[i];
        var maps = ProjectStorage.ReadJsonAsset(assets[preview.Entry]);
        maps["maps"] = preview.Maps.DeepClone();
        assets[preview.Entry] = JsonSerializer.SerializeToUtf8Bytes(maps, LevelProject.JsonOptions);
        var definitions = new TileDefinitions
        {
            Name = "Dev tiles - MegaManLove",
            Tilemap = imported.Tilemap,
            SourceImage = "images/MegaManLove-dev-tiles.png",
            Notices = ["licenses/MegaManLove-MIT.txt", "licenses/MegaManLove-CREDITS.md"],
            Names = new[] { "Solid block A", "45-degree rising visual guide", "45-degree falling visual guide", "Transparent cell A", "Ladder", "Rising slope - lower half", "Rising slope - upper half", "Transparent cell B",
                "Solid block B", "Falling slope - upper half", "Falling slope - lower half", "Water surface", "One-way platform", "Cross marker", "Water fill", "Debug fill" }.Select((name, id) => (name, id)).ToDictionary(p => p.id, p => p.name),
            Categories = [new() { Name = "Development/Solids", Tiles = [0, 8] }, new() { Name = "Development/Slopes/Native 1 to 2", Tiles = [5, 6, 9, 10] },
                new() { Name = "Development/Slopes/45-degree visual guides", Tiles = [1, 2] }, new() { Name = "Development/Platforms", Tiles = [12] },
                new() { Name = "Development/Ladders", Tiles = [4] }, new() { Name = "Development/Water", Tiles = [11, 14] }, new() { Name = "Development/Markers", Tiles = [3, 7, 13, 15] }]
        };
        string folder = Path.GetFileNameWithoutExtension(output) + ".assets", root = Path.GetDirectoryName(Path.GetFullPath(output))!;
        foreach (var asset in assets)
        {
            string relative = folder + "/" + asset.Key, path = Path.Combine(root, relative);
            Directory.CreateDirectory(Path.GetDirectoryName(path)!);
            File.WriteAllBytes(path, asset.Value);
            definitions.Resources.Add(new()
            {
                Entry = asset.Key,
                File = relative
            });
        }
        Directory.CreateDirectory(root);
        File.WriteAllBytes(output, definitions.Bytes());
    }
}
