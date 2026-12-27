using System.Text.Json.Nodes;
using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.IO;
using XSharp.Math.Fixed.Geometry;
using XSharp.Objects.X2;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private X2ActorDispatcher RabbitCameraPool(int occupied = 0, bool limited = true, byte[]? source = null)
    {
        PrepareX2CameraPool(limited);
        Prepare(typeof(RideroidG));
        engine.Content.RegisterModule(new X2ObjectsModule());
        Target().Origin = (32, 100);
        var dispatcher = X2EnemyFactories.EnsureDispatcher(engine);
        engine.CompleteGameplaySpawns();
        if (limited)
        {
            source ??= new byte[8192];
            for (int i = 0; i < occupied; i++)
                source[0xD18 + i * 64 + 1] = 2;
            dispatcher.ImportInitialEnemyPool(source);
        }
        return dispatcher;
    }

    private Sprite RabbitEvent(int x, ushort subtype)
    {
        Assert.True(engine.Content.TryCreate(OriginalGame.X2, 0x2F, engine, subtype, (x, 100), out var actor));
        return actor;
    }

    [Fact]
    public void X2RabbitFullPoolRejectsBothKindsOfMarkerButNotAnAuthoredVehicle()
    {
        var dispatcher = RabbitCameraPool(15);
        var fixture = LevelPackageTests.Fixture();
        fixture["level.json"]["game"] = "X2";
        fixture["entities/entities.json"] = JsonNode.Parse("""
            [
              {"ClassName":"original_object","Properties":{"origin":{"x":64,"y":100},"id":47,"subid":1}},
              {"ClassName":"vehicle_rabbit_ride_armor","Properties":{"origin":{"x":96,"y":100},"OffsetFromApproach":true}},
              {"ClassName":"vehicle_rabbit_ride_armor","Properties":{"origin":{"x":128,"y":100}}}
            ]
            """)!;
        using var archive = LevelPackageTests.Archive(fixture);
        var package = LevelPackage.Read(archive);
        Set("customLevel", new JsonLevelLoader(package));
        foreach (var apply in LevelEntityLoader.Prepare(package))
            apply(engine);
        var vehicles = engine.Entities.OfType<RabbitRideArmor>().OrderBy(a => a.Origin.X.Floor()).ToArray();
        Assert.Equal(3, vehicles.Length);
        Assert.Single(engine.Entities.OfType<CameraEventSpawner>()).OnCameraUpdated();
        Assert.All(vehicles.Take(2), marker => Assert.False(marker.Spawning || marker.Alive || marker.MarkedToRemove));
        Assert.True(vehicles[2].Spawning);
        engine.CompleteGameplaySpawns();
        Assert.Equal(new Vector(128, 100), vehicles[2].Origin);
        Assert.False(dispatcher.HasFreeEnemySlot);
    }

    // tools/parity/test_x2_bank03_rabbit_slots.py exercises the same sequence
    // through $00:DD34 and $00:D1C1, including a busy $0CC8.
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void X2RabbitMarkerHoldsLastSlotUntilInitializationAndReturnsOnlyItsOwnFractions(bool busy)
    {
        byte[] source = new byte[8192];
        source[0x1098 + 4] = 128;
        source[0x1098 + 7] = 64;
        var dispatcher = RabbitCameraPool(14, source: source);
        if (busy)
        {
            engine.Entities.Create<RabbitRideArmor>(new { Origin = new Vector(160, 100) }).Target.Spawn();
            engine.CompleteGameplaySpawns();
        }
        var marker = Assert.IsType<RabbitRideArmor>(RabbitEvent(64, 1));
        var pilot = Assert.IsType<RideroidG>(RabbitEvent(100, 0));
        var scanner = Assert.Single(engine.Entities.OfType<CameraEventSpawner>());
        scanner.OnCameraUpdated();
        Assert.True(marker.Spawning);
        Assert.False(dispatcher.HasFreeEnemySlot);
        Assert.False(pilot.Spawning);
        engine.CompleteGameplaySpawns();
        Assert.True(dispatcher.HasFreeEnemySlot);
        Assert.Equal(busy, marker.MarkedToRemove);
        Assert.Equal(!busy, marker.Alive);
        if (!busy)
            Assert.Equal(new Vector(96, 84), marker.Origin);
        scanner.OnCameraUpdated();
        Assert.False(pilot.Spawning);
        engine.Camera.SetOrigin(256, 128, false);
        scanner.OnCameraUpdated();
        engine.Camera.SetOrigin(224, 128, false);
        scanner.OnCameraUpdated();
        Assert.True(pilot.Spawning);
        Assert.Equal(new Vector(100.5, 100.25), pilot.Origin);
        Assert.False(dispatcher.HasFreeEnemySlot);
        engine.CompleteGameplaySpawns();
        Assert.Equal(48, pilot.Health.Floor());
        Assert.Equal(new Vector(100.5, 84.25), pilot.Origin);
        pilot.Kill();
        Assert.True(dispatcher.HasFreeEnemySlot);
    }

    [Theory]
    [InlineData(0, 1, 0, 132)]
    [InlineData(128, 1, 0, 132)]
    [InlineData(1, 0, 48, 96)]
    [InlineData(1, 128, 48, 96)]
    [InlineData(0, 128, 48, 0)]
    [InlineData(128, 0, 3, 132)]
    [InlineData(0, 0, 3, 132)]
    public void X2RabbitDispatchUsesNativeAdmissionOrderEvenWithReversedEntityIndices(
        ushort firstSubtype, ushort secondSubtype, int secondHealth, int vehicleX)
    {
        var dispatcher = RabbitCameraPool(13);
        // Entity indices are deliberately opposite to the camera columns.
        var second = RabbitEvent(100, secondSubtype);
        var first = RabbitEvent(64, firstSubtype);
        Assert.Single(engine.Entities.OfType<CameraEventSpawner>()).OnCameraUpdated();
        Assert.True(first.Spawning && second.Spawning);
        Assert.False(dispatcher.HasFreeEnemySlot);
        engine.CompleteGameplaySpawns();
        Assert.True(dispatcher.HasFreeEnemySlot);
        if (first is RideroidG)
            Assert.True(first.MarkedToRemove && first.KilledOnOffscreen);
        Assert.True(second.Alive && !second.MarkedToRemove);
        if (second is RideroidG)
            Assert.Equal(secondHealth, second.Health.Floor());
        var vehicles = engine.Entities.OfType<RabbitRideArmor>().Where(a => a.Alive).ToArray();
        if (vehicleX == 0)
            Assert.Empty(vehicles);
        else
            Assert.Equal(new Vector(vehicleX, 84), Assert.Single(vehicles).Origin);
    }

    [Theory]
    [InlineData(2, 0x2F, true)]
    [InlineData(0, 0x2F, false)]
    [InlineData(2, 0x30, false)]
    public void X2RabbitOnlyAnOccupiedImportedRecordWithMatchingIdSuppressesThePilot(
        byte high, byte selector, bool blocked)
    {
        byte[] source = new byte[8192];
        source[0x1098 + 1] = high;
        source[0x1098 + 10] = selector;
        source[0xD18 + 4] = 64;
        source[0xD18 + 7] = 192;
        RabbitCameraPool(source: source);
        var pilot = RabbitEvent(100, 0);
        Assert.Single(engine.Entities.OfType<CameraEventSpawner>()).OnCameraUpdated();
        engine.CompleteGameplaySpawns();
        Assert.Equal(blocked, pilot.MarkedToRemove);
        Assert.Equal(blocked, pilot.KilledOnOffscreen);
        Assert.Equal(!blocked, RabbitRideArmor.SlotOccupied(engine));
        if (!blocked)
        {
            Assert.Equal(new Vector(100.25, 100.75), pilot.Origin);
            Assert.Equal(new Vector(132, 84), Assert.Single(engine.Entities.OfType<RabbitRideArmor>()).Origin);
        }
    }

    [Fact]
    public void X2RabbitActivePilotBlocksAnotherPilotButTheNeutralMarkerBypassesTheScan()
    {
        RabbitCameraPool();
        var first = RabbitEvent(100, 128);
        var later = RabbitEvent(304, 0);
        var marker = RabbitEvent(336, 1);
        var scanner = Assert.Single(engine.Entities.OfType<CameraEventSpawner>());
        scanner.OnCameraUpdated();
        engine.CompleteGameplaySpawns();
        Assert.True(first.Alive);
        engine.Camera.SetOrigin(160, 128, false);
        scanner.OnCameraUpdated();
        engine.CompleteGameplaySpawns();
        Assert.True(later.MarkedToRemove && later.KilledOnOffscreen);
        Assert.False(RabbitRideArmor.SlotOccupied(engine));
        engine.Camera.SetOrigin(192, 128, false);
        scanner.OnCameraUpdated();
        engine.CompleteGameplaySpawns();
        Assert.True(marker.Alive && first.Alive);
        Assert.Equal(new Vector(368, 84), marker.Origin);
    }

    [Fact]
    public void X2RabbitRefusedMarkerDoesNotCountAgainstThePilotInTheLastSlot()
    {
        var dispatcher = RabbitCameraPool(14);
        var pilot = RabbitEvent(64, 0);
        var marker = RabbitEvent(100, 1);
        Assert.Single(engine.Entities.OfType<CameraEventSpawner>()).OnCameraUpdated();
        Assert.True(pilot.Spawning);
        Assert.False(marker.Spawning);
        engine.CompleteGameplaySpawns();
        Assert.True(pilot.Alive && !pilot.MarkedToRemove);
        Assert.Equal(3, pilot.Health.Floor());
        Assert.False(dispatcher.HasFreeEnemySlot);
        var body = Assert.Single(engine.Entities.OfType<RabbitRideArmor>(), a => a.Alive);
        Assert.Equal(new Vector(96, 84), body.Origin);
        Assert.False(marker.Alive);
    }

    [Fact]
    public void X2RabbitObjectOnlyHostCanLoadALegacyMarkerWithCompatibilityEnabled()
    {
        PrepareEventSpawning();
        PrepareRabbitSprites();
        var fixture = LevelPackageTests.Fixture();
        fixture["level.json"]["game"] = "X2";
        using var archive = LevelPackageTests.Archive(fixture);
        Set("customLevel", new JsonLevelLoader(LevelPackage.Read(archive)));
        engine.UseOriginalObjectSlots = true;
        engine.Content.RegisterModule(new X2ObjectsModule());
        Target().Origin = (32, 100);
        var marker = RabbitEvent(64, 1);
        Assert.Single(engine.Entities.OfType<CameraEventSpawner>()).OnCameraUpdated();
        engine.CompleteGameplaySpawns();
        Assert.True(marker.Alive);
        Assert.Equal(new Vector(96, 84), marker.Origin);
        Assert.Empty(engine.Entities.OfType<X2ActorDispatcher>());
    }

    [Theory]
    [InlineData(1)]
    [InlineData(128)]
    public void X2RabbitCancellingAHigherRecordBeforeDispatchReleasesItAndPreservesThePilot(ushort subtype)
    {
        var dispatcher = RabbitCameraPool(13);
        var pilot = RabbitEvent(64, 0);
        var cancelled = RabbitEvent(100, subtype);
        Assert.Single(engine.Entities.OfType<CameraEventSpawner>()).OnCameraUpdated();
        Assert.False(dispatcher.HasFreeEnemySlot);
        cancelled.Kill();
        Assert.True(dispatcher.HasFreeEnemySlot);
        Assert.False(RabbitRideArmor.SlotOccupied(engine));
        engine.CompleteGameplaySpawns();
        Assert.True(pilot.Alive && !pilot.MarkedToRemove);
        Assert.Equal(3, pilot.Health.Floor());
        Assert.True(RabbitRideArmor.SlotOccupied(engine));
    }

    [Fact]
    public void X2RabbitUnrestrictedCameraKeepsBothPilotPlacements()
    {
        RabbitCameraPool(limited: false);
        var first = RabbitEvent(64, 0);
        var second = RabbitEvent(100, 0);
        Assert.Single(engine.Entities.OfType<CameraEventSpawner>()).OnCameraUpdated();
        engine.CompleteGameplaySpawns();
        Assert.True(first.Alive && second.Alive);
        Assert.Equal(3, first.Health.Floor());
        Assert.Equal(48, second.Health.Floor());
        Assert.Single(engine.Entities.OfType<RabbitRideArmor>());
    }
}
