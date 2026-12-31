using System;
using System.Buffers.Binary;
using XSharp.Engine.Parity;
using Xunit;

namespace XSharp.Tests;

public sealed class X3PlayerIdleClockTests
{
    private static readonly X3AnimationTick Frame = new(0x09D8, 17, 0x9000, 0x80, 0x22);

    private static byte[] Bank(ushort address = 0x8300)
    {
        var bank = new byte[0x8000];
        BinaryPrimitives.WriteUInt16LittleEndian(bank, 0x8100);
        bank[2] = 0x3F;
        BinaryPrimitives.WriteUInt16LittleEndian(bank.AsSpan(0x1A0), (ushort)(address - 0x8100));
        bank[address - 0x8000] = 29;
        bank[address - 0x8000 + 1] = 1;
        bank[address - 0x8000 + 2] = 3;
        return bank;
    }

    [Theory]
    [InlineData(0, 255, 994, 255)]
    [InlineData(1, 128, 1032, 128)]
    [InlineData(0, 9, 1054, 8)]
    [InlineData(1, 1, 1092, 0)]
    [InlineData(255, 127, 1092, 126)]
    public void SignPrecedesTheFiringDecrement(byte resume, byte fire, int cost, byte next)
    {
        var player = new X3PlayerIdleClock(2, resume, fire, 0, 0x31, 0, Frame);
        var tick = Frame.Advance([], out int tickCost);
        Assert.Equal(232, tickCost);
        var after = player.Advance(0, tick, [], out int clocks);
        Assert.Equal(cost, clocks);
        Assert.Equal(player with { Resume = (byte)System.Math.Max(0, resume - 1), Fire = next, Frame = tick }, after);
    }

    [Theory]
    [InlineData(0x40, 3430)]
    [InlineData(0, 3462)]
    public void SetupClearsVelocityAndSkipsBothDecrements(byte facing, int cost)
    {
        var player = new X3PlayerIdleClock(0, 10, 1, 0x50, 0x5C, 0x178, Frame);
        var after = player.Advance(facing, null, Bank(), out int clocks);
        Assert.Equal(cost, clocks);
        Assert.Equal(player with
        {
            Phase = 2, Velocity = 0, Selector = 0x50, Frame = new(0x09D8, 29, 0x8300, 1, 0x83)
        }, after);
    }

    [Theory]
    [InlineData(0, 0x8300, 2366)]
    [InlineData(1, 0x8300, 2404)]
    [InlineData(1, 0x83FE, 2410)]
    [InlineData(1, 0x83FF, 2416)]
    public void ExpiryInstallsTheRelativeRecordInsteadOfTicking(byte resume, ushort address, int cost)
    {
        var player = new X3PlayerIdleClock(2, resume, 0, 0, 0, 0, Frame);
        var after = player.Advance(0, null, Bank(address), out int clocks);
        Assert.Equal(cost, clocks);
        Assert.Equal(new X3PlayerIdleClock(2, 0, 255, 0x50, 0x50, 0, new(0x09D8, 29, address, 1, 0x83)), after);
    }

    [Fact]
    public void RejectUnreviewedScriptsAndDoubleCharges()
    {
        var player = new X3PlayerIdleClock(2, 0, 0, 0, 0, 0, Frame);
        var bank = Bank();
        Assert.Throws<NotSupportedException>(() => player.Advance(0, Frame, bank, out _));
        Assert.Throws<NotSupportedException>(() => (player with { Fire = 1 }).Advance(0, null, bank, out _));
        Assert.Throws<NotSupportedException>(() => (player with { Phase = 4 }).Advance(0, null, bank, out _));
        Assert.Throws<NotSupportedException>(() => (player with { Phase = 0 }).Advance(0, null, bank, out _));
        Assert.Throws<NotSupportedException>(() => player.Advance(0, null, [], out _));
        bank[2] = 1;
        Assert.Throws<NotSupportedException>(() => player.Advance(0, null, bank, out _));
        bank[2] = 0x3F;
        BinaryPrimitives.WriteUInt16LittleEndian(bank.AsSpan(0x1A0), 0x7EFF);
        Assert.Throws<NotSupportedException>(() => player.Advance(0, null, bank, out _));
    }
}
