using System.Security.Cryptography;
using System.Text.Json.Nodes;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Triggers;
using XSharp.Engine.IO;
using XSharp.Graphics;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private JsonLevelLoader PrepareSkyMarkers(bool limited, bool native = true, bool pinned = true, int stage = 4)
    {
        PrepareEventSpawning();
        var fixture = LevelPackageTests.Fixture();
        var level = fixture["level.json"];
        level["game"] = "X2";
        level["id"] = $"X2/{stage:00}";
        level["stageId"] = stage;
        level["nativeControllers"] = native;
        if (pinned) level["sourceSha1"] = "637079014421563283CDED6AEAA0604597B2E33C";
        static JsonNode Marker(int index, int x, int y, int subtype) => new JsonObject
        {
            ["index"] = index, ["type"] = 1, ["id"] = 0x3E, ["subtype"] = subtype,
            ["match"] = 0, ["x"] = x, ["y"] = y
        };
        fixture["events/native.json"] = new JsonArray(Marker(0, 64, 384, 0), Marker(1, 224, 412, 0),
            Marker(2, 128, 393, 1));
        using var stream = LevelPackageTests.Archive(fixture);
        var root = LevelPackage.Read(stream);
        var loader = new JsonLevelLoader(root);
        Set("customLevel", loader);
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.CurrentStage))!.SetValue(engine, root.Stage);
        engine.UseOriginalObjectSlots = limited;
        loader.ApplyEntities(engine);
        return loader;
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void X2StagSceneryDrawsTheTwoDirectTransfersFromOneRepeatedPage(bool mounted)
    {
        using var graphics = new StageGraphics(engine);
        engine.Content.RegisterModule(new XSharp.Enemies.X2.X2EnemiesModule());
        if (mounted) engine.RegisterAssetAssembly(GetType().Assembly);
        var root = PalettePackage("X2", 4);
        var loader = LoadStageGraphics(root, root.DefaultResources);
        var planes = Get<Dictionary<(string, bool), BaseEngine.ScenerySource>>("scenerySources");
        var page = Assert.Single(planes).Value;
        Assert.Equal((256, 256), (page.Width, page.Height));
        Assert.Equal("7BEF92D2C9551BF86418913C260DF6A0E183C6B16F03EF33C74105398D72A09E",
            Convert.ToHexString(SHA256.HashData(page.Indices)));
        Assert.Equal(54311, page.Indices.Count(index => index == 9));
        Assert.All(page.Indices.Distinct(), index => Assert.Contains((int)index, new[] { 9, 10, 11, 13, 14, 15 }));
        foreach (int selector in new[] { 0, 1, 2, 3, 4 })
        {
            var state = root.AvailableResourceStates.First(s => s.Palette == selector);
            loader.SelectGraphics(engine, state, DynamicProperty.PALETTE);
            var palette = engine.BackgroundPalette;
            Assert.Equal(new Color(112, 152, 208), palette.GetColor(9));
            Assert.Equal(selector is 1 or 2 ? new Color(128, 184, 240) : palette.GetColor(9), palette.GetColor(14));
        }
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void X2StagSceneryAdmitsOneResidentOwnerOnTheEnteringCameraBand(bool limited)
    {
        PrepareSkyMarkers(limited);
        var markers = engine.Entities.OfType<X2Bg3ScrollSlot>().OrderBy(e => e.Origin.X.Floor()).ToArray();
        Assert.Equal(2, markers.Length);
        var scanner = Assert.Single(engine.Entities.OfType<CameraEventSpawner>());
        scanner.OnCameraUpdated();
        Assert.All(markers, marker => Assert.False(marker.Spawning || marker.Alive));
        engine.Camera.NoConstraints = true;
        engine.Camera.SetOrigin(128, 409, false);
        scanner.RestartScan();
        engine.CompleteGameplaySpawns();
        // Both headers exist before $01:8AA0 runs. The first record sees
        // its peer and retires, so the second initializes on this scan.
        Assert.All(markers, marker => Assert.True(marker.Alive));
        foreach (var marker in markers) TickRecoveryActor(marker);
        var owner = Assert.Single(markers, e => e.Alive && !e.MarkedToRemove);
        Assert.Equal(new Vector(224, 412), owner.Origin);
        Assert.Equal(limited ? 0x1838 : 0, (int)owner.CameraEventSlotAddress);
        Assert.Equal(new Vector(0, 140), owner.Scroll);
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.FreezingSprites))!.SetValue(engine, true);
        engine.Camera.SetOrigin(901, 899, false);
        TickRecoveryActor(owner);
        Assert.Equal(new Vector(0, 140), owner.Scroll);
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.FreezingSprites))!.SetValue(engine, false);
        TickRecoveryActor(owner);
        Assert.Equal(new Vector(386, 385), owner.Scroll);
        Assert.False(owner.MarkedToRemove);
        Assert.False(owner.KillOnOffscreen);
    }

    [Theory]
    [InlineData(false, true, 4)]
    [InlineData(true, false, 4)]
    [InlineData(true, true, 5)]
    public void X2StagSceneryRejectsUnpinnedAndUnrelatedControllers(bool native, bool pinned, int stage)
    {
        PrepareSkyMarkers(true, native, pinned, stage);
        Assert.Empty(engine.Entities.OfType<X2Bg3ScrollSlot>());
    }
}
