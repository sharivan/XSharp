using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Text.Json.Nodes;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Items;
using XSharp.Engine.IO;
using XSharp.Engine.Players;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private int StagePlayerLayer(LevelPackage level)
    {
        var loader = new JsonLevelLoader(level);
        Set("customLevel", loader);
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.CurrentLevelPackage))!.SetValue(engine, level);
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.CurrentStage))!.SetValue(engine, level.Stage);
        engine.PlayerProfile = PlayerProfile.X2;
        return Target().Layer;
    }

    private static int StagePriority(int stage, [CallerFilePath] string source = "")
    {
        string path = Path.Combine(Path.GetDirectoryName(source)!, "..", "docs", "parity", "x2-strike-chain", "source.json");
        using var data = JsonDocument.Parse(File.ReadAllBytes(path));
        var span = data.RootElement.GetProperty("source").EnumerateArray().Single(row =>
            row.GetProperty("address").GetString() == "06AF22");
        byte[] flags = Convert.FromHexString(span.GetProperty("bytes").GetString()!);
        return (flags[0xAF78 - 0xAF22 + stage] >> 4) & 3;
    }

    [Fact]
    public void X2StagePriorityPlacesXAboveTheHighForegroundWithoutRemovingSpotlightCover()
    {
        var level = PalettePackage("X2", 5);
        // A full centre cell in the first covered section. Material $0F
        // excludes a player point from the manual spotlight check.
        var entries = level.Entries;
        const int x = 896, y = 384;
        var scene = entries["layouts/layouts.json"][0].GetProperty("scenes")[y / 256][x / 256].GetInt32();
        var block = entries["scenes/scenes.json"][scene].GetProperty("blocks")[y / 32 % 8][x / 32 % 8].GetInt32();
        int map = entries["blocks/blocks.json"][block].GetProperty("maps")[y / 16 % 2][x / 16 % 2].GetInt32();
        var geometry = entries["tilemaps/ForegroundTilemap.json"].GetProperty("maps")[map];
        Assert.Equal(0x0F, geometry.GetProperty("collision").GetInt32());
        foreach (var row in geometry.GetProperty("cells").EnumerateArray())
            foreach (var tile in row.EnumerateArray()) Assert.True(tile.GetProperty("upLayer").GetBoolean());

        Assert.Equal(3, StagePriority(5));
        Assert.Equal(1, StagePlayerLayer(level));
    }

    [Theory]
    [InlineData(0, true, true, 0)]
    [InlineData(1, true, true, 0)]
    [InlineData(2, true, true, 0)]
    [InlineData(3, true, true, 0)]
    [InlineData(4, true, true, 0)]
    [InlineData(5, true, true, 1)]
    [InlineData(6, true, true, 0)]
    [InlineData(7, true, true, 0)]
    [InlineData(8, true, true, 0)]
    [InlineData(9, true, true, 0)]
    [InlineData(5, false, true, 0)]
    [InlineData(5, true, false, 0)]
    public void X2StagePriorityUsesTheStageAttributeForXAndExtraLives(int stage, bool native, bool pinned, int layer)
    {
        var entries = LevelPackageTests.Fixture();
        var level = entries["level.json"];
        level["game"] = "X2";
        level["id"] = $"X2/{stage:00}";
        level["stageId"] = stage;
        level["nativeControllers"] = native;
        if (pinned) level["sourceSha1"] = "637079014421563283CDED6AEAA0604597B2E33C";
        entries["events/native.json"] = new JsonArray();
        using var stream = LevelPackageTests.Archive(entries);
        PrepareEventSpawning();
        engine.UseOriginalObjectSlots = true;
        if (native && pinned) Assert.Equal(2 + layer, StagePriority(stage));
        int playerLayer = StagePlayerLayer(LevelPackage.Read(stream));
        PrepareFacingSprite<LifeUp>("X Weapons", "LifeUp", 8);
        var life = engine.AddLifeUp((128, 176));
        Assert.Single(engine.Entities.OfType<CameraEventSpawner>()).OnCameraUpdated();
        engine.CompleteGameplaySpawns();
        Assert.Equal((layer, layer), (playerLayer, life.Layer));
        Assert.Contains(life, engine.GetSprites(layer));
    }
}
