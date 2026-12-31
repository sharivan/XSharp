using System.Buffers.Binary;
using XSharp.Engine.Parity;
using Xunit;

namespace XSharp.Tests;

public sealed class X3MarkerClockTests
{
    private static byte[] Bank()
    {
        var bank = new byte[0x8000];
        bank[0x5FCE] = bank[0x6098] = bank[0x609A] = 5;
        void Put(int index, ushort value) =>
            BinaryPrimitives.WriteUInt16LittleEndian(bank.AsSpan(0x2172 + index), value);
        Put(10, 40);
        Put(12, 44);
        Put(40, 80);
        Put(42, 90);
        Put(83, 0xFFFF);
        Put(93, 0xFFFF);
        return bank;
    }

    private static byte[] Slot(byte id, byte phase, byte side, bool linked = true)
    {
        byte parameter = (byte)(id == 4 ? 16 : 1);
        return [1, phase, side, 0xA5, 0, 90, 0, 0, 90, 0, id, parameter, (byte)(linked ? 2 : 0),
            (byte)(linked ? 0xFA : 0), 0x81, 0x42];
    }

    [Theory]
    [InlineData(4, 710, 324)]
    [InlineData(0x15, 770, 384)]
    [InlineData(0x17, 770, 384)]
    public void SampleTheSignTwiceOnSetupAndClearOnlyTheRetiredWords(byte id, int steady, int setup)
    {
        var bank = Bank();
        foreach (var (x, side) in new[] { (89, 2), (90, 0), (0x805A, 2) })
        foreach (byte phase in new byte[] { 0, 2 })
        foreach (var (inside, link, extra) in new[] { (true, true, 0), (false, false, 362), (false, true, 510) })
        {
            var slot = Slot(id, phase, (byte)(phase == 0 ? 0 : side), link);
            var clock = new X3MarkerClock(0x1D18, (ushort)x, 90, 5);
            var next = clock.Advance(slot, inside, 1, 0, 255, bank);
            int total = steady + extra + (phase == 0 ? setup + 20 * side : 0);
            Assert.Equal(new X3MarkerVisit(total, 0, 255, (byte)(inside || !link ? 1 : 0)), next);
            Assert.Equal(inside ? 0x0201 : 0, BinaryPrimitives.ReadUInt16LittleEndian(slot));
            Assert.Equal(inside ? 0xA500 | side : 0, BinaryPrimitives.ReadUInt16LittleEndian(slot.AsSpan(2)));
            Assert.Equal(link ? 0xFA02 : 0, BinaryPrimitives.ReadUInt16LittleEndian(slot.AsSpan(12)));
            Assert.Equal(inside ? 0x4281 : 0, BinaryPrimitives.ReadUInt16LittleEndian(slot.AsSpan(14)));
        }
    }

    [Theory]
    [InlineData(89, 0, 6598, 0)]
    [InlineData(90, 2, 6424, 1)]
    public void PaletteListRunsBeforeTheLifetimeTestAndKeepsTheWordCarry(ushort x, byte side, int cost, byte selection)
    {
        var clock = new X3MarkerClock(0x1E08, x, 0, 5);
        foreach (bool inside in new[] { true, false })
        {
            var slot = Slot(0x17, 2, side);
            var next = clock.Advance(slot, inside, 1, 7, 255, Bank());
            Assert.Equal(new X3MarkerVisit(cost + (inside ? 0 : 510), selection, 256, (byte)(inside ? 1 : 0)), next);
            Assert.Equal(inside && side == 0 ? 0xA502 : 0, BinaryPrimitives.ReadUInt16LittleEndian(slot.AsSpan(2)));
        }
    }

    [Fact]
    public void OnlyCompleteReviewedTransfersCanBePriced()
    {
        var clock = new X3MarkerClock(0x1D28, 90, 90, 5);
        var bank = Bank();
        var slot = Slot(0x17, 2, 2);
        bank[0x2172 + 93] = 0;
        Assert.Throws<NotSupportedException>(() => clock.Advance(slot, true, 1, 0, 0, bank));
        Assert.Equal(Slot(0x17, 2, 2), slot);
        Assert.Throws<NotSupportedException>(() => clock.Advance(Slot(4, 2, 2), true, 1, 0, 0, bank));
        Assert.Throws<NotSupportedException>(() => clock.Advance(Slot(0x15, 2, 2), true, 1, 0, 0, bank));
        Assert.Throws<NotSupportedException>(() => clock.Advance(Slot(0x16, 2, 0), true, 1, 0, 0, bank));
    }
}
