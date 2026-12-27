using System.Security.Cryptography;
using System.Text.Json.Nodes;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Engine.IO;
using XSharp.Math.Fixed.Geometry;
using XSharp.Objects.X2;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData("Cheval", "DCD14231D9EB58E5655D82610BBE221F9255D32754EEC6503A7662A6FAF40BE5")]
    [InlineData("RideChaser", "8483CE61CA2110D9597AFF071E2941A749E880DC6D4B08C33DB556CE53083899")]
    public void X2RideChaserPlacementUsesTheSuppliedUnmodifiedSheets(string sheet, string digest)
    {
        using var stream = typeof(X2ObjectsModule).Assembly
            .GetManifestResourceStream($"XSharp.Objects.X2.Assets.Objects.{sheet}.png");
        Assert.NotNull(stream);
        Assert.Equal(digest, Convert.ToHexString(SHA256.HashData(stream)));
    }

    private void LoadChaserMarkers(bool full = false, bool enabled = true, int stage = 7)
    {
        PrepareEventSpawning();
        PrepareFacingSprite<RideChaser>("X2 Cheval", "Original", 22);
        Get<Dictionary<string, int>>("precachedPalettesByName")["X2 Cheval"] = 0;
        foreach (var type in new[] { typeof(RideChaserRequest), typeof(RideChaserAttack) })
            Get<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] =
                new(type) { Called = true };
        var root = PalettePackage("X2", 7);
        var events = root.Entries["events/native.json"];
        var fixture = LevelPackageTests.Fixture();
        var metadata = fixture["level.json"];
        metadata["game"] = "X2";
        metadata["id"] = $"X2/{stage:00}";
        metadata["stageId"] = stage;
        metadata["sourceSha1"] = root.Entries["level.json"].GetProperty("sourceSha1").GetString();
        var first = JsonNode.Parse(events[15].GetRawText())!;
        var second = JsonNode.Parse(events[68].GetRawText())!;
        var subtype = first.DeepClone();
        var family = first.DeepClone();
        var id = first.DeepClone();
        subtype["subtype"] = 0;
        family["type"] = 3;
        id["id"] = 0x36;
        fixture["events/native.json"] = new JsonArray(first, second, subtype, family, id);
        fixture["entities/entities.json"] = new JsonArray();
        using var stream = LevelPackageTests.Archive(fixture);
        var loader = new JsonLevelLoader(LevelPackage.Read(stream));
        Set("customLevel", loader);
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.CurrentStage))!.SetValue(engine, (ushort)stage);
        if (enabled) engine.Content.RegisterModule(new X2ObjectsModule());
        engine.UseOriginalObjectSlots = true;
        if (full)
        {
            var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1818, 32, 40).Pool;
            for (int i = 0; i < 40; i++) Assert.True(pool.TryAllocate(3000 + i, out _));
        }
        loader.ApplyEntities(engine);
        engine.Camera.NoConstraints = true;
        engine.Camera.SetOrigin((824, 5520), false);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void X2RideChaserPlacementReservesOneSmallSlotThenSeedsOneBody(bool full)
    {
        LoadChaserMarkers(full);
        var module = typeof(X2ObjectsModule).Assembly;
        var markers = engine.Entities.Where(e => e.GetType().Assembly == module && e.SpawnOnNear).ToArray();
        Assert.Equal(new[] { new Vector(824, 5520), new Vector(3544, 4944) },
            markers.Select(e => e.ProximitySpawnOrigin));
        var scanner = Assert.Single(engine.Entities.OfType<CameraEventSpawner>());
        scanner.RestartScan();
        engine.CompleteGameplaySpawns();
        Assert.Equal(!full, markers[0].Alive);
        Assert.False(markers[1].Alive);
        Assert.Empty(engine.Entities.OfType<IPlayerVehicle>());
        if (full) return;
        Assert.Equal(0x1818, markers[0].CameraEventSlotAddress);
        Assert.True(markers[0].UpdateAfterCamera);
        TickSandActor(markers[0]);
        Assert.True(markers[0].KilledOnOffscreen);
        Assert.True(markers[0].MarkedToRemove);
        FinishRemoval(markers[0]);
        var body = Assert.IsAssignableFrom<Sprite>(Assert.Single(engine.Entities.OfType<IPlayerVehicle>()));
        Assert.Equal(new Vector(824, 5520), body.Origin);
        Assert.True(body.Spawning);
        Assert.True(RabbitRideArmor.SlotOccupied(engine));
        engine.Camera.SetOrigin((3544, 4944), false);
        scanner.RestartScan();
        engine.CompleteGameplaySpawns();
        Assert.True(markers[1].Alive);
        Assert.Equal(0x1818, markers[1].CameraEventSlotAddress);
        TickSandActor(markers[1]);
        Assert.True(markers[1].KilledOnOffscreen);
        Assert.True(markers[1].MarkedToRemove);
        Assert.Same(body, Assert.Single(engine.Entities.OfType<IPlayerVehicle>()));
        Assert.Equal(new Vector(824, 5520), body.Origin);
    }

    [Theory]
    [InlineData(false, 7)]
    [InlineData(true, 8)]
    public void X2RideChaserPlacementRequiresTheOptionalModuleAndStageFamily(bool enabled, int stage)
    {
        LoadChaserMarkers(enabled: enabled, stage: stage);
        Assert.DoesNotContain(engine.Entities, e => e.GetType().Assembly == typeof(X2ObjectsModule).Assembly);
    }
}
