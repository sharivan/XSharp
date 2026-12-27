using System.Buffers.Binary;
using System.IO.Compression;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies.RayBit;
using XSharp.Engine.Graphics;
using XSharp.Engine.Parity;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private static byte[] X1CaveOpeningScene()
    {
        using var file = File.OpenRead(Path.Combine(NativeLevelAnimationTests.Root,
            "docs", "parity", "penguin-stage-cave", "native", "scene.bin.gz"));
        using var scene = new GZipStream(file, CompressionMode.Decompress);
        var ram = new byte[8192];
        scene.ReadExactly(ram);
        return ram;
    }

    private (RayBit Rabbit, CameraEventSpawner Scanner, byte[] Ram) PrepareX1ImportedBank(bool originalSlots)
    {
        PrepareEventSpawning();
        engine.UseOriginalObjectSlots = originalSlots;
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.CurrentStage))!.SetValue(engine, (ushort)8);
        PrepareFacingSprite<RayBit>("RayBit", "Idle", 12);
        var sheet = Get<List<SpriteSheet>>("spriteSheets")[Get<Dictionary<string, int>>("spriteSheetsByName")["RayBit"]];
        foreach (var name in new[] { "PreJumping", "Jumping", "Falling", "Shooting" })
            sheet.AddFrameSquence(name).AddFrame(new Box(0, 0, 8, 8), new Box(-4, -4, 8, 8));
        Get<Dictionary<string, int>>("precachedPalettesByName")["rayBitPalette"] = 0;
        Target();
        var rabbit = engine.Entities.Create<RayBit>(new
        {
            Origin = new Vector(100, 100),
            SpawnOnCameraColumn = true
        }).Target;
        rabbit.Place();

        var ram = X1CaveOpeningScene();
        // Translate the stationary viewport into the fixture world.
        Write(0x1E4D, engine.Camera.Left.Floor());
        Write(0x1E50, engine.Camera.Top.Floor());
        Write(0x1E6A, engine.Camera.Left.Floor());
        Write(0x1E6C, engine.Camera.Top.Floor());
        return (rabbit, Assert.Single(engine.Entities.OfType<CameraEventSpawner>()), ram);

        void Write(int address, int value) =>
            BinaryPrimitives.WriteUInt16LittleEndian(ram.AsSpan(address), (ushort)value);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void X1EmptyImportedEnemyBankWaitsForReentryAndPreservesOtherEventScans(bool pending)
    {
        // The saved Ray Bit selector and link survive retirement. The planted
        // bomb in the child bank does too. Neither owns an enemy record.
        var (rabbit, scanner, ram) = PrepareX1ImportedBank(true);
        Assert.Equal(0x51, ram[0xE72]);
        Assert.NotEqual(0, ram[0x14A8]);
        if (pending)
        {
            scanner.OnCameraUpdated();
            Assert.True(rabbit.Spawning);
        }
        var marker = engine.Entities.Create<ColumnPlacementProbe>(new { Origin = new Vector(100, 112) }).Target;
        marker.Place();
        // Exercise the retained fractions even when the checkpoint held slot zero.
        ram[0xE6C] = 147;
        ram[0xE6F] = 225;
        engine.RestartImportedCameraEvents([], ram);
        Assert.True(marker.Spawning);
        Assert.False(rabbit.Alive || rabbit.Spawning || rabbit.MarkedToRemove);
        Assert.False(engine.spawnedEntities.Contains(rabbit));
        Assert.True(rabbit.SpawnOnNear && rabbit.SpawnOnCameraColumn);

        for (int offset = 0; offset <= 128; offset += 8)
        {
            engine.Camera.SetOrigin(128 + offset, 128, false);
            scanner.OnCameraUpdated();
            Assert.False(rabbit.Spawning);
        }
        // When the column is exposed again, this is an ordinary new spawn.
        engine.Camera.SetOrigin(255, 128, false);
        scanner.OnCameraUpdated();
        Assert.True(rabbit.Spawning);
        Assert.Equal(0x0E68, rabbit.CameraEventSlotAddress);
        Assert.Equal(new SnesObjectSlot(0x0E68, 147, 225).ApplyFractions((100, 100)), rabbit.Origin);
    }

    [Theory]
    [InlineData(true, 0x0E68, 1)] // Newly admitted
    [InlineData(true, 0x11E9, 2)] // Last header, high byte only
    [InlineData(true, 0x00D2, 2)] // READY
    [InlineData(true, 0x0BA9, 0)] // Uninitialized player
    [InlineData(true, 0x1E49, 0)] // Camera still starting
    [InlineData(true, 0x1E6C, 1)] // Viewport has just moved
    [InlineData(true, 0x1F7A, 7)] // Different stage
    [InlineData(false, 0x0E68, 0)] // Unrestricted host
    public void X1EmptyImportedEnemyBankRequiresAnActiveSynchronizedStart(bool originalSlots, int address, byte value)
    {
        var (rabbit, _, ram) = PrepareX1ImportedBank(originalSlots);
        ram[address] = value;
        engine.RestartImportedCameraEvents([], ram);
        Assert.True(rabbit.Spawning);
    }
}
