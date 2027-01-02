using Moq;
using Moq.Protected;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Math.Fixed.Geometry;
using XSharp.Objects.X1;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class X1OceanDefeatStageTests
{
    [Theory]
    [InlineData(0, true)]
    [InlineData(1, true)]
    [InlineData(0, false)]
    [InlineData(1, false)]
    public void DefeatBurstsReachTheCompositedOceanFrame(int room, bool slots)
    {
        CheckDefeat(slots, room, tail: null);
    }

    [Theory]
    [InlineData(true, true)]
    [InlineData(true, false)]
    [InlineData(false, true)]
    [InlineData(false, false)]
    public void UpperUtuborosHeadAndTailBurstsReachTheOceanFrame(bool slots, bool tail)
    {
        CheckDefeat(slots, 0, tail);
    }

    private static void CheckDefeat(bool slots, int room, bool? tail)
    {
        using var stage = new PackagedStage(slots, keepFrames: true, nativeCameraBounds: true);
        var game = stage.Game;
        Mock.Get(game).Protected().SetupGet<bool>("SupportsSnesColorComposition").Returns(true);
        var raster = X2StageRaster.Attach(game);
        stage.LoadX1(1, 1);
        game.StageSize = (256, 224);
        game.DrawScale = 1;
        using var pass = new SnesPassCapture(game, 256, 224, logicalTarget: true);
        raster.Connect(pass);
        for (int i = 0; i < 500 && game.Player is not { Alive: true, PlayerSpawning: false, InputLocked: false }; i++)
            stage.Tick();

        var body = tail.HasValue ? null : game.Entities.OfType<X1Anglerge>().OrderBy(b => b.Origin.X.Floor()).ElementAt(room);
        int x = body?.Origin.X.Floor() ?? 0;
        game.Camera.FocusOn = null!;
        game.Camera.NoConstraints = true;
        game.Camera.StopMoving();
        game.Camera.LeftTop = tail.HasValue ? (6272, 496) : (x - 136, 528);
        game.Player.Invincible = true;
        game.Player.NoClip = true;
        game.Player.Origin = tail.HasValue ? (6400, 608) : (x - 88, 648);
        game.Player.Velocity = Vector.NULL_VECTOR;
        game.Entities.OfType<CameraEventSpawner>().Single().RestartScan();
        game.CompleteGameplaySpawns();
        if (body != null)
        {
            for (int i = 0; i < 104; i++) stage.Tick();
            Assert.True(body.Alive);
            body.Break();
        }
        else
        {
            for (int i = 1; i <= 660; i++)
            {
                if (i == 501) game.Camera.LeftTop = (6400, 536);
                stage.Tick();
            }
            var head = Assert.Single(game.Entities.OfType<X1Utuboros>(), h => h.Alive);
            if (tail == true) head.Tail.Break();
            else head.Break();
        }

        for (int i = 1; i <= (body != null ? 129 : 20); i++)
        {
            stage.Tick();
            if (body != null)
            {
                if (i is not (11 or 66 or 116 or 129)) continue;
                Assert.Equal(i < 129, body.Alive);
            }
            else if (i is not (5 or 10 or 16 or 20)) continue;
            var bursts = game.AliveEntities.OfType<ExplosionEffect>().Where(e => e.Visible).ToArray();
            Assert.NotEmpty(bursts);
            // The body uses foreground tiles. A live effect alone does not
            // prove the explosions survive priority and underwater blending.
            byte[] shown = raster.Present().ToArray();
            foreach (var burst in bursts) burst.Visible = false;
            bool identical = shown.AsSpan().SequenceEqual(raster.Present());
            foreach (var burst in bursts) burst.Visible = true;
            Assert.False(identical, $"No explosion pixels in room {room} at defeat visit {i}.");
        }
    }
}
