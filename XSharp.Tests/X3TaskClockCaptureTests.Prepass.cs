using XSharp.Engine.Parity;
using Xunit;

namespace XSharp.Tests;

public sealed partial class X3TaskClockCaptureTests
{
    private sealed record PrepassInput(int Other, X3PlayerPrepassEntry Entry, X3PlayerPrepassResult After);

    private static int PrepassWork(PrepassInput? input, int before, int? nested = null)
    {
        if (input == null) return nested ?? before;
        Assert.InRange(input.Other, 0, before);
        int work = X3PlayerPrepassClock.Ordinary(input.Entry, out var after);
        Assert.Equal(input.After, after);
        int total = (nested ?? input.Other) + work;
        Assert.Equal(before, total);
        return total;
    }

    [Fact]
    public void ThePlayerPrepassUsesVelocityBeforeFacingAndKeepsTheFourContactThresholds()
    {
        Check(0, 0,  [616, 634, 686, 738, 790, 814], false);
        Check(0, 64, [606, 674, 726, 778, 830, 804], true);
        Check(1, 0,  [600, 668, 720, 772, 824, 798], true);
        Check(-256, 64, [610, 628, 680, 732, 784, 808], false);

        static void Check(short vx, byte flags, int[] clocks, bool right)
        {
            byte[] kinds = [0, 1, 2, 3, 4, 5, 8, 9, 12, 13, 130, 131, 255];
            int[] paths = [0, 1, 1, 2, 2, 3, 3, 4, 4, 5, 5, 1, 1];
            byte[] indices = right ? [4, 1, 0, 3, 2, 4] : [5, 0, 1, 2, 3, 5];
            for (int i = 0; i < kinds.Length; i++)
            {
                var entry = new X3PlayerPrepassEntry(vx, flags, kinds[i], 9, 18, 1, 2, 8, 0, 131, 35,
                    0x81, 0x41, 0x82, 0x4200, 0x4400, 0, 0);
                var expected = new X3PlayerPrepassResult(indices[paths[i]], 27, 11, 35, 2, 130, 4,
                    0, 0xF8, 0x4200, 0x4400, 0x4400);
                int total = 748 + clocks[paths[i]] + 3000;
                Assert.Equal(total, PrepassWork(new(748, entry, expected), total));
            }
        }
    }

    [Theory]
    [InlineData(0, 35, 0)]
    [InlineData(130, 32, 88)]
    [InlineData(131, 35, 32)]
    [InlineData(132, 64, 78)]
    [InlineData(32899, 64, 78)]
    public void PrepassKeepsGravityOnEqualityAndClearsFireBeforeMerging(ushort water, byte gravity, int extra)
    {
        foreach (ushort held in new ushort[] { 1, 0x4001 })
        foreach (ushort pressed in new ushort[] { 2, 0x4002 })
        {
            bool fire = ((held | pressed) & 0x4000) != 0;
            var entry = new X3PlayerPrepassEntry(0, 0, 0, 9, 18, 1, 2, 8, water, 131, 35,
                0x81, 0x41, 0, 0x4200, 0x4400, held, pressed);
            ushort previous = fire ? (ushort)0x400 : (ushort)0x4400;
            var expected = new X3PlayerPrepassResult(5, 27, 11, gravity, 2, 130, 0, 0, 0xF8,
                (ushort)(held | (fire ? 0x200 : 0x4200)), (ushort)(pressed | previous), previous);
            int total = 3616 + extra + (fire ? 174 : 0);
            Assert.Equal(total, PrepassWork(new(0, entry, expected), total));
        }
    }

    [Fact]
    public void MissingPrepassPreservesOlderInputAndAnActiveCeilingEffectIsNotAnOrdinaryVisit()
    {
        Assert.Equal(706, PrepassWork(null, 706));
        X3PlayerPrepassEntry active = new() { HistoryAF = 1 };
        Assert.Throws<NotSupportedException>(() => X3PlayerPrepassClock.Ordinary(active, out _));
    }
}
