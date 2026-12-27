using XSharp.Bosses.X2;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies.Bosses;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Math.Fixed.Geometry;
using Xunit;
using Body = XSharp.Bosses.X2.WheelGatorControl;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private WheelGator GatorAtDecision(bool limited, int health = 32)
    {
        PrepareX2CameraPool(limited);
        var actions = Get<Dictionary<string, PrecacheAction>>("precacheActions");
        foreach (var type in new[] { typeof(BossHealthHUD), typeof(ReinforcedProbe) })
            actions[type.AssemblyQualifiedName!] = new PrecacheAction(type) { Called = true };
        PrepareFacingSprite<WheelGator>(WheelGatorAtlas.Sheet, "Body", 128);
        var player = Target();
        player.Origin = (16, 16);
        var boss = engine.Entities.Create<WheelGator>().Target;
        var body = boss.Control;
        var input = new Body.Input(0, 0, 128, 120, RoomReady: true);
        for (int i = 0; i < 600 && body.Current != Body.Phase.Decide; i++)
        {
            Body.Hit? hit = body.Current == Body.Phase.Dive && health < 32
                ? new(1, (byte)(32 - health), false) : null;
            body.Advance(input with { ResolvedHit = hit }, () => throw new InvalidOperationException());
        }
        Assert.Equal(Body.Phase.Decide, body.Current);
        Assert.Equal(health, body.Health);
        boss.Alive = true;
        boss.Health = body.Health;
        return boss;
    }

    private WheelGator GatorAtGuard(bool faceRight, bool limited = true, int health = 32)
    {
        var boss = GatorAtDecision(limited, health);
        var body = boss.Control;
        var input = new Body.Input(0, 0, faceRight ? 240 : 16, 120, ForceGuard: true);
        for (int i = 0; i < 100 && body.Current != Body.Phase.Intercept; i++)
            body.Advance(input, () => throw new InvalidOperationException());
        Assert.Equal(Body.Phase.Intercept, body.Current);
        Assert.Equal(faceRight, body.FacingRight);
        return boss;
    }

    private ReinforcedProbe AtGator(byte column, WheelGator boss, int offset)
    {
        var shot = TestReinforcedAttack(column);
        shot.Bind(engine.Player);
        shot.Origin = new Vector(boss.Control.X + offset, boss.Control.Y);
        return shot;
    }

    [Theory]
    [InlineData(PlayerState.WALL_SLIDE, true, Body.Phase.Guard)]
    [InlineData(PlayerState.WALL_SLIDE, false, Body.Phase.Volley)]
    [InlineData(PlayerState.FALL, true, Body.Phase.Volley)]
    [InlineData(PlayerState.WALK, true, Body.Phase.Guard)]
    public void WheelGatorDecidesFromThePlayerReactionByteAndLiveShot(PlayerState state, bool armed, Body.Phase expected)
    {
        var boss = GatorAtDecision(true);
        boss.CreateResources();
        boss.CheckTouchingEntities = false;
        boss.KillOnOffscreen = false;
        var player = engine.Player;
        player.CapturePhysics(PlayerPhysicsProfile.MegaManX2);
        player.State = state;
        Assert.False(player.Landed);
        if (armed) AtGator(1, boss, 80);
        engine.RNG.UpdateSeed(4);
        int draws = 0;
        engine.RNG.Advanced += (_, _) => draws++;
        boss.PreThink();
        boss.DoFrame();
        Assert.Equal(expected, boss.Control.Current);
        Assert.Equal(expected == Body.Phase.Guard ? 0 : 1, draws);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void WheelGatorMouthScansNumberedRecordsInAddressOrder(bool faceRight)
    {
        var boss = GatorAtGuard(faceRight);
        var sensors = (Body.ISensors)boss;
        int offset = faceRight ? 38 : -38;
        var later = AtGator(1, boss, offset);
        var first = AtGator(7, boss, offset);
        var pool = SnesObjectPoolController.X2PlayerWeapons(engine).Pool;
        Assert.True(pool.TryAllocate(first.Index, out _));
        Assert.True(pool.TryAllocate(later.Index, out _));
        Assert.Equal((byte?)7, sensors.Intercept());
        Assert.Equal(1, first.Reflections);
        Assert.False(later.MarkedToRemove);
        first.Origin += (0, 20);
        Assert.Equal((byte?)1, sensors.Intercept());
        Assert.Equal(0, later.Damage.Floor());
        Assert.False(later.MarkedToRemove);
        Assert.Null(sensors.Intercept());
    }

    [Theory]
    [InlineData(4, false, 24)]
    [InlineData(29, false, 31)]
    [InlineData(4, true, 19)]
    [InlineData(29, true, 26)]
    [InlineData(7, true, 27)]
    [InlineData(0, true, 27)]
    public void WheelGatorMouthAppliesRowFiveBeforeTheSeparateChainReceiver(byte column, bool follow, int hp)
    {
        var boss = GatorAtGuard(false);
        var body = boss.Control;
        var pool = SnesObjectPoolController.X2PlayerWeapons(engine).Pool;
        var first = AtGator(column, boss, -38);
        Assert.True(pool.TryAllocate(first.Index, out _));
        if (follow) Assert.True(pool.TryAllocate(AtGator(12, boss, -38).Index, out _));
        var input = new Body.Input(0, 0, 32, 120, Sensors: boss);
        var result = body.Advance(input, () => throw new InvalidOperationException());
        Assert.True(result.Signals.HasFlag(Body.Signal.ConsumeAttack));
        Assert.Equal(follow, result.OrdinaryHit);
        Assert.Equal(column, body.CaughtWeapon);
        Assert.Equal(follow ? Body.Phase.Recoil : Body.Phase.Swallow, body.Current);
        Assert.Equal(follow ? 59 : 0, body.Flash);
        Assert.Equal((hp, hp), (body.Health, boss.Health.Floor()));
        Assert.Equal(column == 7 ? 1 : 0, first.Reflections);
        Assert.Equal(0, first.Damage.Floor());
        Assert.False(first.MarkedToRemove);
    }

    [Theory]
    [InlineData(4, 8)]
    [InlineData(29, 1)]
    public void WheelGatorMouthKeepsTheCommonDefeatPathForForcedExhaustion(byte column, int health)
    {
        // Deliberate host safeguard. The isolated CPU input ends with an
        // empty health bar and no defeat signal on this pass.
        var boss = GatorAtGuard(false, health: health);
        AtGator(column, boss, -38);
        var result = boss.Control.Advance(new(0, 0, 32, 120, Sensors: boss),
            () => throw new InvalidOperationException());
        Assert.True(result.Signals.HasFlag(Body.Signal.StartDefeat));
        Assert.Equal((Body.Phase.Defeat, 0), (boss.Control.Current, boss.Control.Health));
    }

    [Fact]
    public void WheelGatorMouthLeavesTheGigaCrushRecordActiveForTheSecondPass()
    {
        var boss = GatorAtGuard(false);
        var blast = AtGator(15, boss, -38);
        AtGator(12, boss, -38);
        var result = boss.Control.Advance(new(0, 0, 32, 120, Sensors: boss),
            () => throw new InvalidOperationException());
        Assert.True(result.Signals.HasFlag(Body.Signal.ConsumeAttack));
        Assert.False(result.OrdinaryHit);
        Assert.Equal(1, blast.Reflections);
        Assert.False(blast.MarkedToRemove);
        Assert.Equal(Body.Phase.Swallow, boss.Control.Current);
        Assert.Equal(32, boss.Control.Health);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(1)]
    public void WheelGatorSwallowPreservesThePelletImpactUntilItsNextVisit(int sign)
    {
        var boss = GatorAtGuard(sign < 0);
        PrepareBusterSheet();
        engine.PlayerProfile = PlayerProfile.X2;
        engine.PlayerBuster = BusterProfile.X2;
        var player = engine.Player;
        player.CapturePhysics(PlayerPhysicsProfile.MegaManX2);
        player.State = PlayerState.FALL;
        var body = boss.Control;
        var mouth = new Vector(body.X + sign * 38, body.Y);
        var shot = engine.Entities.Create<BusterLemon>(new { Origin = mouth, Shooter = player }).Target;
        shot.SpawnBasicShot();
        engine.CompleteGameplaySpawns();
        Assert.Equal(2, shot.X2OriginalState!.Value.Routine);
        var input = new Body.Input(0, 0, body.X + sign * 64, 120, Sensors: boss);
        var result = body.Advance(input, () => throw new InvalidOperationException());
        Assert.True(result.Signals.HasFlag(Body.Signal.ConsumeAttack));
        Assert.Equal((Body.Phase.Swallow, 0, 32, 0), (body.Current, (int)body.CaughtWeapon, body.Health, body.Flash));
        Assert.Equal(8, shot.X2OriginalState!.Value.Routine);
        Assert.False(shot.X2OriginalState!.Value.CanDamage);
        Assert.False(shot.MarkedToRemove);
        Assert.Equal(mouth, shot.Origin);
    }

    [Theory]
    [InlineData(true, true)]
    [InlineData(true, false)]
    [InlineData(false, false)]
    public void WheelGatorOrdinaryScanStopsEvenOnAReflection(bool limited, bool reverse)
    {
        var boss = GatorAtGuard(false, limited);
        var sensors = (Body.ISensors)boss;
        var a = AtGator(reverse ? (byte)12 : (byte)1, boss, -4);
        var b = AtGator(reverse ? (byte)1 : (byte)12, boss, -4);
        var (first, later) = reverse ? (b, a) : (a, b);
        if (limited)
        {
            var pool = SnesObjectPoolController.X2PlayerWeapons(engine).Pool;
            Assert.True(pool.TryAllocate(first.Index, out _));
            Assert.True(pool.TryAllocate(later.Index, out _));
        }
        Assert.Null(sensors.ResolveContacts(true));
        Assert.Equal(0, first.Reflections);
        Assert.Null(sensors.ResolveContacts(false));
        Assert.Equal(1, first.Reflections);
        Assert.Equal(32, boss.Health.Floor());
        first.Origin += (0, 60);
        var hit = sensors.ResolveContacts(false);
        Assert.Equal((byte?)0x0C, hit?.Weapon);
        Assert.Equal((byte?)5, hit?.Damage);
        Assert.Equal(27, boss.Health.Floor());
    }
}
