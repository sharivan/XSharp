using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Players;
using XSharp.Engine.Parity;
using XSharp.Enemies.X3;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class X3BuffaloUpdraftTests
{
    [Theory]
    [InlineData(false, Keys.RIGHT)]
    [InlineData(true, Keys.LEFT)]
    public void TheBuffaloFanCannotLiftThePlayerThroughTheRoof(bool visiting, Keys exit)
    {
        using var stage = new PackagedStage(true, nativeCameraBounds: true)
        {
            ProfileOverride = visiting ? PlayerProfile.X1Strict : PlayerProfile.X3
        };
        stage.LoadX3(2, 1);
        var engine = stage.Game;
        for (int i = 0; i < 450 && engine.Player is not { Alive: true, PlayerSpawning: false, InputLocked: false }; i++)
            stage.Tick();
        var camera = engine.Camera;
        var player = engine.Player;
        var fan = Assert.Single(engine.Entities.OfType<WindTurbine>());
        var bounds = new X2CameraLimits(3840, 5120, 512, 768);
        var controller = Assert.Single(engine.Entities.OfType<X3CameraBoundsController>());
        var scanner = Assert.Single(engine.Entities.OfType<CameraEventSpawner>());
        var approach = new X2CameraLimits(3584, 5120, 512, 768);
        Assert.True(controller.TryTransferScene(approach, approach), "Failed to enter the shaft");
        player.Invincible = true;
        player.Origin = (4096, 864);
        void Scroll(int x, int y) => camera.SetOrigin(camera.Origin + new Vector(x, y) - camera.LeftTop, false);
        for (int x = 3839; x <= 3840; x++)
        {
            Scroll(x, 768);
            scanner.OnCameraUpdated();
        }
        Assert.True(fan.Spawning || fan.Alive, $"Missing column {fan.ProximitySpawnOrigin} at {camera.LeftTop}");
        Assert.True(controller.TryTransferScene(bounds, bounds), "Failed to enter the roof");
        Scroll(4280, 512);
        Assert.Equal(new Vector(4280, 512), camera.LeftTop);
        player.Origin = (4408, 575);
        player.Velocity = Vector.NULL_VECTOR;
        for (int i = 0; i < 5 && !fan.WindActive; i++) stage.Tick();
        Assert.True(fan.WindActive, $"Inactive {fan.Origin} at {camera.LeftTop}, player {player.Origin}");
        Assert.Equal(new Vector(4408, 912), fan.Origin.RoundToFloor());
        for (int i = 0; i < 100; i++)
        {
            stage.Tick();
            Assert.True(player.InUpdraft, $"Not in draft at {i}, {player.Origin} {fan.Origin}");
            Assert.True(player.Origin.Y >= 530, $"Visit {i}: {player.Origin}, speed {player.Velocity}, camera {camera.LeftTop}");
        }
        Assert.Equal(530, player.Origin.Y.Floor());
        Assert.Equal(player.Physics.MaximumFallSpeed, player.Velocity.Y);
        for (int i = 0; i < 45 && player.InUpdraft; i++) stage.Tick(exit);
        Assert.False(player.InUpdraft);
        Assert.False(player.InputLocked);
        for (int i = 0; i < 12; i++) stage.Tick(exit);
        Assert.True(player.Origin.Y > 560, $"No exit {player.Origin}");
    }
}
