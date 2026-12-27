using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies.GunVolt;
using XSharp.Engine.IO;
using XSharp.Engine.Levels;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Fact]
    public void X1GunVoltHoldsTheLastSlotUntilARejectedApproachRearmsItsPlacement()
    {
        PrepareEventSpawning();
        PrepareGunVoltPlacement();
        engine.UseOriginalObjectSlots = true;
        var player = Target();
        player.Origin = (340, 192);
        var first = engine.AddGunVolt(0, (288, 96)).Target;
        var second = engine.AddGunVolt(0x80, (312, 176)).Target;
        var scanner = Assert.Single(engine.Entities.OfType<CameraEventSpawner>());
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x0E68, 64, 15).Pool;
        for (int i = 0; i < 15; i++)
            Assert.True(pool.TryAllocate(1000 + i, out _));
        pool.Release(1014, (12.5, 13.25));

        void Scroll(int center)
        {
            engine.Camera.SetOrigin(center, 128, false);
            scanner.OnCameraUpdated();
        }

        // Approach from the right. Both events enter column 288 together.
        Scroll(480);
        Scroll(448);
        Assert.False(first.Spawning || second.Spawning);
        Assert.False(first.CanSpawnFromProximity());
        Assert.True(second.CanSpawnFromProximity());
        Scroll(447);
        Assert.True(first.Spawning);
        Assert.Equal(0x11E8, first.CameraEventSlotAddress);
        Assert.False(second.Spawning);
        Assert.Equal(0, pool.FreeCount);
        engine.CompleteGameplaySpawns();
        Assert.Equal(new Vector(288.5, 96.25), first.Origin);
        first.PreThink();
        first.DoFrame();
        Assert.True(first.MarkedToRemove && first.KilledOnOffscreen);
        Assert.Equal(0, first.CameraEventSlotAddress);
        Assert.Equal(1, pool.FreeCount);
        DrainCancelledSpawns();
        Assert.Same(first, engine.Entities[first.Index]);
        Assert.Equal(new Vector(288, 96), first.Origin);

        // Releasing a slot does not rescan the column. Equal integer X admits
        // the first marker on the next crossing, including recycled fractions.
        player.Origin = (288.75, 192);
        Scroll(447);
        Assert.False(first.Spawning || second.Spawning);
        Scroll(448);
        Scroll(447);
        Assert.True(first.Spawning);
        Assert.False(second.Spawning);
        engine.CompleteGameplaySpawns();
        first.PreThink();
        first.DoFrame();
        Assert.False(first.MarkedToRemove || first.KilledOnOffscreen);
        Assert.Equal(new Vector(288.5, 96.25), first.Origin);
        Assert.Equal(0x11E8, first.CameraEventSlotAddress);

        // Ordinary death consumes this placement. The persistent actor may now enter.
        first.Kill();
        DrainCancelledSpawns();
        Assert.DoesNotContain(first, engine.Entities);
        player.Origin = (340, 192);
        Scroll(448);
        Scroll(447);
        Assert.True(second.Spawning);
        Assert.Equal(0x11E8, second.CameraEventSlotAddress);
        engine.CompleteGameplaySpawns();
        second.PreThink();
        second.DoFrame();
        Assert.False(second.MarkedToRemove);
    }

    [Theory]
    [InlineData(200, 201, true)]
    [InlineData(201, 200, false)]
    public void X1GunVoltSamplesThePlayerAtDispatchAfterSpawnCompletion(int scanX, int dispatchX, bool rejected)
    {
        PrepareEventSpawning();
        PrepareGunVoltPlacement();
        engine.UseOriginalObjectSlots = true;
        var player = Target();
        player.Origin = (scanX, 192);
        var actor = engine.AddGunVolt(0, (200, 96)).Target;
        var scanner = Assert.Single(engine.Entities.OfType<CameraEventSpawner>());
        scanner.OnCameraUpdated();
        Assert.True(actor.Spawning);
        engine.CompleteGameplaySpawns();
        Assert.True(actor.Alive);
        actor.PreThink();
        player.Origin = (dispatchX, 192);
        actor.DoFrame();
        Assert.Equal(rejected, actor.MarkedToRemove);
        Assert.Equal(rejected, actor.KilledOnOffscreen);
        Assert.Equal(rejected ? 0 : 0x0E68, actor.CameraEventSlotAddress);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void X1GunVoltRestoresWhetherTheFirstSlotUpdateAlreadyRan(bool dispatched)
    {
        PrepareEventSpawning();
        PrepareGunVoltPlacement();
        engine.UseOriginalObjectSlots = true;
        Target().Origin = (199, 192);
        var actor = engine.AddGunVolt(0, (200, 96)).Target;
        Assert.Single(engine.Entities.OfType<CameraEventSpawner>()).OnCameraUpdated();
        engine.CompleteGameplaySpawns();
        if (dispatched)
        {
            actor.PreThink();
            actor.DoFrame();
        }

        int index = actor.Index;
        using var saved = new MemoryStream();
        using (var writer = new EngineBinarySerializer(saved))
        {
            writer.WriteSnapshotHeader();
            engine.Entities.Serialize(writer);
        }
        using var copy = new MemoryStream(saved.ToArray());
        using var reader = new EngineBinarySerializer(copy);
        Assert.True(reader.ReadSnapshotHeader());
        engine.Entities.Deserialize(reader);
        reader.Resolve();
        var restored = Assert.IsType<GunVolt>(engine.Entities[index]);
        Assert.NotSame(actor, restored);
        var pool = Assert.Single(engine.Entities.OfType<SnesObjectPoolController>()).Pool;
        Assert.Equal(0x0E68, restored.CameraEventSlotAddress);
        Assert.Equal(dispatched ? 1L : 0L, restored.FrameCounter);
        Assert.Equal(14, pool.FreeCount);
        engine.Player.Origin = (201, 192);
        restored.PreThink();
        restored.DoFrame();
        Assert.Equal(!dispatched, restored.MarkedToRemove);
        Assert.Equal(!dispatched, restored.KilledOnOffscreen);
        Assert.Equal(dispatched ? 14 : 15, pool.FreeCount);
        Assert.Equal(dispatched ? 0x0E68 : 0, restored.CameraEventSlotAddress);
    }

    [Theory]
    [InlineData("X1", false)]
    [InlineData("X2", true)]
    [InlineData("X3", true)]
    public void GunVoltKeepsTheScanTimeGateOutsideTheX1EnemyPool(string game, bool bounded)
    {
        PrepareEventSpawning();
        PrepareGunVoltPlacement();
        engine.UseOriginalObjectSlots = bounded;
        var fixture = LevelPackageTests.Fixture();
        fixture["level.json"]["game"] = game;
        using var archive = LevelPackageTests.Archive(fixture);
        Set("customLevel", new JsonLevelLoader(LevelPackage.Read(archive)));
        Target().Origin = (201, 192);
        var actor = engine.AddGunVolt(0, (200, 96)).Target;
        Assert.Single(engine.Entities.OfType<CameraEventSpawner>()).OnCameraUpdated();
        Assert.False(actor.Spawning || actor.Alive);
        Assert.Equal(0, actor.CameraEventSlotAddress);
    }
}
