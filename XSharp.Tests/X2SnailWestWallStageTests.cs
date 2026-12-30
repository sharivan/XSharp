using Moq;
using XSharp.Bosses.X2;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Graphics;
using Xunit;
using Phase = XSharp.Bosses.X2.CrystalSnailProjectile.Phase;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class X2SnailWestWallStageTests
{
    [Fact]
    public void WalkingInFromTheGateLeavesTwoOpaqueDrawsBeforeTheCrystalOpensAroundX()
    {
        using var stage = new PackagedStage(true, keepFrames: true, nativeCameraBounds: true);
        stage.LoadX2(6, 3);
        var game = stage.Game;
        game.StageSize = (256, 224);
        game.DrawScale = 1;
        // Zero is the first update after loading. The door timing selects the
        // first volley without changing the random seed or the boss's state.
        for (int tick = 0; tick <= 1503; tick++)
        {
            stage.Tick(tick switch
            {
                >= 325 and <= 397 => Keys.RIGHT,
                >= 1314 and <= 1434 => Keys.LEFT,
                _ => Keys.NONE
            });
            if (tick == 397) Assert.True(game.Player.CrossingBossDoor);
            if (tick is 1007 or 1035 or 1059 or 1079 or 1095) CheckLanding(game);
            if (tick == 1434)
            {
                var shots = game.Entities.OfType<CrystalSnailShot>().Where(s => s.Alive && s.Projectile != null)
                    .OrderBy(s => s.ControllerPriority).ToArray();
                Assert.Equal(new[] { Phase.Flight, Phase.Capture, Phase.Flight }, shots.Select(s => s.Projectile!.State));
                Assert.Same(shots[1], game.Player.CaptureOwner);
                Assert.Equal((5398, 5412), (game.Player.Origin.X.Floor(), shots[1].Origin.X.Floor()));
            }
            // $30 pose 10 covers the player for two updates. Pose 11
            // reveals both held cells, including during the following rise.
            if (tick is 1440 or 1441) CheckTrap(game, 10, 0, 1076);
            if (tick == 1442) CheckTrap(game, 11, 344, 502);
            if (tick is 1443 or 1445 or 1453 or 1503) CheckTrap(game, 11, 329, 502);
        }
    }

    private static void CheckLanding(BaseEngine game)
    {
        var boss = Assert.Single(game.Entities.OfType<CrystalSnail>(), b => b.Alive);
        Assert.Equal((686, 703), (boss.Origin.Y.Floor(), boss.CollisionBox.Bottom.Floor()));
        var mock = Mock.Get(game);
        mock.Invocations.Clear();
        game.DrawWorldActors(boss.ObjectPlane);
        var draw = Assert.Single(mock.Invocations, c => c.Method.Name == nameof(BaseEngine.RenderSprite)
            && ReferenceEquals(c.Arguments[1], boss.Palette));
        var pixels = X2IndexedActorPlane.Compose(game, draw);
        Assert.Equal(1020, pixels.Count(p => p != 0));
        Assert.Equal(701, game.Camera.Top.Floor() + Array.FindLastIndex(pixels, p => p != 0) / 256);
    }

    private static void CheckTrap(BaseEngine game, int pose, int exposed, int crystalPixels)
    {
        var player = game.Player;
        var crystal = Assert.IsType<CrystalSnailShot>(player.CaptureOwner);
        Assert.True(player.Visible && crystal.Visible);
        Assert.Equal(pose, crystal.CurrentAnimation.CurrentFrame);
        var mock = Mock.Get(game);
        mock.Invocations.Clear();
        game.DrawWorldActors(player.ObjectPlane);
        var draws = mock.Invocations.Where(i => i.Method.Name == nameof(BaseEngine.RenderSprite) &&
            i.Arguments[1] is Palette { Name: "X2 Buster Player" or CrystalSnailAtlas.Sheet }).ToArray();
        var body = Assert.Single(draws, call => ReferenceEquals(player.Palette, call.Arguments[1]));
        var shell = Assert.Single(draws, call => ReferenceEquals(crystal.Palette, call.Arguments[1]) &&
            call.Arguments[0] is ITexture { Width: 32, Height: 40 });
        Assert.True(Array.IndexOf(draws, body) < Array.IndexOf(draws, shell));
        var x = X2IndexedActorPlane.Compose(game, body);
        var ice = X2IndexedActorPlane.Compose(game, shell);
        var plane = X2IndexedActorPlane.Compose(game, draws);
        Assert.Contains(x, p => p != 0);
        int visible = 0, covered = 0;
        for (int i = 0; i < plane.Length; i++)
        {
            if (x[i] != 0 && ice[i] == 0 && plane[i] == x[i]) visible++;
            if (ice[i] != 0 && plane[i] == ice[i]) covered++;
        }
        Assert.Equal((exposed, crystalPixels), (visible, covered));
    }
}
