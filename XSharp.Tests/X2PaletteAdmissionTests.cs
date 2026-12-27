using XSharp.Engine.Entities;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Fact]
    public void X2PaletteAdmissionRetainsTheDuplicateUntilAfterPlayerEffectsAllocate()
    {
        PrepareX2PaletteStage(true);
        var existing = X2TestPalette(0x20, 200, 128, 120, 12, 4, 6);
        var slots = SnesObjectPoolController.GetOrCreate(engine, 0x1818, 32, 40);
        Assert.True(slots.TryReserveUntilDeath(existing, out var first));
        existing.CameraEventSlotAddress = first.Address;
        existing.Spawn();
        engine.CompleteGameplaySpawns();
        TickPalette(existing);
        TickPalette(existing);
        Assert.Equal(12, existing.Remaining);

        var different = X2TestPalette(0x1F, 204, 128, 108, 8, 4, 6);
        var duplicate = X2TestPalette(0x20, 208, 128, 120, 12, 4, 6);
        Assert.Single(engine.Entities.OfType<CameraEventSpawner>()).OnCameraUpdated();
        engine.CompleteGameplaySpawns();
        Assert.Equal(0x1838, different.CameraEventSlotAddress);
        Assert.Equal(0x1858, duplicate.CameraEventSlotAddress);
        Assert.False(duplicate.MarkedToRemove);
        // $00:DA97 runs during the player update before $01:F1C6 scans the pool.
        Assert.True(slots.Pool.TryAllocate(5000, out var effect));
        Assert.Equal(0x1878, effect.Address);
        different.PreThink();
        duplicate.PreThink();
        engine.AdvanceAfterCameraControllers(false);
        Assert.True(duplicate.MarkedToRemove);
        Assert.False(existing.MarkedToRemove || different.MarkedToRemove);
        Assert.Equal(11, existing.Remaining);
        Assert.Equal(0, different.Remaining);
        Assert.True(slots.Pool.TryAllocate(5001, out var reused));
        Assert.Equal(0x1858, reused.Address);
        engine.AdvanceAfterCameraControllers(false);
        Assert.Equal(8, different.Remaining);
    }

    [Fact]
    public void X2PaletteAdmissionScansOccupiedPeersInSmallSlotOrder()
    {
        PrepareX2PaletteStage(true);
        var lower = X2TestPalette(0x20, 200, 128, 120, 12, 4, 6);
        var higher = X2TestPalette(0x20, 212, 128, 120, 12, 4, 6);
        Assert.Single(engine.Entities.OfType<CameraEventSpawner>()).OnCameraUpdated();
        engine.CompleteGameplaySpawns();
        Assert.Equal(0x1818, lower.CameraEventSlotAddress);
        Assert.Equal(0x1838, higher.CameraEventSlotAddress);
        lower.PreThink();
        higher.PreThink();
        engine.AdvanceAfterCameraControllers(false);
        Assert.True(lower.MarkedToRemove);
        Assert.False(higher.MarkedToRemove);
        Assert.Equal(0, higher.Remaining);
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1818, 32, 40).Pool;
        Assert.True(pool.IsVacant(0));
        Assert.False(pool.IsVacant(1));
    }
}
