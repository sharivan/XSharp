using System.Buffers.Binary;
using XSharp.Engine.Parity;
using XSharp.Gameplay.X2;
using Xunit;

namespace XSharp.Tests;

public sealed class X2GateHoldTests
{
    private static ushort Word(byte[] bytes, int address) =>
        BinaryPrimitives.ReadUInt16LittleEndian(bytes.AsSpan(address));

    private static void Put(byte[] bytes, int address, int value) =>
        BinaryPrimitives.WriteUInt16LittleEndian(bytes.AsSpan(address), (ushort) value);

    private static (byte[] Ram, byte[] Image) Before(byte life, byte ticks, int cell, byte color = 2)
    {
        byte[] ram = new byte[0x20000];
        byte[] image = new byte[0x180000];
        ram.AsSpan(0x1F25, 6).Fill(1);
        Put(ram, 0x9C2, 0xE000);
        ram[0x9C4] = 0x16;
        Put(ram, 0x1E5D, 0x1C00);
        Put(ram, 0x1E60, 0x2FF);
        ram[0x1FD1] = 16;
        const int x = 0x9D8;
        ram[x + 1] = 2;
        ram[x + 2] = 0x18;
        Put(ram, x + 5, 0x1C88);
        Put(ram, x + 8, 0x329);
        ram[x + 0x11] = 0x62;
        ram[x + 0x17] = 0x9B;
        Put(ram, x + 0x1C, 0xFF40);
        ram[x + 0x1E] = 64;
        Put(ram, x + 0x20, 0xA153);
        ram[x + 0x27] = life;
        ram[x + 0x57] = 0x5C;
        ram[x + 0x69] = 64;
        ram[x + 0x6A] = 8;
        ram[x + 0x6E] = 1;
        ram[x + 0xA2] = 32;
        ram[x + 0xA4] = 27;
        if (ticks != 0)
        {
            ram[x + 0x58] = 6;
            ram[x + 0x5A] = ticks;
            ram[x + 0x5B] = 2;
            ram[x + 0x82] = color;
        }
        if (cell >= 0)
        {
            ram[x + 0xA5] = 1;
            const int slot = 0xB48;
            Put(ram, slot, 0x01FF);
            ram[slot + 10] = 1;
            ram[slot + 15] = (byte)(cell == 21 ? 128 : 0);
            ram[slot + 16] = 4;
            ram[slot + 17] = 0x64;
            ram[slot + 18] = 2;
            ram[slot + 19] = 1;
            Put(ram, slot + 20, 0xD3A5 + cell * 3);
            ram[slot + 22] = 0x70;
            ram[slot + 23] = (byte)(128 | cell);
        }

        // Two different one-row programs, with and without a destination bias.
        const int bank = 6 * 0x8000;
        Put(image, bank + 0x2F88, 0x136);
        Put(image, bank + 0x17A + 0x100, 0x9000);
        Put(image, bank + 0x17A + 0x136, 0x9010);
        foreach (int row in new[] { 0, 1 })
        {
            int descriptor = bank + 0x1000 + 16 * row;
            image[descriptor] = 16;
            Put(image, descriptor + 1, 0x9800 + 32 * row);
            image[descriptor + 3] = (byte)(0x90 - 0x10 * row);
            image.AsSpan(5 * 0x8000 + 0x1800 + 32 * row, 32).Fill((byte)(0x41 + row));
        }
        return (ram, image);
    }

    [Theory]
    [InlineData(2, 0, -1, 2, 16836)]
    [InlineData(16, 0, -1, 2, 16848)]
    [InlineData(16, 1, -1, 2, 22408)]
    [InlineData(16, 2, 21, 2, 19770)]
    [InlineData(16, 1, 20, 2, 25162)]
    [InlineData(16, 1, 19, 0, 25164)]
    [InlineData(16, 1, 21, 0, 25272)]
    [InlineData(4, 1, 20, 2, 25150)]
    public void TheLockStopsMovementButKeepsThePaletteAndEffectPass(byte life, byte ticks,
        int cell, byte color, int work)
    {
        var (ram, image) = Before(life, ticks, cell, color);
        var clock = new SnesNtscCpuClock();
        var expected = new SnesNtscCpuClock();
        expected.AdvanceCpuWork(work);
        X2LockedFallStageTasks.HoldGatePlayer(clock, ram, image);
        Assert.Equal(expected.MasterCycles, clock.MasterCycles);
        Assert.Equal(1, ram[0x9CC]);
        Assert.Equal(0x1C88, Word(ram, 0x9FA));
        Assert.Equal(0x329, Word(ram, 0x9FC));
        Assert.Equal(0xFF40, Word(ram, 0x9F4));
        Assert.Equal(0x0800, Word(ram, 0xA01));
        Assert.Equal(life <= 4 ? 30 : 0, ram[0xA4B]);
        Assert.Equal(ticks switch { 1 => 2, 2 => 1, _ => 0 }, ram[0xA32]);
        Assert.Equal(ticks == 1 ? 1 : 0, ram[0xA2]);
        Assert.Equal(ticks == 1 ? color == 0 ? 0x42 : 0x41 : 0, ram[0x43F]);
        Assert.Equal(0, ram[0x41F]);
        Assert.Equal(0, ram[0x440]);
        Assert.Equal(cell < 0 ? 0 : 1, ram[0xEA]);
        if (cell < 0) return;
        int next = (cell + 1) % 22;
        Assert.Equal(0xB48, Word(ram, 0x780));
        Assert.Equal(0xD3A5 + next * 3, Word(ram, 0xB5C));
        Assert.Equal(128 | next, ram[0xB5F]);
        Assert.Equal(next == 21 ? 128 : 0, ram[0xB57]);
    }

    [Fact]
    public void APressStillStartsBothHorizontalTimersDuringTheHold()
    {
        var (ram, image) = Before(2, 0, -1);
        Put(ram, 0xA0E, 0x100);
        Put(ram, 0xA12, 0x100);
        var clock = new SnesNtscCpuClock();
        var expected = new SnesNtscCpuClock();
        expected.AdvanceCpuWork(17038);
        X2LockedFallStageTasks.HoldGatePlayer(clock, ram, image);
        Assert.Equal(expected.MasterCycles, clock.MasterCycles);
        Assert.Equal(0x1402, Word(ram, 0xA57));
        Assert.Equal(2, ram[0xA2C]);
        Assert.Equal(12, ram[0xA29]);
        Assert.Equal(1, ram[0xA2B]);
    }

    [Theory]
    [InlineData(0x10D8)]
    [InlineData(0x1318)]
    [InlineData(0x0CC8)]
    [InlineData(0x1F2B)]
    [InlineData(0x1F36)]
    [InlineData(0x0A7B)]
    public void AdditionalTasksNeedTheirOwnDispatch(int offset)
    {
        var (ram, image) = Before(2, 0, -1);
        ram[offset] = 1;
        var clock = new SnesNtscCpuClock();
        Assert.Throws<NotSupportedException>(() => X2LockedFallStageTasks.HoldGatePlayer(clock, ram, image));
        Assert.Equal(0, clock.MasterCycles);
    }
}
