using System;
using System.Buffers.Binary;
using XSharp.Engine.Parity;
using Xunit;

namespace XSharp.Tests;

public sealed class X3ActorWrapperClockTests
{
    [Theory]
    [InlineData(0, 0xF7A8, 464)]
    [InlineData(1, 0xF8A4, 290)]
    [InlineData(2, 0xF8D8, 464)]
    [InlineData(3, 0xF49B, 464)]
    [InlineData(4, 0xFA2F, 464)]
    [InlineData(5, 0xF527, 104)]
    [InlineData(6, 0xF6CF, 104)]
    [InlineData(7, 0xF6C8, 104)]
    public void WrapperIndexesThePoolAndChargesOnlyTheReachedStub(byte pool, int table, int expected)
    {
        byte[] bank = new byte[0x8000];
        foreach (byte family in new byte[] { 0, 1, 127, 128, 129, 255 })
        {
            int address = table - 0x8000 + 2 * (family & 127);
            BinaryPrimitives.WriteUInt16LittleEndian(bank.AsSpan(address), 0x8123);
            var clock = new X3ActorWrapperClock(pool, family);
            bank[0x123] = 0x60;
            Assert.Equal(((ushort)0x8123, 0), clock.Dispatch(bank, out int empty));
            Assert.Equal(expected - 62, empty);
            bank[0x123] = 0x22;
            bank[0x124] = 0xCD;
            bank[0x125] = 0xAB;
            bank[0x126] = 0x02;
            bank[0x127] = 0x60;
            Assert.Equal(((ushort)0x8123, 0x02ABCD), clock.Dispatch(bank, out int clocks));
            Assert.Equal(expected, clocks);
            bank[0x127] = 0;
            Assert.Throws<ArgumentException>(() => clock.Dispatch(bank, out _));
            bank[address] = bank[address + 1] = 0;
        }
    }

    [Fact]
    public void UnsupportedDispatchesAreKeptOutsideTheClock()
    {
        byte[] bank = new byte[0x8000];
        var clock = new X3ActorWrapperClock(0, 1);
        Assert.Throws<ArgumentOutOfRangeException>(() => new X3ActorWrapperClock(8, 0).Dispatch(bank, out _));
        Assert.Throws<ArgumentException>(() => clock.Dispatch(new byte[0x7FFF], out _));
        Assert.Throws<ArgumentException>(() => clock.Dispatch(bank, out _));
        BinaryPrimitives.WriteUInt16LittleEndian(bank.AsSpan(0x77AA), 0xFFFF);
        bank[^1] = 0x22;
        Assert.Throws<ArgumentException>(() => clock.Dispatch(bank, out _));
        bank[^1] = 0x60;
        Assert.Equal(((ushort)0xFFFF, 0), clock.Dispatch(bank, out int clocks));
        Assert.Equal(402, clocks);
    }
}
