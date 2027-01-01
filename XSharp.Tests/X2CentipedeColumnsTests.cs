using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Engine.Levels;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class X2CentipedeColumnsTests
{
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void FirstSixAdmissionsAndFirstTerrainStore(bool slots)
    {
        using var stage = new PackagedStage(slots, nativeCameraBounds: true);
        stage.LoadX2(5, 1, levelTest: true, variant: StageVariant.Original);
        var game = stage.Game;
        var columns = new CentipedeColumns();
        var spawns = new List<(int Tick, int X)>();
        int t = 0;
        bool Admit(int x, int y, int speed)
        {
            Assert.Equal((1472, 6), (y, speed));
            spawns.Add((t, x));
            return true;
        }
        foreach (int alarm in new[] { 0, 1, 1, 2, 3, 4, 0 })
            columns.Advance(4119, 3991, 1536, alarm, game.RNG, Admit);
        Assert.Equal(4, columns.Tier);
        Assert.Empty(spawns);

        // Pre-dispatch values at $03:E985, after other actors' draws.
        int[] camera = [3991, 3995, 3998, 4002, 4005, 4009, 4012, 4016, 4019, 4023, 4026];
        ushort[] seeds = [35655, 34362, 12857, 43624, 34609, 49928, 28551, 37429, 16566, 29823, 25956];
        for (t = 402; t <= 412; t++)
        {
            game.RNG.UpdateSeed(seeds[t - 402]);
            columns.Advance(4123, camera[t - 402], 1536, 0, game.RNG, Admit);
            if (t == 402) Assert.Equal(11444, game.RNG.Value);
            Assert.NotEqual(seeds[t - 402], game.RNG.Value);
        }
        Assert.Equal(new[] { (403, 4240), (407, 4272), (407, 4304), (408, 4208), (410, 4336), (411, 4368) }, spawns);
        Assert.Equal(6, columns.Pending);
        var map = game.World.ForegroundLayout;
        var first = game.ResolveLevelMap("ForegroundTilemap", 275);
        Assert.Same(first, map.GetMapFrom((4264, 2231)));
        Assert.NotSame(first, map.GetMapFrom((4264, 1719)));
        columns.Land(game, 4272, 1727);
        columns.Land(game, 4304, 1727);
        Assert.Equal(4, columns.Pending);
        Assert.Same(first, map.GetMapFrom((4264, 1719)));
        Assert.Same(first, map.GetMapFrom((4264, 2231)));
        foreach (int x in new[] { 4272, 4304 })
        {
            Assert.Same(first, map.GetMapFrom((x + 8, 1719)));
            Assert.Same(game.ResolveLevelMap("ForegroundTilemap", 270), map.GetMapFrom((x - 8, 1735)));
            Assert.Same(game.ResolveLevelMap("ForegroundTilemap", 271), map.GetMapFrom((x + 8, 1735)));
            Assert.NotSame(first, map.GetMapFrom((x - 8, 1751)));
        }
        columns.Finish(game, 4272, 1727);
        columns.Finish(game, 4304, 1727);
        foreach (int x in new[] { 4264, 4280, 4296, 4312 })
            Assert.Same(first, map.GetMapFrom((x, 1751)));
        Assert.Equal(4, columns.Pending);
        columns.Advance(5336, 4026, 1536, 0, game.RNG, Admit);
        Assert.True(columns.Closed);
    }

    [Theory]
    [InlineData(4287, 0)]
    [InlineData(4288, 4176)]
    [InlineData(5184, 0)]
    [InlineData(5344, 0)]
    [InlineData(5471, 5328)]
    [InlineData(5472, 0)]
    public void FirstRejectedCandidateStopsTheBatch(int left, int expected)
    {
        var field = new CentipedeColumns();
        int first = 0;
        field.Advance(4120, left - 8 * 32, 1536, 0, new RNG(35655), (x, y, speed) =>
        {
            first = x;
            return false;
        });
        Assert.Equal(expected, first);
        Assert.Equal(0, field.Pending);
    }

    [Fact]
    public void CorruptSeedCannotHangTheFrame()
    {
        var field = new CentipedeColumns();
        field.Advance(4120, 4300, 1536, 0, new RNG(0), (_, _, _) => throw new Exception());
        Assert.Equal(0, field.Pending);
    }
}
