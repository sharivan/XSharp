using System;
using System.Buffers.Binary;
using XSharp.Engine.Parity;
using Xunit;

namespace XSharp.Tests;

public sealed class X3SweepServiceClockTests
{
    [Fact]
    public void EmptyVehicleGatesBeforeItsController()
    {
        Assert.Equal(96, X3SweepServiceClock.EmptyVehicle(0));
        Assert.Throws<NotSupportedException>(() => X3SweepServiceClock.EmptyVehicle(1));
        Assert.Throws<NotSupportedException>(() => X3SweepServiceClock.EmptyVehicle(128));
    }

    [Theory]
    [InlineData(0, 1007, 1024, 1023, 500)]
    [InlineData(0, 1008, 1024, 1008, 468)]
    [InlineData(0, 1009, 1024, 1009, 468)]
    [InlineData(0, 65519, 0, 65535, 500)]
    [InlineData(0, 65520, 0, 65520, 468)]
    [InlineData(0, 32751, 0, 32751, 468)]
    [InlineData(0, 32752, 0, 32768, 500)]
    [InlineData(0, 65535, 16, 15, 500)]
    [InlineData(1, 1007, 1024, 1007, 244)]
    [InlineData(64, 1008, 1024, 1008, 244)]
    [InlineData(255, 65535, 16, 65535, 244)]
    public void CorrectionDependsOnThePostContactWord(byte blocked, ushort y, ushort limit,
        ushort final, int clocks)
    {
        Assert.Equal(final, X3SweepServiceClock.FinishPlayer(blocked, y, limit, out int work));
        Assert.Equal(clocks, work);
    }

    private static void Put(byte[] ram, int index, int value) =>
        BinaryPrimitives.WriteUInt16LittleEndian(ram.AsSpan(index), unchecked((ushort)value));

    [Theory]
    [InlineData(0x09D8, 0, 0)]
    [InlineData(0x0CC8, -96, -96)]
    [InlineData(0x0D18, 96, 96)]
    [InlineData(0x1098, 255, 224)]
    [InlineData(0x1318, 256, 225)]
    [InlineData(0x14D8, 32767, -32768)]
    [InlineData(0x17E8, -1, 1)]
    public void PendingAnchorAppliesOnce(int owner, int dx, int dy)
    {
        var ram = new byte[8192];
        Put(ram, 0x1F42, owner);
        Put(ram, 0x1E5D, 1394);
        Put(ram, 0x1E60, 1024);
        Put(ram, owner + 5, 1394 + dx);
        Put(ram, owner + 8, 1024 + dy);
        Put(ram, owner + 18, 0x0704);
        Put(ram, owner + 20, 0x0B00);
        ram[0x1E9C] = 129;
        ram[0x1E9F] = 127;
        var expected = (byte[])ram.Clone();
        Put(expected, 0x1F42, 0);
        Put(expected, 0x1E9D, 0x0704 - dx);
        Put(expected, 0x1EA0, 0x0B00 - dy);

        Assert.Equal(568, X3SweepServiceClock.ApplyScrollAnchor(ram));
        Assert.Equal(expected, ram);
        Assert.Equal(148, X3SweepServiceClock.ApplyScrollAnchor(ram));
        Assert.Equal(expected, ram);
    }

    [Theory]
    [InlineData(0x1FEB)]
    [InlineData(0x4000)]
    [InlineData(0x7F00)]
    [InlineData(0xFFFF)]
    public void UnavailableTargetDoesNotClearTheRequest(int owner)
    {
        var ram = new byte[8192];
        Put(ram, 0x1F42, owner);
        var expected = (byte[])ram.Clone();
        Assert.Throws<NotSupportedException>(() => X3SweepServiceClock.ApplyScrollAnchor(ram));
        Assert.Equal(expected, ram);
    }
}
