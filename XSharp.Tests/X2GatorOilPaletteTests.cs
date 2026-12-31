using Moq;
using Moq.Protected;
using XSharp.Bosses.X2;
using XSharp.Engine;
using Box = XSharp.Math.Fixed.Geometry.Box;
using XSharp.Engine.Graphics;
using XSharp.Graphics;
using XSharp.Math.Geometry;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class X2GatorOilPaletteTests
{
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void OilFollowsTheMapPaletteThroughDefeatAndRecovery(bool indexed)
    {
        using var stage = new PackagedStage(true, keepFrames: true);
        var game = stage.Game;
        Mock.Get(game).Protected().SetupGet<bool>("SupportsSnesColorComposition").Returns(indexed);
        var (player, boss, _) = X2GatorCombatRouteTests.Enter(stage);
        for (int t = 3; t < 540; t++) stage.Tick(t is >= 20 and <= 97 ? Keys.RIGHT : Keys.NONE);
        var red = game.ForegroundPalette.GetColor(2);
        Check(red);
        player.Hurt(boss, 32);
        for (int i = 0; i < 70 && !boss.Exploding; i++) stage.Tick();
        Assert.True(boss.Exploding);

        // BG3 uses index 2 from the same first CGRAM row as the foreground.
        foreach (var (age, expected) in new (int, Color)[]
        {
            (154, new Color((int)red.R, 248, 248, 255)),
            (162, new Color(248, 248, 248, 255)),
            (246, new Color(248, 248, 248, 255)),
            (520, red)
        })
        {
            for (int i = 0; i < 520 && boss.DefeatPaletteTick + 1 < age && boss.Exploding; i++) stage.Tick();
            Check(expected);
            Assert.Equal(age, boss.DefeatPaletteTick);
            Assert.Equal(red, game.ForegroundPalette.GetColor(2));
            if (age == 154) DefeatArtBindingTests.CheckBlueBursts(game);
        }

        void Check(Color expected)
        {
            stage.TickAndRender(Keys.NONE);
            var calls = Mock.Get(game).Invocations;
            if (indexed)
            {
                var oil = Assert.Single(calls, call => call.Method.Name == nameof(BaseEngine.RenderSprite) &&
                    call.Arguments[0] is ITexture { Width: 224, Height: 48 });
                Assert.Equal(expected, Assert.IsAssignableFrom<Palette>(oil.Arguments[1]).GetColor(2));
            }
            else
            {
                var room = Assert.IsType<WheelGatorArena>(boss.Surface);
                var oil = game.WorldBoxToScreen(new Box(room.Origin.X.Floor() - 112, room.Origin.Y.Floor() + 72, 224, 48));
                var fills = calls.Where(call => call.Method.Name == nameof(BaseEngine.FillRectangle)
                    && call.Arguments[0] is RectangleF rect && rect.Height > oil.Height / 48 && rect.Bottom == oil.Bottom).ToList();
                Assert.NotEmpty(fills);
                Assert.Equal(oil.Width, fills.Sum(draw => ((RectangleF)draw.Arguments[0]!).Width));
                Assert.All(fills, draw => Assert.Equal(expected, Assert.IsType<Color>(draw.Arguments[1])));
            }
        }
    }
}
