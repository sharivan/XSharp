using System;
using System.Linq;
using XSharp.Engine;
using Xunit;

namespace XSharp.Tests;

public sealed class X2ObjectScanlineTests
{
    [Theory]
    [InlineData(false, 8)]
    [InlineData(true, 0)]
    public void ThirtyFourthColumnComesFromScreenLeftEvenWhenMirrored(bool mirror, int lost)
    {
        var rows = new X2ObjectScanlines();
        // The last sixteen pieces consume 32 columns, plus one small piece.
        // The first large piece must keep only its screen-left half.
        rows.Submit(null, [new(0, 0, 16), new(0, 0, 8)], 100, 80, mirror, false);
        rows.Submit(null, Enumerable.Repeat(new X2ObjectPiece(0, 0, 16), 16).ToArray(), 0, 80, false, false);
        Assert.True(rows.Evaluate());
        Assert.Equal(8, rows.Cuts.Count);
        for (int i = 0; i < 8; i++)
        {
            var cut = rows.Cuts[i];
            Assert.Equal((0, lost, i, 8), (cut.Part, cut.X, cut.Y, cut.Width));
        }
    }

    [Fact]
    public void OffscreenEntriesUseSlotsAndTheLastAssemblyCanBeTruncated()
    {
        var rows = new X2ObjectScanlines();
        // Sixteen HUD entries and 111 offscreen entries leave one slot.
        rows.Submit(null, Enumerable.Repeat(new X2ObjectPiece(0, 0, 8), 111).ToArray(), 260, 100, false, false);
        rows.Submit(null, [new(0, -16, 8), new(0, 0, 8), new(8, 0, 8)], 32, 0, true, false);
        Assert.True(rows.Evaluate());
        Assert.Equal(8, rows.Cuts.Count);
        for (int i = 0; i < 8; i++)
            Assert.Equal(new X2ObjectScanlines.Cut(null, 8, i, 8, 2), rows.Cuts[i]);
    }

    [Fact]
    public void ThirtyThirdObjectLosesRangeBeforeReverseFetchAndResetClearsIt()
    {
        var rows = new X2ObjectScanlines();
        var pieces = Enumerable.Repeat(new X2ObjectPiece(0, 0, 8), 33).ToArray();
        rows.Submit(null, pieces, 48, 221, false, false);
        Assert.True(rows.Evaluate());
        Assert.Equal(3, rows.Cuts.Count);
        Assert.All(rows.Cuts, cut => Assert.Equal(32, cut.Part));
        rows.Reset();
        rows.Submit(null, pieces.AsSpan(0, 32), 48, 221, false, false);
        Assert.False(rows.Evaluate());
        Assert.Empty(rows.Cuts);
    }

    [Theory]
    [InlineData(-256, true)]
    [InlineData(-16, false)]
    [InlineData(-8, false)]
    [InlineData(-7, true)]
    [InlineData(247, true)]
    [InlineData(248, false)]
    public void EdgeFetchIncludesOnlyEligibleColumns(int x, bool overflow)
    {
        var rows = new X2ObjectScanlines();
        rows.Submit(null, Enumerable.Repeat(new X2ObjectPiece(0, 0, 16), 16).ToArray(), 80, 100, false, false);
        rows.Submit(null, [new(0, 0, 8)], 24, 100, false, false);
        rows.Submit(null, [new(0, 0, 16)], x, 100, false, false);
        Assert.Equal(overflow, rows.Evaluate());
    }
}
