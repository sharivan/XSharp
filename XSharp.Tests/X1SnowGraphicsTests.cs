using System.Reflection;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Enemies.Flammingle;
using XSharp.Engine.Entities.Enemies.Snowball;
using XSharp.Engine.Entities.Enemies.SnowShooter;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Games;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Fact]
    public void X1SnowPassCanOverrunWithAnImpactAndTwoLiveLemons()
    {
        var (impact, finish) = PrepareSemiChargeGraphics();
        var game = new DemoGameManager("snow", new("test", () => new MemoryStream()));
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.GameManager))!.SetValue(engine, game);
        game.Context.ArmorEquipment = ArmorLoadout.FromParts(ArmorParts.Legs, OriginalGame.X1);
        var actors = Get<EntitySet<Entity>>("aliveEntities");
        T Add<T>(int x, bool visible = true) where T : Sprite, new()
        {
            Get<Dictionary<string, PrecacheAction>>("precacheActions")[typeof(T).AssemblyQualifiedName!] =
                new PrecacheAction(typeof(T)) { Called = true };
            T actor = engine.Entities.Create<T>().Target;
            actor.Origin = (x, 140);
            actor.Alive = true;
            actor.Visible = visible;
            actors.Add(actor);
            return actor;
        }

        // The three birds and three igloos still dispatch off screen.
        for (int i = 0; i < 3; i++)
        {
            Add<Flammingle>(512, false);
            var spawner = Add<Igloo>(512, false).OriginalSpawner;
            for (int n = 0; n < (i == 2 ? 348 : 61); n++)
                spawner.Advance(0, null);
            Assert.Equal(i == 2 ? 6 : 4, spawner.Phase);
        }
        foreach (int x in new[] { 130, 242 })
        {
            var shooter = Add<SnowShooter>(x);
            var control = shooter.OriginalControl;
            control.Initialize(shooter.Origin, engine.Player.Origin);
            if (x == 130)
            {
                control.StartWindup();
                for (int n = 0; n < 48 && control.Animation.Frame != 4; n++)
                    control.Advance(engine.Player.Origin, null);
                Assert.Equal(4, control.Animation.Frame);
            }
            control.UpdateViewport(32, 64);
        }
        var ball = Add<Snowball>(200);
        ball.OriginalControl.Initialize(ball.Origin);
        ball.OriginalControl.Restore(ball.OriginalControl.Snapshot with { Phase = 2, Contact = 4, Visible = true });
        ball.LastOrigin = ball.Origin + (1, 0);
        Add<SnowballDustEffect>(214);
        Add<SnowballDustEffect>(218);
        BusterLemon Pellet(bool dash)
        {
            var shot = (BusterLemon)engine.ShootLemon(engine.Player, (170, 100), dash, 34).Target;
            engine.spawnedEntities.Remove(shot);
            FinishSpawn(shot);
            shot.CheckTouchingEntities = shot.KillOnOffscreen = false;
            TickRecoveryActor(shot);
            return shot;
        }
        var oldLemon = Pellet(true);
        TickRecoveryActor(oldLemon);
        for (int n = 0; n < 3; n++)
            TickRecoveryActor(impact);
        Assert.Equal(8, impact.X1ImpactTicks);
        var player = engine.Player;
        player.CapturePhysics(engine.PlayerPhysics);
        void SetPlayer(string name, object value) => typeof(Player).GetField(name,
            BindingFlags.Instance | BindingFlags.NonPublic)!.SetValue(player, value);
        SetPlayer("state", PlayerState.FALL);
        SetPlayer("x1FallGunAge", (byte)9);
        typeof(Player).GetProperty(nameof(Player.Shooting))!.SetValue(player, true);
        SetPlayer("shotFrameCounter", 16);
        Assert.Equal((12, 0), player.X1StageGraphicsPose());
        Assert.Equal(0x24, player.X1AirPresentation!.Value.Image);

        // Cross two row bands with the prior 32-tile upload.
        engine.Camera.SetOrigin((159, 176), false);
        Set("lastCameraLeftTop", engine.Camera.LeftTop - (3, 4));
        Set("priorHighwayTiles", 32);
        finish();
        Assert.False(engine.PendingX1MainTask);
        Assert.Equal(0, Get<int>("priorHighwayTiles"));

        // The next update crosses two column bands, admits a second
        // pellet and reloads X's pose. No decoder or music is running.
        Set("lastCameraLeftTop", engine.Camera.LeftTop);
        engine.Camera.SetOrigin((163, 180), false);
        TickRecoveryActor(impact);
        Assert.Equal(7, impact.X1ImpactTicks);
        var lemon = Pellet(false);
        Assert.Equal(1, lemon.FrameCounter);
        Assert.True(lemon.X1ShotPool.Pool.TryGetOwnedSlot(lemon.Index, out var slot));
        Assert.Equal(0x12A8, slot.Address);
        SetPlayer("x1FallGunAge", (byte)10);
        SetPlayer("shotFrameCounter", 1);
        Assert.Equal((12, 32), player.X1StageGraphicsPose());
        finish();
        Assert.True(engine.PendingX1MainTask);
        Assert.Equal(32, Get<int>("priorHighwayTiles"));
        Assert.Null(engine.PendingX1MusicCommand);
        var advance = typeof(BaseEngine).GetMethod("AdvanceX1Transfer", BindingFlags.Instance | BindingFlags.NonPublic)!
            .CreateDelegate<Func<bool>>(engine);
        Assert.False(advance());
        Assert.False(engine.PendingX1MainTask);
        Assert.Equal(7, impact.X1ImpactTicks);
        Assert.Equal(32, Get<int>("priorHighwayTiles"));
    }
}
