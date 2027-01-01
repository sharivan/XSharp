using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Math.Fixed.Geometry;
using XSharp.Objects.X1;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class X1UtuborosStageTests
{
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void UpperDragonCrossesTheSand(bool slots)
    {
        using var stage = new PackagedStage(slots, keepFrames: true, nativeCameraBounds: true);
        var game = stage.Game;
        var raster = X2StageRaster.Attach(game);
        stage.LoadX1(1, 1);
        for (int i = 0; i < 500 && game.Player is not { Alive: true, PlayerSpawning: false, InputLocked: false }; i++)
            stage.Tick();
        game.Camera.FocusOn = null!;
        game.Camera.NoConstraints = true;
        game.Camera.StopMoving();
        game.Camera.LeftTop = (6272, 496);
        var player = game.Player;
        player.Invincible = true;
        player.NoClip = true;
        player.Origin = (6400, 608);
        player.Velocity = Vector.NULL_VECTOR;
        game.Entities.OfType<CameraEventSpawner>().Single().RestartScan();
        game.CompleteGameplaySpawns();
        game.StageSize = (256, 224);
        game.DrawScale = 1;
        using var pass = new SnesPassCapture(game, 256, 224, logicalTarget: true);
        raster.Connect(pass);
        for (int tick = 1; tick <= 680; tick++)
        {
            if (tick == 501) game.Camera.LeftTop = (6400, 536);
            stage.Tick();
            if (tick is not (420 or 480 or 590 or 660 or 670 or 680)) continue;

            var head = Assert.Single(game.Entities.OfType<X1Utuboros>(), h => h.Alive);
            var links = game.Entities.OfType<X1UtuborosLink>().OrderBy(s => s.Ordinal).ToArray();
            Assert.Equal(7, links.Length);
            Assert.Equal(links.Reverse().Cast<Sprite>().Append(head).Append(player),
                game.GetSprites(0).Concat(game.GetSprites(1))
                    .Where(s => s is X1Utuboros or X1UtuborosLink || s == player));

            // Isolate each link before drawing the high foreground tiles.
            // Neighboring links must not count as opaque sand.
            (int Shown, int Total) Crossing(int ordinal)
            {
                var part = links[ordinal - 1];
                Assert.True(part.Visible);
                raster.StartActorPlane();
                part.Render(null!);
                var actor = raster.Scanout().ToArray();
                game.World.RenderForeground(1);
                var top = raster.Scanout();
                int total = 0, shown = 0;
                for (int i = 0; i < actor.Length; i += 3)
                {
                    if ((actor[i] | actor[i + 1] | actor[i + 2]) == 0) continue;
                    total++;
                    if (actor.AsSpan(i, 3).SequenceEqual(top.AsSpan(i, 3))) shown++;
                }
                return (shown, total);
            }

            switch (tick)
            {
                case 420:
                    Assert.Contains(game.Entities.OfType<X1AnglergeSand>(), s => s.Alive && s.Visible);
                    Assert.Equal((768, 768), Crossing(2));
                    Assert.Equal((667, 768), Crossing(3));
                    Assert.Equal((39, 768), Crossing(4));
                    Assert.Equal((0, 477), Crossing(5));
                    break;
                case 480:
                    Assert.Equal((649, 1306), Crossing(7));
                    break;
                case 590:
                    Assert.Equal((0, 492), Crossing(1));
                    Assert.Equal((262, 492), Crossing(2));
                    Assert.Equal((768, 768), Crossing(3));
                    break;
                case 660:
                    Assert.Equal((93, 492), Crossing(6));
                    Assert.Equal((1293, 1312), Crossing(7));
                    break;
                case 670:
                    Assert.Equal(new Vector(6593, 708), links[5].PixelOrigin);
                    Assert.Equal(new Vector(6593, 684), links[6].PixelOrigin);
                    Assert.Equal((0, 492), Crossing(6));
                    Assert.Equal((908, 1312), Crossing(7));
                    break;
                case 680:
                    Assert.Equal((360, 1312), Crossing(7));
                    break;
            }
        }
    }
}
