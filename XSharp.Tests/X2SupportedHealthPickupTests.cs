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

    [Fact]
    public void AFullHealthOverlapFeedsTheFirstAvailableTankAndKeepsTheContactFrame()
    {
        var bank = Loop();
        var hit = Idle.Visit(bank, 0, 240, 112, 334, 0x62, 0xA153, Floor, 0x0081808E);
        Assert.Equal(13174 + 138, hit.HandlerMasterCycles);
        Assert.Equal(0x0081828Eu, hit.SubTanks);
        Assert.Equal((byte) 0x16, hit.Command);
        Assert.Null(hit.SecondCommand);
        Assert.True(hit.Queued);
        Assert.Equal(new X2Cx4SpriteRecord(0x12, 4, 0, 313), hit.Sprite);
        Assert.Equal(Idle with { CollectionDelay = 4 }, hit.State);

        for (int delay = 3; delay >= 0; delay--)
        {
            hit = hit.State.Visit(bank, 0, 240, 112, 334, 0x62, 0xA153, Floor, 0x0081828E);
            Assert.Equal(delay == 0 ? 2116 : 1310, hit.HandlerMasterCycles);
            Assert.Equal(delay == 0, hit.Retired);
            Assert.False(hit.Queued);
            Assert.Null(hit.SubTanks);
            if (delay == 0)
                Assert.Equal((byte) 0x16, hit.Command);
            else
            {
                Assert.Null(hit.Command);
                Assert.Equal(delay, hit.State.CollectionDelay);
            }
        }
    }

    [Theory]
    [InlineData(0, 0, 12656, false)]
    [InlineData(0x8E, 0x8E, 12688, false)]
    [InlineData(0x8D, 0x8E, 13568, true)]
    [InlineData(0x8C, 0x8E, 13700, true)]
    public void UnavailableOrCompletedTanksScheduleTheShortRelease(
        int tanks, int expectedTanks, int clocks, bool filled)
    {
        var hit = Idle.Visit(Loop(), 0, 240, 112, 334, 0x62, 0xA153, Floor, (uint) tanks);
        Assert.Equal(clocks, hit.HandlerMasterCycles);
        Assert.True(hit.Queued);
        Assert.Equal((uint) expectedTanks, hit.SubTanks);
        Assert.True(hit.State.ReleasePending);
        if (filled)
        {
            Assert.Equal((byte) 0x16, hit.Command);
            Assert.Equal((byte) 0x17, hit.SecondCommand);
        }
        else
        {
            Assert.Null(hit.Command);
            Assert.Null(hit.SecondCommand);
        }
        var release = hit.State.Visit(Loop(), 0, 240, 112, 334, 0x62, 0xA153, Floor);
        Assert.False(release.Queued);
        Assert.True(release.Retired);
        Assert.Equal(842, release.HandlerMasterCycles);
    }

    [Fact]
    public void OnlyAnInclusiveDashBoxOverlapStartsCollection()
    {
        var bank = Loop();
        var miss = Idle.Visit(bank, 0, 240, 113, 303, 0x22, 0xB045, Floor, 0x81);
        Assert.Null(miss.SubTanks);
        var hit = Idle.Visit(bank, 0, 240, 112, 303, 0x22, 0xB045, Floor, 0x81);
        Assert.Equal(13070, hit.HandlerMasterCycles);
        Assert.Equal(0x83u, hit.SubTanks);
        Assert.Equal(4, hit.State.CollectionDelay);
    }
}
