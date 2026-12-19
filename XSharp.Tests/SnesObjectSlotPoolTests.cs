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
        memory[0x111C] = 192;
        memory[0x111F] = 98;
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
        Assert.True(pool.TryAllocate(0, out _));
        Assert.False(pool.HasFree);
        Assert.False(pool.TryAllocate(1, out _));
        Assert.Throws<InvalidOperationException>(() => pool.ImportInitialState(new byte[8192]));
    }

    [Fact]
    public void ReusedSlotsRetainProjectileVelocityAndTimerButReleaseClearsLifecycleAndAnimationFlags()
    {
        var pool = new SnesObjectSlotPool(0x1318, 64, 1);
        Assert.True(pool.TryAllocate(1, out var initial));
        pool.WriteRetainedWord(1, 0x1A, 0xFD80);
        pool.WriteRetainedByte(1, 0x39, 63);
        pool.WriteRetainedWord(1, 0x0E, 0xABCD);
        pool.Release(1, (123.5, 45.25));
        var residue = pool.VacantRecord(0);
        Assert.Equal(64, residue.Length);
        Assert.Equal(0x80, residue[4]);
        Assert.Equal(0x40, residue[7]);
        Assert.Equal(0xFD, residue[0x1B]);
        Assert.True(pool.TryAllocate(2, out var reused));
        Assert.True(pool.VacantRecord(0).IsEmpty);
        Assert.Equal(initial.Address, reused.Address);
        Assert.Equal(0xFD80, pool.ReadRetainedWord(2, 0x1A));
        Assert.Equal(63, pool.ReadRetainedByte(2, 0x39));
        Assert.Equal(0, pool.ReadRetainedWord(2, 0x0E));
        Assert.Equal(1, pool.ReadRetainedWord(2, 0));
        Assert.Throws<InvalidOperationException>(() => pool.ReadRetainedByte(1, 0x39));
    }

    [Fact]
    public void RetainedFieldsCannotCrossSlotsOrReleaseAnOwnedAllocation()
    {
        var pool = new SnesObjectSlotPool(0x1318, 64, 2);
        pool.TryAllocate(1, out _);
        pool.TryAllocate(2, out _);
        pool.WriteRetainedByte(2, 63, 19);
        Assert.Throws<ArgumentOutOfRangeException>(() => pool.WriteRetainedWord(1, 63, 0x1234));
        Assert.Throws<ArgumentOutOfRangeException>(() => pool.ReadRetainedByte(1, 64));
        Assert.Throws<ArgumentOutOfRangeException>(() => pool.ReadRetainedWord(1, -1));
        Assert.Throws<ArgumentOutOfRangeException>(() => pool.WriteRetainedByte(1, 0, 0));
        Assert.Throws<ArgumentOutOfRangeException>(() => pool.WriteRetainedWord(1, 3, 0));
        Assert.Throws<ArgumentOutOfRangeException>(() => pool.ReadRetainedByte(-2, 0x1A));
        Assert.Equal(19, pool.ReadRetainedByte(2, 63));
        Assert.False(pool.HasFree);
    }
}
