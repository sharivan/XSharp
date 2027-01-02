using XSharp.Bosses.X3;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class DopplerSigmaLayerTests
{
    [FinalRoom]
    [InlineData(true, true)]
    [InlineData(true, false)]
    [InlineData(false, true)]
    [InlineData(false, false)]
    public void KaiserRebuildsTheFaceAndWeakPointAfterEitherCapDirection(bool slots, bool right)
    {
        using var stage = new PackagedStage(slots, nativeCameraBounds: true);
        var body = BeginCap(stage);
        stage.Game.Player.GodMode = true;
        var expected = right ? Direction.RIGHT : Direction.LEFT;
        // Let the first form cross the room under its own control.
        for (int i = 0; i < 1300 && body.Direction != expected; i++) stage.Tick();
        Assert.True(body.Fighting);
        Assert.Equal(expected, body.Direction);
        Assert.Equal(right, body.PixelOrigin.X.Floor() < 1920);
        stage.Game.Player.GodMode = false;
        stage.Game.Player.Hurt(body, 32);
        Assert.True(body.Exploding);
        bool assembled = false;
        bool dialogue = false;
        int age = 0;
        for (int i = 0; i < 2200 && !body.Fighting; i++)
        {
            stage.Tick(Keys.SHOT);
            if (!body.Kaiser || body.Opening.Action < 6) continue;
            if (!assembled)
            {
                Assert.Equal(6, body.Opening.Action);
                Assert.Equal(new Vector(1972, 2688), body.PixelOrigin);
                Assert.Equal(1960, body.Hitbox.Origin.X.Floor());
                Assert.Equal(Direction.LEFT, body.Direction);
                assembled = true;
            }
            if (body.Opening.Action == 10 && body.Opening.Step < 6)
            {
                dialogue = true;
                Assert.True(body.Visible);
                int eyes = age++ switch
                {
                    < 8 => 25, < 16 => 26, < 24 => 27, < 32 => 28,
                    < 35 => 27, < 38 => 28, _ => 27
                };
                Assert.Equal(eyes, body.CurrentAnimation.CurrentFrame);
                var pages = stage.Game.Entities.OfType<DopplerSigmaHull>().Where(p => p.Alive).ToArray();
                Assert.Equal(2, pages.Length);
                Assert.All(pages, page => Assert.False(page.Visible));
                Assert.All(stage.Game.Entities.OfType<DopplerSigmaPart>().Where(p => p.Alive),
                    link => Assert.False(link.Visible));
            }
        }

        Assert.True(assembled && dialogue && body.Kaiser && body.Fighting);
        Assert.True(body.Visible);
        Assert.Equal(2, stage.Game.Entities.OfType<DopplerSigmaHull>().Count(p => p.Alive && p.Visible));
        Assert.Equal(Direction.LEFT, body.Direction);
        Assert.Equal(new Vector(1960, 2656), body.Hitbox.Origin);
    }

    private static DopplerSigma BeginCap(PackagedStage stage, bool levelTest = true)
    {
        stage.LoadX3(13, 0, levelTest);
        var game = stage.Game;
        var body = Assert.Single(game.Entities.OfType<DopplerSigma>());
        for (int i = 0; i < 400 && game.Player is not { Alive: true, PlayerSpawning: false, InputLocked: false }; i++)
            stage.Tick();
        X3SceneEntrance.Position(game, 1792, 2848, 1911, 2864);
        for (int i = 0; i < 3; i++) stage.Tick();
        DopplerHatchStageTests.Approach(stage);
        game.Player.Invincible = true;
        for (int i = 0; i < 2200 && !body.Fighting; i++) stage.Tick(Keys.SHOT);
        Assert.True(body.Fighting && !body.Kaiser);
        return body;
    }
}
