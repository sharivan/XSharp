using System;
using System.Buffers.Binary;
using XSharp.Engine.Parity;
using Xunit;

namespace XSharp.Tests;

public sealed class X3FrostWindupClockTests
{
    [Theory]
    [InlineData(8, 10168)]
    [InlineData(10, 10220)]
    public void ChargedReleasePaysTheIndexedDispatchOnce(byte phase, int prepare)
    {
        Assert.Equal(prepare, X3PlayerActionClock.ReleaseFrost(phase));
        Assert.Equal(7316, X3FrostWindupClock.ChargedFire);
        Assert.Throws<NotSupportedException>(() => X3PlayerActionClock.ReleaseFrost(4));
    }

    [Theory]
    [InlineData(false, true, 7660)]
    [InlineData(true, true, 7692)]
    [InlineData(true, false, 7674)]
    public void FirstChargePassUsesTheNewMuzzleAndQueuesBothTransfers(bool right, bool above, int total)
    {
        Assert.Equal(total, X3FrostWindupClock.ChargedStart(right, true, above) + 842);
    }

    private const ushort Page = 0x10D8;
    private readonly byte[] bank06 = new byte[0x8000], bank39 = new byte[0x8000], bank3F = new byte[0x8000];
    private readonly byte[] slot = new byte[64];

    public X3FrostWindupClockTests()
    {
        slot[1] = 2;
        slot[10] = 13;
        slot[17] = 64;
        slot[56] = 255;
        bank39[0x1009] = 6;
        bank39[0x106A] = 252;
        bank39[0x106B] = 226;
        bank06[0x3A1C] = 16;
        bank06[0x3A24] = 3;
        BinaryPrimitives.WriteInt16LittleEndian(bank06.AsSpan(0x3A26), -1024);
        bank06[0x3A2E] = 7;
        bank06[0x3A2F] = 255;
        bank3F[0x31] = 0x81;
        bank3F[0x32] = 0x3F;
        bank3F[0x101] = 2;
        bank3F[0x107] = 3;
        bank3F[0x300] = 6;
        bank3F[0x400] = 9;
    }

    private X3FrostWindupVisit Tick(byte flags = 0, bool inside = true) =>
        new X3FrostWindupClock(Page, 1, 16, 30).Advance(slot, null, new(Page, 2, 0x8888, flags, 9),
            inside, bank06, bank39, bank3F);

    [Theory]
    [InlineData(0, 64, 9, 110, 6748)]
    [InlineData(1, 64, 9, 110, 4896)]
    [InlineData(1, 0, 9, 50, 4800)]
    [InlineData(1, 64, 0, 77, 4230)]
    public void LaunchCanReuseGraphicsAndRetainAnUnanchoredPosition(byte resident, byte facing, byte pose, byte x, int cost)
    {
        slot[1] = 0;
        slot[5] = 77;
        slot[59] = 2;
        var clock = new X3FrostWindupClock(Page, resident, 16, 30);
        var visit = clock.Advance(slot, new(80, 100, pose, facing), null, true, bank06, bank39, bank3F);
        Assert.Equal(cost, visit.CpuMasterCycles);
        Assert.Equal(1, visit.Resident);
        Assert.Equal(resident == 0 ? 24 : 16, visit.Cursor);
        Assert.Equal(resident == 0 ? 1 : 255, slot[56]);
        Assert.Equal((x, 4, 0, 6), (slot[5], (int)slot[48], (int)slot[59], (int)slot[19]));
    }

    [Theory]
    [InlineData(1, 4, 3, 3060)]
    [InlineData(0, 3, 0, 3046)]
    [InlineData(255, 4, 3, 1192)]
    public void LastUploadClearsTheCollisionGateFirst(byte upload, byte disabled, byte after, int cost)
    {
        slot[56] = upload;
        slot[48] = disabled;
        var visit = Tick();
        Assert.Equal(cost, visit.CpuMasterCycles);
        Assert.Equal(after, slot[48]);
        Assert.Equal(upload == 255 ? 16 : 24, visit.Cursor);
    }

    [Theory]
    [InlineData(0, 0, 1154, 30)]
    [InlineData(1, 0, 1814, 0)]
    [InlineData(1, 1, 1200, 30)]
    [InlineData(2, 1, 1292, 30)]
    public void QueueOnlyANewAudibleMarker(byte flags, byte previous, int cost, byte next)
    {
        slot[55] = previous;
        var visit = Tick(flags);
        Assert.Equal(cost, visit.CpuMasterCycles);
        Assert.Equal(next, visit.Queue);
        Assert.Equal(next == 0 ? (ushort?)7 : null, visit.Command);
        Assert.Equal(flags, slot[55]);
    }

    [Theory]
    [InlineData(64, 3614, 240, 1024)]
    [InlineData(0, 3550, 16, -1024)]
    public void FlightStartsAfterTheLastWindupTick(byte facing, int cost, byte acceleration, short limit)
    {
        slot[17] = facing;
        Assert.Equal(cost, Tick(128).CpuMasterCycles);
        Assert.Equal((2, 9, 0), ((int)slot[2], (int)slot[19], (int)slot[55]));
        Assert.Equal(acceleration, slot[31]);
        Assert.Equal(limit, BinaryPrimitives.ReadInt16LittleEndian(slot.AsSpan(60)));
    }

    [Fact]
    public void LeaveOtherVariantsAndUnreviewedPhasesUntimed()
    {
        Assert.Equal(1194, Tick(inside: false).CpuMasterCycles);
        Assert.Equal(10, slot[1]);
        Assert.Throws<NotSupportedException>(() => Tick());
        slot[1] = 2;
        slot[57] = 1;
        Assert.Throws<NotSupportedException>(() => Tick());
        slot[57] = 0;
        Assert.Throws<NotSupportedException>(() => Tick(3));
    }
}
