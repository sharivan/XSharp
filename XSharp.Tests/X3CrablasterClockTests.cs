using System;
using System.Buffers.Binary;
using XSharp.Engine.Parity;
using Xunit;

namespace XSharp.Tests;

public sealed class X3CrablasterClockTests
{
    private const ushort Page = 0x0D58;
    private readonly byte[] bank06 = new byte[0x8000], bank3F = new byte[0x8000], body = new byte[64];
    private readonly X3AnimationTick tick = new(Page, 207, 0x90F3, 128, 128);

    public X3CrablasterClockTests()
    {
        body[1] = 2;
        body[2] = 4;
        body[10] = 17;
        body[16] = body[17] = 45;
        body[22] = 32;
        body[24] = 128;
        body[39] = 12;
        body[55] = 1;
        BinaryPrimitives.WriteUInt16LittleEndian(body.AsSpan(5), 1952);
        BinaryPrimitives.WriteUInt16LittleEndian(body.AsSpan(8), 1168);
        bank06[0x39F6] = 14;
        bank06[0x39F7] = 7;
        bank06[0x3DC5] = 23;
        for (int i = 0; i < 4; i++)
        {
            BinaryPrimitives.WriteInt16LittleEndian(bank06.AsSpan(0x3DCD + i * 4), (short)((i & 1) == 0 ? -16 : 16));
            BinaryPrimitives.WriteInt16LittleEndian(bank06.AsSpan(0x3DCF + i * 4), (short)(i < 2 ? -10 : 10));
        }
        new byte[] { 32, 17, 2, 12, 2 }.CopyTo(bank06, 0x62DE);
        new byte[] { 0, 0x90, 0x3F }.CopyTo(bank3F, 96);
        bank3F[0x1000] = 0xF3;
        new byte[] { 255, 128, 0 }.CopyTo(bank3F, 0x10F3);
    }

    [Theory]
    [InlineData(1951, 45, 3632)]
    [InlineData(1952, 109, 3616)]
    [InlineData(1953, 109, 3616)]
    public void SetupUsesTheIntegerFacingAndKeepsThePlacementFlagSeparate(ushort x, int flags, int clocks)
    {
        body[1] = 0;
        body[11] = 128;
        body[26] = body[53] = body[58] = 1;
        var clock = new X3CrablasterClock(Page, x, 255, 2);
        var visit = clock.Advance(body, new(128, 45), null, null, null, bank06, bank3F);
        Assert.Equal(clocks, visit.CpuMasterCycles);
        Assert.Equal((flags, flags | 128), ((int)body[17], (int)body[16]));
        Assert.Equal(0x90F3, BinaryPrimitives.ReadUInt16LittleEndian(body.AsSpan(20)));
        Assert.Equal(0, body[26] | body[53] | body[58]);
        Assert.Equal((12, 48, 0), ((int)body[39], (int)body[55], (int)body[56]));
    }

    [Theory]
    [InlineData(0, 3, 8318)]
    [InlineData(1, 7, 8666)]
    [InlineData(2, 7, 8492)]
    [InlineData(3, 15, 9014)]
    [InlineData(0x55, 0x5F, 8840)]
    [InlineData(0x7E, 255, 9362)]
    [InlineData(0x7F, 255, 9200)]
    [InlineData(255, 255, 7820)]
    public void BothScansPrecedeLethalFrostAndOnlySuccessQueuesACommand(byte mask, int final, int clocks)
    {
        var clock = new X3CrablasterClock(Page, 1889, mask, 30);
        var visit = clock.Advance(body, null, tick, new(1910, 1163, 102, 0xB9F4),
            new(true, -3, -15), bank06, bank3F);
        Assert.Equal((clocks, final), (visit.CpuMasterCycles, (int)visit.Occupied));
        Assert.Equal(mask == 255 ? 30 : mask == 127 ? 0 : 2, visit.Queue);
        Assert.Equal(new X3CrablasterImpact(1930, 1163, 6), visit.Impact);
        Assert.Equal((4, 0, 128), ((int)body[1], (int)body[2], (int)body[39]));
        Assert.Equal((48, 1), ((int)body[55], (int)body[56]));
        if (visit.First is { } left)
            Assert.Equal((1936, 1158, 0), ((int)left.X, (int)left.Y, (int)left.Selector));
        if (visit.Second is { } right)
            Assert.Equal((1968, 1158, 1), ((int)right.X, (int)right.Y, (int)right.Selector));
    }

    [Fact]
    public void ReservationsAndSparkStartsHaveSeparateBudgets()
    {
        byte occupied = 3;
        int work = X3CrablasterClock.FirstVolley;
        Assert.Equal(2, X3CrablasterClock.ReserveSpark(false, ref occupied, ref work));
        Assert.Equal(3, X3CrablasterClock.ReserveSpark(false, ref occupied, ref work));
        Assert.Equal(15, occupied);
        Assert.Equal(6150 - 1290, work);
        for (byte selector = 0; selector < 4; selector++)
            Assert.Equal(selector == 0 ? 2468 : 2462,
                X3CrablasterShotClock.Setup(selector) + X3AnimationStart.BaseCycles);
    }

    [Fact]
    public void CeilingAddsTwoSelectorsAndTheSecondExpiryResumesWalking()
    {
        body[16] |= 128;
        var clock = new X3CrablasterClock(Page, 1889, 0, 30);
        var visit = clock.Advance(body, null, tick, null, null, bank06, bank3F);
        Assert.Equal(5546, visit.CpuMasterCycles);
        Assert.Equal(2, visit.First!.Value.Selector);
        Assert.Equal(3, visit.Second!.Value.Selector);
        Assert.Equal(1178, visit.Second.Value.Y);
        body[55] = 1;
        visit = clock.Advance(body, null, tick, null, null, bank06, bank3F);
        Assert.Equal(1396, visit.CpuMasterCycles);
        Assert.Equal(0, body[2] | body[55] | body[56]);
        Assert.Null(visit.First);
        Assert.Null(visit.Second);
    }

    [Fact]
    public void OtherWeaponsAndShellDamageRemainOutsideTheReviewedPath()
    {
        var clock = new X3CrablasterClock(Page, 1889, 0, 30);
        Assert.Throws<NotSupportedException>(() => clock.Advance(body, null, tick,
            new(1910, 1163, 102, 0xB9EA), new(true, -3, -15), bank06, bank3F));
        body[58] = 1;
        Assert.Throws<NotSupportedException>(() => clock.Advance(body, null, tick, null, null, bank06, bank3F));
    }
}
