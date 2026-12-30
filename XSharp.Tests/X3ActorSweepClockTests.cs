using System;
using XSharp.Engine.Parity;
using Xunit;

namespace XSharp.Tests;

public sealed class X3ActorSweepClockTests
{
    [Theory]
    [InlineData(0, 9, 40)]
    [InlineData(1, 12, 40)]
    [InlineData(2, 8, 40)]
    [InlineData(3, 16, 40)]
    [InlineData(4, 15, 40)]
    [InlineData(5, 40, 174)]
    [InlineData(6, 16, 114)]
    [InlineData(7, 3, 114)]
    public void TheEarlyAndLatePassesPayTheirOwnDispatch(int pool, int size, int additional)
    {
        var records = new ulong[8];
        foreach (int index in new[] { 0, size - 1 })
        {
            records[pool] = 1UL << index;
            Assert.Equal(28292 + additional, X3ActorSweepClock.CpuMasterCycles(records));
        }
        records[pool] = (1UL << size) - 1;
        Assert.Equal(28292 + size * additional, X3ActorSweepClock.CpuMasterCycles(records));
        records[pool]++;
        Assert.Throws<ArgumentOutOfRangeException>(() => X3ActorSweepClock.CpuMasterCycles(records));
    }

    [Theory]
    [InlineData(0, 0, 4908)]
    [InlineData(1, 0, 4948)]
    [InlineData(2, 1, 4988)]
    [InlineData(511, 4095, 5748)]
    public void TheLatePassReadsTheUpdatedOccupants(ulong weapons, ulong companions, int extra)
    {
        ulong[] visits = [1, 0, 0, 0, 1UL << 14, 0, 0, 0];
        Assert.Equal(28372 + extra, X3ActorSweepClock.CpuMasterCycles(visits, [weapons, companions]));
    }

    [Fact]
    public void ASecondPassHasTwoIndependentActivityMasks()
    {
        var empty = new ulong[8];
        Assert.Throws<ArgumentException>(() => X3ActorSweepClock.CpuMasterCycles(empty, [0]));
        Assert.Throws<ArgumentException>(() => X3ActorSweepClock.CpuMasterCycles(empty, [0, 0, 0]));
        Assert.Throws<ArgumentOutOfRangeException>(() => X3ActorSweepClock.CpuMasterCycles(empty, [512, 0]));
        Assert.Throws<ArgumentOutOfRangeException>(() => X3ActorSweepClock.CpuMasterCycles(empty, [0, 4096]));
        Assert.Equal(28292, X3ActorSweepClock.CpuMasterCycles(empty, default));
    }

    [Fact]
    public void EverySlotIsVisitedEvenWithoutAnActiveActor()
    {
        Assert.Equal(28292, X3ActorSweepClock.CpuMasterCycles(new ulong[8]));
        Assert.Equal(39818, X3ActorSweepClock.CpuMasterCycles(
            [0x1FF, 0xFFF, 0xFF, 0xFFFF, 0x7FFF, 0xFFFFFFFFFF, 0xFFFF, 7]));
        Assert.Throws<ArgumentException>(() => X3ActorSweepClock.CpuMasterCycles(new ulong[7]));
        Assert.Throws<ArgumentException>(() => X3ActorSweepClock.CpuMasterCycles(new ulong[9]));
    }
}
