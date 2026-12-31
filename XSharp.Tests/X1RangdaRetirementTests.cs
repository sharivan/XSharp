using XSharp.Bosses.X1;
using XSharp.Engine;
using Xunit;
using Stage = XSharp.Bosses.X1.RangdaRoom.Stage;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class X1RangdaRetirementTests
{
    [Theory]
    [InlineData("RLN", 0x1239, true)]
    [InlineData("RLN", 0x1239, false)]
    [InlineData("LRN", 0x1204, true)]
    [InlineData("LRN", 0x1204, false)]
    [InlineData("LNR", 0x1200, true)]
    [InlineData("LNR", 0x1200, false)]
    [InlineData("RNL", 0x122D, true)]
    [InlineData("RNL", 0x122D, false)]
    [InlineData("NLR", 0x1210, true)]
    [InlineData("NLR", 0x1210, false)]
    [InlineData("NRL", 0x120D, true)]
    [InlineData("NRL", 0x120D, false)]
    public void DestroyedNoseLeavesBothShuttersClosedThroughVictory(string order, int seed, bool originalSlots)
    {
        using var level = new PackagedStage(originalSlots);
        var room = Enter(level, seed);
        var game = level.Game;
        var parts = game.Entities.OfType<RangdaPart>().Where(p => p.Alive).ToDictionary(
            p => p.IsNose ? 'N' : p.Origin.X < room.RoomLeft + 128 ? 'L' : 'R');
        int hit = 0;
        bool locked = false;
        for (int t = 0; t < 6000 && room.Phase != Stage.Pause; t++)
        {
            level.Tick();
            if (locked)
            {
                Assert.NotEqual(Stage.Opening, room.Phase);
                Assert.DoesNotContain(game.Entities.OfType<RangdaWall>(), w => w.Alive);
            }
            if (hit == order.Length || parts[order[hit]] is not { AcceptShots: true } target) continue;
            game.Player.Hurt(target, 32);
            Assert.Equal(0, target.Health.Floor());
            if (order[hit++] != 'N') continue;
            locked = true;
            CheckClosed();
        }

        Assert.Equal(3, hit);
        Assert.Equal(Stage.Pause, room.Phase);
        Assert.Equal(0, room.Health.Floor());
        for (int x = 5; x <= 10; x++) Check(x, 13, 4);
        CheckClosed();
        for (int i = 0; i < 549; i++)
        {
            level.Tick();
            if (i == 40) Assert.Equal(Stage.Explosions, room.Phase);
            if (i is 40 or 294 or 548) CheckClosed();
        }
        Assert.Equal(Stage.End, room.Phase);

        void CheckClosed()
        {
            for (int i = 1; i <= 4; i++)
            for (int y = 1; y <= 11; y++)
            {
                Check(i, y, i == 4 ? 601 : 600);
                Check(15 - i, y, i == 4 ? 599 : 600);
            }
        }
        void Check(int x, int y, int map) => Assert.Same(game.ResolveLevelMap("ForegroundTilemap", map),
            game.World.ForegroundLayout.GetMapFrom(room.At(x * 16, y * 16)));
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void AReturnedLiveNoseStillOpensBothShuttersForTheEyes(bool originalSlots)
    {
        using var level = new PackagedStage(originalSlots);
        var room = Enter(level, 0x1200);
        var game = level.Game;
        var nose = Assert.Single(game.Entities.OfType<RangdaPart>(), p => p.Alive && p.IsNose);
        for (int t = 0; t < 2600 && !nose.AcceptShots; t++) level.Tick();
        Assert.True(nose.AcceptShots);
        for (int t = 0; t < 1200 && room.Phase != Stage.Opening; t++) level.Tick();
        Assert.Equal(Stage.Opening, room.Phase);
        for (int t = 0; t < 90 && room.Phase != Stage.Choose; t++) level.Tick();
        Assert.Equal(Stage.Choose, room.Phase);
        foreach (bool east in new[] { false, true })
        for (int i = 1; i <= 4; i++)
        for (int row = 0; row < 11; row++)
        {
            int tile = RangdaWall.RestoredMap(i, east, row);
            Assert.Same(game.ResolveLevelMap("ForegroundTilemap", tile),
                game.World.ForegroundLayout.GetMapFrom(room.At((east ? 15 - i : i) * 16, (row + 1) * 16)));
        }
    }

    private static RangdaRoom Enter(PackagedStage level, int seed)
    {
        level.LoadX1(10, 3);
        var game = level.Game;
        for (int t = 0; t < 1200; t++)
        {
            level.Tick(game.BossBattle ? Keys.NONE : Keys.RIGHT);
            if (game.Boss is RangdaRoom { Phase: Stage.Choose }) break;
        }
        var room = Assert.IsType<RangdaRoom>(game.Boss);
        Assert.Equal(Stage.Choose, room.Phase);
        game.Player.GodMode = true;
        game.RNG.UpdateSeed((ushort)seed);
        return room;
    }
}
