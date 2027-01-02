using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Weapons;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class X1HomingTorpedoStageTests
{
    [Theory]
    [InlineData(false, false)]
    [InlineData(false, true)]
    [InlineData(true, false)]
    [InlineData(true, true)]
    public void LaunchedMissilesDisplayTheDirectionalImageWithoutASecondFlip(bool right, bool charged)
    {
        using var stage = new PackagedStage(true, keepFrames: true);
        var game = stage.Game;
        var raster = X2StageRaster.Attach(game);
        stage.LoadX1(1, 0, levelTest: true);
        game.StageSize = (256, 224);
        game.DrawScale = 1;
        using var pass = new SnesPassCapture(game, 256, 224, logicalTarget: true);
        raster.Connect(pass);
        for (int i = 0; i < 500 && game.Player is not { Alive: true, PlayerSpawning: false, InputLocked: false }; i++)
            stage.Tick();
        var launch = game.Camera.LeftTop + (128, 112);
        Assert.True(game.SpawnX1Projectile<X1HomingTorpedoWeapon>(game.Player, BaseEngine.HomingTorpedoWeaponId,
            launch, right ? Direction.RIGHT : Direction.LEFT, charged));
        stage.Tick();
        stage.Tick();
        var missiles = game.AliveEntities.OfType<X1HomingTorpedoWeapon>().ToArray();
        Assert.Equal(charged ? 5 : 1, missiles.Length);
        foreach (var shot in missiles)
        {
            int selector = (right ? 12 : 4) - unchecked((sbyte)shot.Subtype) / 2;
            int image = (charged ? 16 : 0) + selector;
            Assert.Equal(image, shot.CurrentAnimation.CurrentFrame);
            var frame = game.HomingTorpedoProgram.Art.Poses.Frames[image];
            var point = game.WorldVectorToScreen(shot.PixelOrigin, false);
            raster.StartActorPlane();
            shot.Render(null!);
            var rgb = raster.Scanout();
            for (int y = 0; y < frame.Height; y++)
            for (int x = 0; x < frame.Width; x++)
            {
                int dst = 3 * (((int)point.Y - frame.Y + y) * 256 + (int)point.X - frame.X + x);
                int pixel = rgb[dst] << 16 | rgb[dst + 1] << 8 | rgb[dst + 2];
                Assert.Equal(frame.Pixels[y * frame.Width + x] & 0xFFFFFF, pixel);
            }
        }
    }
}
