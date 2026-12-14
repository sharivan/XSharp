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
