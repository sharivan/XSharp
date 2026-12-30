using XSharp.Bosses.X3;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Players;
using XSharp.Math.Fixed.Geometry;
using Xunit;
using Phase = XSharp.Bosses.X3.BlizzardBuffaloControl.Phase;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class X3BuffaloRoomTests
{
    private static void Until(PackagedStage stage, Func<bool> ready, int limit, Keys input = Keys.NONE)
    {
        while (!ready() && limit-- > 0) stage.Tick(input);
        var boss = stage.Game.Entities.OfType<BlizzardBuffalo>().Single();
        Assert.True(ready(), $"{boss.Control.State} at {boss.Origin}, player {stage.Game.Player.Origin}, camera {stage.Game.Camera.LeftTop}");
    }

    private static BlizzardBuffalo Enter(PackagedStage stage)
    {
        stage.LoadX3(2, 2, levelTest: true);
        var game = stage.Game;
        var boss = game.Entities.OfType<BlizzardBuffalo>().Single();
        Until(stage, () => game.Player is { Alive: true, PlayerSpawning: false, Landed: true, InputLocked: false }, 480);
        Until(stage, () => game.Player.CrossingBossDoor, 240, Keys.RIGHT);
        Until(stage, () => boss.Control.State == Phase.WaitingForAction, 650);
        game.PlayerGodMode = true;
        return boss;
    }

    private static void Choose(PackagedStage stage, BlizzardBuffalo boss, ushort seed)
    {
        Until(stage, () => boss.Control.State == Phase.ChargeRecovery, 220);
        Until(stage, () => boss.Control.State == Phase.WaitingForAction, 120);
        stage.Game.Player.Origin = (6056, 919);
        stage.Game.Player.Velocity = Vector.NULL_VECTOR;
        Until(stage, () => boss.Control.State == Phase.Choosing, 70);
        stage.Game.RNG.UpdateSeed(seed);
        stage.Tick();
    }

    [Fact]
    public void HornsStayBehindBothCellsOfThePendingPlayerAction()
    {
        using var stage = new PackagedStage(true, nativeCameraBounds: true);
        var boss = Enter(stage);
        Choose(stage, boss, 4);
        Assert.Equal(Phase.PreparingGrab, boss.Control.State);
        Until(stage, () => boss.Control.State == Phase.GrabRun, 60);
        var player = stage.Game.Player;
        stage.Game.PlayerGodMode = false;
        Until(stage, () => player.IsCaptured, 120);
        Assert.Same(boss, player.CaptureOwner);
        Assert.Null(player.X2CapturePresentation);
        Assert.True(boss.Layer < player.Layer || boss.Layer == player.Layer && boss.Priority < player.Priority,
            $"Buffalo {boss.Layer}/{boss.Priority}, player {player.Layer}/{player.Priority}");
        for (int t = 0; t < 20; t++)
        {
            stage.Tick();
            Assert.True(player.IsCaptured);
            var pose = Assert.IsType<Player.X1AirPose>(player.X2CapturePresentation);
            Assert.Equal(t < 8 ? 0x33 : 0x34, pose.Image);
            Assert.Equal(8 - t % 8, pose.Ticks);
            Assert.True(boss.Layer < player.Layer || boss.Layer == player.Layer && boss.Priority < player.Priority);
        }
        Until(stage, () => !player.IsCaptured, 145);
        Assert.Null(player.X2CapturePresentation);
        Assert.False(player.Static);
    }

    [Fact]
    public void ABeamWaitResolvesTheFloorWhileTheIceStillOwnsInput()
    {
        using var stage = new PackagedStage(true, nativeCameraBounds: true);
        var boss = Enter(stage);
        var player = stage.Game.Player;
        typeof(BlizzardBuffaloControl).GetProperty(nameof(boss.Control.Health))!.SetValue(boss.Control, 16);
        Choose(stage, boss, 1);
        Assert.Equal(Phase.PreparingBeam, boss.Control.State);
        Until(stage, () => boss.Control.State == Phase.Beam, 90);
        Until(stage, () => stage.Game.Entities.OfType<BlizzardProjectile>().Any(p => p.Beam?.WindowActive == true &&
            p.Beam.LeadingX >= 6040), 150);
        stage.Game.PlayerGodMode = false;
        player.Origin = (6032, 884);
        player.Velocity = (0, 1);
        Until(stage, () => player.EncounterHeld, 6);
        var ice = Assert.Single(stage.Game.Entities.OfType<BlizzardFreeze>().Where(i => i.Alive));
        var y = player.Origin.Y;
        Assert.False(player.Landed);
        for (int t = 0; t < 26; t++)
        {
            stage.Tick();
            Assert.True(player.InputLocked && ice.Alive && player.IsEncounterHeldBy(ice), $"Early thaw at {t}: {player.Origin}");
        }
        Assert.True(player.Origin.Y > y, $"No fall from {y}: {player.Origin}, velocity {player.Velocity}");
        Assert.True(player.Landed, $"Not on floor at {player.Origin}");
        Assert.Equal(player.Origin.RoundToFloor(), ice.Origin.RoundToFloor());
        for (int t = 0; t < 66 && player.EncounterHeld; t++)
            stage.Tick((t & 1) == 0 ? Keys.RIGHT : Keys.NONE);
        Assert.False(player.EncounterHeld);
        Assert.False(player.InputLocked);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void TheTwoGrowthCellsFaceIntoTheRoom(bool rightWall)
    {
        using var stage = new PackagedStage(true, nativeCameraBounds: true);
        var boss = Enter(stage);
        int x = rightWall ? 6368 : 5920;
        int aim = x - stage.Game.Player.Origin.X.Floor() + (rightWall ? 112 : -112);
        Assert.True(BlizzardProjectile.TryLaunch(boss, new((x, 866), rightWall ? Direction.RIGHT : Direction.LEFT, aim, false, true)));
        var shot = stage.Game.Entities.OfType<BlizzardProjectile>().Single(p => p.Ice != null);
        Until(stage, () => shot.Ice?.Embedded == true, 24);
        Assert.Equal(BlizzardIceControl.Phase.WallSpike, shot.Ice!.State);
        for (int i = 0; i < 9; i++)
        {
            Assert.Equal(i < 5 ? 17 : 18, shot.Ice.Frame);
            Assert.Equal(rightWall, shot.CurrentAnimation.Mirrored);
            Assert.Equal(rightWall, shot.Hitbox.Center.X > shot.Origin.X);
            stage.Tick();
        }
    }
}
