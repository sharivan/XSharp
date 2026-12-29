using XSharp.Engine.Parity;
using Xunit;

namespace XSharp.Tests;

public sealed class X3ChargeSpillTests
{
    [Fact]
    public void TheOpeningStoreTargetsTheNextVacantRecordWithoutAllocatingIt()
    {
        var pool = new ContentObjectSlotPool(0x0B48, 32, 12, true);
        Assert.True(pool.TryAllocate(17, out _));
        pool.WriteRetainedByte(17, 31, 8);
        Assert.Throws<ArgumentOutOfRangeException>(() => pool.WriteRetainedByte(17, 0x33, 14));
        Assert.True(pool.TryWriteNextVacantByte(17, 19, 14));
        Assert.Equal(8, pool.ReadRetainedByte(17, 31));
        Assert.Equal(14, pool.VacantRecord(1)[19]);
        Assert.Equal(11, pool.FreeCount);
        Assert.True(pool.TryAllocate(2, out var slot));
        Assert.Equal(0x0B68, slot.Address);
        Assert.Equal(14, pool.ReadRetainedByte(2, 19));
        Assert.False(pool.TryWriteNextVacantByte(17, 19, 16));
        Assert.Equal(14, pool.ReadRetainedByte(2, 19));
        Assert.False(pool.TryWriteNextVacantByte(2, 0, 16));
        Assert.False(pool.TryWriteNextVacantByte(2, 14, 16));
        Assert.False(pool.TryWriteNextVacantByte(2, -1, 16));
        Assert.False(pool.TryWriteNextVacantByte(2, 32, 16));
        Assert.False(pool.TryWriteNextVacantByte(54, 19, 16));
        Assert.False(pool.TryWriteNextVacantByte(-1, 19, 16));
        pool.Release(17, (1, 2));
        Assert.False(pool.TryWriteNextVacantByte(17, 19, 16));
    }

    [Fact]
    public void TheSpillCannotCrossAnOccupiedRecordOrTheEndOfThePool()
    {
        var pool = new ContentObjectSlotPool(0x0B48, 32, 12, true);
        var ram = new byte[8192];
        ram[0x0B68] = 255;
        ram[0x0B68 + 19] = 1;
        pool.ImportInitialState(ram);
        Assert.True(pool.TryAllocate(1, out _));
        Assert.False(pool.TryWriteNextVacantByte(1, 19, 14));
        Assert.True(pool.TryAllocateAt(2, 11, out _));
        Assert.False(pool.TryWriteNextVacantByte(2, 19, 14));
        var unlimited = new ContentObjectSlotPool(0x0B48, 32, 12, false);
        Assert.True(unlimited.TryAllocate(17, out _));
        Assert.False(unlimited.TryWriteNextVacantByte(17, 19, 14));
    }
}
