using System.Buffers.Binary;
using System.IO.Compression;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Items;
using XSharp.Engine.Entities.Logical;
using XSharp.Engine.Graphics;
using XSharp.Engine.IO;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private static byte[] ReadStageMarkerRow(string clip, int index)
    {
        using var trace = new GZipStream(File.OpenRead(Path.Combine(NativeLevelAnimationTests.Root,
            "docs", "parity", "penguin-stage-" + clip, "native", "scene.bin.gz")), CompressionMode.Decompress);
        byte[] ram = new byte[8192];
        for (int i = 0; i <= index; i++)
            trace.ReadExactly(ram);
        return ram;
    }

    private (X1StageSlotMarker Marker, SnesObjectPoolController Slots) PrepareStageSlotMarker()
    {
        PrepareEventSpawning();
        var type = typeof(X1StageSlotMarker);
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] = new(type) { Called = true };
        var package = LevelPackage.Read(Path.Combine(NativeLevelAnimationTests.Root,
            "XSharp.LevelSandbox", "Assets", "Levels", "X1", "08.xlevel"));
        engine.UseOriginalObjectSlots = false;
        X1StageSlotMarker.PlaceNative(engine, package);
        Assert.Empty(engine.Entities.OfType<X1StageSlotMarker>());
        engine.UseOriginalObjectSlots = true;
        X1StageSlotMarker.PlaceNative(engine, package);
        var marker = Assert.Single(engine.Entities.OfType<X1StageSlotMarker>());
        Assert.Equal(0xFACF, marker.EventLink);
        Assert.Equal(new Vector(3008, 640), marker.Origin);
        return (marker, SnesObjectPoolController.GetOrCreate(engine, 0x1628, 48, 16));
    }

    [Fact]
    public void X1StageMarkerOccupiesTheFirstFreeItemSlotWithoutAnItemHandler()
    {
        var (marker, slots) = PrepareStageSlotMarker();
        var camera = Assert.Single(engine.Entities.OfType<CameraEventSpawner>());
        void Scan(byte[] ram)
        {
            int Word(int address) => BinaryPrimitives.ReadUInt16LittleEndian(ram.AsSpan(address));
            engine.Camera.SetOrigin(Word(0x1E4D) + 128, Word(0x1E50) + 128, false);
            camera.OnCameraUpdated();
        }
        void Compare(byte[] ram)
        {
            for (int i = 0; i < 48; i++)
                Assert.Equal(ram[0x1628 + i], slots.Pool.ReadRetainedByte(marker.Index, i));
        }

        // Frame 81 is the last vacant record. Only the observed camera
        // crossing admits the marker. Its first dispatch follows admission.
        var before = ReadStageMarkerRow("post-capsule", 81);
        slots.Pool.RestoreVacantRecords(before);
        Scan(before);
        Assert.False(marker.Spawning);
        Assert.Equal(16, slots.Pool.FreeCount);
        var admission = ReadStageMarkerRow("post-capsule", 82);
        Scan(admission);
        Assert.True(marker.Spawning);
        FinishSpawn(marker);
        Assert.Equal(0x1628, marker.CameraEventSlotAddress);
        Assert.False(marker.CheckTouchingEntities || marker.KillOnOffscreen);
        Compare(admission);
        marker.PreThink();
        marker.DoFrame();
        marker.PostThink();
        Compare(ReadStageMarkerRow("post-capsule", 83));

        Scan(ReadStageMarkerRow("ride-armor", 0));
        marker.PreThink();
        marker.DoFrame();
        marker.PostThink();
        Assert.True(marker.Alive && !marker.MarkedToRemove);
        Assert.Equal(15, slots.Pool.FreeCount);
        Compare(ReadStageMarkerRow("ride-armor", 604));
    }

    [Fact]
    public void X1StageMarkerImportRequiresTheEventLinkAndPreservesNextPickupAllocation()
    {
        var (marker, slots) = PrepareStageSlotMarker();
        var ram = ReadStageMarkerRow("ride-armor", 0);
        slots.Pool.RestoreVacantRecords(ram);
        foreach (int offset in new[] { 0, 1, 2, 3, 5, 8, 10, 11, 12 })
        {
            ram[0x1628 + offset] ^= 1;
            X1DropImport.Restore(engine, ram, SpawnImportedActor);
            Assert.False(marker.Alive || marker.Spawning);
            Assert.Equal(16, slots.Pool.FreeCount);
            ram[0x1628 + offset] ^= 1;
        }
        X1DropImport.Restore(engine, ram, SpawnImportedActor);
        X1DropImport.Restore(engine, ram, SpawnImportedActor);
        Assert.True(marker.Alive && !marker.Spawning);
        Assert.Empty(engine.Entities.OfType<Item>());
        Assert.Equal(0x1628, marker.CameraEventSlotAddress);
        Assert.Equal(new Vector(3008, FixedSingle.FromSubpixels(640 * 256 + 71)), marker.Origin);
        Assert.Equal(15, slots.Pool.FreeCount);

        // The next type-0 admission is selector $0B, at $1658. It inherits
        // that slot's fractions, independent of the retained marker.
        engine.PlayerProfile = PlayerProfile.X1Strict;
        engine.UpdatePlayerPhysicsBeforeActors = true;
        PrepareFacingSprite<HeartTank>("X Weapons", "HeartTank", 44);
        var camera = Assert.Single(engine.Entities.OfType<CameraEventSpawner>());
        // Translate the placement and both camera samples by whole screens.
        const int dx = 4864, dy = 512;
        var heart = engine.AddHeartTank((5260 - dx, 692 - dy));
        void Scan(byte[] sample)
        {
            int Word(int address) => BinaryPrimitives.ReadUInt16LittleEndian(sample.AsSpan(address));
            engine.Camera.SetOrigin(Word(0x1E4D) + 128 - dx, Word(0x1E50) + 128 - dy, false);
            camera.OnCameraUpdated();
        }
        Scan(ReadStageMarkerRow("ride-armor", 222));
        Assert.False(heart.Spawning || heart.Alive);
        var next = ReadStageMarkerRow("ride-armor", 223);
        Assert.Equal(0x0B, next[0x1658 + 10]);
        Scan(next);
        Assert.True(heart.Spawning);
        Assert.True(slots.Pool.TryGetOwnedSlot(heart.Index, out var pickup));
        Assert.Equal(0x1658, pickup.Address);
        Assert.Equal(next[pickup.Address + 4], pickup.FractionX);
        Assert.Equal(next[pickup.Address + 7], pickup.FractionY);
        Assert.Equal(pickup.ApplyFractions(new Vector(5260 - dx, 692 - dy)), heart.Origin);
        Assert.Equal(14, slots.Pool.FreeCount);
    }
}
