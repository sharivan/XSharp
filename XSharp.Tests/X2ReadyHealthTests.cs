using XSharp.Engine;
using XSharp.Engine.Entities.HUD;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class X2ReadyHealthTests
{
    [Fact]
    public void ReadyHighlightUsesX2ObjectBankOneWithoutChangingX1()
    {
        using var stage = new PackagedStage(true, keepFrames: true, nativeCameraBounds: true);
        stage.LoadX2(3, 1);
        var game = stage.Game;
        var x2 = game.GetPaletteByName("Ready.X2");
        Assert.NotNull(x2);
        Assert.Equal(new XSharp.Graphics.Color(247, 247, 247), x2.GetColor(5));
        Assert.Equal(new XSharp.Graphics.Color(231, 231, 231), game.GetPaletteByName("Ready.X1").GetColor(5));
    }

    [Theory]
    [InlineData(true, 18)]
    [InlineData(false, 32)]
    public void CrabShowsTheFullLifeMeterBeforeTheBeamAndKeepsOneMeterAfterArrival(bool limited, int health)
    {
        using var stage = new PackagedStage(limited, keepFrames: true, nativeCameraBounds: true);
        stage.LoadX2(3, 1);
        var game = stage.Game;
        game.HealthCapacity = health;
        var meter = game.HP;
        for (int tick = 0; tick <= 302; tick++)
        {
            stage.Tick();
            if (tick < 107)
            {
                Assert.False(meter.Alive);
                continue;
            }

            Assert.Same(meter, game.HP);
            Assert.True(meter.Alive && meter.Visible, $"Missing X2 life meter at {tick}");
            Assert.Equal(health, meter.Capacity.Floor());
            Assert.Equal(health, meter.Value.Floor());
            Assert.Equal(HUDImage.X, meter.Image);
            Assert.Equal(tick >= 274, game.Player.Alive);
            if (tick == 272)
                Assert.Equal(992, game.Player.Origin.Y.Floor());
        }
        Assert.Equal(1119, game.Player.Origin.Y.Floor());
        game.Player.Health -= 2;
        stage.Tick();
        Assert.Equal(health - 2, meter.Value.Floor());
    }
}
