using System.Buffers.Binary;
using XSharp.Gameplay.X2;
using Xunit;

namespace XSharp.Tests;

public sealed class X2ScriverTaskTests
{
    private static byte[] Script()
    {
        var bank = new byte[0x8000];
        void Word(int offset, ushort value) => BinaryPrimitives.WriteUInt16LittleEndian(bank.AsSpan(offset), value);
        Word(0x200F, 0x8100); // Sheet 5.
        bank[0x2011] = 0x2F;
        Word(0x100, 0x20);
        Word(0x10C, 0x30);
        bank[0x120] = 8;
        bank[0x121] = 128;
        Word(0x123, 0xFFFD);
        bank[0x130] = 5;
        bank[0x132] = 7;
        bank[0x133] = 11;
        bank[0x136] = 11;
        bank[0x137] = 128;
        return bank;
    }

    [Fact]
    public void GravityUsesTheOldIntegerRowThenChecksThreeUnextendedAirProbes()
    {
        var actor = new X2ScriverTask(3, 100, 88, 0xFA02);
        var bank = Script();
        var probes = new List<(ushort X, ushort Y)>();
        byte Floor(ushort x, ushort y)
        {
            probes.Add((x, y));
            return y >= 96 ? (byte) 0x3B : (byte) 0;
        }
        X2ScriverWork Visit() => actor.Visit(bank, new(0x60, 0x2B), 0, 120, 0, 0x62, 0xA153, Floor);

        Assert.Equal(4900, Visit().HandlerMasterCycles);
        Assert.Equal(16, actor.Mode);
        Assert.Equal(4, actor.Substate);
        Assert.Equal(88 << 8, actor.YRaw);
        Assert.Equal(9388, Visit().HandlerMasterCycles);
        Assert.Equal(22, actor.Mode);
        Assert.Equal(4, actor.Contacts);
        Assert.Equal((83 << 8) + 64, actor.YRaw);
        Assert.Equal(0, actor.VelocityY);
        Assert.Equal(16790, Visit().HandlerMasterCycles);
        Assert.Equal(0, actor.Contacts);
        Assert.Equal((83 << 8) + 128, actor.YRaw);
        Assert.Equal(-64, actor.VelocityY);
        Assert.Equal(10180, Visit().HandlerMasterCycles);
        Assert.Equal(18, actor.Mode);
        Assert.Equal(83 << 8, actor.YRaw);
        Assert.Equal(-128, actor.VelocityY);
        Assert.Equal(5, actor.Animation.Remaining);
        Assert.Equal(new (ushort, ushort)[] { (100, 104), (100, 95), (91, 95), (109, 95), (100, 96) }, probes);
        for (int i = 0; i < 4; i++)
            Assert.Equal(2274, Visit().HandlerMasterCycles);
        Assert.Equal(2848, Visit().HandlerMasterCycles);
        Assert.Equal(11, actor.Animation.Remaining);
        Assert.False(actor.Visible);
    }

    [Fact]
    public void AFirstVisibleVisitAddsTheSpriteBeforeEnablingPlayerContactOnTheNextVisit()
    {
        var actor = new X2ScriverTask(3, 100, 88, 0xFA02);
        var bank = Script();
        X2ScriverWork Visit(ushort x) => actor.Visit(bank, new(0x60, 0x2B), 0, 105, x, 0x62, 0xA153,
            (_, y) => y >= 96 ? (byte) 0x3B : (byte) 0);
        Assert.Null(Visit(100).Sprite);
        var visible = actor.Visit(bank, default, 0, 99, 100, 0x62, 0xA153,
            (_, y) => y >= 96 ? (byte) 0x3B : (byte) 0);
        Assert.Equal(new X2Cx4SpriteRecord(5, 0, 0x2B, 83), visible.Sprite);
        Assert.Throws<NotSupportedException>(() => Visit(100));
    }

    [Fact]
    public void AnIdleSensorAtHorizontalReachChecksTheVerticalEdgesBeforeMovingThePlayer()
    {
        var bank = Script();
        int Idle(ushort x, ushort y)
        {
            var actor = new X2ScriverTask(3, 100, 88, 0xFA02);
            X2ScriverWork Visit(ushort px, ushort py) =>
                actor.Visit(bank, new(0x60, 0x2B), 0, 120, px, 0x62, 0xA153,
                    (_, row) => row >= 96 ? (byte) 0x3B : (byte) 0, py);
            for (int i = 0; i < 20; i++) _ = Visit(0, 0);
            Assert.Equal(8, actor.Mode);
            Assert.Equal(83, actor.Y);
            return Visit(x, y).HandlerMasterCycles;
        }

        // $C14D at (76,77) and $A153 at (x,y-1). At X separation
        // 30 the second axis is tested. Both axes include their edges.
        int miss = Idle(45, 110);
        Assert.Equal(miss + 814, Idle(46, 111));
        Assert.Equal(miss + 760, Idle(46, 45));
        Assert.Throws<NotSupportedException>(() => Idle(46, 110));
        Assert.Throws<NotSupportedException>(() => Idle(46, 46));
    }

    [Fact]
    public void TypeThreeUsesFifteenIndependentHeadersAndRequiresSupportedPlacementData()
    {
        var bank = new byte[0x8000];
        void Word(int offset, ushort value) => BinaryPrimitives.WriteUInt16LittleEndian(bank.AsSpan(offset), value);
        Word(0x53D1, 0xD3F1);
        Word(0x53D3, 0xD3FA);
        bank[0x53F1] = bank[0x53F9] = 9;
        bank[0x53F2] = 3;
        bank[0x53F5] = 9;
        Word(0x53F7, 0x8120);
        int Scan(X2TriggerPlacementBuffer pool) => X2CameraEventScan.Measure(31, 0, 32, 0, bank, placements: pool);
        Assert.Throws<NotSupportedException>(() => Scan(new(0)));
        var pool = new X2TriggerPlacementBuffer(0xFFFF, 0b1011);
        Assert.Equal(1788 + 136 + 1770 + 2 * 174 + 156, Scan(pool));
        var actor = Assert.Single(pool.AddedEnemies);
        Assert.Equal(2, actor.Slot);
        Assert.Equal(288, actor.X);
        Assert.Equal(0xFA02, actor.PlacementAddress);
        Assert.Equal(1788 + 386, Scan(pool));
        Assert.Single(pool.AddedEnemies);
        Assert.Empty(pool.Added);
        var full = new X2TriggerPlacementBuffer(0, 0x7FFF);
        Assert.Equal(1788 + 136 + 3542 - 174 + 156, Scan(full));
        Assert.Empty(full.AddedEnemies);
        bank[0x53F6] = 1;
        Assert.Throws<NotSupportedException>(() => Scan(new(0, 0)));
    }
}
