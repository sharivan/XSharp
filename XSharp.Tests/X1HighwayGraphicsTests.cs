using System.Text.Json;
using XSharp.Engine.Timing;
using Xunit;

namespace XSharp.Tests;

public sealed class X1HighwayGraphicsTests
{
    // USA Rev 1 group 1. The sequence begins on the column crossing.
    // Each item is the pose part count, prior actor workload and new
    // player tile request. The overrun is not supplied to the scheduler.
    [Fact]
    public void TrafficChangesWhetherTheFinalPollMissesTheMainTask()
    {
        int[] parts = [9, 9, 7, 7, 7, 5, 5, 9, 9, 10, 10, 10, 9, 9, 9, 10, 10, 10];
        int[] playerDma = [0, 0, 28, 0, 0, 24, 0, 25, 0, 32, 0, 0, 31, 0, 0, 29, 0, 0];
        var state = X1HighwayGraphics.Start(1);
        for (int i = 0; i < parts.Length; i++)
        {
            var work = new X1HighwayWork(i is 0 or 11 ? 2 : 0, parts[i], true, false,
                i < 12 ? 2 : 1, 4, 0, playerDma[i]);
            var saved = JsonSerializer.Deserialize<X1HighwayGraphics>(JsonSerializer.Serialize(state));
            Assert.Equal(state, saved);
            state = saved.Advance(work, out var sample, out bool overrun);
            Assert.True(state.IsValid());
            Assert.Equal(i == 13, overrun);
            Assert.Equal(i < 8 ? 0x1F : i < 17 ? 0x30 : 0, sample.Key);
            Assert.Equal(i < 4 || i is >= 8 and <= 13, sample.Busy);
            Assert.Equal(playerDma[i] + (i switch { 5 or 14 => 64, 7 => 12, 16 => 46, _ => 0 }), sample.Tiles);
        }
        Assert.False(state.Active);

        // Same $30 descriptor, without the two vehicles and their exhaust.
        state = X1HighwayGraphics.Start(3);
        int[] quiet = [7, 7, 5, 5, 9, 9, 10, 10, 10, 9, 9];
        for (int i = 0; i < quiet.Length; i++)
        {
            var work = new X1HighwayWork(i switch { 0 => 2, 6 => 1, _ => 0 }, quiet[i], false, false, 0, 0, 0,
                i switch { 2 => 24, 4 => 25, 6 => 32, 9 => 31, _ => 0 });
            state = state.Advance(work, out var sample, out bool overrun);
            Assert.False(overrun);
            Assert.Equal(i == 0 || i is >= 3 and <= 5, sample.Busy);
        }
        Assert.False(state.Active);
    }

    [Theory]
    [InlineData(31, 95, 2)]
    [InlineData(32, 32, 1)]
    [InlineData(44, 44, 1)]
    public void CheckTileLimitBeforeSubmittingThePage(int tiles, int expected, int next)
    {
        var state = new X1HighwayGraphics(2, 0, 0, 1, 0);
        var after = state.Advance(default(X1HighwayWork) with { TileRequests = tiles }, out var sample, out bool hold);
        Assert.False(hold);
        Assert.Equal(next, after.Upload);
        Assert.Equal(expected, sample.Tiles);
        Assert.Equal(expected, after.PreviousTiles);
    }

    [Theory]
    [InlineData(318, 319, 0)]
    [InlineData(319, 321, 2)]
    [InlineData(328, 327, 1)]
    [InlineData(336, 335, 2)]
    public void ColumnWorkUsesBothScrollRates(int previous, int current, int expected) =>
        Assert.Equal(expected, X1HighwayWork.ChangedColumns(previous, current));

    [Fact]
    public void InvalidQueuesCannotEnterTheScheduler()
    {
        foreach (var invalid in new[] { -1, 0, 7, 8, 255 })
            Assert.False(X1HighwayGraphics.Start(invalid).Active);
        var state = X1HighwayGraphics.Start(1);
        Assert.True(state.IsValid());
        Assert.False((state with { Group = -1 }).IsValid());
        Assert.False((state with { Page = -1 }).IsValid());
        Assert.False((state with { Page = 3 }).IsValid());
        Assert.False((state with { Upload = 4 }).IsValid());
        Assert.False((state with { Progress = 550204 }).IsValid());
        Assert.False((state with { Progress = 100, Upload = 1 }).IsValid());
        Assert.False((state with { PreviousTiles = 256 }).IsValid());
        Assert.False((state with { Page = 2, Upload = 1 }).IsValid());
    }
}
