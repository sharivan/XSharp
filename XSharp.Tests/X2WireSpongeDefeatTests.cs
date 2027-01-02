using System.Reflection;
using Moq;
using XSharp.Bosses.X2;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Gameplay.X2;
using XSharp.Math.Fixed.Geometry;
using XSharp.Enemies.X2;
using XSharp.Engine.Sound;
using XSharp.Engine.Entities.Weapons;
using Xunit;
using Phase = XSharp.Bosses.X2.WireSpongeControl.Phase;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class X2WireSpongeDefeatTests
{
    private static WireSponge EnterRoom(PackagedStage stage)
    {
        stage.LoadX2(2, 2);
        var game = stage.Game;
        game.StageSize = (256, 224);
        game.DrawScale = 1;
        for (int i = 0; i < 1200; i++)
        {
            var actor = game.Boss as WireSponge;
            if (actor?.Control.State == Phase.Choose) break;
            stage.Tick(actor == null || actor.Control.State == Phase.Entry ? Keys.RIGHT : Keys.NONE);
        }
        var boss = Assert.IsType<WireSponge>(game.Boss);
        Assert.Equal(Phase.Choose, boss.Control.State);
        game.Player.Invincible = true;
        return boss;
    }

    // Same initial geometry and retained slot fractions as test_x2_double_buster.
    [Theory]
    [InlineData(71, 0, 0, "10/1/30 11/0/29 16/2/28")]
    [InlineData(71, -55, 0, "")]
    [InlineData(71, 54, 0, "14/2/30")]
    [InlineData(71, 0, 10, "10/1/30 11/0/29 16/2/28")]
    [InlineData(71, 0, 11, "10/1/31 11/0/30 16/2/29")]
    [InlineData(71, -30, 59, "10/1/31 11/0/30")]
    [InlineData(26, 0, 0, "0/0/30 1/1/29 3/2/28")]
    public void DoubleBusterVisitsOnePartPerBossScan(int dx, int dy, int cooldown, string expected)
    {
        using var stage = new PackagedStage(true, nativeCameraBounds: true);
        var boss = EnterRoom(stage);
        var game = stage.Game;
        var player = game.Player;
        player.NoClip = true;
        player.Direction = Direction.RIGHT;
        typeof(WireSpongeControl).GetProperty(nameof(WireSpongeControl.State))!.SetValue(boss.Control, Phase.Guard);
        typeof(WireSpongeControl).GetProperty(nameof(WireSpongeControl.HitTime))!.SetValue(boss.Control, (byte)cooldown);
        var slots = game.X2WeaponPool().Pool;
        var memory = new byte[8192];
        for (int i = 0; i < 9; i++)
        {
            memory[0x10D8 + i * 64 + 4] = (byte)(128 + i * 2);
            memory[0x10D8 + i * 64 + 7] = (byte)(64 + i);
        }
        slots.ImportInitialState(memory);
        var muzzle = boss.Origin.RoundToFloor() - (dx, dy);
        player.Origin = muzzle - X2ArmBusterControl.GunOrigin(Vector.NULL_VECTOR, 132, true);
        typeof(Sprite).GetProperty(nameof(Sprite.RequestedPhysicsOrigin))!.SetValue(player, player.Origin);
        Assert.True(game.FireX2StoredArmShot(player, true, 2, 132));
        var parts = game.Entities.OfType<X2PurpleBuster>().ToArray();
        var hits = new List<string>();
        int hp = 32;
        for (int t = 0; t < 28; t++)
        {
            stage.Tick();
            if (boss.Health == hp) continue;
            hp = boss.Health.Floor();
            var part = Assert.Single(parts, p => p.OriginalState.Routine == 8);
            Assert.Equal(59, boss.Control.HitTime);
            hits.Add($"{t}/{part.Variant}/{hp}");
        }
        Assert.Equal(expected, string.Join(" ", hits));
    }

    [Theory]
    [InlineData(0, 31, 30)]
    [InlineData(1, 32, 30)]
    [InlineData(59, 32, 31)]
    public void DoubleBusterBlockedFirstStockStillUsesTheBossScan(int cooldown, int firstHp, int nextHp)
    {
        using var stage = new PackagedStage(true, nativeCameraBounds: true);
        var boss = EnterRoom(stage);
        var game = stage.Game;
        var player = game.Player;
        player.NoClip = true;
        player.Direction = Direction.RIGHT;
        typeof(WireSpongeControl).GetProperty(nameof(WireSpongeControl.State))!.SetValue(boss.Control, Phase.Guard);
        typeof(WireSpongeControl).GetProperty(nameof(WireSpongeControl.HitTime))!.SetValue(boss.Control, (byte)cooldown);
        player.Origin = boss.Origin.RoundToFloor() - X2ArmBusterControl.GunOrigin(Vector.NULL_VECTOR, 120, true);
        typeof(Sprite).GetProperty(nameof(Sprite.RequestedPhysicsOrigin))!.SetValue(player, player.Origin);
        Assert.True(game.FireX2StoredArmShot(player, false, 1, 120));
        Assert.True(game.FireX2StoredArmShot(player, true, 1, 132));
        stage.Tick();
        Assert.Equal(firstHp, boss.Health.Floor());
        Assert.All(game.Entities.OfType<X2PurpleBuster>(), p => Assert.Equal(2, p.OriginalState.Routine));
        stage.Tick();
        Assert.Equal(nextHp, boss.Health.Floor());
        Assert.Equal(59, boss.Control.HitTime);
    }

    // The native post-action fixture holds X and the standing boss still.
    // Stock requests are separated by delay. The two flight times differ.
    [Theory]
    [InlineData(1, 62, 15, 31, 28)]
    [InlineData(1, 63, 15, 31, 27)]
    [InlineData(2, 59, 12, 30, 27)]
    [InlineData(2, 60, 12, 30, 26)]
    public void DoubleBusterUsesImpactInterval(byte stock, int delay, int firstTick, int firstHp, int finalHp)
    {
        using var stage = new PackagedStage(true, nativeCameraBounds: true);
        var boss = EnterRoom(stage);
        var game = stage.Game;
        var player = game.Player;
        player.NoClip = true;
        player.Direction = Direction.RIGHT;
        typeof(WireSpongeControl).GetProperty(nameof(WireSpongeControl.State))!.SetValue(boss.Control, Phase.Guard);
        game.X2WeaponPool().Pool.ImportInitialState(new byte[8192]);
        player.Origin = boss.Origin.RoundToFloor() + (-95, 3);
        typeof(Sprite).GetProperty(nameof(Sprite.RequestedPhysicsOrigin))!.SetValue(player, player.Origin);
        Assert.True(game.FireX2StoredArmShot(player, false, stock, 52));
        var hits = new List<(int Visit, int Health)>();
        int hp = 32;
        for (int t = 0; t < delay + 24; t++)
        {
            if (t == delay) Assert.True(game.FireX2StoredArmShot(player, true, stock, 0));
            stage.Tick();
            if (boss.Health == hp) continue;
            hp = boss.Health.Floor();
            hits.Add((t, hp));
        }
        Assert.Equal(new[] { (firstTick, firstHp), (delay + 12, finalHp + 2),
            (delay + 13, finalHp + 1), (delay + 17, finalHp) }, hits);
    }

    [Fact]
    public void ElectrifiedBodyKeepsContactDamageWithoutTheChargeTint()
    {
        using var stage = new PackagedStage(true, nativeCameraBounds: true);
        var boss = EnterRoom(stage);
        var body = boss.Control;
        typeof(WireSpongeControl).GetProperty(nameof(WireSpongeControl.State))!.SetValue(body, Phase.Charge);
        for (int t = 0; t < 700 && body.BoostTime == 0; t++) stage.Tick();
        Assert.Equal(600, body.BoostTime);
        for (int remaining = 600; remaining >= 0; remaining--)
        {
            Assert.Equal(remaining, body.BoostTime);
            Assert.Equal(7, body.ContactDamage);
            Assert.Equal("X2.WireSponge", boss.PaletteName);
            stage.Tick();
        }
        Assert.Equal("X2.WireSponge", boss.PaletteName);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void GuardHookMovesBeforeTheBodyAndLinksFollowOnTheSameVisit(bool limited)
    {
        using var stage = new PackagedStage(limited, keepFrames: true, nativeCameraBounds: true);
        var boss = EnterRoom(stage);
        typeof(WireSpongeControl).GetProperty(nameof(WireSpongeControl.State))!.SetValue(boss.Control, Phase.Spin);
        for (int i = 0; i < 250 && boss.Control.State != Phase.GuardReturn; i++) stage.Tick();
        Assert.Equal(Phase.GuardReturn, boss.Control.State);
        int x = boss.Control.X;
        // Visit zero in test_x2_bank03_wire_order is the cast marker.
        for (int n = 0; n <= 42; n++, stage.Tick())
        {
            var shots = stage.Game.Entities.OfType<WireSpongeShot>()
                .Where(s => s.Alive && !s.MarkedToRemove && s.Hook != null).ToArray();
            var hook = shots.SingleOrDefault(s => s.Hook.Role == WireSpongeControl.Child.GuardHook);
            if (n == 42)
            {
                Assert.Null(hook);
                break;
            }
            Assert.NotNull(hook);
            int offset = n == 0 ? 0 : -34 - 7 * System.Math.Max(0, System.Math.Min(n - 1, 40 - n));
            Assert.Equal((n, x + offset), (n, hook.Hook.X));
            Assert.Equal((byte?)(n == 0 ? 2 : 0), hook.ReleasedQueue);
            if (n < 2) continue;
            var links = shots.Where(s => s.Hook.Role == WireSpongeControl.Child.GuardLinks).ToArray();
            var expected = Enumerable.Range(0, 10)
                .Select(i => n <= 20 ? -26 - 7 * System.Math.Max(0, n - 20 + 2 * i) : -26 - 14 * i + 7 * (n - 21))
                .Where(dx => dx <= -12 && n < 41).Order().ToArray();
            Assert.Equal(expected, links.Select(s => s.Hook.X - x).Order().ToArray());
            Assert.All(links, link => Assert.True(link.Priority < boss.Priority));
            Assert.True(hook.Priority > boss.Priority);
        }
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void RaisedHandCoversTheCeilingCableThroughTheClimb(bool limited)
    {
        using var stage = new PackagedStage(limited, keepFrames: true, nativeCameraBounds: true);
        var boss = EnterRoom(stage);
        typeof(WireSpongeControl).GetProperty(nameof(WireSpongeControl.State))!.SetValue(boss.Control, Phase.Climb);
        bool cast = false, lift = false, descend = false, retract = false;
        for (int i = 0; i < 600; i++)
        {
            stage.Tick();
            var actors = stage.Game.Entities.OfType<WireSpongeShot>()
                .Where(a => a.Alive && !a.MarkedToRemove && a.Visible).ToArray();
            var hook = actors.FirstOrDefault(a => a.Hook is { Role: WireSpongeControl.Child.CeilingHook, IsDebris: false, IsSpark: false });
            foreach (var link in actors.Where(a => a.Hook is { Role: WireSpongeControl.Child.CeilingLinks, IsLink: true }))
            {
                Assert.Equal(boss.Layer, link.Layer);
                Assert.True(link.Priority < boss.Priority, $"Cable {link.Priority}, body {boss.Priority}");
                Assert.Equal((byte?)8, link.ReleasedQueue);
                if (hook != null)
                {
                    Assert.Equal(boss.Layer, hook.Layer);
                    Assert.Equal((byte?)6, hook.ReleasedQueue);
                    Assert.InRange(hook.Priority, link.Priority + 1, boss.Priority - 1);
                }
                cast |= boss.Control.State == Phase.AwaitHook;
                lift |= boss.Control.State == Phase.Ascend;
                descend |= boss.Control.State == Phase.Drop;
                retract |= boss.Control.State == Phase.Retract;
            }
            if (retract && boss.Control.State == Phase.Choose) break;
        }
        Assert.True(cast && lift && descend && retract, $"cast={cast}, lift={lift}, descend={descend}, retract={retract}");
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void APlantedThornBurstsOnceAtTheTipOnLethalDamageOrCharge(bool charge)
    {
        using var stage = new PackagedStage(true, keepFrames: true, nativeCameraBounds: true);
        var boss = EnterRoom(stage);
        var game = stage.Game;
        var player = game.Player;
        var cues = new List<NativeSoundRequest>();
        game.NativeSoundRequested += cues.Add;
        var spawn = new WireSpongeControl.Spawn(WireSpongeControl.Child.Seed,
            (ushort)(player.PixelOrigin.X.Floor() + 70), (ushort)(player.PixelOrigin.Y.Floor() - 10));
        typeof(WireSpongeShot).GetMethod("Launch", BindingFlags.NonPublic | BindingFlags.Static)!
            .Invoke(null, [boss, spawn]);
        for (int i = 0; i < 60; i++) stage.Tick();
        var tip = Assert.Single(game.Entities.OfType<WireSpongeShot>(), s => s.Projectile?.CheckWeapons == true);
        Assert.Equal((byte?)6, tip.ReleasedQueue);
        var supports = game.Entities.OfType<WireSpongeShot>()
            .Where(a => a.Alive && a.Visible && a.ReleasedQueue == 8 && a.Hook == null).ToArray();
        Assert.Equal(3, supports.Length);
        Assert.All(supports, a => Assert.True(a.Priority < tip.Priority));
        Assert.Equal(3, tip.Projectile.SegmentCount);
        Assert.Equal(5, tip.Health.Floor());

        void Shoot()
        {
            BusterLemon shot = game.Entities.Create<BusterLemon>(new { Shooter = player, Origin = tip.Hitbox.Center });
            shot.Spawn();
        }
        Shoot();
        for (int i = 0; i < 5 && tip.Health == 5; i++) stage.Tick();
        Assert.Equal(2, tip.Health.Floor());
        Assert.DoesNotContain(cues, cue => cue.Command == 0x23);
        var origin = tip.PixelOrigin;
        if (charge)
            typeof(WireSpongeControl).GetProperty(nameof(WireSpongeControl.State))!.SetValue(boss.Control, Phase.Charge);
        else Shoot();
        for (int i = 0; i < 5 && tip.Projectile.Active; i++) stage.Tick();
        Assert.False(tip.Projectile.Active);
        Assert.True(tip.Projectile.BurstRequested);
        Assert.Equal(0, tip.Projectile.SegmentCount);
        var explosion = Assert.Single(game.Entities.OfType<X2EnemyExplosion>());
        Assert.Equal(origin, explosion.PixelOrigin);
        for (int i = 0; i < 5; i++) stage.Tick();
        Assert.Single(cues, cue => cue.Command == 0x23);
    }

    [Fact]
    public void TheLastExplosionDoesNotRestoreTheBodyWhileRemovalIsPending()
    {
        using var stage = new PackagedStage(true, keepFrames: true, nativeCameraBounds: true);
        var boss = EnterRoom(stage);
        var game = stage.Game;
        boss.Health = 1;
        typeof(WireSpongeControl).GetProperty(nameof(WireSpongeControl.Health))!.SetValue(boss.Control, (byte)1);
        BusterLemon shot = game.Entities.Create<BusterLemon>(new { Shooter = game.Player, Origin = boss.Hitbox.Center });
        shot.Spawn();
        for (int i = 0; i < 160 && !boss.Exploding; i++) stage.Tick();
        Assert.True(boss.Exploding);
        Assert.Equal(0, boss.ExplodingFrameCounter);

        // $2A:C02C stops submitting at count 488. Sponge reads the terminal
        // flag at 581, and stays in the world queue for that last draw.
        var calls = Mock.Get(game).Invocations;
        int BodyDraws()
        {
            calls.Clear();
            game.DrawWorldActors(0);
            game.DrawWorldActors(1);
            return calls.Count(c => c.Method.Name == nameof(BaseEngine.RenderSprite)
                && ReferenceEquals(c.Arguments[1], boss.Palette));
        }

        for (int count = 0; count <= 581; count++)
        {
            stage.Tick();
            Assert.Equal(count < 581, boss.Exploding);
            Assert.Equal(count + 1, boss.ExplodingFrameCounter);
            if (count is 3 or 487) Assert.Equal(1, BodyDraws());
            if (count >= 488) Assert.Equal(0, BodyDraws());
        }
        Assert.Equal(Phase.Complete, boss.Control.State);
        Assert.True(boss.Alive);
        stage.Tick();
        Assert.False(boss.Alive);
        Assert.Equal(0, BodyDraws());
    }
}
