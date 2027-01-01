using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Math.Fixed.Geometry;
using XSharp.Objects.X1;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class X1WreckStageTests
{
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void SinkingLeavesAnExitUnderTheRightWall(bool originalSlots)
    {
        using var stage = new PackagedStage(originalSlots, keepFrames: true, nativeCameraBounds: true);
        stage.LoadX1(1, 1);
        var game = stage.Game;
        for (int i = 0; i < 500 && game.Player is not { Alive: true, PlayerSpawning: false, InputLocked: false }; i++)
            stage.Tick();
        var player = game.Player;
        // Start past Anglerge and let the stage admit the ship through its own marker.
        player.Origin = (4720, 656);
        game.Camera.SetOrigin(game.Camera.Origin + new Vector(4592, 543) - game.Camera.LeftTop, false);
        game.Entities.OfType<CameraEventSpawner>().Single().OnCameraUpdated();
        void Move(Keys input)
        {
            player.Invincible = true;
            stage.Tick(input);
        }
        for (int i = 0; i < 670 && player.Origin.X < 5376; i++)
            Move(Keys.RIGHT | (i % 72 < 19 ? Keys.JUMP : Keys.NONE));
        var ship = Assert.Single(game.Entities.OfType<X1SinkingShip>(), s => s.Alive);
        ship.Break();
        for (int i = 0; i < 600 && ship.Phase != 6; i++) Move(Keys.NONE);
        Assert.Equal(6, ship.Phase);

        for (int i = 0; i < 275; i++) Move(i < 88 ? Keys.RIGHT : Keys.NONE);
        Assert.True(player.Landed);
        Assert.Equal(1135, player.PixelOrigin.Y.Floor());
        for (int i = 0; i < 169; i++) Move(Keys.RIGHT);
        Assert.False(player.InputLocked || player.NoClip);
        Assert.True(player.Origin.X > 5640, $"Blocked at {player.Origin}, camera {game.Camera.LeftTop}");
        Assert.Equal(1199, player.PixelOrigin.Y.Floor());
        for (int i = 0; i < 130; i++) Move(Keys.LEFT);
        Assert.InRange(player.PixelOrigin.X.Floor(), 5584, 5592);
        for (int i = 0; i < 110; i++) Move(Keys.RIGHT | (i < 46 ? Keys.JUMP : Keys.NONE));
        Assert.True(player.Origin.X > 5696);
    }
}
