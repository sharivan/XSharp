using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Enemies.X1;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class X1CompressorStageTests
{
    [Theory]
    [InlineData(4576, 432)]
    [InlineData(4818, 400)]
    [InlineData(4978, 400)]
    [InlineData(5232, 432)]
    public void PlateStopsAboveTheBelt(int x, int belt)
    {
        using var stage = new PackagedStage(true, keepFrames: true, nativeCameraBounds: true);
        var game = stage.Game;
        var raster = X2StageRaster.Attach(game);
        stage.LoadX1(4, 1);
        for (int i = 0; i < 500 && game.Player is not { Alive: true, PlayerSpawning: false, InputLocked: false }; i++)
            stage.Tick();
        game.Camera.FocusOn = null!;
        game.Camera.NoConstraints = true;
        game.Camera.StopMoving();
        game.Camera.LeftTop = (x - 128, 256);
        var player = game.Player;
        player.NoClip = true;
        player.Invincible = true;
        player.Origin = (x - 64, 386);
        player.Velocity = Vector.NULL_VECTOR;
        game.Entities.OfType<CameraEventSpawner>().Single().RestartScan();
        game.CompleteGameplaySpawns();
        stage.Tick();

        var press = Assert.Single(game.Entities.OfType<Compressor>(), p => p.Alive && p.Origin.X.Floor() == x);
        game.StageSize = (256, 224);
        game.DrawScale = 1;
        using var pass = new SnesPassCapture(game, 256, 224, logicalTarget: true);
        raster.Connect(pass);
        void CheckEdge(int bottom)
        {
            Assert.Equal(bottom, press.Hitbox.Bottom.Floor());
            raster.StartActorPlane();
            press.Render(null!);
            int last = Array.FindLastIndex(raster.Scanout(), value => value != 0);
            Assert.True(last >= 0);
            Assert.Equal(bottom, game.Camera.Top.Floor() + last / (256 * 3) + 1);
        }

        CheckEdge(310);
        int t = 0;
        while (!press.Motion.RequestsImpact && t < 50)
        {
            player.Origin = (x - (++t == 1 ? 31 : 64), 386);
            stage.Tick();
        }
        Assert.Equal(belt == 432 ? 43 : 39, t);
        CheckEdge(belt - 1);
    }
}
