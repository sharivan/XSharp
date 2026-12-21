using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.IO;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private void PrepareX2CameraPool(bool limited)
    {
        PrepareEventSpawning();
        var fixture = LevelPackageTests.Fixture();
        fixture["level.json"]["game"] = "X2";
        using var archive = LevelPackageTests.Archive(fixture);
        Set("customLevel", new JsonLevelLoader(LevelPackage.Read(archive)));
        engine.UseOriginalObjectSlots = limited;
        engine.Content.RegisterModule(new X2EnemiesModule { EnableAclanda = true });
    }

    [Fact]
    public void X2CameraEnemyKeepsRecycledSubpixelsThroughPostSpawn()
    {
        PrepareX2CameraPool(true);
        Prepare(typeof(HangedReploid));
        Target();
        Assert.True(engine.Content.TryCreate(engine.CurrentGame, (ushort) HangedReploid.Data.Art.EventId,
            engine, 0, (100, 100), out var body));
        Assert.IsType<HangedReploid>(body);
        var dispatcher = X2EnemyFactories.EnsureDispatcher(engine);
        dispatcher.NotifySpawn();
        dispatcher.PostSpawn();
        var ram = new byte[8192];
        ram[0xD18 + 4] = 64;
        ram[0xD18 + 7] = 128;
        dispatcher.ImportInitialEnemyPool(ram);
        Assert.Single(engine.Entities.OfType<CameraEventSpawner>()).OnCameraUpdated();
        Assert.True(body.Spawning);
        var expected = new Vector(100.25, 100.5);
        Assert.Equal(expected, body.Origin);
        body.CreateResources();
        body.NotifySpawn();
        body.PostSpawn();
        Assert.Equal(expected, body.Origin);
        Assert.Equal(new Vector(100, 100), body.ProximitySpawnOrigin);
    }

    [Fact]
    public void X2CameraDiskBoyUsesItsReservationAndAllocatesShieldAfterOtherPlacements()
    {
        PrepareX2CameraPool(true);
        Prepare(typeof(DiskBoy08));
        Prepare(typeof(BarrierAttacker));
        Target();
        Assert.True(engine.Content.TryCreate(engine.CurrentGame, (ushort) DiskBoy08.Data.Art.EventId,
            engine, 0, (100, 100), out var body));
        var dispatcher = Assert.Single(engine.Entities.OfType<X2ActorDispatcher>());
        Assert.True(engine.Content.TryCreate(engine.CurrentGame, (ushort) BarrierAttacker.Data.Art.EventId,
            engine, 0, (101, 100), out var neighbor));
        dispatcher.NotifySpawn();
        dispatcher.PostSpawn();
        Assert.Single(engine.Entities.OfType<CameraEventSpawner>()).OnCameraUpdated();
        Assert.True(body.Spawning && neighbor.Spawning);
        body.CreateResources();
        body.NotifySpawn();
        body.PostSpawn();
        Assert.Equal(100, body.ControllerPriority);
        Assert.Equal(102, Assert.Single(engine.Entities.OfType<DiskBoyShield>()).ControllerPriority);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void X2CameraRosterAndAclandaShareCapacityInPlacementOrder(bool limited)
    {
        PrepareX2CameraPool(limited);
        PrepareFacingSprite<Aclanda>("Aclanda", "Original", AclandaSpriteFrames.Frames.Length);
        Prepare(typeof(BarrierAttacker));
        Prepare(typeof(CannonDriver));
        Target();
        var cannon = engine.Entities.Create<CannonDriver>(new
        {
            Origin = new Vector(100, 100),
            Deployment = CannonDriverDeployment.Stationary
        }).Target;
        cannon.Place();
        var first = engine.AddAclanda(0x40, (101, 100)).Target;
        var others = Enumerable.Range(0, 13).Select(i =>
        {
            var body = engine.Entities.Create<BarrierAttacker>(new { Origin = new Vector(102 + i, 100) }).Target;
            body.Place();
            return body;
        }).ToArray();
        var last = engine.AddAclanda(0x40, (115, 100)).Target;
        var dispatcher = engine.Entities.OfType<X2ActorDispatcher>().Single();
        dispatcher.NotifySpawn();
        dispatcher.PostSpawn();
        var scanner = engine.Entities.OfType<CameraEventSpawner>().Single();
        dispatcher.OnCameraUpdated();
        scanner.OnCameraUpdated();
        Assert.True(cannon.Spawning && first.Spawning);
        Assert.All(others, e => Assert.True(e.Spawning));
        Assert.Equal(limited ? 0xD58 : 0, first.NativeSlotAddress);
        Assert.Equal(!limited, last.Spawning);
        Assert.Equal(!limited, dispatcher.HasFreeEnemySlot);
        cannon.CreateResources();
        cannon.NotifySpawn();
        cannon.PostSpawn();
        Assert.True(cannon.Alive);
        Assert.Equal(100, cannon.ControllerPriority);
        if (!limited) return;
        others[0].Kill();
        Assert.True(dispatcher.HasFreeEnemySlot);
        engine.Camera.SetOrigin(256, 128, false);
        scanner.OnCameraUpdated();
        engine.Camera.SetOrigin(224, 128, false);
        scanner.OnCameraUpdated();
        Assert.True(last.Spawning);
        Assert.Equal(0xD98, last.NativeSlotAddress);
    }
}
