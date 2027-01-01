using System.Buffers.Binary;
using XSharp.Engine.Parity;
using XSharp.Gameplay.X2;
using Xunit;

namespace XSharp.Tests;

public sealed class X2GateAdmissionTests
{
    private static byte[] Ready()
    {
        byte[] ram = new byte[0x20000];
        ram[0x30] = 2;
        ram[0x31] = ram[0x1F28] = 1;
        ram[0xD0] = 2;
        ram[0xD1] = ram[0xD2] = 4;
        ram[0x9CE] = ram[0x9CB] = ram[0x9CF] = 255;
        ram[0x9D6] = 0x49;
        ram[0x9D7] = 0xBF;
        ReadOnlySpan<byte> buttons = [0x40, 0x80, 0x20, 8, 4, 1];
        buttons.CopyTo(ram.AsSpan(0xFFC0));
        return ram;
    }

    [Theory]
    [InlineData(1925189248, 1, 0, 1925437656, true, 1925458026)]
    [InlineData(1925549370, 0, 0, 1925795020, false, 1925810852)]
    [InlineData(1925902586, 0, 0, 1926152384, true, 1926168230)]
    [InlineData(2441951430L, 1, 1, 2442188902L, false, 2442209250L)]
    [InlineData(2442306028L, 0, 0, 2442546258L, true, 2442562104L)]
    [InlineData(2442666100L, 1, 1, 2442903626L, false, 2442923974L)]
    public void HatchConsumesOneDisplayAndReusesTheRestoredController(long start, byte full, byte player,
        long nmi, bool afterLoad, long actors)
    {
        var ram = Ready();
        ram[0xA1] = full;
        ram[0xA2] = player;
        ram[0xA9] = 0x40; // Raw Y, mapped previously to A.
        ram[0xA0E] = 0x80;
        var clock = SnesNtscCpuClock.FromNonInterlacedPowerOn(start);
        var result = X2LockedFallStageTasks.AdmitGateDisplay(clock, ram, 0x8180);
        Assert.Equal(nmi, result.NmiEntry);
        Assert.Equal(afterLoad, result.InterruptedLoad);
        Assert.Equal(actors, clock.MasterCycles);
        Assert.Equal(0x8180, Word(0xA8));
        Assert.Equal(0x4000, Word(0xAA));
        Assert.Equal(0x8180, Word(0xAC));
        Assert.Equal(0x8180, Word(0xA0E));
        Assert.Equal(0x80, Word(0xA10));
        Assert.Equal(0x8100, Word(0xA12));
        Assert.Equal(0x3D86, Word(0x9D6));
        Assert.Equal(afterLoad ? 0x8103 : 0x8100, Word(0x2FD));
        Assert.Equal(3, Word(0x30));
        Assert.Equal(0, Word(0xA1));
        Assert.Equal(0, ram[0x9CB]);
        Assert.Equal(0, ram[0x9CF]);
        Assert.Equal(255, ram[0x9CE]);

        ushort Word(int address) => BinaryPrimitives.ReadUInt16LittleEndian(ram.AsSpan(address));
    }

    [Theory]
    [InlineData(0, 0x385A)]
    [InlineData(8, 8)]
    [InlineData(40, 40)]
    public void GateInterruptLeavesTheLastTileLengthOrItsOwnReturnByte(byte last, int expected)
    {
        var ram = Ready();
        ram[0x2EC] = 0x5A;
        ram[0x2ED] = 0xC3;
        if (last != 0)
        {
            ram[0xF000] = ram[0xF044] = 0x80;
            ram[0xF003] = 64;
            ram[0xF047] = last;
            ram[0xA6] = (byte) (72 + last);
        }
        var clock = SnesNtscCpuClock.FromNonInterlacedPowerOn(1925902586);
        X2LockedFallStageTasks.AdmitGateDisplay(clock, ram, 0);
        Assert.Equal(expected, BinaryPrimitives.ReadUInt16LittleEndian(ram.AsSpan(0x2EC)));
        Assert.Equal(0, BinaryPrimitives.ReadUInt16LittleEndian(ram.AsSpan(0xA6)));
        Assert.Equal(last, ram[0xF047]);
    }

    [Fact]
    public void AnIncompleteRowCannotConsumeTheNextHatchDisplay()
    {
        var ram = Ready();
        ram[0xF000] = 0x80;
        ram[0xF003] = 8;
        ram[0xA6] = 11;
        var original = (byte[]) ram.Clone();
        var clock = SnesNtscCpuClock.FromNonInterlacedPowerOn(1925902586);
        Assert.Throws<ArgumentException>(() => X2LockedFallStageTasks.AdmitGateDisplay(clock, ram, 0));
        Assert.Equal(1925902586, clock.MasterCycles);
        Assert.Equal(original, ram);
    }

    [Theory]
    [InlineData(true, 2, 0)]
    [InlineData(false, 2, 30)]
    [InlineData(true, 0, 0)]
    public void GateConsumesAtMostOneReadyPairAndWrapsTheCursorAndAck(bool ready, byte written, byte cursor)
    {
        var ram = Ready();
        ram[0x9D3] = written;
        ram[0x9D4] = 30;
        ram[0xFFFE] = 255;
        ram[0x9A2 + 30] = 0x37;
        var clock = SnesNtscCpuClock.FromNonInterlacedPowerOn(1896954598);
        var next = X2LockedFallStageTasks.AdmitGateDisplay(clock, ram, 0, ready);
        Assert.Equal(1897205754, next.NmiEntry);
        Assert.Equal(written, ram[0x9D3]);
        Assert.Equal(cursor, ram[0x9D4]);
        Assert.Equal(ready ? 0 : 255, ram[0xFFFE]);
        Assert.Equal(0x37, ram[0x9A2 + 30]);
        if (ready)
            Assert.Equal(1897221964, clock.MasterCycles);
        else
            Assert.True(clock.MasterCycles < 1897221964);
    }

    [Theory]
    [InlineData(0, 0, true)]
    [InlineData(0, 2, null)]
    [InlineData(1, 2, false)]
    [InlineData(2, 32, true)]
    public void GateRequiresValidCursorsAndTheRequestedPortBit(byte read, byte written, bool? ready)
    {
        var ram = Ready();
        ram[0x9D4] = read;
        ram[0x9D3] = written;
        var original = (byte[]) ram.Clone();
        var clock = SnesNtscCpuClock.FromNonInterlacedPowerOn(1896954598);
        Assert.Throws<NotSupportedException>(() => X2LockedFallStageTasks.AdmitGateDisplay(clock, ram, 0, ready));
        Assert.Equal(1896954598, clock.MasterCycles);
        Assert.Equal(original, ram);
    }

    [Theory]
    [InlineData(0x30)]
    [InlineData(0x90)]
    [InlineData(0xA4)]
    [InlineData(0xA7)]
    [InlineData(0x9CE)]
    [InlineData(0x1F28)]
    [InlineData(0x1F63)]
    public void AForeignPassCannotConsumeTheDisplay(int offset)
    {
        var ram = Ready();
        ram[offset] ^= 1;
        var original = (byte[]) ram.Clone();
        var clock = SnesNtscCpuClock.FromNonInterlacedPowerOn(1925902586);
        Assert.Throws<NotSupportedException>(() => X2LockedFallStageTasks.AdmitGateDisplay(clock, ram, 0));
        Assert.Equal(1925902586, clock.MasterCycles);
        Assert.Equal(original, ram);
    }
}
