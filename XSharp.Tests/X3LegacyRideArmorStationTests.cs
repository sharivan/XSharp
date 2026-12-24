using System.Text.Json.Nodes;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.IO;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private void LoadLegacyArmorEvent(string game, int stage, int subtype, int x, int y, bool explicitGame)
    {
        var fixture = LevelPackageTests.Fixture();
        fixture["level.json"]["game"] = game;
        fixture["level.json"]["stageId"] = stage;
        var properties = new JsonObject
        {
            ["id"] = 0x2F, ["subid"] = subtype,
            ["origin"] = new JsonObject { ["x"] = x, ["y"] = y }
        };
        if (explicitGame) properties["game"] = game;
        fixture["entities/entities.json"].AsArray().Add(new JsonObject
        {
            ["ClassName"] = "original_object",
            ["Properties"] = properties
        });
        using var archive = LevelPackageTests.Archive(fixture);
        var loader = new JsonLevelLoader(LevelPackage.Read(archive));
        Set("customLevel", loader);
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.CurrentStage))!.SetValue(engine, loader.Stage);
        loader.ApplyEntities(engine);
    }

    public static IEnumerable<object[]> X3LegacyRideArmorStationPlacements()
    {
        // Type 3 events and the corresponding exported decks. Stage 14 is the alternate route in 11.xlevel.
        foreach (bool explicitGame in new[] { false, true })
        {
            yield return [1, 0x0B, 1424, 592, 1712, 432, -88, explicitGame];
            yield return [2, 0x0B, 304, 928, 1360, 656, 56, explicitGame];
            yield return [3, 0x0A, 4656, 1200, 4784, 1168, -88, explicitGame];
            yield return [4, 0x0A, 2896, 624, 2992, 624, -88, explicitGame];
            yield return [5, 0x0C, 3032, 864, 2896, 896, 56, explicitGame];
            yield return [6, 0x0B, 464, 592, 352, 896, 56, explicitGame];
            yield return [8, 0x0C, 3120, 624, 3136, 624, 56, explicitGame];
            yield return [10, 0x0B, 4024, 400, 4016, 400, -88, explicitGame];
            yield return [11, 0x0B, 1680, 1392, 1712, 1392, -88, explicitGame];
            yield return [14, 0x0B, 1680, 1392, 1712, 1392, -88, explicitGame];
        }
    }

    [Theory]
    [MemberData(nameof(X3LegacyRideArmorStationPlacements))]
    public void X3LegacyRideArmorStationUsesTheEventColumnThenMovesToTheStageDeck(
        int stage, int subtype, int x, int y, int centerX, int centerY, int offset, bool explicitGame)
    {
        PrepareEventSpawning();
        Set("partition", new Partition<Entity>(new Box(0, 0, 5120, 2048), 8, 20));
        PrepareFacingSprite<RideArmorStation>(nameof(RideArmorStation), "Original", 1);
        LoadLegacyArmorEvent("X3", stage, subtype, x, y, explicitGame);

        Assert.Empty(engine.Entities.OfType<XSharp.Engine.Entities.Enemies.ArmorSoldier>());
        var station = Assert.Single(engine.Entities.OfType<RideArmorStation>());
        var anchor = new Vector(x, y);
        Assert.Equal(anchor, station.Origin);
        Assert.Equal(anchor, station.ProximitySpawnOrigin);
        Assert.True(station.SpawnOnNear && station.SpawnOnCameraColumn);
        Assert.False(station.Alive || station.Spawning);
        Assert.Equal(new Vector(centerX, centerY), station.StationCenter);
        Assert.Equal(offset, station.SelectorOffsetX);

        station.Spawn();
        FinishSpawn(station);
        Assert.Equal(station.StationCenter, station.Origin);
        Assert.Equal(anchor, station.ProximitySpawnOrigin);
    }

    [Fact]
    public void X3LegacyRideArmorStationDoesNotCreateASoldierOnAStageWithoutADeck()
    {
        PrepareEventSpawning();
        PrepareFacingSprite<RideArmorStation>(nameof(RideArmorStation), "Original", 1);
        LoadLegacyArmorEvent("X3", 7, 0x0B, 640, 512, false);
        Assert.Empty(engine.Entities.OfType<XSharp.Engine.Entities.Enemies.ArmorSoldier>());
        Assert.Empty(engine.Entities.OfType<RideArmorStation>());
    }

    [Theory]
    [InlineData(0, typeof(XSharp.Enemies.X1.ArmorSoldier))]
    [InlineData(0x80, typeof(XSharp.Enemies.X1.ArmorSoldier))]
    [InlineData(1, typeof(XSharp.Objects.X1.RideArmor))]
    public void X3LegacyRideArmorStationKeepsX1SoldierAndVehicleFactories(int subtype, Type expected)
    {
        PrepareEventSpawning();
        PrepareArmorContent();
        engine.Content.RegisterModule(new XSharp.Enemies.X1.X1EnemiesModule());
        engine.Content.RegisterModule(new XSharp.Objects.X1.X1ObjectsModule());
        LoadLegacyArmorEvent("X1", 8, subtype, 640, 512, false);
        Assert.IsType(expected, Assert.Single(engine.Entities.OfType<Sprite>(), actor => actor.Origin == new Vector(640, 512)));
        Assert.Empty(engine.Entities.OfType<RideArmorStation>());
    }
}
