using System;
using XSharp.Engine.Parity;
using XSharp.Engine.Players;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed class X3ActorCollisionClockTests
{
    private static readonly X3ActorCollider First = new(128, 128, 0, 0x8040);
    private static readonly X3ActorCollider Second = new(128, 128, 0, 0x8050);

    private static byte[] Bank()
    {
        var bank = new byte[0x8000];
        bank[0x42] = 3;
        bank[0x43] = 2;
        bank[0x52] = 1;
        bank[0x53] = 2;
        return bank;
    }

    [Theory]
    [InlineData(10, 10, false, 5, 4, 2200)]
    [InlineData(-10, 10, false, -5, 4, 2254)]
    [InlineData(1, 10, false, -4, 5, 3032)]
    [InlineData(1, -10, false, -4, -5, 3086)]
    [InlineData(-1, -1, true, 4, 4, 3140)]
    [InlineData(4, 4, true, -1, -1, 3032)]
    [InlineData(-4, -4, true, 1, 1, 3140)]
    [InlineData(5, 4, false, 0, 4, 2200)]
    [InlineData(4, 5, false, -1, 0, 3032)]
    [InlineData(0, 0, true, -5, -5, 3032)]
    public void InclusiveEdgesAgreeWithLiveContactAfterFlooringBothOrigins(int dx, int dy, bool hit,
        short x, short y, int expected)
    {
        var first = First with { X = (ushort)(128 + dx), Y = (ushort)(128 + dy) };
        var a = new Box((128.875 + dx, 128.125 + dy), (-3, -2), (3, 2));
        var b = new Box((128.125, 128.875), (-1, -2), (1, 2));
        Assert.Equal(hit, X3BusterControl.Intersects(a, b));
        foreach (ushort page in new ushort[] { 0x0D18, 0x0D00 })
        {
            var pair = new X3ActorPairClock(page, first, Second);
            Assert.Equal(new X3PairResult(hit, x, y), pair.Advance(Bank(), out int clocks));
            Assert.Equal(page == 0x0D18 ? expected : expected - 30, clocks);
        }
    }

    [Fact]
    public void NegativeOffsetsAndFlipsApplySeparatelyAfterWordWrap()
    {
        var bank = Bank();
        bank[0x40] = 255;
        bank[0x51] = 255;
        var pair = new X3ActorPairClock(0x1318, First with { X = 65535, Flags = 64 },
            Second with { X = 0, Flags = 128 });
        Assert.Equal(new X3PairResult(true, -5, 4), pair.Advance(bank, out int clocks));
        Assert.Equal(3032 + 2 * 18 + 2 * 32 + 54, clocks);
        bank[0x42] = 255;
        bank[0x52] = 1;
        pair = pair with { Second = pair.Second with { X = 1 } };
        Assert.Equal(new X3PairResult(false, 0, 4), pair.Advance(bank, out clocks));
        Assert.Equal(2200 + 18 + 32 + 54, clocks);
    }

    [Fact]
    public void MissingDescriptorPreservesBothScratchWords()
    {
        var pair = new X3ActorPairClock(0x1318, default, Second);
        Assert.Equal(default, pair.Advance([], out int clocks));
        Assert.Equal(178, clocks);
        pair = pair with { First = First, Second = default };
        Assert.Equal(default, pair.Advance([], out clocks));
        Assert.Equal(246, clocks);
        var unknown = pair with { Second = Second with { Descriptor = 0x7FFF } };
        Assert.Throws<NotSupportedException>(() => unknown.Advance(Bank(), out _));
    }

    [Theory]
    [InlineData(0x80, 0, 1, 202, 12)]
    [InlineData(0x90, 1, 1, 248, 18)]
    [InlineData(0x90, 0, 0, 294, 24)]
    [InlineData(0x90, 0, 1, 2124, 24)]
    public void ReceiverClearsTheHighBitBeforeAnySlotCheck(byte health, byte delay, byte visible, int cycles, int penalty)
    {
        foreach (ushort page in new ushort[] { 0x0D18, 0x0D00 })
        {
            var scan = new X3ReceiverScanClock(page, health, delay, visible, 0, First);
            Assert.Equal(((byte)(health & 127), (ushort)0), scan.Advance(Bank(), new X3ReceiverWeapon?[9], out int clocks));
            Assert.Equal(page == 0x0D18 ? cycles : cycles - penalty, clocks);
        }
    }

    [Theory]
    [InlineData(0, 0, 1, 0, false, 2178)]
    [InlineData(0, 0, 0, 0, false, 4650)]
    [InlineData(0, 0, 0, 0, true, 3634)]
    [InlineData(0, 12, 0, 0, false, 556)]
    [InlineData(0, 21, 0, 0, false, 588)]
    [InlineData(0, 18, 0, 0, true, 3632)]
    [InlineData(0, 18, 0, 0, false, 4648)]
    [InlineData(0, 18, 0, 1, false, 2294)]
    [InlineData(1, 0, 0, 0, true, 3836)]
    [InlineData(8, 0, 0, 0, true, 5250)]
    public void WeaponFamiliesCanStopOrSkipTheScan(int index, byte family, byte disabled, byte exclusion,
        bool hit, int expected)
    {
        var shots = new X3ReceiverWeapon?[9];
        shots[index] = new(family, disabled, hit ? Second : Second with { X = 200 });
        var scan = new X3ReceiverScanClock(0x0D18, 0x90, 0, 0x81, exclusion, First);
        ushort slot = hit ? (ushort)(0x10D8 + index * 64) : (ushort)0;
        Assert.Equal(((byte)16, slot), scan.Advance(Bank(), shots, out int clocks));
        Assert.Equal(expected, clocks);
    }

    [Fact]
    public void MissesAndExclusionsLeaveTheNextWeaponEligible()
    {
        var scan = new X3ReceiverScanClock(0x0D18, 10, 0, 1, 1, First);
        var shots = new X3ReceiverWeapon?[9];
        shots[0] = new(0x12, 0, Second);
        shots[1] = new(0x0D, 0, Second with { X = 200 });
        shots[2] = new(0x12, 1, Second);
        shots[3] = new(0x0D, 0, Second);
        shots[4] = new(0x0D, 0, Second);
        var places = new List<ushort>();
        Assert.Equal(((byte)10, (ushort)0x1198), scan.Advance(Bank(), shots, out _, (page, _) => places.Add(page)));
        Assert.Equal(new ushort[] { 0x1118, 0x1198 }, places);
        shots[1] = new(0x0C, 0, Second);
        Assert.Equal(((byte)10, (ushort)0), scan.Advance(Bank(), shots, out _));
        Assert.Throws<ArgumentException>(() => scan.Advance(Bank(), shots[..8], out _));
    }
}
