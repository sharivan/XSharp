using System.Runtime.CompilerServices;
using Moq;
using Moq.Protected;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Entities;
using XSharp.Engine.IO;
using XSharp.Engine.Levels;
using XSharp.Engine.World;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    // Load just the requested foreground region in the device-free engine.
    // Resolve source IDs through the same atlas offsets as a normal level.
    private LevelPackage X2EncounterTerrain(string stage, Box bounds, [CallerFilePath] string source = "")
    {
        using var stream = File.OpenRead(NativeStageFiles.Resolve(Path.Combine(Path.GetDirectoryName(source)!,
            "..", "XSharp.LevelSandbox", "Assets", "Levels", "X2", stage + ".xlevel")));
        return EncounterTerrain(LevelPackage.Read(stream), bounds);
    }

    private LevelPackage EncounterTerrain(LevelPackage package, Box bounds)
    {
        Set("customLevel", new JsonLevelLoader(package));
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.CurrentStage))!.SetValue(engine, package.Stage);
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.CurrentLevelPackage))!.SetValue(engine, package);
        var data = package.Entries;
        var rows = data["layouts/layouts.json"][0].GetProperty("scenes");
        var scenes = data["scenes/scenes.json"];
        var blocks = data["blocks/blocks.json"];
        var maps = data["tilemaps/ForegroundTilemap.json"].GetProperty("maps");
        int height = rows.GetArrayLength(), width = rows[0].GetArrayLength();
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.World))!.SetValue(engine, new World(height, width));
        Set("partition", new Partition<Entity>(new Box(0, 0, width * 256, height * 256), height, width));
        Mock.Get(engine).Protected().Setup<Scene>("CreateScene", ItExpr.IsAny<int>())
            .Returns<int>(id => new Mock<Scene>(id).Object);
        var layout = engine.World.ForegroundLayout;
        for (int i = 0; i <= maps.GetArrayLength(); i++) layout.AddMap();
        foreach (var map in maps.EnumerateArray())
            engine.ResolveLevelMap("ForegroundTilemap", map.GetProperty("id").GetInt32()).CollisionData =
                (CollisionData)map.GetProperty("collision").GetByte();
        for (int y = bounds.Top.Floor(); y < bounds.Bottom; y += 16)
        for (int x = bounds.Left.Floor(); x < bounds.Right; x += 16)
        {
            int scene = rows[y / 256][x / 256].GetInt32();
            int block = scenes[scene].GetProperty("blocks")[y / 32 % 8][x / 32 % 8].GetInt32();
            int map = blocks[block].GetProperty("maps")[y / 16 % 2][x / 16 % 2].GetInt32();
            layout.SetMap((x, y), engine.ResolveLevelMap("ForegroundTilemap", map));
        }
        engine.Camera.NoConstraints = true;
        return package;
    }
}
