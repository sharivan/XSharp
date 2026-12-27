using XSharp.Engine.Entities;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(0, 0x1548)]
    [InlineData(15, 0x1518)]
    public void X2GatorRestoresOneScrollOwnerBeforeTheFirstRecoveryAllocation(int index, ushort next)
    {
        var (scroll, shake) = WarmGatorScenery();
        engine.UseOriginalObjectSlots = true;
        var ram = GatorReady();
        ushort address = (ushort)(0x1518 + index * 48);
        if (index != 0)
        {
            ram.AsSpan(0x1518, 48).CopyTo(ram.AsSpan(address));
            ram.AsSpan(0x1518, 48).Clear();
            ram[address + 1] = 2;
        }
        ram[next + 4] = 64;
        ram[next + 7] = 192;
        engine.RestoreX2Scenery(ram);
        engine.RestoreX2Scenery(ram);
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1518, 48, 16).Pool;
        Assert.Equal(15, pool.FreeCount);
        Assert.True(pool.TryGetOwnedSlot(scroll.Index, out var source));
        Assert.Equal(address, source.Address);
        Assert.Equal(address, scroll.CameraEventSlotAddress);
        Assert.Equal(0, shake.CameraEventSlotAddress);
        Assert.False(pool.TryGetOwnedSlot(shake.Index, out _));
        Assert.True(pool.TryAllocate(1000, out var item));
        Assert.Equal(next, item.Address);
        Assert.Equal(new Vector(111.25, 159.75), item.ApplyFractions((111, 159)));
        scroll.Kill();
        Assert.Equal(0, scroll.CameraEventSlotAddress);
        Assert.Equal(15, pool.FreeCount);
        Assert.True(pool.IsVacant(index));
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void X2GatorImportLeavesConflictingOrAmbiguousScrollSlotsAlone(bool conflicting)
    {
        var (scroll, _) = WarmGatorScenery();
        engine.UseOriginalObjectSlots = true;
        var pool = SnesObjectPoolController.GetOrCreate(engine, 0x1518, 48, 16).Pool;
        var ram = GatorReady();
        if (conflicting)
            Assert.True(pool.TryAllocate(1000, out _));
        else
            ram.AsSpan(0x1518, 48).CopyTo(ram.AsSpan(0x1548));
        engine.RestoreX2Scenery(ram);
        Assert.Equal(0, scroll.CameraEventSlotAddress);
        Assert.False(pool.TryGetOwnedSlot(scroll.Index, out _));
        Assert.Equal(conflicting, pool.TryGetOwnedSlot(1000, out _));
        Assert.Equal(conflicting ? 15 : 16, pool.FreeCount);
    }
}
