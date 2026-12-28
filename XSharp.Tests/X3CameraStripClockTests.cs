using System.Buffers.Binary;
using XSharp.Engine.Parity;
using Xunit;

namespace XSharp.Tests;

public sealed class X3CameraStripClockTests
{
    private static void SetLayer(byte[] memory, int layer, ushort x, ushort y, ushort oldX, ushort oldY)
    {
        memory[layer] = 1;
        BinaryPrimitives.WriteUInt16LittleEndian(memory.AsSpan(layer + 5), x);
        BinaryPrimitives.WriteUInt16LittleEndian(memory.AsSpan(layer + 8), y);
        BinaryPrimitives.WriteUInt16LittleEndian(memory.AsSpan(layer + 0x22), oldX);
        BinaryPrimitives.WriteUInt16LittleEndian(memory.AsSpan(layer + 0x24), oldY);
    }

    [Theory]
    [InlineData(0, 0, 0, 0, 1654, "")]
    [InlineData(7, 7, 0, 0, 1654, "")]
    [InlineData(0, 0, 8, 0, 29526, "4040")]
    [InlineData(8, 0, 0, 0, 29570, "4040")]
    [InlineData(0, 0, 65535, 0, 29570, "4040")]
    [InlineData(0, 0, 32768, 0, 29570, "4040")]
    [InlineData(8, 16, 0, 16, 30640, "4040")]
    [InlineData(0, 8, 0, 0, 35508, "40400808")]
    [InlineData(0, 0, 0, 8, 35464, "40400808")]
    [InlineData(224, 0, 224, 8, 35542, "08084040")]
    [InlineData(240, 0, 240, 8, 37614, "040440400404")]
    [InlineData(255, 255, 0, 0, 66644, "4040040440400404")]
    public void ActiveAxesMatchTheIndependentCpuVisits(
        ushort x, ushort y, ushort oldX, ushort oldY, int expected, string payloads)
    {
        foreach (int layer in new[] { 0x1E58, 0x1E98 })
        {
            var memory = new byte[8192];
            SetLayer(memory, layer, x, y, oldX, oldY);
            memory[0xA6] = 0xFF; // Stale cursor cannot choose a layout.
            var result = X3CameraStripClock.FromOrdinaryScan(memory);
            Assert.Equal(expected - (layer == 0x1E98 ? 22 : 0), result.CpuMasterCycles);
            Assert.Equal(Convert.FromHexString(payloads), result.Payloads);
            Assert.Equal(result.Payloads.Sum(b => b + 4), result.QueueBytes);
        }
    }

    [Fact]
    public void CrossingBothPlanesCanBeHeldOrAdmittedAtIdenticalQueueSizes()
    {
        var memory = new byte[8192];
        SetLayer(memory, 0x1E58, 8, 0, 7, 0);
        SetLayer(memory, 0x1E98, 0, 16, 8, 16);
        var work = X3CameraStripClock.FromOrdinaryScan(memory);
        Assert.Equal(0x110, work.QueueBytes);
        Assert.Equal(new byte[] { 64, 64, 64, 64 }, work.Payloads);
        memory[0x30] = 3;
        memory[0x36] = 0x3F;
        memory[0x37] = 1;
        memory[0xC3] = 0xB1;
        memory[0x9CE] = 255;
        memory[0x9FF] = 0x90;
        Convert.FromHexString("EF8D0324345CDD005C9C8B99").CopyTo(memory, 0x132);
        BinaryPrimitives.WriteUInt16LittleEndian(memory.AsSpan(0xA6), 0x110);
        var interrupted = X3TaskReturnClock.ResumeFromFinalCommandPoll(
            new(224 * 1364 + 1192, 1192, 224), memory, work.Payloads, new(0x4100), new(0x4100));
        var advance = X3TaskReturnClock.ResumeFromFinalCommandPoll(
            new(222 * 1364, 0, 222), memory, work.Payloads, new(0x4100));
        Assert.NotNull(interrupted.DiscardedPost);
        Assert.Null(advance.DiscardedPost);
        Assert.Equal(interrupted.NormalHandler.CpuMasterCycles, advance.NormalHandler.CpuMasterCycles);
        Assert.Equal((5, 800), (interrupted.NormalHandler.DmaTransfers, interrupted.NormalHandler.PayloadBytes));
        Assert.Equal((ushort)0, interrupted.NormalHandler.First.Pressed);
        Assert.Equal((ushort)0x4100, advance.NormalHandler.First.Pressed);
        Assert.Equal(0x110, BinaryPrimitives.ReadUInt16LittleEndian(memory.AsSpan(0xA6)));
    }

    [Fact]
    public void BothColumnsAndRowsKeepTheirProductionOrderAndCanBeSuspended()
    {
        var memory = new byte[8192];
        SetLayer(memory, 0x1E58, 24, 8, 16, 0);
        SetLayer(memory, 0x1E98, 224, 8, 216, 0);
        var work = X3CameraStripClock.FromOrdinaryScan(memory);
        Assert.Equal(0x250, work.QueueBytes);
        Assert.Equal(new byte[] { 64, 64, 60, 60, 12, 12, 64, 64, 8, 8, 64, 64 }, work.Payloads);
        memory[0x1F2B] = 1;
        var suspended = X3CameraStripClock.FromOrdinaryScan(memory);
        Assert.Empty(suspended.Payloads);
        Assert.Equal((0, 0), (suspended.CpuMasterCycles, suspended.QueueBytes));
        memory[0x1F2B] = 0;
        memory[0x1E99] = 8;
        Assert.Throws<NotSupportedException>(() => X3CameraStripClock.FromOrdinaryScan(memory));
        Assert.Throws<ArgumentException>(() => X3CameraStripClock.FromOrdinaryScan(memory.AsSpan(0, 8191)));
    }
}
