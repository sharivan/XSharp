using System;
using XSharp.Engine.Parity;
using Xunit;

namespace XSharp.Tests;

public sealed class X3PaletteProgramClockTests
{
    private static X3PaletteProgramClock Sample(ushort x, ushort y, byte health = 1) =>
        new(0x1818, x, y, health, 256, 2943, 256, 1535, 4);

    [Theory]
    [InlineData(0, 255, 255, 366, 360)]
    [InlineData(128, 256, 256, 366, 360)]
    [InlineData(1, 255, 255, 656, 644)]
    [InlineData(1, 2943, 255, 718, 706)]
    [InlineData(1, 256, 255, 820, 808)]
    [InlineData(1, 2942, 1535, 882, 870)]
    public void GatePreservesTheLastTick(byte health, ushort x, ushort y, int cycles, int aligned)
    {
        var effect = Sample(x, y, health);
        // A stopped program cannot read beyond the current cursor.
        Assert.Equal((1, 0xFFFF), effect.Advance(1, 0xFFFF, [], out int work));
        Assert.Equal(cycles, work);
        Assert.Equal((1, 0xFFFF), (effect with { Page = 0x1900 }).Advance(1, 0xFFFF, [], out work));
        Assert.Equal(aligned, work);
    }

    [Theory]
    [InlineData(256, 256, 2, 1)]
    [InlineData(2942, 1534, 255, 254)]
    [InlineData(256, 1534, 0, 255)]
    public void RunningDecrementsOneByteBeforeTestingZero(ushort x, ushort y, byte timer, int next)
    {
        var clock = Sample(x, y, 0x81);
        Assert.Equal((next, 0x8000), clock.Advance(timer, 0x8000, [], out int work));
        Assert.Equal(1066, work);
    }

    [Theory]
    [InlineData(3, 2750, 2684)]
    [InlineData(4, 2992, 2926)]
    [InlineData(15, 5654, 5588)]
    [InlineData(16, 5896, 5830)]
    public void CopyLengthAndRelativeLoopContributeSeparately(byte count, int normal, int aligned)
    {
        var clock = Sample(600, 700) with { Count = count };
        byte[] program = [2, 0, 0, 9, 0, 0, 0, 0xF9, 0xFF];
        Assert.Equal((9, 0x8003), clock.Advance(1, 0x8000, program, out int work));
        Assert.Equal(normal, work);
        Assert.Equal((2, 0x8000), clock.Advance(1, 0x8003, program, out work));
        Assert.Equal(normal + 220, work);
        clock = clock with { Page = 0x1900 };
        Assert.Equal((9, 0x8003), clock.Advance(1, 0x8000, program, out work));
        Assert.Equal(aligned, work);
        Assert.Equal((2, 0x8000), clock.Advance(1, 0x8003, program, out work));
        Assert.Equal(aligned + 196, work);
    }

    [Fact]
    public void ATruncatedRecordCannotCompleteAWrite()
    {
        var clock = Sample(256, 256);
        Assert.Throws<NotSupportedException>(() => clock.Advance(1, 0x8000, [1, 0, 0], out _));
        Assert.Throws<NotSupportedException>(() => clock.Advance(1, 0x8000, [1, 0, 0, 0], out _));
        Assert.Throws<NotSupportedException>(() => clock.Advance(1, 0x8000, [1, 0, 0, 0, 1, 0], out _));
    }
}
