using System.Text.Json.Nodes;

namespace XSharp.LevelEditing;

public static class ProjectTemplate
{
    public static LevelProject Create(string path, string name = "New level", int width = 64, int height = 32, string game = "X1")
    {
        var p = new LevelProject { Name = name, Width = width, Height = height };
        p.Metadata["game"] = game;
        p.Metadata["spawn"] = Position(64, 112);
        p.Metadata["camera"] = Position(0, 0);
        p.Metadata["nativeControllers"] = false;
        p.Layers.Add(new()
        {
            Cells = Enumerable.Repeat(-1, width * height).ToArray()
        });
        p.Layers.Add(new()
        {
            Name = "BackgroundLayout",
            Tilemap = "ForegroundTilemap",
            Cells = Enumerable.Repeat(-1, width * height).ToArray()
        });
        int floor = System.Math.Min(12, height - 1);
        for (int y = floor; y < height; y++)
            for (int x = 0; x < width; x++)
                p.Layers[0].Cells[y * width + x] = 1;
        p.Checkpoints.Add(new JsonObject
        {
            ["id"] = 0,
            ["spawn"] = Position(64, System.Math.Max(0, floor * 16 - 80)),
            ["camera"] = Position(0, 0),
            ["boundingBox"] = new JsonObject { ["origin"] = Position(0, 0), ["mins"] = Position(0, 0), ["maxs"] = Position(width * 16, height * 16) }
        });
        JsonArray Matrix(int size, Func<int, int, int> cell) => new(Enumerable.Range(0, size).Select(y => (JsonNode) new JsonArray(Enumerable.Range(0, size).Select(x => JsonValue.Create(cell(x, y))).ToArray())).ToArray());
        var tiles = new JsonArray();
        for (int t = 0; t < 5; t++)
        {
            int id = t;
            tiles.Add(new JsonObject { ["id"] = t, ["data"] = Matrix(8, (x, y) => id == 0 ? 0 : id == 1 ? (y == 0 || (x + y * 3) % 11 == 0 ? 2 : 1) : id == 2 ? (x is 1 or 6 || y is 1 or 5 ? 3 : 0) : id == 3 ? 4 : 5) });
        }
        var maps = new JsonArray();
        int[] collisions = [0, 0x3B, 0x12, 0x13, 0x0D];
        for (int t = 0; t < 5; t++)
        {
            int id = t;
            var rows = new JsonArray();
            for (int y = 0; y < 2; y++)
                rows.Add(new JsonArray(Enumerable.Range(0, 2).Select(_ => (JsonNode) new JsonObject { ["tile"] = id, ["palette"] = 0, ["flipped"] = false, ["mirrored"] = false, ["upLayer"] = false }).ToArray()));
            maps.Add(new JsonObject { ["id"] = t, ["cells"] = rows, ["collision"] = collisions[t] });
        }
        var resources = new Dictionary<string, JsonNode>
        {
            ["palettes/terrain.json"] = new JsonObject { ["name"] = "TerrainPalette", ["colors"] = new JsonArray(Enumerable.Range(0, 16).Select(i => JsonValue.Create(new[] { "#00000000", "#FF285987", "#FF4F8DBA", "#FF55BBEE", "#FF70A0D0", "#FFA47835" }[System.Math.Min(i, 5)])).ToArray()) },
            ["tilesets/terrain.json"] = new JsonObject { ["name"] = "TerrainTiles", ["palette"] = "TerrainPalette", ["tiles"] = tiles },
            ["tilemaps/terrain.json"] = new JsonObject { ["name"] = "ForegroundTilemap", ["tileset"] = "TerrainTiles", ["maps"] = maps }
        };
        p.Validate();
        string folder = Path.GetFileNameWithoutExtension(path) + ".assets";
        string root = Path.GetDirectoryName(Path.GetFullPath(path))!;
        if (Directory.Exists(Path.Combine(root, folder)) && Directory.EnumerateFileSystemEntries(Path.Combine(root, folder)).Any())
            throw new IOException("The new project's asset directory is not empty.");
        foreach (var entry in resources)
        {
            string relative = folder + "/" + entry.Key;
            string target = Path.Combine(root, relative);
            ProjectStorage.AtomicWrite(target, s => s.Write(ProjectCompiler.Bytes(entry.Value)));
            p.Assets.Add(new()
            {
                Entry = entry.Key,
                File = relative
            });
        }
        ProjectStorage.EnsureTileDefinitions(p, path);
        ProjectStorage.Save(p, path);
        return p;
    }
    public static JsonObject Position(double x, double y)
    {
        return new()
        {
            ["x"] = x,
            ["y"] = y
        };
    }
}
