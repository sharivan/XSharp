using System.Buffers.Binary;
using XSharp.Engine.Parity;
using Xunit;

namespace XSharp.Tests;

public sealed class X3ActorDisplayClockTests
{
    [Theory]
    [InlineData(0, 255)]
    [InlineData(2, 1)]
    public void NonzeroCountdownDoesNotReadTheScriptBank(byte timer, byte next)
    {
        var input = new X3AnimationTick(0xD18, timer, 0, 128, 44);
        Assert.Equal(input with { Timer = next }, input.Advance([], out int clocks));
        Assert.Equal(232, clocks);
    }

    [Theory]
    [InlineData(0xD00, 0, 0x9500, 740)]
    [InlineData(0xD00, 128, 0x9500, 836)]
    [InlineData(0xD18, 0, 0x9500, 806)]
    [InlineData(0xD18, 128, 0x9500, 914)]
    [InlineData(0xD18, 0, 0x95FB, 812)]
    [InlineData(0xD18, 0, 0x95FC, 818)]
    [InlineData(0xD18, 128, 0x95FE, 920)]
    [InlineData(0xD18, 128, 0x95FF, 926)]
    public void RelativeWordAndPageCarriesAreIndependent(ushort page, byte flags, ushort pointer, int clocks)
    {
        var bank = new byte[0x8000];
        int index = pointer - 0x8000 + 3;
        ushort target = (ushort)(pointer + 3);
        if (flags != 0)
        {
            BinaryPrimitives.WriteInt16LittleEndian(bank.AsSpan(index), -3);
            target = pointer;
        }
        bank[target - 0x8000] = 6;
        bank[target - 0x8000 + 1] = 2;
        bank[target - 0x8000 + 2] = 0x61;
        var input = new X3AnimationTick(page, 1, pointer, flags, 44);
        Assert.Equal(new X3AnimationTick(page, 6, target, 2, 0xE1), input.Advance(bank, out int actual));
        Assert.Equal(clocks, actual);
    }

    [Theory]
    [InlineData(0xD00, false, -1, 226, 250)]
    [InlineData(0xD18, true, -1, 270, 250)]
    [InlineData(0xD18, false, 0, 944, 250)]
    [InlineData(0xD00, true, 1, 2022, 252)]
    [InlineData(0xD00, false, 2, 3078, 255)]
    [InlineData(0xD18, false, 2, 3126, 255)]
    [InlineData(0xD18, true, 3, 4264, 2)]
    public void OnlyPendingPosesUseTheDirectoryAndChargePerRecord(ushort page, bool alternate, int records,
        int clocks, byte units)
    {
        var bank = new byte[0x8000];
        BinaryPrimitives.WriteUInt16LittleEndian(bank.AsSpan(0x140A), 0x100);
        for (int i = 0; i < records; i++)
        {
            int start = 0x1500 + i * 6;
            bank[start] = (byte)(5 + i);
            if (i == records - 1) bank[start + 5] = 0x80;
        }
        byte pose = (byte)(records < 0 ? 5 : 0x85);
        var call = new X3PoseTransfer(page, alternate, pose, 0x9400, 8, 250);
        byte cursor = (byte)(8 + System.Math.Max(0, records) * 8);
        Assert.Equal(call with { Pose = 5, Cursor = cursor, Units = units }, call.Advance(bank, out int actual));
        Assert.Equal(clocks, actual);
    }

    [Fact]
    public void TruncatedScriptsAndTransfersDoNotSilentlyWrapIntoWorkRam()
    {
        var bank = new byte[0x8000];
        var tick = new X3AnimationTick(0xD18, 1, 0xFFFB, 0, 0);
        Assert.Throws<NotSupportedException>(() => tick.Advance(bank, out _));
        var call = new X3PoseTransfer(0xD18, false, 0x80, 0x9400, 8, 0);
        BinaryPrimitives.WriteUInt16LittleEndian(bank.AsSpan(0x1400), 0x6BFA);
        bank[^6] = 2;
        Assert.Throws<NotSupportedException>(() => call.Advance(bank, out _));
    }
}
