using System.Buffers.Binary;
using XSharp.Engine.Entities;
using XSharp.Engine.Parity;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(2688, 256, 2688)] // right edge strictly below left - 64
    [InlineData(2688, 465, 2688)] // horizontal exit precedes the vertical test
    [InlineData(2240, 256, 2240)] // left edge equals left + 320
    [InlineData(2500, 465, 465)]  // bottom edge strictly below top - 64
    [InlineData(2500, -64, -64)]  // top edge equals top + 320
    public void X1RetiredRegionLeavesItsPointerAndTheLastAxisInTheSharedEvent(int x, int y, int tested)
    {
        var region = PrepareIntroLocks()[1];
        const int address = 0x1D38;
        var memory = new byte[8192];
        Convert.FromHexString("0102000050E64302C3000001C0FA0000").CopyTo(memory, address);
        engine.RestoreX1CameraLocks(memory);
        Assert.True(region.Alive);
        var pool = CameraEventSpawner.IntroEventSlots(engine).Pool;
        engine.Camera.SetOrigin(2687 + 128, 464 + 128, false);
        engine.NotifyCameraUpdated();
        Assert.True(region.Alive);
        Assert.False(pool.IsVacant(3));

        engine.Camera.SetOrigin(x + 128, y + 128, false);
        engine.NotifyCameraUpdated();
        Assert.False(region.Alive);
        Assert.True(region.KilledOnOffscreen);
        Assert.Equal(0, region.CameraEventSlotAddress);
        var expected = new byte[16];
        BinaryPrimitives.WriteUInt16LittleEndian(expected.AsSpan(4), 0xE650);
        BinaryPrimitives.WriteUInt16LittleEndian(expected.AsSpan(6), unchecked((ushort)(tested + 320)));
        BinaryPrimitives.WriteUInt16LittleEndian(expected.AsSpan(8), unchecked((ushort)(tested - 64)));
        memory.AsSpan(address + 10, 4).CopyTo(expected.AsSpan(10));
        Assert.Equal(expected, pool.VacantRecord(3).ToArray());
        Assert.True(pool.TryAllocateAt(1500, 3, out var next));
        Assert.Equal(expected[4], next.FractionX);
        Assert.Equal(expected[7], next.FractionY);
        Assert.Equal(0xFA, pool.ReadRetainedByte(1500, 13));
    }

    [Fact]
    public void X1RetiredRegionUsesItsOwnDirectoryEntryWhenTheColumnCreatedIt()
    {
        var region = PrepareIntroLocks()[0];
        var scanner = Assert.Single(engine.Entities.OfType<CameraEventSpawner>());
        engine.Camera.SetOrigin(2271 + 128, 256 + 128, false);
        scanner.OnCameraUpdated();
        engine.Camera.SetOrigin(2272 + 128, 256 + 128, false);
        scanner.OnCameraUpdated();
        engine.spawnedEntities.Remove(region);
        FinishSpawn(region);
        engine.Camera.SetOrigin(2624 + 128, 256 + 128, false);
        engine.NotifyCameraUpdated();
        var record = CameraEventSpawner.IntroEventSlots(engine).Pool.VacantRecord(1);
        Assert.Equal(0xE646, BinaryPrimitives.ReadUInt16LittleEndian(record[4..]));
        Assert.Equal(2944, BinaryPrimitives.ReadUInt16LittleEndian(record[6..]));
        Assert.Equal(2560, BinaryPrimitives.ReadUInt16LittleEndian(record[8..]));
        Assert.Equal(0, BinaryPrimitives.ReadUInt16LittleEndian(record[10..]));
    }

    [Fact]
    public void X1RetiredRegionResolvesTheStageDirectoryAndSharedTerminalRectangle()
    {
        int[] counts = [4, 8, 11, 25, 12, 11, 17, 14, 18, 15, 12, 17, 1];
        var addresses = new HashSet<ushort>();
        for (int stage = 0; stage < counts.Length; stage++)
        {
            var pointers = SnesObjectPoolController.X1RegionAddresses(stage);
            Assert.Equal(counts[stage], pointers.Length);
            foreach (ushort pointer in pointers)
                addresses.Add(pointer);
        }
        Assert.Equal(163, addresses.Count);
        Assert.Equal(0xECC6, SnesObjectPoolController.X1RegionAddresses(0x0B)[15]);
        Assert.Equal(0xECC6, SnesObjectPoolController.X1RegionAddresses(0x0B)[16]);
        Assert.Equal(0xECC6, SnesObjectPoolController.X1RegionAddresses(0x0C)[0]);
        Assert.True(SnesObjectPoolController.X1RegionAddresses(13).IsEmpty);
    }

    [Fact]
    public void X1RetiredRegionControllerReleasePreservesThePayloadAndClearsOnlyLifecycleWords()
    {
        var pool = new ContentObjectSlotPool(0x1D08, 16, 1, true);
        var record = new byte[] { 1, 2, 4, 8, 0x50, 0xE6, 0xC0, 0x0B, 0x40, 0x0A, 0, 1, 0xC0, 0xFA, 9, 10 };
        Assert.True(pool.TryRestoreOwner(12, 0x1D08, record));
        pool.ReleaseController(11);
        Assert.False(pool.IsVacant(0));
        pool.ReleaseController(12);
        record.AsSpan(0, 4).Clear();
        record.AsSpan(14, 2).Clear();
        Assert.Equal(record, pool.VacantRecord(0).ToArray());
    }
}
