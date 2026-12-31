using System.Buffers.Binary;
using XSharp.Engine.Parity;
using Xunit;

namespace XSharp.Tests;

public sealed class X3FragmentStartClockTests
{
    private readonly byte[] bank06 = new byte[0x8000];
    private readonly byte[] bank3F = new byte[0x8000];

    public X3FragmentStartClockTests()
    {
        bank06[0x3C33] = 1;
        bank06[0x34AC] = bank06[0x34AD] = 128;
        for (int i = 0; i < 4; ++i)
            bank06[0x26E3 + i] = (byte)(8 + i);
        for (int i = 0; i < 16; ++i)
        {
            bank06[0x5AE6 + i] = (byte)(16 + i);
            bank06[0x5AF6 + i] = (byte)(48 + i);
        }
        new byte[] { 0, 0x90, 0x3F }.CopyTo(bank3F, 3 * 16);
        bank3F[0x1008] = 0x20;
        new byte[] { 4, 0x80, 19 }.CopyTo(bank3F, 0x1020);
    }

    [Theory]
    [InlineData(true, false, false, 3188)]
    [InlineData(false, false, false, 3094)]
    [InlineData(true, false, true, 3328)]
    [InlineData(true, true, false, 2012)]
    [InlineData(true, true, true, 2152)]
    public void LaunchDrawsOnlyWhenTheSelectorAllowsMotion(bool ice, bool retained, bool palette, int expected)
    {
        byte[] slot = new byte[32];
        slot[0] = 1;
        slot[10] = ice ? (byte)0x37 : (byte)0x2B;
        slot[11] = retained ? (byte)0x84 : (byte)4;
        slot[17] = palette ? (byte)0xE0 : (byte)0x66;
        slot[22] = 16;
        slot[26] = slot[28] = slot[30] = 31;
        var clock = new X3FragmentStartClock(0x1878, ice, palette ? (byte)0x7B : null);
        ushort seed = clock.Advance(slot, 4532, bank06, bank3F, out int clocks);
        Assert.Equal(expected, clocks);
        Assert.Equal(retained ? 4532 : 41354, seed);
        Assert.Equal(ice ? 0x88 : 1, slot[0]);
        Assert.Equal(1, slot[1]);
        Assert.Equal(32, slot[11]);
        Assert.Equal(palette ? 0x6B : 0x66, slot[17]);
        Assert.Equal(0x93, slot[23]);
        Assert.Equal(retained ? 31 : 0x30, slot[30]);
        Assert.Equal(retained ? 31 : 48 + (41354 & 14), slot[28]);
        Assert.Throws<ArgumentException>(() => clock.Advance(slot, seed, bank06, bank3F, out _));
    }

    [Theory]
    [InlineData(0, true, 47450)]
    [InlineData(0, false, 45106)]
    [InlineData(1, false, 39038)]
    [InlineData(4, true, 24222)]
    [InlineData(5, true, 18488)]
    [InlineData(5, false, 16144)]
    public void FullPoolsRetainTheFiveRandomDrawsAndTheCommand(int free, bool full, int cost)
    {
        var slots = Enumerable.Range(0, free).Select(index =>
        {
            var data = new byte[32];
            data[4] = 0x79;
            return new X3BreakSlot((ushort)(0x1818 + 32 * index), data);
        }).ToList();
        if (!full) slots.Add(new(0x1518, new byte[48]));
        var clock = new X3CrablasterBreakClock(0xD58, 1952, 13, 30, (1UL << 40) - (1UL << free),
            full ? ushort.MaxValue : (ushort)0);
        var result = clock.Advance(Body(), 53977, slots.ToArray(), bank06);
        Assert.Equal(cost, result.CpuMasterCycles);
        Assert.Equal(4532, result.Seed);
        Assert.Equal((1UL << 40) - 1, result.Effects);
        Assert.Equal(full ? 65535 : 1, result.Items);
        Assert.Equal(0, result.Queue);
        Assert.Equal(0x23, result.Command);
        Assert.Null(result.EventFlag);
        for (int i = 0; i < free; ++i)
        {
            Assert.Equal(0x79, slots[i].Data[4]);
            Assert.Equal(i < 4 ? i + 8 : 5, slots[i].Data[11]);
        }
    }

    [Theory]
    [InlineData(-255, 0x8123, 58)]
    [InlineData(-254, 0x8123, 18)]
    [InlineData(-1, 0xFF23, 18)]
    [InlineData(0, 0x0023, 0)]
    [InlineData(253, 0x7E23, 0)]
    [InlineData(254, 0x7F23, 18)]
    public void CommandKeepsSignedHalfDistanceAndTheClampBranch(int delta, int expected, int extra)
    {
        var clock = new X3CrablasterBreakClock(0xD58, (ushort)(1952 - delta), 13, 30,
            (1UL << 40) - 1, ushort.MaxValue);
        byte[] body = Body();
        body[12] = 1;
        var visit = clock.Advance(body, 53977, [], bank06);
        Assert.Equal(expected, visit.Command);
        Assert.Equal(47450 + 148 + extra, visit.CpuMasterCycles);
        Assert.Equal((byte)0, visit.EventFlag);
        Assert.Equal(0, body[0]);
        Assert.Equal(0, body[1]);
    }

    private static byte[] Body()
    {
        var body = new byte[64];
        body[0] = 1;
        body[1] = 4;
        body[10] = 17;
        BinaryPrimitives.WriteUInt16LittleEndian(body.AsSpan(5), 1952);
        return body;
    }
}
