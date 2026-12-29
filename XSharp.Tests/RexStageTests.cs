using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Enemies.X3;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class RexStageTests
{
    [Fact]
    public void TheBodyBelongsToX3AndItsWritersStayPrivate()
    {
        var registry = new EnemyContentRegistry();
        Assert.Null(registry.GetDefaultActorType(OriginalGame.X3, 0x51));
        registry.RegisterModule(new X3EnemiesModule());
        Assert.Equal(typeof(Rex), registry.GetDefaultActorType(OriginalGame.X3, 0x51));
        Assert.Null(registry.GetDefaultActorType(OriginalGame.X3, 0x3E));
        Assert.Null(registry.GetDefaultActorType(OriginalGame.X2, 0x51));
        Assert.Null(registry.GetDefaultActorType(OriginalGame.X1, 0x51));
    }

    private sealed class RoomFact : FactAttribute
    {
        public RoomFact()
        {
            var names = typeof(Rex).Assembly.GetManifestResourceNames()
                .Concat(typeof(RexStageTests).Assembly.GetManifestResourceNames()).ToHashSet();
            if (!(names.Contains("Objects/X3/Rex.bin") && names.Contains("Objects/X3/RexGate.bin") &&
                names.Contains("Objects/X3/RexPartner.bin")))
                Skip = "Requires the three local REX-2000 object banks.";
        }
    }

    [RoomFact]
    public void TheOriginalRoomAdmitsTheBodyThenTheLinkedGateAndThreeTimers()
    {
        using var stage = new PackagedStage(true, nativeCameraBounds: true);
        stage.LoadX3(10, 0);
        var engine = stage.Game;
        Assert.True(engine.Content.TryCreate(OriginalGame.X3, 0x51, engine, 1, default, out var rejected));
        Assert.Null(rejected);
        for (int i = 0; i < 400 && engine.Player is not { Alive: true, PlayerSpawning: false, InputLocked: false }; i++)
            stage.Tick();
        var body = Assert.Single(engine.Entities.OfType<Rex>());
        Assert.False(body.Alive);
        Assert.Equal(new Vector(2688, 672), body.Origin);
        var camera = engine.Camera;
        var player = engine.Player;
        var bounds = new Box(2304, 512, 608, 224);
        var controller = Assert.Single(engine.Entities.OfType<X3CameraBoundsController>());
        Assert.Equal(player, camera.FocusOn);
        controller.OnCameraConstraintsRequested(bounds);
        player.Origin = (2576, 671);
        player.Invincible = true;
        // Supply a completed room transfer. Setting LeftTop alone
        // clamps against the room we are leaving.
        camera.SetOrigin(camera.Origin + new Vector(2432, 512) - camera.LeftTop, false);
        for (int i = 0; i < 12 && !body.Alive; i++) stage.Tick();
        Assert.True(body.Alive, $"Camera {camera.LeftTop}, player {player.Origin}, bounds {engine.CameraConstraintsBox}");
        Assert.True(player.InputLocked, $"Entry lock at {player.Origin}");
        Assert.Equal(32, body.Health.Floor());
        Assert.Equal(RexPhase.Approach, body.Control.Phase);
        Assert.InRange((int)body.CameraEventSlotAddress, 0x0D18, 0x1098);
        Assert.Single(engine.Entities.OfType<RexAttachment>());
        for (int i = 0; i < 5 && body.Countdown == 0; i++) stage.Tick();
        var gate = Assert.Single(engine.Entities.OfType<RexGate>());
        Assert.Equal(48, gate.Health.Floor());
        Assert.Equal(new Vector(3024, 680), gate.PixelOrigin);
        Assert.Equal(9, body.Countdown);
        var timers = engine.Entities.OfType<RexTimer>().OrderBy(t => t.CameraEventSlotAddress).ToArray();
        Assert.Equal(3, timers.Length);
        Assert.Equal(new[] { 2656, 2816, 2976 }, timers.Select(t => t.PixelOrigin.X.Floor()));
        Assert.Equal(5, timers.Select(t => t.CameraEventSlotAddress).Append(gate.CameraEventSlotAddress)
            .Append(body.CameraEventSlotAddress).Distinct().Count());

        for (int i = 0; i < 420 && body.Control.Phase == RexPhase.Approach; i++) stage.Tick();
        Assert.Equal(RexPhase.Combat, body.Control.Phase);
        var partner = Assert.Single(engine.Entities.OfType<RexPartner>());
        var locked = body.Origin;
        Assert.True(player.InputLocked, "The fixed actor still holds the approach.");
        for (int i = 0; i < 32; i++)
        {
            stage.Tick();
            Assert.Equal(locked, body.Origin);
            Assert.True(partner.Control.RestrictEnemies, partner.Control.Phase.ToString());
        }
        Assert.Equal(RexPartnerControl.Step.FirstMessage, partner.Control.Phase);
        for (int i = 0; i < 640 && partner.Control.RestrictEnemies; i++) stage.Tick(Keys.SHOT);
        Assert.False(partner.Control.RestrictEnemies);
        Assert.False(player.InputLocked);
        Assert.Equal(RexPartnerControl.Step.Watch, partner.Control.Phase);
        Assert.Equal(1852, partner.Control.Timer);
        Assert.False(partner.Visible);
        Assert.Equal(3000, partner.Origin.X.Floor());
    }
}
