using XSharp.Bosses.X1;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Enemies.Bosses;
using XSharp.Engine.Players;
using XSharp.Graphics;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class X1Sigma3DefeatTests
{
    private sealed class Attack(byte column) : Sprite, INativeWeaponAttack
    {
        public OriginalGame WeaponGame => OriginalGame.X1;
        public byte NativeWeaponIndex => column;
    }

    private static T Enter<T>(PackagedStage stage, bool fortress) where T : Boss
    {
        bool mammoth = typeof(T) == typeof(Mammoth);
        if (fortress) stage.LoadX1(11, 0, levelTest: true);
        else stage.LoadX1(mammoth ? 4 : 1, 2, levelTest: true);
        var game = stage.Game;
        var player = game.Player;
        var boss = Assert.Single(game.Entities.OfType<T>());
        for (int i = 0; i < 500 && (!player.Alive || player.PlayerSpawning || player.InputLocked); i++)
            stage.Tick();
        if (fortress)
        {
            // The first checkpoint is several rooms away. Stage the approach
            // on the west ledge, keeping the real door and encounter trigger.
            for (int i = 0; i < 120; i++) stage.Tick();
            int left = mammoth ? 3328 : 2048, top = mammoth ? 512 : 768;
            game.CameraConstraintsBox = new Box(left, top, 256, 224);
            player.Origin = (left + 208, top + (mammoth ? 143 : 175));
            player.StopMoving();
            player.UpdatePartition(true);
            var scan = Assert.Single(game.Entities.OfType<CameraEventSpawner>());
            for (int x = left - (mammoth ? 384 : 128); x <= left + 128; x += 16)
            {
                game.Camera.SetOrigin((x, top + 128), false);
                scan.OnCameraUpdated();
            }
        }
        bool crossed = false;
        for (int i = 0; i < 1350; i++)
        {
            player.Invincible = true;
            bool walk = i >= (fortress ? 8 : 150) && !player.CrossingBossDoor && !boss.Alive;
            stage.Tick(walk ? Keys.RIGHT : Keys.NONE);
            crossed |= player.CrossingBossDoor;
            if (boss.Alive && boss.Health == 32 && !player.InputLocked) break;
        }
        Assert.True(crossed);
        Assert.Same(boss, game.Boss);
        for (int i = 0; i < 15; i++) stage.Tick();
        Assert.Equal(32, boss.Health.Floor());
        return boss;
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void OctopusBurstsAndSmokeStayInFrontAcrossSlotReuse(bool fortress)
    {
        using var stage = new PackagedStage(true, keepFrames: true, nativeCameraBounds: true);
        var boss = Enter<Octopus>(stage, fortress);
        var game = stage.Game;
        new Attack(27) { Alive = true }.Hurt(boss, 1);
        bool shared = false, reused = false;
        int firstSmoke = -1;
        for (int u = 0; u <= 374; u++)
        {
            stage.Tick();
            var sprites = game.GetSprites(0).Concat(game.GetSprites(1)).ToList();
            int body = sprites.IndexOf(boss);
            Assert.True(body >= 0);
            Assert.True(body < sprites.IndexOf(game.Player));
            var smoke = sprites.OfType<X1BossSmoke>().Where(s => s.Visible).ToArray();
            var bursts = sprites.OfType<X1SmallExplosionEffect>().Where(s => s.Visible).ToArray();
            if (smoke.Length > 0 && bursts.Length > 0)
            {
                shared = true;
                if (firstSmoke < 0) firstSmoke = smoke.Min(s => s.NativeSlot);
                Assert.True(sprites.IndexOf(bursts[^1]) < sprites.IndexOf(smoke[0]));
            }
            foreach (var burst in bursts)
            {
                Assert.True(body < sprites.IndexOf(burst));
                Assert.Equal(game.Player.Layer, burst.Layer);
                if (burst.NativeSlot == firstSmoke) reused = true;
            }
            foreach (var puff in smoke) Assert.Equal(game.Player.Layer, puff.Layer);
            if (u == 373) Assert.True(boss.Visible && bursts.Length > 0);
        }
        Assert.True(shared && reused);
        Assert.False(boss.Visible);
    }

    [Theory]
    [InlineData(false, 1)]
    [InlineData(true, 2)]
    public void SeveredTrunkKeepsItsOwnFallDuringDefeat(bool fortress, int delay)
    {
        using var stage = new PackagedStage(true, keepFrames: true, nativeCameraBounds: true);
        var boss = Enter<Mammoth>(stage, fortress);
        var game = stage.Game;
        var trunk = Assert.Single(game.Entities.OfType<MammothTrunk>());
        var cutter = new Attack(13) { Alive = true };
        for (int i = 0; i < 3; i++)
        {
            for (int wait = 0; wait < 65 && boss.Control.HitClock != 0; wait++)
                stage.Tick();
            var previous = trunk.Origin;
            cutter.Hurt(boss, 1);
            stage.Tick();
            Assert.Equal(2 - i, boss.Control.TrunkStrength);
            if (i == 2) Assert.Equal(previous, trunk.Origin);
        }
        Assert.True(trunk.Detached);
        var origin = trunk.Origin;
        if (delay == 2) stage.Tick();
        new Attack(27) { Alive = true }.Hurt(boss, 1);
        for (int u = 0; u <= 110; u++)
        {
            stage.Tick();
            Assert.Equal(MammothPhase.Defeat, boss.Control.Phase);
            int steps = delay + System.Math.Min(1, u) + System.Math.Max(0, u - 61);
            Assert.Equal(origin + Mammoth.Offset(0, steps * 256 + 8 * steps * (steps + 1)), trunk.Origin);
            if (u == 0 || u == 1 || u >= 62)
            {
                bool draw = (game.Player.X1LogicCounter & 1) != 0;
                if (draw && trunk.Origin.Y.Floor() >= game.Camera.Top.Floor() + 240)
                {
                    Assert.False(trunk.Alive || trunk.Visible);
                    return;
                }
                Assert.Equal(draw, trunk.Visible);
            }
            Assert.True(trunk.Alive);
        }
        Assert.Fail("The severed trunk did not leave the viewport.");
    }

    [Theory]
    [InlineData(false, false)]
    [InlineData(false, true)]
    [InlineData(true, false)]
    [InlineData(true, true)]
    public void AttachedTrunkFollowsTheBodyUntilItsLastVisibleStep(bool fortress, bool strict)
    {
        using var stage = new PackagedStage(true, keepFrames: true, nativeCameraBounds: true)
            { ProfileOverride = strict ? PlayerProfile.X1Strict : PlayerProfile.X1 };
        var boss = Enter<Mammoth>(stage, fortress);
        var trunk = Assert.Single(stage.Game.Entities.OfType<MammothTrunk>());
        var attack = new Attack(27) { Alive = true };
        attack.Hurt(boss, 1);
        var sample = new Color(128, 128, 128, 255);
        int cutoff = strict ? 374 : 445;
        for (int i = 0; i < cutoff; i++)
        {
            stage.Tick();
            Assert.Equal(MammothPhase.Defeat, boss.Control.Phase);
            Assert.True(trunk.Alive && trunk.Visible && !trunk.Detached);
            var body = FadingControl.Apply(sample, boss.FadingControl);
            Assert.Equal(body, FadingControl.Apply(sample, trunk.FadingControl));
            if (i == cutoff - 1)
                Assert.Equal(strict ? (240, 255) : (0, 9), ((int)body.R, (int)body.A));
        }
        stage.Tick();
        Assert.Equal(strict ? 314 : 385, boss.ExplodingFrameCounter);
        Assert.False(trunk.Alive);
        Assert.False(trunk.Visible);
        Assert.True(boss.Alive);
        if (strict) Assert.False(boss.Visible);
        else Assert.Equal(0, FadingControl.Apply(sample, boss.FadingControl).A);
    }
}
