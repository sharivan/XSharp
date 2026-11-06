using XSharp.Engine;
using XSharp.Engine.Parity;
using XSharp.Serialization;
using Xunit;

namespace XSharp.Tests;

public sealed class ContentObjectSlotPoolTests
{
    [Theory]
    [InlineData(false)] [InlineData(true)]
    public void AllocationPolicyAndOwnershipSurviveSnapshotRestoration(bool native)
    {
        var pool = new ContentObjectSlotPool(0x1318, 64, 8, native);
        Assert.True(pool.TryAllocate(1, out var slot));
        Assert.Equal(native ? 0x1318 : 0, slot.Address);
        using var stream = new MemoryStream(); using var serializer = new BinarySerializer(stream);
        serializer.WriteObject(pool); stream.Position = 0;
        var restored = (ContentObjectSlotPool)serializer.ReadObject();
        Assert.Equal(native, restored.UsesNativeSlots);
        Assert.Throws<InvalidOperationException>(() => restored.TryAllocate(1, out _));
        restored.Release(1, (123.5, 100.25));
        Assert.True(restored.TryAllocate(2, out var reused));
        Assert.Equal(native ? new SnesObjectSlot(0x1318, 128, 64) : default, reused);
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
        byte[] memory = new byte[8192]; memory[0x1318] = 1;
        pool.ImportInitialState(memory);
        for (int owner = 0; owner < 7; owner++) Assert.True(pool.TryAllocate(owner, out _));
        Assert.False(pool.HasFree); Assert.False(pool.TryAllocate(1000, out _));
    }
}
