using XSharp.Engine.Parity;
using XSharp.Gameplay.X2;
using Xunit;

namespace XSharp.Tests;

public sealed class X2WeaponHudTests
{
    // $D5D1..D6D0 on X2 USA, excluding the 128-clock dispatch.
    // Both callers enter the HUD at the same tick. The extra work
    // crosses horizontal refresh before the first object list.
    [Theory]
    [InlineData(2, 0x40, 5242)]
    [InlineData(4, 0x41, 5614)]
    [InlineData(6, 0x47, 5272)]
    [InlineData(8, 0x48, 5258)]
    [InlineData(10, 0x49, 5630)]
    [InlineData(12, 0x50, 5274)]
    [InlineData(14, 0x58, 5290)]
    [InlineData(16, 0x5B, 5662)]
    [InlineData(16, 0x5C, 5726)]
    [InlineData(20, 0xDC, 5726)]
    [InlineData(20, 0xFF, 5726)]
    public void ActiveWeaponUsesItsOwnSegmentCount(byte weapon, byte stock, int work)
    {
        var memory = X2SpriteHudTests.State(32, 32, life: 26, maximum: 26, enabled: false);
        var other = X2SpriteCommandClock.PrepareFromMain(new(), memory, [0, 0, 0, 0, 0, 0]);
        memory[0x1F23] = 0;
        memory[0xA0B] = weapon;
        memory[0x1FB9 + weapon] = stock;
        var pass = X2SpriteCommandClock.PrepareFromMain(new(), memory, [0, 0, 0, 0, 0, 0]);
        Assert.Equal(other.HudEntry, pass.HudEntry);
        Assert.Equal(other.Work.IntrinsicMasterCycles - 1164 + work, pass.Work.IntrinsicMasterCycles);
        var expected = new SnesNtscCpuClock();
        expected.AdvanceCpuWork(42 + 46 + 640 + 46 + 286 + 46 + 10396 - 1164 + work);
        Assert.Equal(expected.MasterCycles, pass.ListsEntry);
        Assert.Equal(stock, memory[0x1FB9 + weapon]);
    }

    [Theory]
    [InlineData(0, 0)]
    [InlineData(0, 1)]
    [InlineData(0, 22)]
    [InlineData(2, 16)]
    [InlineData(6, 16)]
    public void UnsupportedBarLeavesTheIncomingClockUntouched(byte mode, byte weapon)
    {
        var memory = X2SpriteHudTests.State(32, 32, enabled: false);
        memory[0x1F23] = mode;
        memory[0xA0B] = weapon;
        var clock = new SnesNtscCpuClock();
        Assert.Throws<NotSupportedException>(() =>
            X2SpriteCommandClock.PrepareFromMain(clock, memory, [0, 0, 0, 0, 0, 0]));
        Assert.Equal(0, clock.MasterCycles);
    }
}
