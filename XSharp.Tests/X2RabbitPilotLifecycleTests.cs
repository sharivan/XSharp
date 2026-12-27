using System.Text.Json.Nodes;
using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Graphics;
using XSharp.Engine.IO;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using XSharp.Objects.X2;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(-32, 624, Direction.RIGHT)]
    [InlineData(32, 561, Direction.LEFT)]
    public void X2RabbitStageEightPilotWaitsSixtyVisitsThenJumpsTowardTheSeparateBody(
        int approach, int vehicleX, Direction takeoff)
    {
        // Isolate the supplied pilot placement without admitting unrelated
        // event columns. Its physical foreground comes from the same package.
        RabbitCameraPool();
        var level = LevelPackage.Read(Path.Combine(AppContext.BaseDirectory, "Fixtures", "X2", "08.xlevel"));
        var placement = level.Entries["entities/entities.json"].EnumerateArray().Single(e =>
            e.GetProperty("ClassName").GetString() is "original_object" or "enemy_rideroid_g" &&
            e.GetProperty("Properties").TryGetProperty("origin", out var point) &&
            point.GetProperty("x").ToString() == "592" && point.GetProperty("y").ToString() == "1871");
        var fixture = LevelPackageTests.Fixture();
        fixture["level.json"]["game"] = "X2";
        fixture["entities/entities.json"] = new JsonArray(JsonNode.Parse(placement.GetRawText()));
        using var archive = LevelPackageTests.Archive(fixture);
        var loader = new JsonLevelLoader(level);
        Floor();
        loader.ApplyGeometry(engine);
        Set("customLevel", loader);
        Set("partition", new Partition<Entity>(new Box(0, 0, 2048, 2048), 8, 8));
        engine.Camera.SetOrigin(592, 1855, false);
        engine.Player.Origin = (592 + approach, 1855);
        foreach (var place in LevelEntityLoader.Prepare(LevelPackage.Read(archive)))
            place(engine);
        Assert.Single(engine.Entities.OfType<CameraEventSpawner>()).OnCameraUpdated();
        engine.CompleteGameplaySpawns();
        var pilot = Assert.Single(engine.Entities.OfType<RideroidG>());
        var armor = Assert.Single(engine.Entities.OfType<RabbitRideArmor>());
        Assert.Equal(new Vector(592, 1871), pilot.Origin);
        Assert.Equal(new Vector(vehicleX, 1855), armor.Origin);
        for (int visit = 1; visit <= 62; visit++)
        {
            TickPlatformSprite(armor);
            TickPlatformSprite(pilot);
            Assert.Equal(visit, pilot.ControllerAge);
            Assert.Equal(3, pilot.Health.Floor());
            if (visit < 62)
                Assert.Equal(Vector.NULL_VECTOR, pilot.Velocity);
        }
        Assert.Equal(takeoff, pilot.Direction);
        Assert.Equal(new Vector(takeoff.GetHorizontalSignal(), FixedSingle.FromSubpixels(-0x4C0)), pilot.Velocity);
        Assert.Equal(RabbitRideArmorState.Idle, armor.Phase);
        Assert.Null(armor.Rider);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    public void X2RabbitSingletonHasItsOwnRetainedFractionAndUsesTheApproachAtInitialization(ushort subtype)
    {
        var ram = new byte[8192];
        ram[0xD18 + 4] = 64;
        ram[0xD18 + 7] = 128;
        ram[0xCC8 + 4] = 192;
        ram[0xCC8 + 7] = 64;
        RabbitCameraPool(source: ram);
        var marker = RabbitEvent(100, subtype);
        Assert.Single(engine.Entities.OfType<CameraEventSpawner>()).OnCameraUpdated();
        Assert.True(marker.Spawning);
        engine.Player.Origin = (100, 100);
        engine.CompleteGameplaySpawns();
        var armor = Assert.Single(engine.Entities.OfType<RabbitRideArmor>());
        Assert.Equal(new Vector(69, 84.25), armor.Origin);
        Assert.Equal(Direction.RIGHT, armor.Direction);
        if (marker is RideroidG pilot)
        {
            Assert.Equal(new Vector(100.25, 100.5), pilot.Origin);
            Assert.True(pilot.ControllerPriority > armor.ControllerPriority);
        }
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    public void X2RabbitAnImportedOccupiedSingletonRejectsNeutralAndPremountsThePilot(ushort subtype)
    {
        var ram = new byte[8192];
        ram[0xCC8] = 1;
        var dispatcher = RabbitCameraPool(14, source: ram);
        var marker = RabbitEvent(64, subtype);
        Assert.Single(engine.Entities.OfType<CameraEventSpawner>()).OnCameraUpdated();
        Assert.False(dispatcher.HasFreeEnemySlot);
        engine.CompleteGameplaySpawns();
        Assert.DoesNotContain(engine.Entities.OfType<RabbitRideArmor>(), a => a.Alive && !a.MarkedToRemove);
        if (marker is RideroidG pilot)
        {
            Assert.Equal(48, pilot.Health.Floor());
            Assert.Equal(new Vector(64, 84), pilot.Origin);
            pilot.Kill();
        }
        Assert.True(dispatcher.HasFreeEnemySlot);
    }

    [Fact]
    public void X2RabbitNeutralMarkerKeepsItsPendingSlotDuringReady()
    {
        var dispatcher = RabbitCameraPool(14);
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.CurrentStage))!.SetValue(engine, (ushort) 8);
        var player = engine.Player;
        player.Alive = false;
        player.Dead = false;
        var marker = RabbitEvent(100, 1);
        Assert.False(marker.UseX2CameraEventSlot);
        var scanner = Assert.Single(engine.Entities.OfType<CameraEventSpawner>());
        scanner.OnCameraUpdated();
        Assert.True(marker.UseX2CameraEventSlot);
        engine.CompleteGameplaySpawns();
        scanner.OnCameraUpdated();
        Assert.True(marker.Spawning && !marker.Alive);
        Assert.False(dispatcher.HasFreeEnemySlot);
        player.Origin = (101, 100);
        player.Alive = true;
        engine.CompleteGameplaySpawns();
        Assert.True(marker.Alive && !marker.MarkedToRemove);
        Assert.True(dispatcher.HasFreeEnemySlot);
        Assert.Equal(new Vector(69, 84), marker.Origin);
        Assert.False(marker.UseX2CameraEventSlot);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void X2RabbitReadyKeepsOnlyAnActualCameraReservation(bool cancelled)
    {
        var dispatcher = RabbitCameraPool(14);
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.CurrentStage))!.SetValue(engine, (ushort) 8);
        engine.Player.Alive = false;
        engine.Player.Dead = false;
        var marker = RabbitEvent(100, 1);
        if (cancelled)
        {
            Assert.Single(engine.Entities.OfType<CameraEventSpawner>()).OnCameraUpdated();
            Assert.True(marker.UseX2CameraEventSlot);
            Assert.False(dispatcher.HasFreeEnemySlot);
            marker.Kill();
        }
        else
            marker.Spawn(); // A script can activate a placement outside the camera pass.
        Assert.False(marker.UseX2CameraEventSlot);
        Assert.True(dispatcher.HasFreeEnemySlot);
        engine.CompleteGameplaySpawns();
        Assert.False(engine.spawnedEntities.Contains(marker));
        Assert.Equal(!cancelled, marker.Alive);
        Assert.False(marker.UseX2CameraEventSlot);
    }

    [Fact]
    public void X2RabbitRetiringAnEmptyBodyDoesNotSignalAClaimAndThePilotFindsItsReplacement()
    {
        Prepare(typeof(RideroidG));
        Floor();
        var player = Target();
        player.Origin = (50, 170);
        var pilot = (RideroidG) Spawn(typeof(RideroidG));
        pilot.Origin = (100, 174);
        var original = Assert.Single(engine.Entities.OfType<RabbitRideArmor>());
        original.NotifySpawn();
        original.PostSpawn();
        original.Kill();
        pilot.Health = 2;
        TickPlatformSprite(pilot);
        player.Origin = (150, 170);
        var replacement = engine.Entities.Create<RabbitRideArmor>(new
        {
            Origin = new Vector(100, 180),
            OffsetFromApproach = true
        }).Target;
        replacement.Spawn();
        replacement.NotifySpawn();
        replacement.PostSpawn();
        TickPlatformSprite(pilot);
        Assert.Equal(Direction.LEFT, pilot.Direction);
        Assert.True(pilot.Velocity.X < 0);
        for (int tick = 0; tick < 80 && pilot.Health < 48; tick++)
            TickPlatformSprite(pilot);
        Assert.Equal(48, pilot.Health.Floor());
        Assert.True(replacement.MarkedToRemove);
    }

    [Fact]
    public void X2RabbitCancelledFirstMarkerCannotBlockTheSecondSingleton()
    {
        var dispatcher = RabbitCameraPool(13);
        var second = RabbitEvent(100, 1);
        var first = RabbitEvent(64, 1);
        Assert.Single(engine.Entities.OfType<CameraEventSpawner>()).OnCameraUpdated();
        Assert.True(first.Spawning && second.Spawning);
        first.Kill();
        engine.CompleteGameplaySpawns();
        Assert.True(second.Alive && !second.MarkedToRemove);
        Assert.Equal(new Vector(132, 84), second.Origin);
        Assert.True(dispatcher.HasFreeEnemySlot);
    }

    [Fact]
    public void X2RabbitReturningTheSingletonRetainsOnlyItsVerticalFraction()
    {
        RabbitCameraPool();
        var pilot = Assert.IsType<RideroidG>(RabbitEvent(64, 0));
        var scanner = Assert.Single(engine.Entities.OfType<CameraEventSpawner>());
        scanner.OnCameraUpdated();
        engine.CompleteGameplaySpawns();
        var first = Assert.Single(engine.Entities.OfType<RabbitRideArmor>());
        first.Origin = (96.5, 85.75);
        Assert.True(first.ConsumeForEnemy());
        pilot.Kill();
        var marker = RabbitEvent(100, 1);
        engine.Camera.SetOrigin(256, 128, false);
        scanner.OnCameraUpdated();
        engine.Camera.SetOrigin(224, 128, false);
        scanner.OnCameraUpdated();
        engine.CompleteGameplaySpawns();
        Assert.True(marker.Alive && !marker.MarkedToRemove);
        Assert.Equal(new Vector(132, 84.75), marker.Origin);
    }

    [Theory]
    [InlineData(-129, 0, true)]
    [InlineData(-128, -128, false)]
    [InlineData(0, -129, true)]
    [InlineData(383, 351, false)]
    [InlineData(384, 0, true)]
    [InlineData(0, 352, true)]
    public void X2RabbitSingletonUsesItsWiderCameraWindowBeforeAdvancingTheAction(int x, int y, bool outside)
    {
        RabbitCameraPool();
        var armor = Assert.IsType<RabbitRideArmor>(RabbitEvent(64, 1));
        Assert.Single(engine.Entities.OfType<CameraEventSpawner>()).OnCameraUpdated();
        engine.CompleteGameplaySpawns();
        engine.Camera.SetOrigin(384, 384, false);
        var start = engine.Camera.LeftTop + (x + 0.75, y + 0.25);
        armor.Origin = start;
        TickPlatformSprite(armor);
        Assert.Equal(outside, armor.MarkedToRemove);
        Assert.Equal(outside, armor.KilledOnOffscreen);
        Assert.Equal(!outside, RabbitRideArmor.SlotOccupied(engine));
        Assert.Equal(outside ? 0 : 1, armor.PhaseAge);
        Assert.Equal(start, armor.Origin);
    }

    [Theory]
    [InlineData(-64, 0, false)]
    [InlineData(-65, 0, true)]
    [InlineData(319, 0, false)]
    [InlineData(320, 0, true)]
    [InlineData(0, -64, false)]
    [InlineData(0, -65, true)]
    [InlineData(0, 287, false)]
    [InlineData(0, 288, true)]
    public void X2RabbitPilotChecksTheCameraBeforeTheTimerAndReleasesOnlyHisSlot(int x, int y, bool outside)
    {
        var dispatcher = RabbitCameraPool(14);
        var pilot = Assert.IsType<RideroidG>(RabbitEvent(64, 0));
        Assert.Single(engine.Entities.OfType<CameraEventSpawner>()).OnCameraUpdated();
        engine.CompleteGameplaySpawns();
        var armor = Assert.Single(engine.Entities.OfType<RabbitRideArmor>());
        engine.Camera.SetOrigin(384, 384, false);
        pilot.Origin = engine.Camera.LeftTop + (x + 0.75, y + 0.25);
        TickPlatformSprite(pilot);
        Assert.Equal(outside, pilot.MarkedToRemove);
        Assert.Equal(outside, pilot.KilledOnOffscreen);
        Assert.Equal(outside, dispatcher.HasFreeEnemySlot);
        Assert.Equal(outside ? 0 : 1, pilot.ControllerAge);
        Assert.True(armor.Alive && !armor.MarkedToRemove);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void X2RabbitStrandedPilotUsesTheSharedShotBankAndItsRetainedFractions(bool full)
    {
        var ram = new byte[8192];
        for (int i = 0; i < (full ? 8 : 7); i++)
            ram[0x1318 + 64 * i] = 1;
        ram[0x14D8 + 4] = 128;
        ram[0x14D8 + 7] = 64;
        IX2ProjectileSlotSource shots = RabbitCameraPool(source: ram);
        var type = typeof(RideroidBullet);
        Prepare(type);
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] = new(type) { Called = true };
        var pilot = Assert.IsType<RideroidG>(RabbitEvent(100, 0));
        Assert.Single(engine.Entities.OfType<CameraEventSpawner>()).OnCameraUpdated();
        engine.CompleteGameplaySpawns();
        pilot.ArmorOccupied = true;
        for (int visit = 1; visit <= 19; visit++)
            TickPlatformSprite(pilot);
        Assert.Empty(engine.Entities.OfType<RideroidBullet>());
        TickPlatformSprite(pilot);
        Assert.False(shots.HasFreeProjectileSlot);
        if (full)
        {
            Assert.Empty(engine.Entities.OfType<RideroidBullet>());
            return;
        }
        var bullet = Assert.Single(engine.Entities.OfType<RideroidBullet>());
        Assert.Equal(new Vector(81.5, 94.25), bullet.Origin);
        engine.CompleteGameplaySpawns();
        Assert.False(shots.HasFreeProjectileSlot);
        bullet.Kill();
        Assert.True(shots.HasFreeProjectileSlot);
    }

    private CannonDriverWeaponProbe HitRideroid(RideroidG pilot, byte index)
    {
        var actions = Get<Dictionary<string, PrecacheAction>>("precacheActions");
        foreach (var type in new[] { typeof(Weapon), typeof(CannonDriverWeaponProbe) })
            actions.TryAdd(type.AssemblyQualifiedName!, new(type) { Called = true });
        var weapon = engine.Entities.Create<CannonDriverWeaponProbe>().Target;
        weapon.Aim(engine.Player, pilot.Origin, index);
        weapon.Hurt(pilot, 1);
        weapon.Kill();
        return weapon;
    }

    [Theory]
    [InlineData(-33, 0, false)]
    [InlineData(-32, 0, true)]
    [InlineData(287, 0, true)]
    [InlineData(288, 0, false)]
    [InlineData(0, -17, false)]
    [InlineData(0, -16, true)]
    [InlineData(0, 239, true)]
    [InlineData(0, 240, false)]
    public void X2RabbitRetainedPilotAcceptsWeaponsOnlyWithinTheNarrowCameraWindow(int x, int y, bool accepted)
    {
        var dispatcher = RabbitCameraPool(14);
        var pilot = Assert.IsType<RideroidG>(RabbitEvent(64, 0));
        Assert.Single(engine.Entities.OfType<CameraEventSpawner>()).OnCameraUpdated();
        engine.CompleteGameplaySpawns();
        engine.Camera.SetOrigin(384, 384, false);
        pilot.Origin = engine.Camera.LeftTop + (x + 0.75, y + 0.25);
        TickPlatformSprite(pilot);
        var weapon = HitRideroid(pilot, 20);
        Assert.True(pilot.Alive && !pilot.MarkedToRemove);
        Assert.False(dispatcher.HasFreeEnemySlot);
        Assert.Equal(accepted, weapon.Accepted);
        Assert.False(weapon.Reflected);
        Assert.Equal(accepted ? 2 : 3, pilot.Health.Floor());
    }

    [Fact]
    public void X2RabbitMountedReceiverChangesRowsForFiveFurtherChecksAndRestartsOnNumericDamage()
    {
        RabbitCameraPool();
        var pilot = Assert.IsType<RideroidG>(RabbitEvent(100, 128));
        Assert.Single(engine.Entities.OfType<CameraEventSpawner>()).OnCameraUpdated();
        engine.CompleteGameplaySpawns();
        TickPlatformSprite(pilot);
        void Hit(byte index, int health)
        {
            var weapon = HitRideroid(pilot, index);
            Assert.Equal(health, pilot.Health.Floor());
            Assert.Equal(index == 7, weapon.Reflected);
            Assert.Equal(index != 7, weapon.Accepted);
        }
        Hit(0, 45);
        TickPlatformSprite(pilot);
        Hit(7, 45);
        Hit(0x19, 45);
        Hit(4, 37);
        for (int i = 1; i <= 5; i++)
        {
            TickPlatformSprite(pilot);
            Hit(0, 37);
        }
        TickPlatformSprite(pilot);
        Hit(0x19, 21);
        TickPlatformSprite(pilot);
        Hit(0x1D, 20);
        Hit(0x1A, 20);
    }
}
