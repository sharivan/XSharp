using System.Buffers.Binary;
using XSharp.Gameplay.X2;
using Xunit;

namespace XSharp.Tests;

public sealed class X2SupportedHealthPickupTests
{
    private static byte Floor(ushort x, ushort y) => y >= 320 ? (byte) 0x3B : (byte) 0;
    private static X2SupportedHealthPickup Idle => new(100, 313, 0x24, 1, 0x80, 0x84, 0x8103);

    private static byte[] Loop()
    {
        byte[] bank = new byte[0x8000];
        bank[0x100] = 2;
        bank[0x102] = 3;
        bank[0x103] = 1;
        bank[0x104] = 0x80;
        bank[0x105] = 4;
        BinaryPrimitives.WriteInt16LittleEndian(bank.AsSpan(0x106), -6);
        return bank;
    }

    [Fact]
    public void APlacedSmallHealthMissQueuesThePostAnimationFrameWithoutChargingTransferWork()
    {
        var bank = Loop();
        var first = Idle.Visit(bank, 0, 240, 109, 431, 0x62, 0xA153, Floor);
        Assert.Equal(12816, first.HandlerMasterCycles);
        Assert.Equal(new X2Cx4SpriteRecord(0x12, 3, 0, 313), first.Sprite);
        Assert.Equal(2, first.State.Remaining);
        Assert.Equal(0x8100, first.State.ScriptAddress);
        Assert.Equal(0x83, first.State.FrameFlags);
        var next = first.State.Visit(bank, 0, 240, 109, 431, 0x62, 0xA153, Floor);
        Assert.Equal(12816 - 914 + 232, next.HandlerMasterCycles);
        Assert.Equal(1, next.State.Remaining);
        var third = next.State.Visit(bank, 0, 240, 109, 431, 0x62, 0xA153, Floor);
        Assert.Equal(12816 - 914 + 806, third.HandlerMasterCycles);
        Assert.Equal(Idle, third.State);
    }

    [Fact]
    public void InclusiveContactUsesTheCurrentDescriptorAndStopsBeforeTheCollectionPath()
    {
        var bank = Loop();
        Assert.Throws<NotSupportedException>(() => Idle.Visit(bank, 0, 240, 112, 334, 0x62, 0xA153, Floor));
        var above = Idle.Visit(bank, 0, 240, 112, 335, 0x62, 0xA153, Floor);
        var side = Idle.Visit(bank, 0, 240, 113, 313, 0x62, 0xA153, Floor);
        Assert.Equal(above.HandlerMasterCycles - 802 + 6, side.HandlerMasterCycles);
        var dash = Idle.Visit(bank, 0, 240, 112, 334, 0x62, 0xB045, Floor);
        Assert.Equal(above.HandlerMasterCycles - 18, dash.HandlerMasterCycles);
        Assert.Throws<NotSupportedException>(() => Idle.Visit(bank, 0, 240, 109, 431, 0x62, 0xA153, (x, y) => 0));
        Assert.Throws<NotSupportedException>(() => Idle.Visit(bank, 200, 240, 109, 431, 0x62, 0xA153, Floor));
        Assert.Throws<InvalidDataException>(() => Idle.Visit(new byte[0x8000], 0, 240, 109, 431, 0x62, 0xA153, Floor));
    }
}
