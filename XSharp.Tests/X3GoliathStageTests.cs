using XSharp.Bosses.X3;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Levels;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class X3GoliathStageTests
{
    private static VileMkII Enter(PackagedStage stage)
    {
        stage.LoadX3(11, 2, levelTest: true, variant: StageVariant.VileAlive);
        var game = stage.Game;
        var boss = Assert.Single(game.Entities.OfType<VileMkII>());
        var p = game.Player;
        for (int i = 0; i < 500 && !(p.Alive && p.Landed && !p.InputLocked && !p.PlayerSpawning); i++) stage.Tick();
        for (int i = 0; i < 1400 && !boss.Alive; i++) stage.Tick(p.CrossingBossDoor ? Keys.NONE : Keys.RIGHT);
        for (int i = 0; i < 2000 && !boss.Control.Fighting; i++)
            stage.Tick(boss.Control.Phase == VilePhase.Dialogue && i % 2 == 0 ? Keys.JUMP : Keys.NONE);
        Assert.True(boss.Control.Fighting);
        game.PlayerGodMode = true;
        return boss;
    }

    private static void Fire(VileMkII boss, VileAttack attack, int variant, int x, int y)
    {
        typeof(VileMkIIShot).GetMethod("Fire", System.Reflection.BindingFlags.Static |
            System.Reflection.BindingFlags.NonPublic)!.Invoke(null, [boss, attack, variant, boss.Room + (x, y)]);
    }

    [Fact]
    public void PilotBurstUsesTheResidentEffectBankOnEveryShot()
    {
        using var stage = new PackagedStage(true, nativeCameraBounds: true);
        var boss = Enter(stage);
        var game = stage.Game;
        var contexts = new List<string>();
        game.NativeSoundRequested += cue =>
        {
            if (cue.Command == 0x70 && cue.Source == typeof(VileMkII).FullName) contexts.Add(cue.Context);
        };
        game.Player.Hurt(boss, 32);
        for (int i = 0; i < 1500 && contexts.Count < 6; i++)
        {
            game.RNG.UpdateSeed(0);
            stage.Tick();
        }
        Assert.Equal(6, contexts.Count);
        Assert.All(contexts, name => Assert.Equal("Overlay-60", name));
    }

    [Fact]
    public void FireColumnCrossesTheHiddenPartOfTheRoomAndClimbsToTheCeiling()
    {
        using var stage = new PackagedStage(true, nativeCameraBounds: true);
        var boss = Enter(stage);
        var game = stage.Game;
        game.Player.Origin = boss.Room + (80, 175);
        Fire(boss, VileAttack.Fireball, 0, 400, 110);
        var flame = (VileMkIIShot)null;
        bool outside = false, returned = false, rising = false;
        for (int i = 0; i < 240; i++)
        {
            stage.Tick();
            flame ??= game.Entities.OfType<VileMkIIShot>().FirstOrDefault(s => s.Alive && s.ContactDamage == 4);
            if (flame == null) continue;
            if (!flame.Alive || flame.MarkedToRemove) break;
            Assert.True(flame.IgnoreShots);
            bool inView = X3ProjectileWindow.Contains(flame.Origin, game.WorldCameraLeftTop);
            outside |= !inView;
            returned |= outside && inView;
            rising |= returned && flame.Velocity.Y < 0;
        }
        Assert.True(outside && returned && rising, $"Hidden {outside}, returned {returned}, rising {rising}, last {flame?.Origin}");
        Assert.True(!flame.Alive || flame.MarkedToRemove);
    }

    [Theory]
    [InlineData(0, true)]
    [InlineData(1, false)]
    [InlineData(2, true)]
    [InlineData(3, false)]
    public void PulseOrbitsReturnAfterThirtyFourSteps(int variant, bool right)
    {
        using var stage = new PackagedStage(true, nativeCameraBounds: true);
        var boss = Enter(stage);
        var game = stage.Game;
        boss.Direction = right ? Direction.RIGHT : Direction.LEFT;
        int x = (game.WorldCameraLeftTop.X - boss.Room.X).Floor() + (right ? 52 : 204);
        Fire(boss, VileAttack.Pulse, variant, x, 116);
        for (int i = 0; i < 3; i++) stage.Tick();
        var parent = Assert.Single(game.Entities.OfType<VileMkIIShot>(), s => s.Alive);
        Assert.Equal(variant < 2, parent.Visible);
        var pair = game.Entities.OfType<VilePulseOrb>().Where(o => o.Alive).ToDictionary(o => o, o => o.Origin);
        Assert.Equal(2, pair.Count);
        for (int i = 0; i < 34; i++) stage.Tick();
        foreach (var (orb, start) in pair)
        {
            Assert.True(orb.Alive);
            Assert.Equal(start + (right ? 136 : -136, 0), orb.Origin);
        }
        parent.Kill();
        for (int i = 0; i < 3; i++) stage.Tick();
        Assert.DoesNotContain(game.Entities.OfType<VilePulseOrb>(), o => o.Alive);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void VileSnareStaysAttachedUntilEscapeOrGrab(bool escape)
    {
        using var stage = new PackagedStage(true, nativeCameraBounds: true);
        var boss = Enter(stage);
        var game = stage.Game;
        var p = game.Player;
        p.Hurt(boss, 32);
        Assert.Equal(VilePhase.Wreck, boss.Control.Phase);
        for (int t = 0; t < 1200 && boss.Control.Phase != VilePhase.Climb; t++)
        {
            game.RNG.UpdateSeed(1);
            stage.Tick();
        }
        Assert.Equal(VilePhase.Climb, boss.Control.Phase);
        game.PlayerGodMode = false;
        int x = escape ? (boss.Control.X < 128 ? 194 : 34) : 128;
        p.Origin = boss.Room + (x, 175);
        int count = 0;
        for (int t = 0; t < 210 && !p.IsCaptured; t++)
        {
            p.Invincible = true;
            stage.Tick();
            count = System.Math.Max(count, game.Entities.OfType<VileMkIIShot>().Count(s => s.Alive && s.ContactDamage == 0));
        }
        Assert.True(p.CaptureOwner == boss, $"Pilot {boss.Control.Phase} {boss.Origin}, X {p.Origin}, shots {count}");
        var start = p.Origin;
        for (int t = 1; t <= 120; t++)
        {
            stage.Tick(escape && t % 2 == 1 ? Keys.JUMP : Keys.NONE);
            if (escape && t == 30)
            {
                Assert.False(p.IsCaptured);
                return;
            }
            Assert.Same(boss, p.CaptureOwner);
            if (boss.Control.Holding)
            {
                Assert.False(escape, $"Grab t{t}, X {start}, pilot {boss.Origin}");
                Assert.Equal(boss.Origin + (boss.Control.Facing * 18, -24), p.Origin);
                return;
            }
            Assert.Equal(start, p.Origin);
        }
        Assert.Fail($"No transfer, Vile {boss.Control.Phase} {boss.Origin}, X {p.Origin}");
    }

    [Fact]
    public void VileCrossesTheRoomBackToTheRightAndBreaksEachWallInTurn()
    {
        using var stage = new PackagedStage(true, nativeCameraBounds: true);
        var boss = Enter(stage);
        var game = stage.Game;
        var c = boss.Control;
        var walls = new HashSet<VileMkIIShot>(ReferenceEqualityComparer.Instance);
        var solid = new Dictionary<VileMkIIShot, XSharp.Math.Fixed.Geometry.Vector>(ReferenceEqualityComparer.Instance);
        int stationary = 0;
        bool left = false, crossed = false;
        int removed = 0;
        for (int t = 0; t < 950 && !crossed; t++)
        {
            game.Player.Origin = boss.Room + (c.X > 240 ? 360 : left ? 160 : 32, 175);
            game.RNG.UpdateSeed((ushort)(left ? 0 : 1));
            var prior = boss.Origin;
            stage.Tick();
            if (!left && c.Phase == VilePhase.Impact)
            {
                Assert.Equal(44, c.X.Floor());
                left = true;
            }
            foreach (var s in game.Entities.OfType<VileMkIIShot>().Where(s => s.Alive && !s.MarkedToRemove))
            {
                if (s.Velocity.Y < 0) Assert.True(s.Velocity.X > 0, $"Bomb launched {s.Velocity} facing {boss.Direction}");
                if (s.Velocity == XSharp.Math.Fixed.Geometry.Vector.NULL_VECTOR && s.Origin.Y == boss.Room.Y + 160)
                {
                    walls.Add(s);
                    if (solid.TryGetValue(s, out var anchored))
                    {
                        Assert.Equal(anchored, s.Origin);
                        Assert.Equal(43 + 21, s.CurrentAnimation.CurrentFrame);
                        stationary++;
                    }
                    else if (s.CurrentAnimation.CurrentFrame == 43 + 21)
                        solid.Add(s, s.Origin);
                }
            }
            foreach (var s in walls.Where(s => !s.Alive || s.MarkedToRemove).ToArray())
            {
                Assert.Equal(VilePhase.Ram, c.Phase);
                int distance = System.Math.Min(System.Math.Abs(s.Origin.X.Floor() - boss.Origin.X.Floor()),
                    System.Math.Abs(s.Origin.X.Floor() - prior.X.Floor()));
                Assert.True(distance < 40, $"Wall {s.Origin} vs {prior} -> {boss.Origin}, velocity {c.Velocity}");
                removed++;
                walls.Remove(s);
            }
            crossed = left && c.Phase == VilePhase.Impact && c.X.Floor() == 468;
        }
        Assert.True(stationary > 15);
        Assert.True(crossed, $"Left {left}, X {c.X}, phase {c.Phase}, timer {c.Timer}");
        Assert.True(removed >= 2);
    }
}
