using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Enemies.X1;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class X1RollingGabyoallStageTests
{
    [Theory]
    [InlineData(5885, 679)]
    [InlineData(5897, 566)]
    [InlineData(6524, 711)]
    [InlineData(6590, 599)]
    [InlineData(6814, 599)]
    [InlineData(6934, 599)]
    [InlineData(6946, 711)]
    public void FactoryCrawlersUseTheTwoTransferRowsInBothDirections(int x, int y)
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
        game.Camera.LeftTop = (x - 128, 512);
        var player = game.Player;
        player.NoClip = true;
        player.Invincible = true;
        player.Origin = (x - 64, 624);
        player.Velocity = Vector.NULL_VECTOR;
        game.Entities.OfType<CameraEventSpawner>().Single().RestartScan();
        game.CompleteGameplaySpawns();
        stage.Tick();

        var crawler = Assert.Single(game.Entities.OfType<RollingGabyoall>(), p =>
            p.Alive && p.Origin.Y.Floor() == y && System.Math.Abs(p.Origin.X.Floor() - x) <= 1);
        game.StageSize = (256, 224);
        game.DrawScale = 1;
        using var pass = new SnesPassCapture(game, 256, 224, logicalTarget: true);
        raster.Connect(pass);
        int[] counts = [308, 328, 302, 328, 210, 210, 0, 308];
        foreach (var direction in new[] { Direction.LEFT, Direction.RIGHT })
        {
            crawler.Direction = direction;
            for (int pose = 0; pose < counts.Length; pose++)
            {
                crawler.CurrentAnimation.CurrentFrame = pose;
                raster.StartActorPlane();
                crawler.Render(null!);
                var bytes = raster.Scanout();
                int count = 0;
                for (int i = 0; i < bytes.Length; i += 3)
                    if ((bytes[i] | bytes[i + 1] | bytes[i + 2]) != 0) count++;
                Assert.Equal(counts[pose], count);
            }
        }
    }
}
