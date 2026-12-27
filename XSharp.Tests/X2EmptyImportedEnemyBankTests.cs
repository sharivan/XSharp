using System.Buffers.Binary;
using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Parity;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private (Fishern Fish, CameraEventSpawner Scanner, byte[] Ram) PrepareX2ImportedBank(bool originalSlots)
    {
        PrepareX2CameraPool(originalSlots);
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.CurrentStage))!.SetValue(engine, (ushort)3);
        Prepare(typeof(Fishern));
        Target();
        var fish = engine.Entities.Create<Fishern>(new { Origin = new Vector(100, 100) }).Target;
        fish.Place();
        StartX2SlotImporter();

        var ram = new byte[8192];
        ram[0x1FAD] = 3;
        ram[0xD1] = ram[0xD2] = 4;
        ram[0x9D9] = ram[0x1E59] = 2;
        ram[0x1E58] = 1;
        ram[0x9DB] = 2;
        ram[0x9FF] = 18;
        Write(0x1E5D, engine.Camera.Left.Floor());
        Write(0x1E60, engine.Camera.Top.Floor());
        Write(0x1E7A, engine.Camera.Left.Floor());
        Write(0x1E7C, engine.Camera.Top.Floor());
        // The vacant record in the original still has a Fishern selector,
        // an old event link and two nonzero subpixels.
        ram[0xD22] = 0x19;
        Write(0xD24, 0xFA3E);
        X2RecycledBytes(ram, 0x0D18, 231, 45);
        return (fish, Assert.Single(engine.Entities.OfType<CameraEventSpawner>()), ram);

        void Write(int address, int value) =>
            BinaryPrimitives.WriteUInt16LittleEndian(ram.AsSpan(address), (ushort)value);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void X2EmptyImportedEnemyBankWaitsForReentryAndPreservesOtherEventScans(bool pending)
    {
        // Sea Canthller starts after the fish have retired. All fifteen
        // type-3 headers are zero through sample 201. A new full scan would
        // give four extra $04:9419 decisions on update 20.
        var (fish, scanner, ram) = PrepareX2ImportedBank(true);
        if (pending)
        {
            scanner.OnCameraUpdated();
            Assert.True(fish.Spawning);
        }
        var marker = engine.Entities.Create<ColumnPlacementProbe>(new { Origin = new Vector(100, 112) }).Target;
        marker.Place();
        engine.RestoreX2EnemySlots(ram);
        engine.RestartImportedCameraEvents([], ram);
        Assert.True(marker.Spawning);
        Assert.False(fish.Alive || fish.Spawning || fish.MarkedToRemove);
        Assert.False(engine.spawnedEntities.Contains(fish));
        Assert.True(fish.SpawnOnNear && fish.SpawnOnCameraColumn);

        // First stay still, then move right through four 32-pixel bands.
        for (int offset = 0; offset <= 128; offset += 8)
        {
            engine.Camera.SetOrigin(128 + offset, 128, false);
            scanner.OnCameraUpdated();
            Assert.False(fish.Spawning);
        }
        // The first pixel back to the left exposes column 96 again.
        engine.Camera.SetOrigin(255, 128, false);
        scanner.OnCameraUpdated();
        Assert.True(fish.Spawning);
        Assert.Equal(new SnesObjectSlot(0x0D18, 231, 45).ApplyFractions((100, 100)), fish.Origin);
    }

    [Theory]
    [InlineData(true, 0x0D18, 1)] // Newly admitted, not initialized
    [InlineData(true, 0x1099, 2)] // Last record, high byte only
    [InlineData(true, 0x00D2, 2)] // READY
    [InlineData(true, 0x09D9, 0)] // Uninitialized player
    [InlineData(true, 0x1E59, 0)] // Camera still starting
    [InlineData(true, 0x1E7C, 1)] // Viewport has just moved
    [InlineData(true, 0x1FAD, 4)] // Different stage
    [InlineData(false, 0x0D18, 0)] // Unrestricted host
    public void X2EmptyImportedEnemyBankRequiresAnActiveSynchronizedStart(bool originalSlots, int address, byte value)
    {
        var (fish, _, ram) = PrepareX2ImportedBank(originalSlots);
        ram[address] = value;
        engine.RestoreX2EnemySlots(ram);
        engine.RestartImportedCameraEvents([], ram);
        Assert.True(fish.Spawning);
    }
}
