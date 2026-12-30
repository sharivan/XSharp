using System.Buffers.Binary;
using XSharp.Engine.Parity;
using Xunit;

namespace XSharp.Tests;

public sealed class X3TerrainContactClockTests
{
    private static (byte[] Actor, byte[] Bank) Setup(int dx, int dy, int speed = 0)
    {
        var a = new byte[48];
        var bank = new byte[0x8000];
        void Word(int at, int value) => BinaryPrimitives.WriteUInt16LittleEndian(a.AsSpan(at), unchecked((ushort)value));
        Word(5, 72);
        Word(8, 72);
        Word(0x1C, speed);
        Word(0x20, 0x8000);
        Word(0x22, 72 - dx);
        Word(0x24, 72 - dy);
        a[0x2B] = 0x55;
        bank[7] = bank[8] = 16;
        return (a, bank);
    }

    [Theory]
    [InlineData(0, -16, 0, 4666)]
    [InlineData(-16, -16, 1, 8218)]
    [InlineData(16, -16, 128, 11716)]
    [InlineData(0, 16, 0, 5654)]
    [InlineData(-16, 16, 0, 9538)]
    [InlineData(16, 16, 0, 13304)]
    [InlineData(0, 16, 1, 5796)]
    [InlineData(0, 16, 128, 5854)]
    [InlineData(16, 16, 128, 13840)]
    public void VerticalProbeStopsAtTheFirstSolid(int column, int row, byte control, int clocks)
    {
        var (actor, bank) = Setup(0, row);
        actor[0x11] = 0x40;
        var queries = new List<X3TerrainLookupClock>();
        var result = X3TerrainContactClock.Advance(0xD18, actor, control, bank,
            (x, y) => (byte)(x == 72 + column && y / 16 == (72 + row) / 16 ? 0x3B : 0), queries.Add);
        Assert.Equal(new X3TerrainContact(clocks, 72, row < 0 ? (ushort)80 : (ushort)63,
            row < 0 ? (byte)8 : (byte)4), result);
        Assert.Equal(column == 0 ? 1 : column < 0 ? 2 : 3, queries.Count);
        Assert.Equal(column, queries[^1].OffsetX);
        Assert.Equal(row < 0 ? -16 : control == 0 ? 20 : 22, queries[^1].OffsetY);
    }

    [Theory]
    [InlineData(-16, 0, 0, 16712)]
    [InlineData(-16, -16, 1, 20874)]
    [InlineData(-16, 16, 128, 24270)]
    [InlineData(16, 0, 128, 17452)]
    [InlineData(16, -16, 0, 20148)]
    [InlineData(16, 16, 0, 23502)]
    public void SideProbeStopsBeforeTestingTheFloorAtTheCorrectedX(int column, int row, byte control, int clocks)
    {
        var (actor, bank) = Setup(column, 0);
        actor[0x11] = 0x40;
        var result = X3TerrainContactClock.Advance(0xD18, actor, control, bank,
            (x, y) => (byte)(x / 16 == (72 + column) / 16 && y / 16 == (72 + row) / 16 ? 0x3B : 0));
        Assert.Equal(new X3TerrainContact(clocks, column < 0 ? (ushort)80 : (ushort)63,
            72, column < 0 ? (byte)2 : (byte)1), result);
    }

    [Fact]
    public void AWallAndFloorCanBothBePresentAtTheCorrectedPosition()
    {
        var (actor, bank) = Setup(2, 1);
        var result = X3TerrainContactClock.Advance(0xD18, actor, 0, bank,
            (x, y) => (byte)((x / 16, y / 16) is (5, 4) or (4, 5) ? 0x3B : 0));
        Assert.Equal(new X3TerrainContact(17176, 63, 63, 5), result);
        Assert.Equal(0x55, actor[0x2B]);
    }

    [Theory]
    [InlineData(0, 0, 0, 0, 0, 12700, 20)]
    [InlineData(0, 0, -1, 1, 0, 12696, 16)]
    [InlineData(1, 0, 1, 0, 128, 21862, -16)]
    [InlineData(256, 32768, 0, 0, 0, 21292, -16)]
    public void VerticalDirectionUsesSpeedOnlyAtRest(int dx, int dy, int speed, byte foot, byte control,
        int clocks, int edge)
    {
        var (actor, bank) = Setup(dx, dy, speed);
        actor[0x2F] = foot;
        var queries = new List<X3TerrainLookupClock>();
        var result = X3TerrainContactClock.Advance(0xD18, actor, control, bank, (_, _) => 0, queries.Add);
        Assert.Equal(new X3TerrainContact(clocks, 72, 72, 0), result);
        Assert.Equal(edge, queries[^1].OffsetY);
        Assert.Equal(dx == 0 ? 3 : 6, queries.Count);
    }

    [Fact]
    public void SideSignUsesTheLowByteAndFloorSignUsesTheUnextendedEdge()
    {
        var (actor, bank) = Setup(128, 1);
        bank[5] = 1;
        bank[6] = 237;
        bank[9] = 8;
        var visits = new List<X3TerrainLookupClock>();
        var result = X3TerrainContactClock.Advance(0xD00, actor, 0, bank, (_, _) => 0, visits.Add);
        Assert.Equal(new X3TerrainContact(23150, 72, 72, 0), result);
        Assert.Equal(new sbyte[] { -15, -15, -15, 1, -15, 17 }, visits.Select(q => q.OffsetX));
        Assert.Equal(new sbyte[] { -19, -27, -11, 1, 1, 1 }, visits.Select(q => q.OffsetY));
    }

    [Fact]
    public void MissingDescriptorPreservesFlagsAndUnknownSurfacesDoNotUseTheFlatResponse()
    {
        var (actor, bank) = Setup(0, 1);
        Assert.Throws<NotSupportedException>(() =>
            X3TerrainContactClock.Advance(0xD18, actor, 0, bank, (_, _) => 1));
        Assert.Throws<ArgumentException>(() =>
            X3TerrainContactClock.Advance(0xD18, actor, 0, [], (_, _) => 0));
        actor[0x21] = 0;
        foreach (ushort page in new ushort[] { 0xD00, 0xD18 })
        {
            var result = X3TerrainContactClock.Advance(page, actor, 0, [], (_, _) => throw new InvalidOperationException());
            Assert.Equal(new X3TerrainContact(page == 0xD00 ? 236 : 242, 72, 72, 0x55), result);
        }
    }
}
