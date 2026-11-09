using XSharp.Engine.Parity;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed class SnesObjectSlotPoolTests
{
    [Fact]
    public void AllocationPreservesFractionsAndRejectsOccupiedRoutineWords()
    {
        var pool = new SnesObjectSlotPool(0x10D8, 64, 8);
        var memory = new byte[8192];
        memory[0x10D9] = 2;
        memory[0x111C] = 192; memory[0x111F] = 98;
        pool.ImportInitialState(memory);
        Assert.True(pool.TryAllocate(1, out var slot));
        Assert.Equal(0x1118, slot.Address);
        Assert.Equal(new Vector(FixedSingle.FromPixelsAndSubPixels(123, 192), FixedSingle.FromPixelsAndSubPixels(45, 98)), slot.ApplyFractions((123, 45)));
        Assert.Throws<InvalidOperationException>(() => pool.TryAllocate(1, out _));
        Assert.Throws<InvalidOperationException>(() => pool.ImportInitialState(memory));
        var origin = new Vector(FixedSingle.FromPixelsAndSubPixels(230, 64), FixedSingle.FromPixelsAndSubPixels(19, 128));
        pool.Release(1, origin);
        Assert.True(pool.TryAllocate(2, out var reused));
        Assert.Equal(slot.Address, reused.Address);
        Assert.Equal(origin, reused.ApplyFractions((230, 19)));
    }

    [Fact]
    public void PoolsAreBoundedAndImportMustPrecedeAllocation()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new SnesObjectSlotPool(-1, 64, 8));
        Assert.Throws<ArgumentOutOfRangeException>(() => new SnesObjectSlotPool(8190, 64, 8));
        Assert.Throws<ArgumentOutOfRangeException>(() => new SnesObjectSlotPool(0, 8, 1));
        var pool = new SnesObjectSlotPool(0x1818, 32, 1);
        Assert.True(pool.TryAllocate(0, out _)); Assert.False(pool.HasFree);
        Assert.False(pool.TryAllocate(1, out _));
        Assert.Throws<InvalidOperationException>(() => pool.ImportInitialState(new byte[8192]));
    }
}
