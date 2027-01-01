using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Math.Fixed.Geometry;
using XSharp.Objects.X1;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class X1WreckStageTests
{
    private static X1SinkingShip ApproachShip(PackagedStage stage)
    {
        stage.LoadX1(1, 1);
        var game = stage.Game;
        for (int i = 0; i < 500 && game.Player is not { Alive: true, PlayerSpawning: false, InputLocked: false }; i++)
            stage.Tick();
        var player = game.Player;
        // Start past Anglerge and let the stage admit the ship through its own marker.
        player.Origin = (4720, 656);
        game.Camera.SetOrigin(game.Camera.Origin + new Vector(4592, 543) - game.Camera.LeftTop, false);
        game.Entities.OfType<CameraEventSpawner>().Single().OnCameraUpdated();
        for (int i = 0; i < 670 && player.Origin.X < 5376; i++)
            Move(stage, Keys.RIGHT | (i % 72 < 19 ? Keys.JUMP : Keys.NONE));
        return Assert.Single(game.Entities.OfType<X1SinkingShip>(), s => s.Alive);
    }

    private static void Move(PackagedStage stage, Keys input)
    {
        stage.Game.Player.Invincible = true;
        stage.Tick(input);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void ShipIsVisibleOverTheSeaAtTheSurface(bool originalSlots)
    {
        using var stage = new PackagedStage(originalSlots, keepFrames: true, nativeCameraBounds: true);
        var game = stage.Game;
        var raster = X2StageRaster.Attach(game);
        var ship = ApproachShip(stage);
        game.Player.Origin = (5440, 320);
        game.Player.Velocity = Vector.NULL_VECTOR;
        for (int t = 0; t < 145; t++) Move(stage, Keys.NONE);
        Assert.True(game.Player.Landed);
        var scroll = Assert.IsType<X1SinkingShipController>(XSharp.Engine.World.BackgroundLayout.FindScroll());
        Assert.True(scroll.BackgroundVisible);
        Assert.Same(ship, scroll.Ship);

        game.StageSize = (256, 224);
        game.DrawScale = 1;
        using var pass = new SnesPassCapture(game, 256, 224, logicalTarget: true);
        raster.Connect(pass);
        raster.StartActorPlane();
        game.World.RenderBackground(1);
        var hull = raster.Scanout().ToArray();
        raster.Start();
        game.Render(game);
        var scene = raster.Scanout().ToArray();
        game.World.BackgroundLayout.Visible = false;
        raster.Start();
        game.Render(game);
        var sea = raster.Scanout();

        int opaque = 0, changed = 0;
        for (int i = 0; i < hull.Length; i += 3)
        {
            if ((hull[i] | hull[i + 1] | hull[i + 2]) == 0) continue;
            opaque++;
            if (!scene.AsSpan(i, 3).SequenceEqual(sea.AsSpan(i, 3))) changed++;
        }
        Assert.Equal(10255, opaque);
        // Bombs, sprites and water can still cover individual pixels.
        Assert.InRange(changed, 9000, opaque);
    }

    [Theory]
    [InlineData(true, 5440, 12)]
    [InlineData(false, 5440, 12)]
    [InlineData(true, 5472, -5)]
    [InlineData(false, 5536, -5)]
    public void SurfaceDeckCarriesStandingXAcrossBothTurns(bool originalSlots, int x, int top)
    {
        using var stage = new PackagedStage(originalSlots, keepFrames: true, nativeCameraBounds: true);
        var ship = ApproachShip(stage);
        var player = stage.Game.Player;
        player.Origin = (x, 320);
        player.Velocity = Vector.NULL_VECTOR;
        for (int t = 0; t < 40; t++) Move(stage, Keys.NONE);
        for (int t = 0; t < 135; t++)
        {
            Move(stage, Keys.NONE);
            Assert.True(player.Landed, $"t={t}, {player.State}, X={player.Origin}, hull={ship.Origin}");
            Assert.Equal(ship.PixelOrigin.Y.Floor() + top, player.Hitbox.Bottom.Floor());
        }
        for (int t = 0; t < 5; t++) Move(stage, Keys.LEFT);
        Assert.True(player.Landed);
        Assert.True(player.Origin.X < x);
        for (int t = 0; t < 6; t++) Move(stage, Keys.JUMP);
        Assert.False(player.Landed);
        Assert.True(player.Hitbox.Bottom < ship.PixelOrigin.Y + top);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void SinkingLeavesAnExitUnderTheRightWall(bool originalSlots)
    {
        using var stage = new PackagedStage(originalSlots, keepFrames: true, nativeCameraBounds: true);
        var ship = ApproachShip(stage);
        var player = stage.Game.Player;
        ship.Break();
        for (int i = 0; i < 600 && ship.Phase != 6; i++) Move(stage, Keys.NONE);
        Assert.Equal(6, ship.Phase);

        for (int i = 0; i < 275; i++) Move(stage, i < 88 ? Keys.RIGHT : Keys.NONE);
        Assert.True(player.Landed);
        Assert.Equal(1135, player.PixelOrigin.Y.Floor());
        for (int i = 0; i < 169; i++) Move(stage, Keys.RIGHT);
        Assert.False(player.InputLocked || player.NoClip);
        Assert.True(player.Origin.X > 5640, $"Blocked at {player.Origin}, camera {stage.Game.Camera.LeftTop}");
        Assert.Equal(1199, player.PixelOrigin.Y.Floor());
        for (int i = 0; i < 130; i++) Move(stage, Keys.LEFT);
        Assert.InRange(player.PixelOrigin.X.Floor(), 5584, 5592);
        for (int i = 0; i < 110; i++) Move(stage, Keys.RIGHT | (i < 46 ? Keys.JUMP : Keys.NONE));
        Assert.True(player.Origin.X > 5696);
    }
}
