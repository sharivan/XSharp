using System.Text.Json.Nodes;

namespace XSharp.LevelEditing;

public static class ProjectExamples
{
    /// <summary>Creates a full editable Penguin stage and a smaller authored map sharing the extracted resources.</summary>
    public static (string Full, string Practice) CreatePenguin(string packagePath, string directory)
    {
        Directory.CreateDirectory(directory);
        directory = Path.GetFullPath(directory);
        string fullPath = Path.Combine(directory, "ChillPenguin.xproject"), practicePath = Path.Combine(directory, "SnowTraining.xproject");
        if (File.Exists(fullPath) || File.Exists(practicePath))
            throw new IOException("The example projects already exist.");
        var full = ProjectStorage.Import(packagePath, fullPath);
        full.Name = "Chill Penguin - complete imported stage";
        ProjectStorage.Save(full, fullPath);
        CreatePenguinPractice(fullPath, practicePath);
        return (fullPath, practicePath);
    }
    public static string CreatePenguinPractice(string fullPath, string practicePath)
    {
        if (File.Exists(practicePath))
            throw new IOException("The practice project already exists.");
        var full = ProjectStorage.Load(fullPath);
        var practice = LevelProject.Clone(full);
        practice.Name = "Snow Training - Chill Penguin tiles";
        practice.Width = 64;
        practice.Height = 16;
        practice.Entities.Clear();
        practice.Terrains.Clear();
        string destinationRoot = Path.GetDirectoryName(Path.GetFullPath(practicePath))!;
        foreach (var asset in practice.Assets)
            asset.File = Path.GetRelativePath(destinationRoot, ProjectStorage.AssetPath(fullPath, asset)).Replace('\\', '/');
        int sourceY = full.Metadata["camera"]?["y"] is { } cy ? (int) double.Parse(cy.ToString(), System.Globalization.CultureInfo.InvariantCulture) / 16 : 64;
        for (int n = 0; n < practice.Layers.Count; n++)
        {
            var source = full.Layers[n];
            int sw = source.Width == 0 ? full.Width : source.Width, sh = source.Height == 0 ? full.Height : source.Height;
            var layer = practice.Layers[n];
            layer.Width = 64;
            layer.Height = 16;
            layer.TerrainCells.Clear();
            layer.Cells = Enumerable.Repeat(-1, 64 * 16).ToArray();
            for (int y = 0; y < 16; y++)
                for (int x = 0; x < 64; x++)
                    if (x < sw && y + sourceY < sh)
                        layer.Cells[y * 64 + x] = source.Cells[(y + sourceY) * sw + x];
        }
        practice.Metadata["spawn"] = ProjectTemplate.Position(128, 0);
        practice.Metadata["camera"] = ProjectTemplate.Position(0, 0);
        practice.Metadata["nativeControllers"] = false;
        practice.Checkpoints = [new JsonObject { ["id"] = 0, ["spawn"] = ProjectTemplate.Position(128, 0), ["camera"] = ProjectTemplate.Position(0, 0),
            ["boundingBox"] = new JsonObject { ["origin"] = ProjectTemplate.Position(0, 0), ["mins"] = ProjectTemplate.Position(0, 0), ["maxs"] = ProjectTemplate.Position(1024, 256) } }];
        var assets = ProjectStorage.ReadAssets(full, fullPath);
        var foreground = practice.Layers.Single(l => l.Name == "ForegroundLayout");
        var tilemap = assets.Where(p => p.Key.StartsWith("tilemaps/")).Select(p => ProjectStorage.ReadJsonAsset(p.Value)).Single(m => m["name"]!.GetValue<string>() == foreground.Tilemap);
        var maps = tilemap["maps"]!.AsArray();
        bool Solid(int tile) => tile >= 0 && tile < maps.Count && maps[tile]!["collision"]!.GetValue<int>() == 0x3B;
        var terrain = new TerrainSet { Name = "Snow terrain (native neighbor patterns)", Tilemap = foreground.Tilemap };
        var candidates = new Dictionary<int, List<int>>();
        bool At(int x, int y) => x >= 0 && y >= 0 && x < 64 && y < 16 && Solid(foreground.Cells[y * 64 + x]);
        for (int y = 0; y < 16; y++)
            for (int x = 0; x < 64; x++)
                if (At(x, y))
                {
                    int mask = (At(x, y - 1) ? 1 : 0) | (At(x + 1, y) ? 2 : 0) | (At(x, y + 1) ? 4 : 0) | (At(x - 1, y) ? 8 : 0);
                    if (!candidates.TryGetValue(mask, out var list))
                        candidates[mask] = list = [];
                    list.Add(foreground.Cells[y * 64 + x]);
                }
        foreach (var pair in candidates)
            terrain.Tiles[pair.Key] = pair.Value.GroupBy(t => t).OrderByDescending(g => g.Count()).ThenBy(g => g.Key).First().Key;
        if (terrain.Tiles.Count != 0)
        {
            if (!terrain.Tiles.ContainsKey(15))
                terrain.Tiles[15] = terrain.Tiles.Values.First();
            practice.Terrains.Add(terrain);
            for (int i = 0; i < foreground.Cells.Length; i++)
                if (Solid(foreground.Cells[i]))
                    foreground.TerrainCells[i] = terrain.Id;
        }
        AddTrainingLogic(practice);
        ProjectStorage.Save(practice, practicePath);
        return practicePath;
    }
    /// <summary>A visible authoring example: timer -> console, then disable the timer through its own input.</summary>
    public static void AddTrainingLogic(LevelProject practice)
    {
        Guid timerId = Guid.Parse("fe98d171-2a57-42e9-bceb-c536f765725d"), logId = Guid.Parse("f692e12c-9031-4579-8d60-6db2fb72476c");
        practice.Entities.Add(new ProjectEntity
        {
            Id = timerId,
            ClassName = "logic_timer",
            X = 160,
            Y = 80,
            Properties = new JsonObject { ["targetname"] = "training_timer", ["Interval"] = 180 },
            Outputs =
            [
                new() { Id = Guid.Parse("b31103c5-3992-4e1d-88c5-4b676433ec06"), Output = "OnTimer", Target = logId.ToString(), Input = "Print", Once = true },
                new() { Id = Guid.Parse("ef389bb9-11b9-4c30-9111-fc102234f532"), Output = "OnTimer", Target = "!self", Input = "Disable", Once = true }
            ]
        });
        practice.Entities.Add(new ProjectEntity
        {
            Id = logId,
            ClassName = "point_console",
            X = 208,
            Y = 80,
            Properties = new JsonObject { ["targetname"] = "training_log", ["message"] = "Snow Training: authored entity outputs are running.", ["severity"] = "Information" }
        });
    }
}
