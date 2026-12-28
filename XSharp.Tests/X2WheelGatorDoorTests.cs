using System.Reflection;
using System.Security.Cryptography;
using XSharp.Bosses.X2;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Games;
using XSharp.Engine.Levels;
using XSharp.Math.Fixed;
using Phase = XSharp.Bosses.X2.WheelGatorControl.Phase;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private sealed class GatorTransfer : IX2ObjectGraphicsTask
    {
        public readonly List<(int Stage, int Set)> Requests = [];
        public bool Active;
        public void Request(int stage, int loadSet)
        {
            Requests.Add((stage, loadSet));
            Active = true;
        }

        public bool IsActive(int stage) => Active && Requests[^1].Stage == stage;
    }

    [Theory]
    [InlineData(0)]
    [InlineData(2)]
    [InlineData(16)]
    [InlineData(5, true)]
    public void WheelGatorDoorWaitsForTheOwnerAndReleasesAnInterruptedLoad(int passes, bool abort = false)
    {
        var (player, enemy, _, _) = LoadX2BossDoors(8, 3840, 1280, typeof(WheelGator), 0x45, 0x3C);
        var boss = Assert.IsType<WheelGator>(enemy);
        var loader = new GatorTransfer();
        engine.X2ObjectGraphicsTask = loader;
        engine.Camera.LeftTop = (3840, 1280);
        player.Origin = (3867, 1469);
        engine.StartBossBattle();
        engine.DelayedAction();
        engine.CompleteGameplaySpawns();
        TickRecoveryActor(boss);
        Assert.Equal((8, 1), Assert.Single(loader.Requests));
        Assert.Equal(Phase.Load, boss.Control.Current);
        for (int i = 0; i < passes; i++)
        {
            TickRecoveryActor(boss);
            Assert.True(player.InputLocked && player.Invincible && engine.BossIntroducing);
            Assert.False(boss.Visible || boss.HealthHUD.Visible);
            Assert.Equal(Phase.Load, boss.Control.Current);
        }
        if (!abort)
        {
            loader.Active = false;
            TickRecoveryActor(boss);
            Assert.Equal(Phase.IntroRise, boss.Control.Current);
            Assert.Equal((1030144, 387136), (boss.Control.X256, boss.Control.Y256));
        }
        Assert.Single(loader.Requests);
        boss.Kill();
        Assert.Equal(abort, loader.Active);
        Assert.False(engine.BossBattle || engine.BossIntroducing);
        Assert.False(player.InputLocked || player.Invincible);
        Assert.Null(engine.Boss);
    }

    [Fact]
    public void WheelGatorDoorWalkReachesTheOilAndWaitsForItsObjectTransfer()
    {
        var (boss, player, screen) = EnterGatorRoom();
        VerifyGatorDefeat(boss, player, screen);
    }

    private (WheelGator Boss, LadderGapPhysicsTests.Probe Player, Action Screen) EnterGatorRoom()
    {
        var (player, enemy, doors, scan) = LoadX2BossDoors(8, 3840, 1280, typeof(WheelGator), 0x45, 0x3C);
        var boss = Assert.IsType<WheelGator>(enemy);
        var door = doors[1];
        engine.Camera.NoConstraints = true;
        engine.Camera.LeftTop = (3584, 1280);
        scan.OnCameraUpdated();
        engine.CompleteGameplaySpawns();
        var stageDoor = Assert.Single(engine.Entities.OfType<X2VerticalDoor>().Where(d => d.Origin == door.Origin));
        TickRecoveryActor(stageDoor);
        Assert.True(stageDoor.AdmitsContact);
        player.Walk(Direction.RIGHT);
        player.Origin = (FixedSingle.FromSubpixels(976488), 1391);
        TickRecoveryActor(door);
        Assert.True(player.CrossingBossDoor);
        Assert.Equal(BossDoorState.OPENING, door.State);
        var requests = new List<(int Stage, int Set)>();
        engine.X2ObjectGraphicsRequested += (s, n) => requests.Add((s, n));
        for (int t = 98; t <= 349; t++)
        {
            player.Tick(Keys.NONE);
            if (boss.Surface is { Alive: true } room)
                TickRecoveryActor(room);
            if (t == 149)
            {
                door.State = BossDoorState.OPEN;
                engine.CompleteGameplaySpawns();
                Assert.NotNull(boss.Surface);
            }
            else if (door.State == BossDoorState.OPEN)
                door.OnPlayerCrossing(t - 150);
            scan.OnCameraUpdated();
            // $01:E0BD writes the horizontal speed during the last
            // opening update. Equality is tested after X moves.
            int steps = System.Math.Clamp(t - 149, 0, 118);
            Assert.Equal(976488 + 116 * steps, player.Origin.X.RawValue >> 8);
            if (t is 149 or 150 or 202 or 203 or 266)
            {
                int left = t switch { 149 => 3584, 150 => 3586, 202 => 3713, 203 => 3715, _ => 3840 };
                Assert.Equal(left, engine.Camera.Left.Floor());
            }
            if (t is 202 or 203 or 204)
                Assert.Equal(t switch { 202 => 0, 203 => 65536, _ => 65581 }, boss.Surface!.Control.Height256);
            if (t == 266) Assert.Equal(BossDoorState.OPEN, door.State);
            if (t == 267) Assert.Equal(BossDoorState.CLOSING, door.State);
            if (t is 268 or 292 or 293 or 294 or 349)
            {
                int y = t switch { 268 => 356096, 292 => 375232, 293 or 294 => 376960, _ => 376192 };
                Assert.Equal(y, player.Origin.Y.RawValue >> 8);
                Assert.Equal(t < 294 ? "Falling" : "Stand", player.CurrentAnimationName);
            }
        }
        Assert.Empty(requests);
        Assert.False(boss.Alive);
        door.State = BossDoorState.READY;
        Assert.True(engine.BossBattle && engine.BossIntroducing);
        Assert.False(player.CrossingBossDoor);
        var fading = typeof(BaseEngine).GetProperty(nameof(BaseEngine.FadingControl))!;
        if (fading.GetValue(engine) == null)
            fading.SetValue(engine, Activator.CreateInstance(fading.PropertyType));
        var screen = typeof(BaseEngine).GetMethod("HandleScreenEffects", BindingFlags.Instance | BindingFlags.NonPublic)!
            .CreateDelegate<Action>(engine);
        Assert.Equal(0, engine.DelayedActionFrames);
        screen();
        engine.CompleteGameplaySpawns();
        TickRecoveryActor(boss);
        Assert.Equal((8, 1), Assert.Single(requests));
        Assert.True(player.InputLocked);
        for (int t = 350; t <= 539; t++)
        {
            player.Tick(Keys.NONE);
            foreach (var shot in engine.Entities.OfType<WheelGatorShot>().Where(s => s.Alive && !s.MarkedToRemove).ToArray())
                TickRecoveryActor(shot);
            TickRecoveryActor(boss.Surface!);
            TickRecoveryActor(boss);
            engine.CompleteGameplaySpawns();
            var phase = t switch
            {
                <= 360 => Phase.Load,
                < 393 => Phase.IntroRise,
                < 415 => Phase.IntroFall,
                < 539 => Phase.Fill,
                _ => Phase.Dive
            };
            Assert.Equal(phase, boss.Control.Current);
            if (t == 361)
            {
                Assert.Equal((1030144, 387136), (boss.Control.X256, boss.Control.Y256));
                Assert.Equal(1470, player.Origin.Y.Floor());
            }
            if (t >= 415)
            {
                Assert.Equal(375040, boss.Control.Y256);
                int health = System.Math.Clamp((t - 473) / 2, 0, 32);
                Assert.Equal(health, boss.Health.Floor());
            }
            Assert.Equal(t < 539, player.InputLocked);
        }
        Assert.Equal(1473, player.Origin.Y.Floor());
        Assert.Single(requests);
        Assert.False(engine.BossIntroducing || player.Invincible);
        return (boss, player, screen);
    }

    [Fact]
    public void WheelGatorFirstSubmergedShotHitsAfterTheDiveAndLeavesTheRoomUncleared()
    {
        var (boss, player, _) = EnterGatorRoom();
        player.EnableDamage();
        player.Health = 1;
        using var motion = new MemoryStream();
        using var trace = new BinaryWriter(motion);
        for (int t = 540; t <= 831; ++t)
        {
            player.Tick(Keys.NONE);
            foreach (var shot in engine.Entities.OfType<WheelGatorShot>().Where(s => s.Alive && !s.MarkedToRemove).ToArray())
                TickRecoveryActor(shot);
            TickRecoveryActor(boss.Surface!);
            TickRecoveryActor(boss);
            engine.CompleteGameplaySpawns();
            trace.Write((ushort)player.Origin.X.Floor());
            trace.Write((ushort)((player.Origin.X.RawValue >> 8) & 255));
            trace.Write((ushort)player.Origin.Y.Floor());
            trace.Write((ushort)((player.Origin.Y.RawValue >> 8) & 255));
            trace.Write((ushort)boss.Origin.Y.Floor());
            trace.Write((ushort)player.Health.Floor());
            Assert.True(player.Health == (t == 831 ? 0 : 1), $"Visit {t}, HP {player.Health}, phase {boss.Control.Current}");
            if (t is 787 or 830 or 831)
            {
                var shot = Assert.Single(engine.Entities.OfType<WheelGatorShot>().Where(s => s.Alive &&
                    !s.MarkedToRemove && s.Projectile.Role == WheelGatorControl.ChildKind.Submerged));
                Assert.Equal(t switch { 787 => 4024, 830 => 3884, _ => 3881 }, shot.Origin.X.Floor());
                Assert.Equal(t switch { 787 => 1479, 830 => 1460, _ => 1461 }, shot.Origin.Y.Floor());
            }
        }
        Assert.True(player.Dying);
        Assert.False(player.StageExitActive);
        Assert.Equal(32, boss.Health);
        Assert.Equal(1466, player.Origin.Y.Floor());
        var atHit = player.Origin;
        for (int i = 0; i < 30; ++i)
        {
            Assert.True(player.Freezed && player.Dying);
            Assert.False(engine.DyingEffectActive);
            player.Tick(Keys.NONE, animate: true);
            Assert.Equal(atHit, player.Origin);
        }
        Assert.False(player.Freezed);
        Assert.True(engine.DyingEffectActive);
        Assert.Equal("2c08b14edb0114945ca7e75b507a975c9eed515dcb2752b0e9e30db28ca5911a",
            Convert.ToHexStringLower(SHA256.HashData(motion.ToArray())));
    }

    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(5)]
    public void WheelGatorRetryKeepsTheRemainingSpareCountWhenThePlayerIsRemoved(int lives)
    {
        var (player, _, _, _) = LoadX2BossDoors(8, 3840, 1280, typeof(WheelGator), 0x45, 0x3C);
        var manager = new CampaignGameManager("retry", [new LevelDefinition("08", () => Stream.Null)], "08")
            { SourceGame = OriginalGame.X2 };
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.GameManager))!.SetValue(engine, manager);
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.FadingControl))!.SetValue(engine, new FadingControl());
        Set("checkpoints", new List<EntityReference<Checkpoint>>());
        player.Lives = lives;
        player.EnableDamage();
        player.Die();
        player.Kill();
        FinishRemoval(player);
        Assert.Equal(lives - 1, manager.Context.Lives);
        manager.Context.SelectedWeaponId = "SpeedBurner";
        engine.ReloadLevelTransition();
        Assert.Null(manager.Context.SelectedWeaponId);
        typeof(BaseEngine).GetMethod("UnloadLevel", BindingFlags.Instance | BindingFlags.NonPublic)!
            .Invoke(engine, null);
        Assert.Null(engine.Player);
        Assert.False(engine.BossBattle || engine.BossIntroducing);
        Assert.Equal(lives - 1, Get<int>("lastLives"));
    }

    private void VerifyGatorDefeat(WheelGator boss, LadderGapPhysicsTests.Probe player, Action screen)
    {
        int defeats = 0;
        boss.BossDefeatedEvent += (_, _) => defeats++;
        var surface = Assert.IsType<WheelGatorArena>(boss.Surface);
        int frozen = 0;
        void Visit(int count)
        {
            for (int step = 0; step < count; step++)
            {
                screen();
                if (engine.FreezingSprites) frozen++;
                else
                {
                    player.Tick(Keys.NONE);
                    TickRecoveryActor(surface);
                }
                TickRecoveryActor(boss);
                engine.CompleteGameplaySpawns();
            }
        }
        // The last fill visit still has the intro receiver. Let the next
        // ordinary scan enable the body before resolving the live weapon.
        Assert.True(boss.IgnoreShots);
        var attack = AtGator(37, boss, -4);
        var slots = SnesObjectPoolController.X2PlayerWeapons(engine);
        Assert.True(slots.TryReserveUntilDeath(attack, out _));
        Visit(1);
        Assert.Equal(Phase.Defeat, boss.Control.Current);
        Assert.Equal(0, boss.Control.Health);
        Assert.True(player.InputLocked && player.Invincible);
        Assert.DoesNotContain(engine.Entities.OfType<WheelGatorShot>(),
            shot => shot.Owner == boss && shot.Alive && !shot.MarkedToRemove);
        Visit(61);
        Assert.Equal(60, frozen);
        Assert.False(boss.Exploding);
        Visit(1);
        Assert.True(boss.Exploding);
        Visit(581);
        Assert.Equal(0, defeats);
        Visit(1);
        Assert.Equal(1, defeats);
        Assert.Equal(Phase.Retired, boss.Control.Current);
        Assert.Equal(480, player.VictoryTimer);
        Assert.Equal(boss.SimulationFrame + 1, boss.frameToKill);
        // Exercise the lifecycle callback with the actual room still present.
        boss.Kill();
        Assert.True(surface.Alive && !surface.MarkedToRemove);
        Assert.Equal(1466, player.Origin.Y.Floor());
        int[] support = [1466, 1467, 1467, 1472, 1469, 1470, 1473, 1472, 1469];
        int[] visits = [1, 2, 3, 16, 76, 136, 196, 256, 316];
        using var positions = new MemoryStream();
        using var writer = new BinaryWriter(positions);
        using var departure = new MemoryStream();
        using var trace = new BinaryWriter(departure);
        for (int i = 0, next = 0; i <= 387; i++)
        {
            if (i > 0)
            {
                screen();
                player.Tick(Keys.NONE);
                TickRecoveryActor(surface);
            }
            Assert.Equal(480 - i, player.VictoryTimer);
            Assert.Equal(224, (player.Origin.X.RawValue >> 8) & 255);
            trace.Write((ushort)player.Origin.X.Floor());
            trace.Write((ushort)((player.Origin.X.RawValue >> 8) & 255));
            trace.Write((ushort)player.Origin.Y.Floor());
            trace.Write((ushort)((player.Origin.Y.RawValue >> 8) & 255));
            trace.Write((ushort)(player.ControllerVelocity.X.RawValue >> 8));
            trace.Write((ushort)(-player.ControllerVelocity.Y.RawValue >> 8));
            trace.Write((ushort)player.VictoryTimer);
            if (i >= 366)
            {
                Assert.Equal(i < 387, player.Visible);
                Assert.Equal(0, player.ControllerVelocity.X.RawValue);
                Assert.Equal(-2726, player.ControllerVelocity.Y.RawValue >> 8);
                if (i == 386) Assert.Equal(1213, player.Origin.Y.Floor());
                continue;
            }
            Assert.Equal(128, (player.Origin.Y.RawValue >> 8) & 255);
            Assert.Equal(i >= 2 ? 376 : 0, player.ControllerVelocity.X.RawValue >> 8);
            Assert.Equal(0, player.ControllerVelocity.Y.RawValue);
            writer.Write((ushort)player.Origin.X.Floor());
            writer.Write((ushort)player.Origin.Y.Floor());
            writer.Write((ushort)player.VictoryTimer);
            if (next < visits.Length && i == visits[next])
                Assert.Equal(support[next++], player.Origin.Y.Floor());
        }
        Assert.Equal("881B269E4D3EAF650E8BCDCB7B9E9F337CC4B26E83854722A8A9111D41E1BE7B",
            Convert.ToHexString(SHA256.HashData(positions.ToArray())));
        Assert.Equal("96dec8404f01b741e95509122af35f05891f1b8be322f9d38b16b445eb5287a2",
            Convert.ToHexStringLower(SHA256.HashData(departure.ToArray())));
        Assert.Equal(1, defeats);
    }
}
