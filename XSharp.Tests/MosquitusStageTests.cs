using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Enemies.X3;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class MosquitusStageTests
{
    [Fact]
    public void ANewCampaignFollowsTheVileStreamBeforeLoadingTheRoom()
    {
        using var stage = new PackagedStage(true, nativeCameraBounds: true);
        stage.LoadX3(11, 0);
        var engine = stage.Game;
        Assert.Equal(14, (int)engine.CurrentStage);
        Assert.Empty(engine.Entities.OfType<Mosquitus>());
        Assert.True(engine.Content.TryCreate(OriginalGame.X3, 0x5B, engine, 0, default, out var absent));
        Assert.Null(absent);
    }

    private sealed class RoomTheoryAttribute : TheoryAttribute
    {
        public RoomTheoryAttribute()
        {
            var names = typeof(Mosquitus).Assembly.GetManifestResourceNames()
                .Concat(typeof(MosquitusStageTests).Assembly.GetManifestResourceNames()).ToHashSet();
            foreach (string bank in new[] { "Mosquitus", "MosquitusHazard", "MosquitusRescue", "ZeroBody", "ZeroBlade" })
                if (!names.Contains($"Objects/X3/{bank}.bin"))
                {
                    Skip = $"Requires the local X3 {bank} bank.";
                    break;
                }
        }
    }

    [RoomTheory]
    [InlineData(false)]
    [InlineData(true)]
    public void AnImportedPilotRequiresAnActivePlayerAndAnIndependentXReserve(bool active)
    {
        using var stage = new PackagedStage(true, nativeCameraBounds: true);
        stage.LoadX3(11, 0, levelTest: true);
        var engine = stage.Game;
        for (int i = 0; i < 400 && engine.Player is not { Alive: true, PlayerSpawning: false, InputLocked: false }; i++)
            stage.Tick();
        var player = engine.Player;
        int previous = player.Health.Floor();
        var initial = new byte[8192];
        initial[0x0A8E] = 2;
        initial[0x09FF] = 0x91;
        initial[0x1FB2] = 0x40;
        player.RestoreX3Story(initial, false);
        Assert.True(engine.X3ZeroUnavailable);
        Assert.False(engine.PlayerHasZSaber);
        Assert.False(player.TryDeployX3Zero());
        initial[0x1FB2] = 0x80;
        player.RestoreX3Story(initial, false);
        Assert.False(engine.X3ZeroUnavailable);
        Assert.True(engine.PlayerHasZSaber);
        Assert.False(player.TryDeployX3Zero());
        initial[0x1FB2] = 0;
        Assert.Throws<InvalidDataException>(() => player.RestoreX3Story(initial, true));
        Assert.False(player.PlayingX3Zero);
        Assert.Equal(previous, player.Health.Floor());
        initial[0x0A95] = 7;
        player.RestoreX3Story(initial, active);
        Assert.False(engine.X3ZeroUnavailable);
        Assert.False(engine.PlayerHasZSaber);
        Assert.Equal(active, player.PlayingX3Zero);
        Assert.Equal(active ? 17 : previous, player.Health.Floor());
    }

    [RoomTheory]
    [InlineData(false)]
    [InlineData(true)]
    public void DirectStageUsesTheSameEntranceAndBranchesOnlyAfterDefeat(bool zero)
    {
        using var stage = new PackagedStage(true, nativeCameraBounds: true);
        stage.LoadX3(11, 0, levelTest: true);
        var engine = stage.Game;
        Assert.Equal(11, (int)engine.CurrentStage);
        var body = Assert.Single(engine.Entities.OfType<Mosquitus>());
        Assert.False(body.Alive);
        Assert.Equal(new Vector(2752, 1920), body.Origin);
        Assert.True(engine.Content.TryCreate(OriginalGame.X3, 0x5B, engine, 1, default, out var absent));
        Assert.Null(absent);
        for (int i = 0; i < 400 && engine.Player is not { Alive: true, PlayerSpawning: false, InputLocked: false }; i++)
            stage.Tick();
        var player = engine.Player;
        Assert.False(player.InputLocked);
        player.Health = 14;
        Assert.False(player.TryDeployX3Zero(0));
        Assert.False(player.TryDeployX3Zero(29));
        if (zero) Assert.True(player.TryDeployX3Zero());
        Assert.Equal(zero, player.PlayingX3Zero);
        var camera = engine.Camera;
        var controller = Assert.Single(engine.Entities.OfType<X3CameraBoundsController>());
        controller.OnCameraConstraintsRequested(new Box(2560, 1792, 512, 224));
        player.Origin = (2610, 1951);
        player.Invincible = true;
        camera.SetOrigin(camera.Origin + new Vector(2495, 1792) - camera.LeftTop, false);
        var scanner = Assert.Single(engine.Entities.OfType<CameraEventSpawner>());
        scanner.OnCameraUpdated();
        camera.SetOrigin(camera.Origin + new Vector(2496, 1792) - camera.LeftTop, false);
        scanner.OnCameraUpdated();
        controller.CompleteDoorScroll(true);
        controller.CompleteDoorScroll(false);
        Assert.True(controller.TrySetSceneBounds(new Box(2560, 1792, 512, 224), out _));
        for (int i = 0; i < 12 && !body.Alive; i++) stage.Tick();
        Assert.True(body.Alive, $"Camera {camera.LeftTop}, player {player.Origin}, constraints {engine.CameraConstraintsBox}");
        Assert.True(player.InputLocked, $"Entry at {player.Origin}");
        Assert.False(player.TryDeployX3Zero());
        Assert.Equal(MosquitusPhase.Entry, body.Control.Phase);
        Assert.InRange((int)body.CameraEventSlotAddress, 0x0D18, 0x1098);
        for (int i = 0; i < 120 && body.Control.Phase == MosquitusPhase.Entry; i++) stage.Tick();
        Assert.Equal(MosquitusPhase.Combat, body.Control.Phase);
        Assert.False(player.InputLocked);
        Assert.Equal(32, body.Health.Floor());
        Assert.Single(engine.Entities.OfType<MosquitusWings>());
        stage.Tick();
        // The packaged event owns a real receiver. End combat at the
        // same point for both pilots, without skipping the defeat actions.
        player.Hurt(body, 32);
        stage.Tick();
        Assert.Equal(MosquitusPhase.Defeat, body.Control.Phase);
        Assert.True(player.InputLocked);
        stage.Tick();
        Assert.Equal(zero ? 8 : 2, body.Control.Escape);
        var visits = new List<string>();
        var previous = "";
        bool rescue = false;
        for (int i = 0; i < 4400 && (body.Alive || player.InputLocked); i++)
        {
            stage.Tick(Keys.SHOT);
            var fixedActor = engine.Entities.OfType<MosquitusRescue>().FirstOrDefault(a => a.Alive);
            rescue |= fixedActor != null;
            if (fixedActor?.Control.BeginArrival == true)
            {
                Assert.False(player.PlayingX3Zero);
                Assert.True(player.PlayerSpawning);
                Assert.Equal(1, player.Health.Floor());
                Assert.Equal(new Vector(0, 8), player.Velocity);
                Assert.True(player.InputLocked);
            }
            var hud = engine.Entities.OfType<XSharp.Engine.Entities.HUD.X3CapsuleDialogueHUD>().FirstOrDefault(a => a.Alive);
            string phase = $"{body.Alive} {fixedActor?.Control.Phase} {player.PlayingX3Zero} {player.State} " +
                $"{player.InputLocked} {player.Visible} {player.Dying} {hud?.WindowState?.Phase}";
            if (previous != phase)
            {
                visits.Add($"{i} {phase} {player.Origin} {engine.Camera.LeftTop}");
                previous = phase;
            }
        }
        Assert.Equal(zero, rescue);
        Assert.False(body.Alive, string.Join(Environment.NewLine, visits));
        Assert.False(player.InputLocked, string.Join(Environment.NewLine, visits));
        Assert.True(player.Visible);
        Assert.False(player.PlayingX3Zero);
        Assert.Equal(14, player.Health.Floor());
        Assert.Equal(zero, engine.X3ZeroUnavailable);
        Assert.Equal(zero, engine.PlayerHasZSaber);
        if (zero) Assert.False(player.TryDeployX3Zero());
    }
}
