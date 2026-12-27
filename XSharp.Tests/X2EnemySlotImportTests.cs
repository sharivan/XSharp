using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Graphics;
using XSharp.Engine.Parity;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private X2ActorDispatcher StartX2SlotImporter()
    {
        var dispatcher = X2EnemyFactories.EnsureDispatcher(engine);
        engine.spawnedEntities.Remove(dispatcher);
        FinishSpawn(dispatcher);
        return dispatcher;
    }

    private void CompleteImportedEnemy(Entity actor)
    {
        Assert.True(actor.Spawning);
        engine.spawnedEntities.Remove(actor);
        FinishSpawn(actor);
        Assert.True(actor.Alive);
    }

    private static void X2RecycledBytes(byte[] ram, int address, byte x, byte y)
    {
        ram[address + 4] = x;
        ram[address + 7] = y;
    }

    [Fact]
    public void X2EnemySlotImportScriverKeepsOldFractionsOnlyUntilItsFirstDispatch()
    {
        PrepareX2CameraPool(true);
        PrepareFacingSprite<Scriver>("Scriver", "Original", ScriverSpriteFrames.Frames.Length);
        var sheet = Get<List<SpriteSheet>>("spriteSheets").Last();
        foreach (string name in new[] { "Idle", "Jumping", "Landing", "Drilling", "EndDrilling" })
            sheet.AddFrameSquence(name).AddFrame(new Box(0, 0, 8, 8), new Box(-4, -4, 8, 8));
        Target();
        var body = engine.AddScriver(0, (100, 88)).Target;
        StartX2SlotImporter();
        var ram = new byte[8192];
        X2RecycledBytes(ram, 0xD18, 128, 217);
        engine.RestoreX2EnemySlots(ram);
        Assert.Single(engine.Entities.OfType<CameraEventSpawner>()).OnCameraUpdated();

        Assert.Equal(0xD18, body.NativeSlotAddress);
        Assert.True(body.Spawning);
        Assert.Equal(new SnesObjectSlot(0xD18, 128, 217).ApplyFractions((100, 88)), body.Origin);
        CompleteImportedEnemy(body);
        Assert.Equal(new Vector(100, 88), body.Origin);
        Assert.Equal(new Vector(100, 88), body.ProximitySpawnOrigin);
    }

    [Fact]
    public void X2EnemySlotImportAclandaUsesIndependentBodyHeadAndProjectileRecords()
    {
        PrepareX2CameraPool(true);
        PrepareFacingSprite<Aclanda>("Aclanda", "Original", AclandaSpriteFrames.Frames.Length);
        Target();
        var body = engine.AddAclanda(0x40, (128, 120)).Target;
        var dispatcher = StartX2SlotImporter();
        var ram = new byte[8192];
        X2RecycledBytes(ram, 0xD18, 123, 227);
        X2RecycledBytes(ram, 0xD58, 242, 98);
        X2RecycledBytes(ram, 0x1318, 86, 34);
        X2RecycledBytes(ram, 0x1358, 20, 176);
        engine.RestoreX2EnemySlots(ram);
        Assert.Single(engine.Entities.OfType<CameraEventSpawner>()).OnCameraUpdated();
        var expectedBody = new SnesObjectSlot(0xD18, 123, 227).ApplyFractions((128, 120));
        Assert.Equal(expectedBody, body.Origin);
        CompleteImportedEnemy(body);
        Assert.Equal(expectedBody, body.Origin);
        Assert.Equal(new Vector(128, 120), body.ProximitySpawnOrigin);
        var head = Assert.Single(engine.Entities.OfType<Aclanda>().Where(a => a != body));
        var expectedHead = new SnesObjectSlot(0xD58, 242, 98).ApplyFractions((128, 120));
        Assert.Equal(0xD58, head.NativeSlotAddress);
        Assert.Equal(expectedHead, head.Origin);
        CompleteImportedEnemy(head);
        Assert.Equal(expectedHead, head.Origin);

        foreach (var slot in new[] { new SnesObjectSlot(0x1318, 86, 34), new SnesObjectSlot(0x1358, 20, 176) })
        {
            Assert.True(dispatcher.SpawnAclandaProjectile(body, AclandaProjectileKind.WideBody,
                body.Origin + (22, -12), Vector.NULL_VECTOR));
            var shot = Assert.Single(engine.Entities.OfType<AclandaProjectile>().Where(a => a.Spawning));
            Assert.Equal(slot.Address, shot.NativeSlotAddress);
            var expected = slot.ApplyFractions((150, 108));
            Assert.Equal(expected, shot.Origin);
            CompleteImportedEnemy(shot);
            Assert.Equal(expected, shot.Origin);
            Assert.Equal(2, shot.OriginalState.Routine);
        }
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void X2EnemySlotImportNeverOverwritesLiveOwnersOrReservesAnUnknownRecord(bool limited)
    {
        PrepareX2CameraPool(limited);
        var dispatcher = StartX2SlotImporter();
        var shots = (IX2ProjectileSlotSource)dispatcher;
        var live = new Scriver { Index = 70 };
        var liveShot = new AclandaProjectile { Index = 71 };
        Assert.True(dispatcher.AllocateLinkedEnemy(live, out var enemySlot));
        Assert.True(shots.ReserveProjectile(liveShot, out var shotSlot));
        var ram = new byte[8192];
        foreach (int address in new[] { 0xD18, 0x1318 })
        {
            X2RecycledBytes(ram, address, 64, 128);
            X2RecycledBytes(ram, address + 64, 11, 22);
            X2RecycledBytes(ram, address + 128, 33, 44);
            ram[address + 64 + 1] = 2; // A nonzero routine makes the native header occupied.
        }
        engine.RestoreX2EnemySlots(ram);
        if (limited)
        {
            Assert.True(dispatcher.AllocateLinkedEnemy(live, out var sameEnemy));
            Assert.Equal(enemySlot, sameEnemy);
        }
        Assert.True(dispatcher.AllocateLinkedEnemy(new Scriver { Index = 72 }, out var secondEnemy));
        Assert.True(shots.ReserveProjectile(new AclandaProjectile { Index = 73 }, out var secondShot));
        Assert.True(dispatcher.AllocateLinkedEnemy(new Scriver { Index = 74 }, out var thirdEnemy));
        Assert.True(shots.ReserveProjectile(new AclandaProjectile { Index = 75 }, out var thirdShot));
        Assert.Equal(limited ? new SnesObjectSlot(0xD58, 0, 0) : default, secondEnemy);
        Assert.Equal(limited ? new SnesObjectSlot(0x1358, 0, 0) : default, secondShot);
        Assert.Equal(limited ? new SnesObjectSlot(0xD98, 33, 44) : default, thirdEnemy);
        Assert.Equal(limited ? new SnesObjectSlot(0x1398, 33, 44) : default, thirdShot);
        Assert.Equal(limited ? 0x1318 : 0, shotSlot.Address);
    }

    private (CroakerHopper Body, CroakerHopperCompanion Child) PrepareOldCroaker(bool pendingChild)
    {
        PrepareX2CameraPool(true);
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.CurrentStage))!.SetValue(engine, (ushort)2);
        Prepare(typeof(CroakerHopper));
        Target();
        Assert.True(engine.Content.TryCreate(engine.CurrentGame, (ushort)CroakerHopper.Data.Art.EventId,
            engine, 1, (100, 100), out var actor));
        var body = Assert.IsType<CroakerHopper>(actor);
        StartX2SlotImporter();
        Assert.Single(engine.Entities.OfType<CameraEventSpawner>()).OnCameraUpdated();
        CompleteImportedEnemy(body);
        TickCroaker(body);
        Assert.True(body.UsesCameraDispatch);
        Assert.Equal(CroakerHopperAction.Allocate, body.Action);
        Assert.Empty(engine.Entities.OfType<CroakerHopperCompanion>());
        TickCroaker(body);
        var child = Assert.Single(engine.Entities.OfType<CroakerHopperCompanion>());
        if (!pendingChild) CompleteImportedEnemy(child);
        return (body, child);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void X2EnemySlotImportReleasesAnAbsentCheckpointPairBeforeSeedingVacantSlots(bool pendingChild)
    {
        var (body, child) = PrepareOldCroaker(pendingChild);
        engine.Camera.SetOrigin(800, 128, false);
        var ram = new byte[8192];
        ram[0x1FAD] = 2;
        X2RecycledBytes(ram, 0xD18, 64, 128);
        X2RecycledBytes(ram, 0xD58, 123, 227);
        int births = engine.spawnedEntities.Count;
        engine.RestoreX2EnemySlots(ram);
        Assert.False(body.Alive || body.Spawning || body.MarkedToRemove);
        Assert.True(body.KilledOnOffscreen);
        Assert.Contains(body, engine.Entities);
        Assert.Empty(engine.Entities.OfType<CroakerHopperCompanion>());
        Assert.False(child.Alive || child.Spawning || child.MarkedToRemove);
        Assert.Equal(births - (pendingChild ? 1 : 0), engine.spawnedEntities.Count);
        Assert.Empty(engine.removedEntities);

        engine.Camera.SetOrigin(128, 128, false);
        engine.RestartImportedCameraEvents([]);
        Assert.True(body.Spawning);
        Assert.Equal(new Vector(100.25, 100.5), body.Origin);
        var dispatcher = Assert.Single(engine.Entities.OfType<X2ActorDispatcher>());
        Assert.True(dispatcher.AllocateLinkedEnemy(new Scriver { Index = 72 }, out var slot));
        Assert.Equal(new SnesObjectSlot(0xD58, 123, 227), slot);
    }

    [Theory]
    [InlineData("near")]
    [InlineData("body")]
    [InlineData("companion")]
    [InlineData("occupied")]
    [InlineData("pending")]
    public void X2EnemySlotImportKeepsUncertainOrNearbyCheckpointActors(string reason)
    {
        var (body, child) = PrepareOldCroaker(false);
        var ram = new byte[8192];
        ram[0x1FAD] = 2;
        if (reason != "near") engine.Camera.SetOrigin(800, 128, false);
        switch (reason)
        {
            case "body": ram[0xD98] = 1; ram[0xDA2] = 0x17; break;
            case "companion": ram[0xD98] = 1; ram[0xDA2] = 0x18; break;
            case "occupied": ram[0xD18] = 1; break;
            case "pending": ram[0xD59] = 2; break;
        }
        engine.RestoreX2EnemySlots(ram);
        Assert.True(body.Alive && child.Alive);
        Assert.False(body.MarkedToRemove || child.MarkedToRemove);
    }
}
