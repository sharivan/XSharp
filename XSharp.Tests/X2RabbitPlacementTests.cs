using System.IO.Compression;
using System.Text.Json.Nodes;

using XSharp.Enemies.X2;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.IO;
using XSharp.Exporter;
using XSharp.Math.Fixed.Geometry;
using XSharp.Objects.X2;

using Xunit;

using MMXCore = XSharp.MegaEDX.MMXCore;
using MMXCoreLoader = XSharp.Exporter.MegaEDX.MMXCoreLoader;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void X2RabbitPlacementLoadsTheSameActorsFromLegacyAndRegeneratedEntities(bool objectsFirst)
    {
        PrepareEventSpawning();
        Prepare(typeof(RideroidG));
        if (objectsFirst)
            engine.Content.RegisterModule(new X2ObjectsModule());
        engine.Content.RegisterModule(new X2EnemiesModule());
        if (!objectsFirst)
            engine.Content.RegisterModule(new X2ObjectsModule());

        var fixture = LevelPackageTests.Fixture();
        fixture["level.json"]["game"] = "X2";
        fixture["entities/entities.json"] = JsonNode.Parse("""
            [
              {"ClassName":"original_object","Properties":{"origin":{"x":40,"y":160},"id":47,"subid":1}},
              {"ClassName":"original_object","Properties":{"origin":{"x":56,"y":160},"game":"X2","id":47,"subid":1}},
              {"ClassName":"vehicle_rabbit_ride_armor","Properties":{"origin":{"x":72,"y":160},"OffsetFromApproach":true}},
              {"ClassName":"vehicle_rabbit_ride_armor","Properties":{"origin":{"x":88,"y":160},"Respawnable":false}},
              {"ClassName":"original_object","Properties":{"origin":{"x":104,"y":160},"id":47,"subid":0}},
              {"ClassName":"original_object","Properties":{"origin":{"x":120,"y":160},"id":47,"subid":128}},
              {"ClassName":"enemy_rideroid_g","Properties":{"origin":{"x":136,"y":160},"StartsMounted":false}},
              {"ClassName":"enemy_rideroid_g","Properties":{"origin":{"x":152,"y":160},"StartsMounted":true}}
            ]
            """)!;
        using var archive = LevelPackageTests.Archive(fixture);
        var package = LevelPackage.Read(archive);
        Set("customLevel", new JsonLevelLoader(package));
        foreach (var apply in LevelEntityLoader.Prepare(package))
            apply(engine);

        var vehicles = engine.Entities.OfType<RabbitRideArmor>().OrderBy(a => a.Origin.X.Floor()).ToArray();
        Assert.Equal(new[] { 40, 56, 72, 88 }, vehicles.Select(a => a.Origin.X.Floor()));
        Assert.Equal(new[] { true, true, true, false }, vehicles.Select(a => a.OffsetFromApproach));
        Assert.All(vehicles, armor =>
        {
            Assert.Equal(armor.Origin, armor.ProximitySpawnOrigin);
            Assert.Equal(160, armor.Origin.Y.Floor());
            Assert.True(armor.SpawnOnNear && armor.SpawnOnCameraColumn);
            Assert.False(armor.Spawning || armor.Alive);
        });
        Assert.False(vehicles[^1].Respawnable);

        var pilots = engine.Entities.OfType<RideroidG>().OrderBy(a => a.Origin.X.Floor()).ToArray();
        Assert.Equal(new[] { 104, 120, 136, 152 }, pilots.Select(a => a.Origin.X.Floor()));
        Assert.Equal(new[] { false, true, false, true }, pilots.Select(a => a.StartsMounted));
        Assert.All(pilots, pilot => Assert.False(pilot.ArmorOnly));
    }

    [Theory]
    [InlineData(true, true, -1, 336, 80)]
    [InlineData(false, true, -1, 336, 80)]
    [InlineData(false, true, 0, 273, 80)]
    [InlineData(false, false, 0, 304, 96)]
    public void X2RabbitPlacementUsesTheEventColumnBeforeApplyingTheApproachOffset(
        bool legacy, bool offset, int playerDx, int x, int y)
    {
        PrepareEventSpawning();
        PrepareRabbitSprites();
        engine.Content.RegisterModule(new X2ObjectsModule());
        var player = Target();
        var fixture = LevelPackageTests.Fixture();
        fixture["level.json"]["game"] = "X2";
        var layout = fixture["layouts/layouts.json"][0]!;
        layout["width"] = 3;
        layout["scenes"] = JsonNode.Parse("[[0,0,0]]");
        var properties = legacy ? new JsonObject { ["id"] = 47, ["subid"] = 1 }
            : new JsonObject { ["OffsetFromApproach"] = offset };
        properties["origin"] = new JsonObject { ["x"] = 304, ["y"] = 96 };
        fixture["entities/entities.json"] = new JsonArray(new JsonObject
        {
            ["ClassName"] = legacy ? "original_object" : "vehicle_rabbit_ride_armor",
            ["Properties"] = properties
        });
        using var archive = LevelPackageTests.Archive(fixture);
        var package = LevelPackage.Read(archive);
        Set("customLevel", new JsonLevelLoader(package));
        foreach (var apply in LevelEntityLoader.Prepare(package))
            apply(engine);

        var armor = Assert.Single(engine.Entities.OfType<RabbitRideArmor>());
        var scanner = Assert.Single(engine.Entities.OfType<CameraEventSpawner>());
        scanner.OnCameraUpdated();
        engine.Camera.SetOrigin(159, 128, false);
        scanner.OnCameraUpdated();
        Assert.False(armor.Spawning || armor.Alive);
        player.Origin = (304 + playerDx, 96);
        engine.Camera.SetOrigin(160, 128, false);
        scanner.OnCameraUpdated();
        Assert.True(armor.Spawning);
        armor.NotifySpawn();
        armor.PostSpawn();
        Assert.Equal(new Vector(x, y), armor.Origin);
        Assert.Equal(new Vector(304, 96), armor.ProximitySpawnOrigin);
    }

    [Fact]
    public void X2RabbitPlacementNeedsOnlyTheObjectModuleAndNeverClaimsAHostileVariant()
    {
        PrepareEventSpawning();
        PrepareRabbitSprites();
        engine.Content.RegisterModule(new X2ObjectsModule());
        Assert.True(engine.Content.TryCreate(OriginalGame.X2, 0x2F, engine, 1, (96, 120), out var placed));
        Assert.True(Assert.IsType<RabbitRideArmor>(placed).OffsetFromApproach);
        Assert.False(engine.Content.TryCreate(OriginalGame.X2, 0x2F, engine, 0, (96, 120), out _));
        Assert.False(engine.Content.TryCreate(OriginalGame.X2, 0x2F, engine, 0x80, (96, 120), out _));
        Assert.False(engine.Content.TryCreate(OriginalGame.X1, 0x2F, engine, 1, (96, 120), out _));
        Assert.False(engine.Content.TryCreate(OriginalGame.X3, 0x2F, engine, 1, (96, 120), out _));
    }
}

public class X2RabbitPlacementExportTests
{
    [Fact]
    public void ExportSeparatesUnoccupiedArmorFromBothPilotFormsAndPreservesEventOrder()
    {
        var writer = new LevelWriter();
        using var loader = new MMXCoreLoader(writer);
        typeof(MMXCore).GetProperty(nameof(MMXCore.Type))!.SetValue(loader, (byte) 1);
        foreach (var (x, y, subtype) in new[] { (592, 1871, 0), (800, 1696, 1), (800, 1888, 128), (1024, 920, 2) })
            loader.NativeEvents.First().Add(new()
            {
                type = 3, eventId = 0x2F, eventSubId = (byte) subtype, xpos = (ushort) x, ypos = (ushort) y
            });
        loader.LoadEventsToEngine();

        using var stream = new MemoryStream();
        writer.Save(stream, includeResourceStates: false);
        stream.Position = 0;
        using var archive = new ZipArchive(stream, ZipArchiveMode.Read);
        JsonArray Rows(string path)
        {
            using var reader = new StreamReader(archive.GetEntry(path)!.Open());
            return JsonNode.Parse(reader.ReadToEnd())!.AsArray();
        }

        var native = Rows("events/native.json");
        Assert.Equal(new[] { 0, 1, 128, 2 }, native.Select(e => e!["subtype"]!.GetValue<int>()));
        var entities = Rows("entities/entities.json");
        Assert.Equal(new[] { "enemy_rideroid_g", "vehicle_rabbit_ride_armor", "enemy_rideroid_g", "original_object" },
            entities.Select(e => e!["ClassName"]!.GetValue<string>()));
        for (int i = 0; i < entities.Count; i++)
        {
            var props = entities[i]!["Properties"]!.AsObject();
            Assert.Equal(native[i]!["x"]!.ToString(), props["origin"]!["x"]!.ToString());
            Assert.Equal(native[i]!["y"]!.ToString(), props["origin"]!["y"]!.ToString());
            if (i != 3)
                Assert.DoesNotContain(props, p => p.Key is "id" or "subid" or "Subtype" or "ArmorOnly");
        }
        Assert.False(entities[0]!["Properties"]!["StartsMounted"]!.GetValue<bool>());
        Assert.True(entities[1]!["Properties"]!["OffsetFromApproach"]!.GetValue<bool>());
        Assert.True(entities[2]!["Properties"]!["StartsMounted"]!.GetValue<bool>());
        Assert.Equal(2, entities[3]!["Properties"]!["subid"]!.GetValue<int>());
    }
}
