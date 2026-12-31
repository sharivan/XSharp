using Moq;
using Moq.Protected;
using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Levels;
using XSharp.Graphics;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class X2AlarmPassTests
{
    [Theory]
    [InlineData(StageVariant.Original)]
    [InlineData(StageVariant.X2Final)]
    public void CentipedeSweepAndAlarmComposeAtFourTimesScaleWithoutRoundTrips(StageVariant route)
    {
        using var stage = new PackagedStage(true, keepFrames: true, nativeCameraBounds: true);
        stage.LoadX2(5, 0, levelTest: true, variant: route);
        var game = stage.Game;
        for (int i = 0; i < 310; i++) stage.Tick();
        Assert.Equal(route == StageVariant.X2Final, game.X2FinalStage);
        game.StageSize = (1024, 896);
        game.DrawScale = 4;
        int reads = 0, uploads = 0;
        var levels = new List<byte>();
        using var capture = new SnesPassCapture(game, 1024, 896);
        capture.Read = (_, _) => reads++;
        capture.Upload = _ => uploads++;
        bool accelerated = true;
        var mock = Mock.Get(game).Protected();
        mock.SetupGet<bool>("SupportsSnesFixedRed").Returns(() => accelerated);
        mock.Setup("DrawSnesFixedRed", ItExpr.IsAny<ITexture>(), ItExpr.IsAny<byte>())
            .Callback<ITexture, byte>((_, level) => levels.Add(level));

        // Baseline before the first searchlight at $29:E5F1.
        for (int n = 0; n < 4; n++) stage.TickAndRender(Keys.NONE);
        Assert.Equal(0, reads);
        Assert.Equal(0, uploads);
        Assert.Empty(levels);

        var x = game.Player;
        game.Camera.FocusOn = null!;
        game.Camera.StopMoving();
        game.Camera.NoConstraints = true;
        game.Camera.LeftTop = (704, 272);
        x.NoClip = true;
        x.Origin = (720, 376);
        Assert.Single(game.Entities.OfType<CameraEventSpawner>()).RestartScan();
        game.CompleteGameplaySpawns();
        var light = Assert.Single(game.AliveEntities.OfType<BleckerSpotlight>());
        var cone = light.SpriteSheet.GetFrameSequence("Original")[0].Texture;
        Assert.NotNull(cone);
        var fg = (LevelReaderTests.MemoryTexture)game.ForegroundPalette.Texture;
        var bg = (LevelReaderTests.MemoryTexture)game.BackgroundPalette.Texture;
        int sweepDraws = 0;
        for (int t = 0; t < 36; t++)
        {
            if (t == 2) x.Origin = light.Origin;
            reads = uploads = 0;
            levels.Clear();
            stage.TickAndRender(Keys.NONE);
            var calls = Mock.Get(game).Invocations;
            int drawn = calls.Count(i => i.Method.Name == nameof(BaseEngine.RenderSprite) &&
                ReferenceEquals(i.Arguments[0], cone));
            if (t < 2) sweepDraws += drawn;
            Assert.Equal(light.Visible ? 1 : 0, drawn);
            Assert.Equal(0, reads);
            Assert.Equal(0, uploads);

            // Two moving samples, contact, recovery 16, then all 31 nonzero
            // values and the next wrap. The light holds position on alarm.
            Assert.Equal(t < 2 ? 826 + t : 828, light.Origin.X.Floor());
            byte? expected = t < 2 ? null : t < 4 ? (byte)0 : (byte)((t - 3) & 31);
            Assert.Equal(expected, light.AlarmRed);
            if (expected is not > 0)
            {
                Assert.Empty(levels);
                continue;
            }
            // Lower maps, object palettes 4..7, upper map.
            Assert.Equal(3, levels.Count);
            Assert.All(levels, level => Assert.Equal(expected.Value, level));
            if (expected != 15) continue;

            // Freeze the same actors and map priorities. Neither renderer
            // should edit the stage palettes to apply the alarm.
            var locks = (fg.LockCount, bg.LockCount);
            levels.Clear();
            Assert.True((bool)capture.Call("RenderStageColor", Color.Black)!);
            Assert.Equal(3, levels.Count);
            Assert.Equal(0, reads);
            Assert.Equal(0, uploads);
            Assert.Equal(locks, (fg.LockCount, bg.LockCount));
            accelerated = false;
            Assert.True((bool)capture.Call("RenderStageColor", Color.Black)!);
            Assert.Equal(3, levels.Count);
            Assert.Equal(3, reads);
            Assert.Equal(3, uploads);
            Assert.Equal(locks, (fg.LockCount, bg.LockCount));
            accelerated = true;
        }
        Assert.Equal(1, sweepDraws);
    }
}
