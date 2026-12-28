using XSharp.Engine.Parity;
using XSharp.Serialization;
using Xunit;

namespace XSharp.Tests;

public sealed class ContentObjectSlotPoolTests
{
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void AllocationPolicyAndOwnershipSurviveSnapshotRestoration(bool native)
    {
        var pool = new ContentObjectSlotPool(0x1318, 64, 8, native);
        Assert.True(pool.TryAllocate(1, out var slot));
        Assert.Equal(native ? 0x1318 : 0, slot.Address);
        using var stream = new MemoryStream();
        using var serializer = new BinarySerializer(stream);
        serializer.WriteObject(pool);
        stream.Position = 0;
        var restored = (ContentObjectSlotPool) serializer.ReadObject();
        Assert.Equal(native, restored.UsesNativeSlots);
        Assert.Equal(native ? 7 : int.MaxValue, restored.FreeCount);
        Assert.Throws<InvalidOperationException>(() => restored.TryAllocate(1, out _));
        restored.Release(1, (123.5, 100.25));
        Assert.Equal(native ? 8 : int.MaxValue, restored.FreeCount);
        Assert.True(restored.TryAllocate(2, out var reused));
        Assert.Equal(native ? new SnesObjectSlot(0x1318, 128, 64) : default, reused);
    }

    [Fact]
    public void PostClearDisplayWriteBelongsToReleasedSlotAndSurvivesOnlyUntilNormalClear()
    {
        var pool = new ContentObjectSlotPool(0x0D18, 64, 2, true);
        Assert.True(pool.TryAllocate(0, out _));
        Assert.True(pool.TryAllocate(1, out _));
        pool.WriteRetainedWord(0, 0x0E, 0xFEFF);
        pool.WriteRetainedWord(1, 0x0E, 0x5580);
        pool.Release(0, (99.25, 32.5), 0x81);
        pool.Release(0, (0, 0));
        pool.Release(-1, (0, 0), 0x40);
        Assert.Equal(1, pool.FreeCount);
        Assert.True(pool.TryAllocate(2, out var reused));
        Assert.Equal(new SnesObjectSlot(0x0D18, 64, 128), reused);
        Assert.Equal(0x0081, pool.ReadRetainedWord(2, 0x0E));
        Assert.Equal(0x5580, pool.ReadRetainedWord(1, 0x0E));
        pool.Release(2, (0, 0));
        Assert.True(pool.TryAllocate(3, out _));
        Assert.Equal(0, pool.ReadRetainedWord(3, 0x0E));
    }

    [Fact]
    public void LiveTransferPreservesRecordAndRejectsDuplicateOrUnownedSuccessors()
    {
        var pool = new ContentObjectSlotPool(0x0D18, 64, 15, true);
        Assert.True(pool.TryAllocate(3, out var original));
        Assert.True(pool.TryAllocate(4, out _));
        pool.WriteRetainedWord(3, 0x0E, 0xAB81);
        Assert.False(pool.TryTransferOwner(3, 4));
        Assert.False(pool.TryTransferOwner(3, -1));
        Assert.False(pool.TryTransferOwner(-1, 5));
        Assert.False(pool.TryTransferOwner(6, 5));
        Assert.True(pool.TryTransferOwner(3, 5));
        pool.Release(3, (0, 0));
        using var stream = new MemoryStream();
        using var serializer = new BinarySerializer(stream);
        serializer.WriteObject(pool);
        stream.Position = 0;
        var restored = (ContentObjectSlotPool) serializer.ReadObject();
        Assert.Equal(13, restored.FreeCount);
        Assert.False(restored.TryGetOwnedSlot(3, out _));
        Assert.True(restored.TryGetOwnedSlot(5, out var current));
        Assert.Equal(original, current);
        Assert.Equal(0xAB81, restored.ReadRetainedWord(5, 0x0E));
        restored.Release(5, (0, 0));
        Assert.Equal(14, restored.FreeCount);
    }

    [Fact]
    public void IndexedSmallEffectAllocationSurvivesRestoreAndDoesNotStealAnotherSlot()
    {
        var pool = new ContentObjectSlotPool(0x1928, 32, 31, true);
        Assert.True(pool.TryAllocateAt(10, 30, out var last));
        Assert.Equal(0x1CE8, last.Address);
        Assert.True(pool.IsVacant(0));
        Assert.False(pool.IsVacant(30));
        Assert.False(pool.TryAllocateAt(11, 30, out _));
        Assert.Throws<InvalidOperationException>(() => pool.TryAllocateAt(10, 1, out _));
        Assert.Throws<ArgumentOutOfRangeException>(() => pool.TryAllocateAt(11, 31, out _));
        Assert.Throws<ArgumentOutOfRangeException>(() => pool.IsVacant(-1));
        using var stream = new MemoryStream();
        using var serializer = new BinarySerializer(stream);
        serializer.WriteObject(pool);
        stream.Position = 0;
        var restored = (ContentObjectSlotPool) serializer.ReadObject();
        Assert.False(restored.IsVacant(30));
        restored.Release(10, (89.75, 304.5));
        Assert.True(restored.TryAllocate(11, out var first));
        Assert.Equal(new SnesObjectSlot(0x1928, 0, 0), first);
        Assert.True(restored.TryAllocateAt(12, 30, out var reused));
        Assert.Equal(new SnesObjectSlot(0x1CE8, 192, 128), reused);
    }

    [Fact]
    public void PartialImportRetainsOnlyVacantRecordsWithoutChangingOwnership()
    {
        const int first = 0xE68;
        var pool = new ContentObjectSlotPool(first, 64, 15, true);
        var ram = new byte[8192];
        ram[first + 4] = 133;
        ram[first + 7] = 88;
        ram[first + 64 + 1] = 2; // Nonzero lifecycle word despite a zero low byte.
        ram[first + 64 + 4] = 63;
        ram[first + 128 + 4] = 91;
        pool.RestoreVacantRecords(ram);
        Assert.Equal(15, pool.FreeCount);
        Assert.True(pool.TryAllocate(0, out var firstSlot));
        Assert.Equal(new SnesObjectSlot(first, 133, 88), firstSlot);
        Assert.True(pool.TryAllocate(1, out var secondSlot));
        Assert.Equal(new SnesObjectSlot(first + 64, 0, 0), secondSlot);
        pool.WriteRetainedByte(0, 20, 42);
        ram[first + 4] = 12;
        ram[first + 128 + 4] = 99;
        pool.RestoreVacantRecords(ram);
        Assert.True(pool.TryGetOwnedSlot(0, out var stillOwned));
        Assert.Equal(firstSlot, stillOwned);
        Assert.Equal(42, pool.ReadRetainedByte(0, 20));
        Assert.True(pool.TryAllocate(2, out var thirdSlot));
        Assert.Equal(new SnesObjectSlot(first + 128, 99, 0), thirdSlot);
        Assert.Equal(12, pool.FreeCount);
        Assert.Throws<ArgumentException>(() => pool.RestoreVacantRecords(new byte[8191]));
        Assert.Throws<InvalidOperationException>(() => pool.ImportInitialState(ram));
        var ordinary = new ContentObjectSlotPool(first, 64, 15, false);
        Assert.Throws<InvalidOperationException>(() => ordinary.RestoreVacantRecords(ram));
    }

    [Fact]
    public void RestoredOwnerKeepsItsExactAddressAndReleasesNormally()
    {
        var pool = new ContentObjectSlotPool(0xE68, 64, 15, true);
        var record = new byte[64];
        record[0] = 1;
        record[4] = 86;
        record[7] = 211;
        Assert.True(pool.TryRestoreOwner(77, 0xEA8, record));
        Assert.False(pool.TryRestoreOwner(78, 0xEA8, record));
        Assert.False(pool.TryRestoreOwner(77, 0xE68, record));
        Assert.Throws<ArgumentException>(() => pool.TryRestoreOwner(78, 0xEA9, record));
        Assert.True(pool.TryGetOwnedSlot(77, out var restored));
        Assert.Equal(new SnesObjectSlot(0xEA8, 86, 211), restored);
        Assert.True(pool.TryAllocate(88, out var first));
        Assert.Equal(0xE68, first.Address);
        pool.Release(77, (10.5, 12.25));
        Assert.True(pool.TryAllocate(99, out var recycled));
        Assert.Equal(new SnesObjectSlot(0xEA8, 128, 64), recycled);
    }

    [Fact]
    public void TriadAdmissionCountsOnlyVacantX3WeaponRecords()
    {
        var pool = new ContentObjectSlotPool(0x10D8, 64, 9, true);
        var memory = new byte[8192];
        for (int i = 0; i < 6; i++) memory[0x10D8 + i * 64] = 1;
        pool.ImportInitialState(memory);
        Assert.Equal(3, pool.FreeCount);
        Assert.True(pool.TryAllocate(42, out var slot));
        Assert.Equal(0x1258, slot.Address);
        Assert.Equal(2, pool.FreeCount);
        pool.Release(42, (0, 0));
        Assert.Equal(3, pool.FreeCount);
    }

    [Fact]
    public void OrdinaryContentCanExceedEveryOriginalPoolWithoutClaimingNativeIdentities()
    {
        var pool = new ContentObjectSlotPool(0x1818, 32, 40, false);
        for (int owner = 0; owner < 1000; owner++)
        {
            Assert.True(pool.HasFree);
            Assert.True(pool.TryAllocate(owner, out var slot));
            Assert.Equal(default, slot);
        }
        Assert.Throws<InvalidOperationException>(() => pool.ImportInitialState(new byte[8192]));
    }

    [Fact]
    public void OriginalCompatibilityRetainsCapacityAndOpaqueInitialOccupancy()
    {
        var pool = new ContentObjectSlotPool(0x1318, 64, 8, true);
        byte[] memory = new byte[8192];
        memory[0x1318] = 1;
        pool.ImportInitialState(memory);
        for (int owner = 0; owner < 7; owner++)
            Assert.True(pool.TryAllocate(owner, out _));
        Assert.False(pool.HasFree);
        Assert.False(pool.TryAllocate(1000, out _));
    }

    [Fact]
    public void RetainedNativeDataSurvivesSaveRestorationAndDoesNotApplyToUnlimitedContent()
    {
        var pool = new ContentObjectSlotPool(0x1318, 64, 8, true);
        pool.TryAllocate(4, out _);
        pool.WriteRetainedWord(4, 0x1A, 0x0280);
        pool.WriteRetainedByte(4, 0x39, 21);
        using var stream = new MemoryStream();
        using var serializer = new BinarySerializer(stream);
        serializer.WriteObject(pool);
        stream.Position = 0;
        var restored = (ContentObjectSlotPool) serializer.ReadObject();
        Assert.Equal(0x0280, restored.ReadRetainedWord(4, 0x1A));
        Assert.Equal(21, restored.ReadRetainedByte(4, 0x39));
        restored.Release(4, (0, 0));
        restored.TryAllocate(5, out _);
        Assert.Equal(21, restored.ReadRetainedByte(5, 0x39));
        var unlimited = new ContentObjectSlotPool(0x1318, 64, 8, false);
        unlimited.TryAllocate(4, out _);
        Assert.Throws<InvalidOperationException>(() => unlimited.ReadRetainedByte(4, 0x39));
        Assert.Throws<InvalidOperationException>(() => unlimited.WriteRetainedWord(4, 0x1A, 0));
    }
}
