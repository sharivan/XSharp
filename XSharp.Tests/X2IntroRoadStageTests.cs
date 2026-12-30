using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.World;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class X2IntroRoadStageTests
{
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void TheImpactAndFactoryBoundsHaveSeparateHandoffs(bool native)
    {
        using var stage = new PackagedStage(true, keepFrames: true, nativeCameraBounds: native);
        stage.LoadX2(0, 0);
        var game = stage.Game;
        game.StageSize = (256, 224);
        for (int i = 0; i < 1100; i++)
        {
            stage.Tick();
            if (game.Entities.OfType<X2ActorDispatcher>().Any(driver =>
                driver.Ride?.State == X2IntroControl.Phase.Done)) break;
        }

        var x = game.Player;
        var camera = game.Camera;
        var road = Assert.Single(game.Entities.OfType<X2IntroRoad>());
        Assert.Equal(new Vector(4016, 655), x.PixelOrigin);
        Assert.False(x.InputLocked);
        Assert.Equal(new Vector(3936, 512), camera.LeftTop);
        for (int i = 0; i < 90; i++) stage.Tick(Keys.LEFT);
        Assert.Equal(new Vector(3936, 512), camera.LeftTop);
        Assert.Equal(3944, x.PixelOrigin.X.Floor());
        Assert.Equal(3936, game.CameraConstraintsBox.Left.Floor());
        if (native)
        {
            var bounds = Assert.Single(game.Entities.OfType<NativeCameraBoundsController>());
            Assert.Equal(3936, (int)bounds.EffectiveBounds.MinX);
            Assert.Equal(3936, (int)bounds.RequestedBounds.MinX);
            CheckRoadCoverage();
        }

        // Pass the checkpoint in both directions, staying short of
        // the transition at $10C0. Do not reset the graphics on return.
        x.Invincible = true;
        for (int i = 0; i < 370 && x.Origin.X < 4230; i++) stage.Tick(Keys.RIGHT);
        Assert.InRange(x.PixelOrigin.X.Floor(), 4230, 4232);
        Assert.Equal(1, (int)game.CurrentCheckpoint.Point);
        CheckSky();
        for (int i = 0; i < 240; i++) stage.Tick(Keys.LEFT);
        Assert.Equal(3944, x.PixelOrigin.X.Floor());
        CheckSky();

        for (int i = 0; i < 420 && road.Enabled; i++)
        {
            if (game.CurrentCheckpoint.Point == 1) CheckSky();
            stage.Tick(Keys.RIGHT);
        }
        Assert.False(road.Enabled);
        Assert.InRange(x.PixelOrigin.X.Floor(), 4288, 4289);
        Assert.Equal(60, road.Timer);
        Assert.Equal(new Vector(0, 1280), BackgroundLayout.FindScroll().BackgroundCameraPosition);
        int initial = 0;
        for (int i = 0; i < 96; i++)
        {
            stage.Tick(Keys.RIGHT);
            if (i >= 20) continue;
            int target = (camera.Left.Floor() >> 1) - 2432;
            initial = i == 0 ? target + 256 : initial - 16;
            var bg = BackgroundLayout.FindScroll();
            Assert.False(bg.RepeatHorizontally);
            Assert.Equal(new Vector(System.Math.Max(initial, target), System.Math.Max(512 - i * 16, 256)),
                bg.BackgroundCameraPosition);
        }
        for (int i = 0; i < 240; i++) stage.Tick(Keys.LEFT);
        Assert.Equal(new Vector(4160, 512), camera.LeftTop);
        Assert.Equal(4168, x.PixelOrigin.X.Floor());
        Assert.False(road.Alive);
        Assert.NotSame(road, BackgroundLayout.FindScroll());

        // Below the split the original still writes the double-speed
        // offset. The authored opaque foreground covers all those texels.
        void CheckRoadCoverage()
        {
            var foreground = game.World.ForegroundLayout;
            for (int y = 512 + road.Horizon; y < 512 + 224; y += 8)
                for (int x = 0; x < 4160; x += 8)
                {
                    var cell = foreground.GetMapAtCell(y >> 4, x >> 4)?[(y >> 3) & 1, (x >> 3) & 1];
                    Assert.True(cell?.Tile?.Data is { Length: 64 } data && !data.AsSpan().Contains((byte)0),
                        $"Uncovered road tile at {x}, {y}.");
                }
        }

        void CheckSky()
        {
            Assert.True(road.Enabled);
            var source = BackgroundLayout.FindScroll();
            Assert.Same(road, source);
            Assert.True(source.BackgroundVisible && source.RepeatHorizontally);
            Assert.Equal(new Vector(camera.Left.Floor() >> 1, 1280), source.BackgroundCameraPosition);
            Assert.Equal(camera.Left.Floor() << 1, road.Lower);
            Assert.Equal(152, road.Horizon);
        }
    }
}
