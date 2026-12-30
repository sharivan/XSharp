using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Triggers;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(0)]
    [InlineData(3)]
    [InlineData(15)]
    public void AnAscendingBandCanReadmitTheSameX3RegionOnConsecutiveUpdates(int occupied)
    {
        PrepareCameraLocks(rows: []);
        for (int i = 0; i < occupied; i++)
            engine.AddCameraLockTrigger(new Box(32 + i, 416, 16, 16), [], Vector.NULL_VECTOR);
        var region = engine.AddCameraLockTrigger(new Box(160, 256, 208, 63), [], new Vector(0, 128)).Target;
        engine.CompleteGameplaySpawns();
        engine.Camera.SetOrigin(128, 412 + 128, false);
        engine.NotifyCameraUpdated();
        int address = 0x1D18 + occupied * 16;
        Assert.True(region.Spawning);
        Assert.Equal(address, region.CameraEventSlotAddress);
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1D18, 16, 16, OriginalGame.X3).Pool;

        // The marker is in the newly scanned top band. Its rectangle
        // still ends above the low edge, so each pass releases it first.
        for (int top = 407; top >= 387; top -= 5)
        {
            engine.CompleteGameplaySpawns();
            Assert.True(region.Alive);
            region.PreThink();
            region.DoFrame();
            engine.Camera.SetOrigin(128, top + 128, false);
            engine.NotifyCameraUpdated();
            Assert.True(region.Spawning, $"Missing readmission at camera Y {top}.");
            Assert.False(region.MarkedToRemove);
            Assert.True(pool.TryGetOwnedSlot(region.Index, out var claimed));
            Assert.Equal(address, claimed.Address);
            Assert.Equal(address, region.CameraEventSlotAddress);
        }

        // At the next position the region overlaps the new window and
        // the marker has already left the entering band.
        engine.CompleteGameplaySpawns();
        region.PreThink();
        region.DoFrame();
        engine.Camera.SetOrigin(128, 382 + 128, false);
        engine.NotifyCameraUpdated();
        Assert.True(region.Alive);
        Assert.False(region.Spawning || region.MarkedToRemove);
        Assert.Equal(address, region.CameraEventSlotAddress);
        Assert.True(pool.TryGetOwnedSlot(region.Index, out var retained));
        Assert.Equal(address, retained.Address);
    }

    [Fact]
    public void X3CameraWithoutNativeSlotsStillRetiresTheRegionOnItsOwnUpdate()
    {
        PrepareCameraLocks(limited: false);
        var region = Assert.Single(engine.Entities.OfType<CameraLockTrigger>());
        engine.Camera.SetOrigin(192, 128, false);
        region.Spawn();
        engine.spawnedEntities.Remove(region);
        FinishSpawn(region);
        Assert.Equal(0, region.CameraEventSlotAddress);
        engine.Camera.SetOrigin(8, 128, false);
        Assert.False(region.TryRetireForCamera());
        region.PreThink();
        region.DoFrame();
        Assert.True(region.MarkedToRemove);
        Assert.True(region.KilledOnOffscreen);
    }

    [Fact]
    public void ThePreviousX3OwnerLeavesTheParticipantsBeforeItsSlotIsClaimedAgain()
    {
        PrepareCameraLocks(rows: []);
        var old = engine.AddCameraLockTrigger(new Box(383, 128, 32, 64), [], Vector.NULL_VECTOR).Target;
        var next = engine.AddCameraLockTrigger(new Box(736, 128, 32, 64), [], Vector.NULL_VECTOR).Target;
        engine.CompleteGameplaySpawns();
        engine.Camera.SetOrigin(256 + 128, 128, false);
        engine.NotifyCameraUpdated();
        Assert.True(old.Spawning);
        engine.CompleteGameplaySpawns();
        engine.Camera.SetOrigin(479 + 128, 128, false);
        engine.NotifyCameraUpdated();
        Assert.True(old.Alive);
        Assert.False(next.Spawning || next.Alive);
        old.PreThink();
        old.DoFrame();
        engine.Camera.SetOrigin(480 + 128, 128, false);
        engine.NotifyCameraUpdated();
        Assert.True(old.KilledOnOffscreen);
        Assert.False(old.MarkedToRemove || old.Alive || old.Spawning);
        Assert.Equal(0, old.CameraEventSlotAddress);
        Assert.True(next.Spawning);
        Assert.Equal(0x1D18, next.CameraEventSlotAddress);
        engine.CompleteGameplaySpawns();
        engine.NotifyCameraUpdated();
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1D18, 16, 16, OriginalGame.X3).Pool;
        Assert.False(pool.TryGetOwnedSlot(old.Index, out _));
        Assert.True(pool.TryGetOwnedSlot(next.Index, out var slot));
        Assert.Equal(0x1D18, slot.Address);
    }
}
