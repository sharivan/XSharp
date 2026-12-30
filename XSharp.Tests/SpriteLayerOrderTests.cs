using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.IO;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class SpriteLayerOrderTests
{
    public sealed class Piece : Sprite
    {
        public byte Selector { get; set; }
        protected override byte? OriginalObjectQueue => Selector;
    }

    [Theory]
    [InlineData(OriginalGame.X2, 12, 0)]
    [InlineData(OriginalGame.X1, 1, 1)]
    [InlineData(OriginalGame.X3, 1, 0)]
    [InlineData(OriginalGame.X2, 5, 1)]
    [InlineData(OriginalGame.X1, 2, 0)]
    public void ChangingMapPriorityPreservesObjectQueueOrderInBothDirections(OriginalGame game, int level, int home)
    {
        using var stage = new PackagedStage(true);
        switch (game)
        {
            case OriginalGame.X1: stage.LoadX1(level, 0, levelTest: true); break;
            case OriginalGame.X2: stage.LoadX2(level, (ushort)(level == 12 ? 1 : 0), levelTest: true); break;
            case OriginalGame.X3: stage.LoadX3(level, 0, levelTest: true); break;
        }
        var engine = stage.Game;
        Assert.Equal(game, engine.CurrentGame);
        bool arrived = false;
        for (int i = 0; i < 450; i++)
        {
            stage.Tick();
            if (engine.Player is not { Alive: true } entrant) continue;
            if (!entrant.PlayerSpawning) break;
            arrived = true;
            Assert.Equal(home, entrant.Layer);
        }
        Assert.True(arrived);
        var player = engine.Player;
        Assert.True(player.Alive);
        Assert.False(player.PlayerSpawning);
        Assert.Equal(home, player.Layer);
        int other = 1 - home;

        Piece Spawn(byte selector)
        {
            var actor = engine.Entities.Create<Piece>(new { Layer = home, Selector = selector }).Target;
            actor.Spawn();
            engine.CompleteGameplaySpawns();
            Assert.Equal(home, actor.Layer);
            return actor;
        }
        var front = Spawn(2);
        var rear = Spawn(4);
        void Check(int layer)
        {
            var selected = engine.GetSprites(layer).Where(s => s == player || s == front || s == rear);
            Assert.Equal(new Sprite[] { rear, player, front }, selected);
            for (int plane = 0; plane < 2; plane++)
            {
                var list = engine.GetSprites(plane);
                for (int i = 0; i < list.Count; i++)
                {
                    Assert.Equal(i, list[i].Priority);
                    Assert.Equal(plane, list[i].Layer);
                }
            }
        }

        Check(home);
        front.Layer = other;
        rear.Layer = other;
        player.SetSceneLayer(other == 0 ? SpriteLayerMode.BehindHighTiles : SpriteLayerMode.AboveHighTiles);
        Check(other);
        player.SetSceneLayer(SpriteLayerMode.Automatic);
        front.Layer = home;
        rear.Layer = home;
        Check(home);

        player.StartTeleporting(false);
        int departureY = player.Origin.Y.Floor();
        for (int i = 0; i < 50 && player.Origin.Y > departureY - 24; i++)
        {
            stage.Tick();
            Assert.Equal(home, player.Layer);
            Check(home);
        }
        Assert.True(player.Teleporting);
        Assert.True(player.Origin.Y <= departureY - 24);
    }
}
