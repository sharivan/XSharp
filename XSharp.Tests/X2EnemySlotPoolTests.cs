using XSharp.Engine.Parity;
using XSharp.Math.Fixed.Geometry;
using XSharp.Serialization;
using Xunit;

namespace XSharp.Tests;

public sealed class X2EnemySlotPoolTests
{
    [Fact]
    public void NativeAllocationRetainsUnusedFractionsRespectsOpaqueOccupancyAndFailsWhenFull()
    {
        byte[] memory = new byte[8192];
        memory[0xD18] = 1;
        memory[0xD58 + 4] = 123;
        memory[0xD58 + 7] = 227;
        // A zero flag with a nonzero routine word is not free in $00:DAE5.
        memory[0xD98 + 1] = 2;
        var pool = new SnesObjectSlotPool(0xD18, 64, 15);
        pool.ImportInitialState(memory);
        Assert.True(pool.TryAllocate(50, out var first));
        Assert.Equal(new SnesObjectSlot(0xD58, 123, 227), first);
        Assert.Equal(new Vector(5784.48046875, 120.88671875), first.ApplyFractions((5784, 120)));
        Assert.True(pool.TryAllocate(51, out var second));
        Assert.Equal(0xDD8, second.Address);
        for (int index = 0; index < 11; index++)
            Assert.True(pool.TryAllocate(100 + index, out _));
        Assert.False(pool.HasFree);
        Assert.False(pool.TryAllocate(200, out _));
        Assert.Throws<InvalidOperationException>(() => pool.TryAllocate(50, out _));
        pool.Release(50, (1000.25, -0.5));
        Assert.True(pool.TryAllocate(201, out var reused));
        Assert.Equal(new SnesObjectSlot(0xD58, 64, 128), reused);
        Assert.Throws<InvalidOperationException>(() => pool.ImportInitialState(memory));
    }

    [Fact]
    public void SavingPreservesOwnershipFreeSlotsFractionsAndTheOneTimeImportGuard()
    {
        byte[] memory = new byte[8192];
        memory[0x1318] = 1;
        var pool = new SnesObjectSlotPool(0x1318, 64, 8);
        pool.ImportInitialState(memory);
        Assert.True(pool.TryAllocate(1, out var first));
        Assert.Equal(0x1358, first.Address);
        using var stream = new MemoryStream();
        using var serializer = new BinarySerializer(stream);
        serializer.WriteObject(pool);
        serializer.WriteObject(first);
        stream.Position = 0;
        var restored = (SnesObjectSlotPool) serializer.ReadObject();
        Assert.Equal(first, (SnesObjectSlot) serializer.ReadObject());
        foreach (var value in new[] { pool, restored })
        {
            value.Release(1, (200.5, 100.25));
            Assert.True(value.TryAllocate(2, out var slot));
            Assert.Equal(new SnesObjectSlot(0x1358, 128, 64), slot);
            Assert.Throws<InvalidOperationException>(() => value.ImportInitialState(memory));
        }
    }
}
