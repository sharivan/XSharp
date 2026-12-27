using XSharp.Bosses.X1;
using XSharp.Engine.Parity;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed class IntroBeeDeckSlotProbeTests
{
    [Theory]
    [InlineData(2672, 612.828125, 36, 640)]
    [InlineData(3312, 610.203125, 0, 642)]
    public void LandingChecksTheUnsnappedPositionAndKeepsTheFinalSignedOffset(
        int center, double before, byte airborne, int probeY)
    {
        var bank = new ContentObjectSlotPool(0x1628, 48, 16, true);
        Assert.True(bank.TryAllocate(30, out _));
        bank.WriteRetainedByte(30, 0x2D, 0x4B);
        bank.WriteRetainedByte(30, 0x2F, airborne);
        var seen = new List<(int X, int Y)>();
        BeeBladerDeck.RetainLandingProbe(bank, 30, (center, before), 1280, 1280, 0, point =>
        {
            Assert.Equal(3, point.Phase);
            seen.Add((point.X, point.Y));
            return point.X == center - 111 && point.Y >= 640 ? (byte)0x3B : (byte)0;
        });
        Assert.Equal(new[] { (center, probeY), (center - 111, probeY) }, seen);
        Assert.Equal(0x1791, bank.ReadRetainedWord(30, 0x29));
        Assert.Equal(4, bank.ReadRetainedByte(30, 0x2B));
        Assert.Equal(0x4B, bank.ReadRetainedByte(30, 0x2D));
        Assert.Equal(0x3B, bank.ReadRetainedByte(30, 0x2E));
        Assert.Equal(0, bank.ReadRetainedByte(30, 0x2F));
    }

    [Theory]
    [InlineData(0, 0x1700)]
    [InlineData(111, 0x176F)]
    public void FinalDeckProbeUsesTheFirstSupportedColumn(int support, int offsets)
    {
        var bank = new ContentObjectSlotPool(0x1628, 48, 16, true);
        Assert.True(bank.TryAllocate(1, out _));
        BeeBladerDeck.RetainLandingProbe(bank, 1, new Vector(300, 300), 1280, 1280, 0,
            sample => sample.X == 300 + support ? (byte)0x34 : (byte)0);
        Assert.Equal(offsets, bank.ReadRetainedWord(1, 0x29));
        Assert.Equal(0x34, bank.ReadRetainedByte(1, 0x2E));
    }
}
