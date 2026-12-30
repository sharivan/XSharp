using System;
using System.Buffers.Binary;
using XSharp.Engine.Parity;
using Xunit;

namespace XSharp.Tests;

public sealed class X3ActorWindowClockTests
{
    [Theory]
    [InlineData(0, 64, 64, 288, 264, 412, 412)]
    [InlineData(1, 13, 64, 288, 452, 600, 600)]
    [InlineData(2, 13, 13, 269, 560, 778, 1140)]
    [InlineData(3, 96, 80, 304, 294, 458, 842)]
    [InlineData(4, 32, 32, 256, 294, 458, 842)]
    public void CameraWindowsWrapBeforeTheUpperEdge(byte kind, int mx, int my, int bottom,
        int outsideX, int outsideY, int inside)
    {
        foreach (ushort page in new ushort[] { 0x1118, 0x1100 })
        {
            void Check(int dx, int dy, bool expected, int clocks, int accesses)
            {
                var ram = new byte[8192];
                ushort x = unchecked((ushort)(30 + dx)), y = unchecked((ushort)(7 + dy));
                var service = new X3ActorWindowClock((X3WindowKind)kind, page, x, y, 30, 7, 13, 2);
                Assert.Equal(expected, service.Advance(ram, out int actual));
                Assert.Equal(page == 0x1100 ? clocks - accesses * 6 : clocks, actual);
                Assert.Equal(kind >= 2 && expected ? 1 : 0, ram[0xEA]);
            }
            Check(-mx, -my, true, inside, kind < 2 ? 2 : 4);
            Check(255 + mx, bottom - 1, true, inside, kind < 2 ? 2 : 4);
            Check(-mx - 1, 0, false, outsideX, kind < 2 ? 1 : 2);
            Check(256 + mx, 0, false, outsideX, kind < 2 ? 1 : 2);
            Check(0, -my - 1, false, outsideY, kind < 2 ? 2 : 3);
            Check(0, bottom, false, outsideY, kind < 2 ? 2 : 3);
        }
    }

    [Theory]
    [InlineData(0, 1)] [InlineData(2, 2)] [InlineData(4, 3)] [InlineData(6, 4)]
    [InlineData(8, 5)] [InlineData(10, 0)] [InlineData(128, 0)] [InlineData(255, 0)]
    public void LastFreeEntryPreservesOrderAndOverflowKeepsVisibility(byte selector, int group)
    {
        var ram = new byte[8192];
        ram[0xE8 + group] = 30;
        int offset = 0x700 + group * 64 + 60;
        foreach (ushort slot in new ushort[] { 0x1118, 0x0D18, 0x1218 })
        {
            var service = new X3ActorWindowClock(X3WindowKind.Ordinary, slot, 1, 1, 0, 0, 0, selector);
            Assert.True(service.Advance(ram, out int clocks));
            Assert.Equal((slot == 0x1218 ? 670 : 842) + (selector >= 128 ? 10 : 0), clocks);
        }
        Assert.Equal(32, ram[0xE8 + group]);
        Assert.Equal(0x1118, BinaryPrimitives.ReadUInt16LittleEndian(ram.AsSpan(offset)));
        Assert.Equal(0x0D18, BinaryPrimitives.ReadUInt16LittleEndian(ram.AsSpan(offset + 2)));
        Assert.Equal(0, BinaryPrimitives.ReadUInt16LittleEndian(ram.AsSpan(offset + 4)));
    }

    [Fact]
    public void VisibleReturnOnlyBranchLeavesTheQueueUntouched()
    {
        var ram = new byte[8192];
        var service = new X3ActorWindowClock(X3WindowKind.Ordinary, 0x1118, 0, 0, 0, 0, 0, 12);
        Assert.True(service.Advance(ram, out int clocks));
        Assert.Equal(600, clocks);
        Assert.Equal(new byte[8192], ram);
        Assert.Throws<NotSupportedException>(() => (service with { Priority = 14 }).Advance(ram, out _));
        Assert.Throws<ArgumentOutOfRangeException>(() => (service with { Kind = (X3WindowKind)5 }).Advance(ram, out _));
    }
}
