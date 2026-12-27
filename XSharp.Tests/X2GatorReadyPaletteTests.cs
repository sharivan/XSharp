using XSharp.Engine.Entities;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void X2GatorReadyKeepsVacantPaletteSlotsFreeUntilTheCameraReentersTheBand(bool warmed)
    {
        var sunset = WarmGatorSunset(true);
        var actor = X2TestPalette(0x22, 128, 512, 48, 4, 16, 6);
        var scanner = Assert.Single(engine.Entities.OfType<CameraEventSpawner>());
        if (warmed)
        {
            scanner.RestartScan();
            engine.CompleteGameplaySpawns();
            Assert.True(actor.Alive);
            Assert.Equal(0x1818, actor.CameraEventSlotAddress);
        }
        var ram = GatorSunsetSlot();
        ram[0x1E58] = 1;
        ram[0x1E59] = 2;
        GatorWord(ram, 0x1E7C, 512);
        // Stale type bytes in a free record are not evidence of a live owner.
        ram[0x1822] = 0x33;
        ram[0x1823] = 0x22;
        engine.RestoreX2Palettes(ram, opening: true);
        engine.RestartImportedCameraEvents([], ram);
        Assert.False(actor.Alive || actor.Spawning);
        Assert.True(sunset.Alive);
        Assert.Equal(0x1D18, sunset.CameraEventSlotAddress);
        var effects = SnesObjectPoolController.GetOrCreate(engine, 0x1818, 32, 40);
        Assert.True(effects.Pool.IsVacant(0));

        // During Gator Capsule's jump a dust owner holds $1818. The
        // upward band at state 202 includes Y=512 for the first time.
        var effect = SpawnTestController<StageClockProbe>();
        engine.spawnedEntities.Remove(effect);
        Assert.True(effects.TryReserveUntilDeath(effect, out var first));
        Assert.Equal(0x1818, first.Address);
        engine.Camera.SetOrigin(78 + 128, 544 + 128, false);
        scanner.OnCameraUpdated();
        Assert.False(actor.Alive || actor.Spawning);
        engine.Camera.SetOrigin(83 + 128, 543 + 128, false);
        scanner.OnCameraUpdated();
        Assert.True(actor.Spawning);
        Assert.Equal(0x1838, actor.CameraEventSlotAddress);
        engine.CompleteGameplaySpawns();
        TickPalette(actor);
        Assert.Equal(0, actor.Remaining);
        TickPalette(actor);
        Assert.Equal(4, actor.Remaining);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void X2CameraRestartDoesNotInferVacantReadyPalettesFromAnotherTaskOrAnOccupiedBank(bool occupied)
    {
        WarmGatorSunset(true);
        var actor = X2TestPalette(0x22, 128, 512, 48, 4, 16, 6);
        var ram = GatorSunsetSlot();
        ram[0x1E58] = 1;
        ram[0x1E59] = 2;
        GatorWord(ram, 0x1E7C, 512);
        if (occupied)
        {
            ram[0x1818] = 1;
            ram[0x1822] = 0x33;
        }
        else ram[0xD3] = 0;
        engine.RestartImportedCameraEvents([], ram);
        Assert.True(actor.Spawning);
    }
}
