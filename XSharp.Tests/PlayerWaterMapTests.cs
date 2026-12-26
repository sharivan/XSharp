using System.Runtime.CompilerServices;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.IO;
using XSharp.Engine.Sound;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    private static LevelPackage ReadWaterPackage(string game, int stage, [CallerFilePath] string source = "") =>
        LevelPackage.Read(Path.Combine(Path.GetDirectoryName(source)!, "..", "XSharp.LevelSandbox", "Assets",
            "Levels", game, $"{stage:D2}.xlevel"));

    [Theory]
    [InlineData(0, false, false)]
    [InlineData(1, true, true)]
    [InlineData(2, false, true)]
    [InlineData(6, false, false)]
    [InlineData(11, false, false)]
    public void PlayerWaterLaunchMaskAndFollowerRequireSeparateNativeEvents(int stage, bool display, bool follower)
    {
        var loader = new JsonLevelLoader(ReadWaterPackage("X1", stage));
        Assert.Equal(display, loader.HasWaterDisplay);
        Assert.Equal(follower, loader.HasWaterFollower);
    }

    [Theory]
    [InlineData("X1", 1, 394, 136, 416, 416)]
    [InlineData("X1", 2, 63, 136, 1360, 1360)]
    [InlineData("X1", 11, 8, 1576, 768, 768)]
    [InlineData("X2", 3, 83, 424, 624, 626)]
    [InlineData("X2", 10, 26, 168, 736, 738)]
    [InlineData("X3", 4, 80, 2600, 960, 960)]
    [InlineData("X3", 11, 80, 1576, 2096, 2096)]
    public void PlayerWaterPackagedMapStartsTheSplashAtTheMarkerAndKeepsItsDisplayReference(
        string game, int stage, int expectedCells, int x, int y, int display)
    {
        var player = WaterPlayer();
        var package = ReadWaterPackage(game, stage);
        var loader = new JsonLevelLoader(package);
        loader.ApplyGeometry(engine);
        Set("customLevel", loader);
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.CurrentStage))!.SetValue(engine, (ushort)stage);
        engine.Camera.Size = (256, 224);
        engine.Camera.LeftTop = (x - 128, y - 112);
        var layout = engine.World.ForegroundLayout;
        int markers = 0;
        for (int row = 0; row < layout.MapRowCount; row++)
            for (int col = 0; col < layout.MapColCount; col++)
                if (layout.GetMapAtCell(row, col)?.CollisionData == CollisionData.WATER_SURFACE) markers++;
        Assert.Equal(expectedCells, markers);
        Assert.Equal(display, engine.CurrentWaterSurface);
        Assert.Equal(display, engine.CurrentWaterSurfaceAt(x));

        var sounds = new List<NativeSoundRequest>();
        engine.NativeSoundRequested += sounds.Add;
        player.Origin = (x, y - 8);
        player.Fall();
        player.Velocity = (0, 2);
        player.Tick(Keys.NONE);
        var splash = Assert.Single(engine.Entities.OfType<X3WaterSplash>());
        Assert.Equal(0, splash.Selector);
        Assert.Equal(new Vector(x, y), splash.Origin);
        Assert.Equal(game == "X1" ? 0x2E : 0x14, Assert.Single(sounds).Command);
        splash.NotifySpawn();
        Assert.True(splash.Visible);
        Assert.Equal("Original", splash.CurrentAnimationName);
        if (game == "X1" && stage == 2)
        {
            Assert.Null(engine.CurrentWaterSurfaceAt(376));
            Assert.Equal(1472, engine.CurrentWaterSurfaceAt(1064));
            Assert.Equal(1456, engine.CurrentWaterSurfaceAt(1384));
        }
    }

    [Fact]
    public void PlayerWaterChameleonUsesTheLiveHomingTorpedoCellsAndKeepsBothRows()
    {
        var player = WaterPlayer();
        var loader = new JsonLevelLoader(ReadWaterPackage("X1", 2));
        var manager = new XSharp.Engine.Games.LevelTestGameManager(new XSharp.Engine.Levels.LevelDefinition("stage",
            () => new MemoryStream()));
        typeof(BaseEngine).GetProperty("GameManager")!.SetValue(engine, manager);
        loader.ApplyGeometry(engine);
        Set("customLevel", loader);
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.CurrentStage))!.SetValue(engine, (ushort)2);
        engine.Camera.Size = (256, 224);
        engine.Camera.LeftTop = (944, 576);
        Assert.Null(engine.CurrentWaterSurfaceAt(1064));
        Assert.Null(engine.CurrentWaterSurface);

        manager.Context.WeaponEnergy["homing_torpedo"] = 0;
        loader.ApplyForegroundVariants(engine);
        Assert.Equal(688, engine.CurrentWaterSurface);
        Assert.Equal(688, engine.CurrentWaterSurfaceAt(1064));
        Assert.Equal(688, engine.CurrentWaterSurfaceAt(608));
        Assert.Null(engine.CurrentWaterSurfaceAt(768));
        Assert.Equal(704, engine.CurrentWaterSurfaceAt(288));
        Assert.Null(engine.CurrentWaterSurfaceAt(384));

        engine.Camera.LeftTop = (944, 736);
        Assert.Equal(848, engine.CurrentWaterSurface);
        Assert.Equal(848, engine.CurrentWaterSurfaceAt(1064));
        Assert.Equal(848, engine.CurrentWaterSurfaceAt(1391));
        Assert.Null(engine.CurrentWaterSurfaceAt(1392));
        Assert.Equal(848, engine.CurrentWaterSurfaceAt(1408));
        Assert.Null(engine.CurrentWaterSurfaceAt(1664));
        player.Origin = (1064, 840);
        player.Fall();
        player.Velocity = (0, 2);
        player.Tick(Keys.NONE);
        Assert.Equal(new Vector(1064, 848), Assert.Single(engine.Entities.OfType<X3WaterSplash>()).Origin);
    }

    [Fact]
    public void PlayerWaterCrabBandsLatchWhenThePlayerClimbsBackUp()
    {
        Assert.Equal(626, WaterWindow.X2Reference(0, 422, 800, false));
        Assert.Equal(1504, WaterWindow.X2Reference(0, 3712, 512, true));
        int current = 0;
        foreach (var (x, expected) in new[] { (383, 626), (384, 882), (1568, 1426), (2528, 706) })
        {
            current = WaterWindow.X2Reference(current, x, 1024, false);
            Assert.Equal(expected, current);
            Assert.Equal(current, WaterWindow.X2Reference(current, 10, 1023, false));
        }
    }

    [Fact]
    public void PlayerWaterSeahorseWindowHasExclusiveBoundsAndDrainsDuringTheDoorHold()
    {
        var row = WaterWindow.X3(4, 2496, 896, 0)!.Value;
        Assert.Null(row.SurfaceAt(2495));
        Assert.Equal(960, row.SurfaceAt(2496));
        Assert.Equal(960, row.SurfaceAt(4863));
        Assert.Null(row.SurfaceAt(4864));
        Assert.Equal(1536, row.Bottom);
        Assert.Null(WaterWindow.X3(4, 4096, 703, 0));
        Assert.NotNull(WaterWindow.X3(4, 4095, 703, 0));
        Assert.NotNull(WaterWindow.X3(4, 4096, 704, 0));
        Assert.Equal(960, WaterWindow.X3(4, 4607, 1320, 0)!.Value.Top);
        Assert.Equal(960, WaterWindow.X3(4, 4608, 1320, 255)!.Value.Top);
        for (int tick = 1; tick < 255; tick++)
            Assert.Equal(1280 + tick, WaterWindow.X3(4, 4608, 1320, 255 - tick)!.Value.Top);
        Assert.Null(WaterWindow.X3(4, 4608, 1320, 0));
        Assert.Equal(2096, WaterWindow.X3(11, 4095, 2100, 0)!.Value.Top);
        Assert.Equal(512, WaterWindow.X3(11, 4096, 540, 0)!.Value.Top);
        Assert.Null(WaterWindow.X3(10, 5664, 1696, 0));
    }
}
