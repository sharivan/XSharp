using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Logical;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(true, 0, 128)]
    [InlineData(true, 64, 0)]
    [InlineData(false, 0, 0)]
    public void X2ItemTracerCameraAdmissionKeepsTheSelectedSlotsSubpixels(bool bounded, int subX, int subY)
    {
        PrepareX2PaletteStage(bounded);
        var home = new Vector(32, 128);
        var target = engine.Entities.Create<ItemTracerTarget>(new { Origin = home }).Target;
        target.Place();

        // Basic Movements 1428..1429 has $3B in the ninth small slot at
        // (32, 808.5). Move the same placement to the local test camera.
        var slots = bounded ? SnesObjectPoolController.GetOrCreate(engine, 0x1818, 32, 40).Pool : null;
        if (slots != null)
        {
            var ram = new byte[8192];
            ram[0x1918 + 4] = (byte)subX;
            ram[0x1918 + 7] = (byte)subY;
            slots.RestoreVacantRecords(ram);
            for (int i = 0; i < 8; i++)
                Assert.True(slots.TryAllocate(1000 + i, out _));
        }
        Assert.Single(engine.Entities.OfType<CameraEventSpawner>()).OnCameraUpdated();
        var expected = home + new Vector(subX / 256.0, subY / 256.0);
        Assert.True(target.Spawning);
        Assert.Equal(bounded ? 0x1918 : 0, target.CameraEventSlotAddress);
        Assert.Equal(expected, target.Origin);

        engine.CompleteGameplaySpawns();
        Assert.True(target.Alive);
        Assert.Equal(expected, target.Origin);
        Assert.Equal(home, target.ProximitySpawnOrigin);
        target.Kill();
        Assert.Equal(0, target.CameraEventSlotAddress);
        if (slots != null)
        {
            Assert.True(slots.TryAllocate(2000, out var reused));
            Assert.Equal(0x1918, reused.Address);
            Assert.Equal(expected, reused.ApplyFractions(home));
        }
    }
}
