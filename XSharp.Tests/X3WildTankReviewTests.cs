using XSharp.Enemies.Common;
using XSharp.Enemies.X3;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Content;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private WildTank SpawnReviewWildTank(int playerX, bool buried = false)
    {
        Prepare(typeof(WildTank));
        engine.Camera.SetOrigin((128, 128), false);
        var shell = typeof(WildTankShell);
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[shell.AssemblyQualifiedName!] = new(shell) { Called = true };
        Floor();
        Target().Origin = (playerX, 174);
        WildTank tank = engine.Entities.Create<WildTank>(new { Origin = new Vector(100, 174), StartsBuried = buried });
        tank.Spawn();
        tank.CreateResources();
        tank.NotifySpawn();
        tank.PostSpawn();
        return tank;
    }

    private (WildTank tank, WildTankShell shell) PlantWildTankShell()
    {
        var tank = SpawnReviewWildTank(150);
        PrepareEnemyExplosion();
        StepReviewWildTank(tank, 95);
        var shell = Assert.Single(engine.Entities.OfType<WildTankShell>());
        shell.NotifySpawn();
        shell.PostSpawn();
        for (int i = 0; i < 60 && shell.CurrentAnimation.CurrentFrame != 23; i++)
            StepReviewWildTank(shell, 1);
        Assert.Equal(23, shell.CurrentAnimation.CurrentFrame);
        return (tank, shell);
    }

    [Fact]
    public void WildTankResolvesBothNativeReceiverRowsAndDeflectsOnlyReflectionEntries()
    {
        var (tank, shell) = PlantWildTankShell();
        byte[] body = [3, 5, 30, 9, 18, 4, 5, 9, 0, 15, 9, 5, 0, 15, 2, 9, 9, 5, 15, 30,
            9, 0, 15, 6, 5, 5, 9, 5, 5, 9, 15, 18, 9, 9, 30, 9, 6, 127];
        byte[] shots = [3, 5, 24, 8, 18, 6, 4, 3, 0, 1, 2, 2, 0, 3, 0, 12, 4, 0, 12,
            1, 5, 0, 3, 0, 2, 9, 15, 1, 2, 9, 0, 12, 8, 3, 31, 9, 6, 0];
        for (byte i = 0; i < shots.Length; i++)
        {
            var attack = new DrimoleAttack(i) { Alive = true };
            Assert.Equal((FixedSingle)body[i], tank.ResolvePersistentWeaponDamage(attack, 99));
            Assert.Equal((FixedSingle)shots[i], shell.ResolvePersistentWeaponDamage(attack, 99));
            if (shots[i] != 0) continue;
            attack.Hurt(shell, 9);
            Assert.Equal(i is 8 or 14 or 17 or 23 or 30, attack.Reflected);
            Assert.Equal(4, shell.Health.Floor());
        }
        Assert.Equal((FixedSingle)7, shell.ResolvePersistentWeaponDamage(new Receiver02Shot(OriginalGame.X2, 0, true), 7));
    }

    [Theory]
    [InlineData(9, true)]
    [InlineData(27, true)]
    [InlineData(19, false)]
    public void WildTankChecksThePlantedShellDuringThePostVolleyCountdown(byte column, bool armed)
    {
        var (tank, shell) = PlantWildTankShell();
        StepReviewWildTank(tank, 258);
        Assert.Equal(0, tank.RoundsRemaining);
        var hit = new Receiver02Shot(OriginalGame.X3, column, true) { Alive = true };
        hit.Hurt(shell, 1);
        Assert.Equal(3, shell.Health.Floor());
        StepReviewWildTank(shell, 1);
        Assert.Equal(armed ? 16 : 10, shell.Hitbox.Width.Floor());
        StepReviewWildTank(shell, 1);
        Assert.Equal(10, shell.Hitbox.Width.Floor());
        Assert.Equal(armed ? 16 : 23, shell.CurrentAnimation.CurrentFrame);
        shell.Origin = tank.Origin.RoundToFloor() + (16, 15);
        StepReviewWildTank(shell, 1);
        Assert.False(shell.MarkedToRemove);
        shell.Origin -= (1, 0);
        StepReviewWildTank(shell, 1);
        Assert.True(shell.MarkedToRemove);
        Assert.Equal(18, tank.Health.Floor());
        Assert.Single(engine.Entities.OfType<ExplosionEffect>());
        for (int i = 1; i <= 6; i++)
        {
            StepReviewWildTank(tank, 1);
            Assert.Equal(armed ? 18 - 3 * i : 18, tank.Health.Floor());
            Assert.False(tank.MarkedToRemove);
        }
        engine.RNG.UpdateSeed(1);
        StepReviewWildTank(tank, 1);
        Assert.Equal(armed, tank.MarkedToRemove);
        Assert.Equal(armed ? 2 : 1, engine.Entities.OfType<ExplosionEffect>().Count());
        int[] frames = armed ? [17, 18, 19, 20, 21, 22] : [17, 18];
        var pieces = engine.Entities.OfType<X3ShatterPiece>().OrderBy(s => s.Index).ToArray();
        Assert.Equal(frames.Length, pieces.Length);
        for (int i = 0; i < frames.Length; i++)
        {
            pieces[i].NotifySpawn();
            pieces[i].PostSpawn();
            Assert.Equal(frames[i], pieces[i].CurrentAnimation.CurrentFrame);
        }
    }

    [Fact]
    public void WildTankUnarmedShellClearsDamageFromAnEarlierActivatedShell()
    {
        var (tank, first) = PlantWildTankShell();
        StepReviewWildTank(tank, 110);
        var second = Assert.Single(engine.Entities.OfType<WildTankShell>(), shot => shot != first);
        second.NotifySpawn();
        second.PostSpawn();
        StepReviewWildTank(second, 60);
        Assert.Equal(23, second.CurrentAnimation.CurrentFrame);
        new Receiver02Shot(OriginalGame.X3, 9, true) { Alive = true }.Hurt(first, 1);
        first.Origin = tank.Origin;
        StepReviewWildTank(first, 2);
        Assert.True(first.MarkedToRemove);
        StepReviewWildTank(tank, 2);
        Assert.Equal(12, tank.Health.Floor());
        second.Origin = tank.Origin;
        StepReviewWildTank(second, 1);
        Assert.True(second.MarkedToRemove);
        StepReviewWildTank(tank, 6);
        Assert.Equal(12, tank.Health.Floor());
        Assert.False(tank.MarkedToRemove);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void WildTankShellReleasesOnTheDispatchAfterLethalDamageOrOwnerDefeat(bool defeatOwner)
    {
        var tank = SpawnReviewWildTank(150);
        PrepareEnemyExplosion();
        var pool = EnableX3ProjectileSlots(1);
        StepReviewWildTank(tank, 95);
        CompleteSpawns();
        var shell = Assert.Single(engine.Entities.OfType<WildTankShell>());
        StepReviewWildTank(shell, 2);
        Assert.Equal(10, shell.Hitbox.Width.Floor());
        var attack = new Receiver02Shot(OriginalGame.X3, 2, true) { Alive = true };
        if (defeatOwner)
        {
            attack.Hurt(tank, 1);
            Assert.False(tank.MarkedToRemove);
            StepReviewWildTank(shell, 1);
        }
        else
            attack.Hurt(shell, 1);
        Assert.False(pool.HasFree);
        Assert.False(shell.MarkedToRemove);
        Assert.Empty(engine.Entities.OfType<ExplosionEffect>());
        StepReviewWildTank(shell, 1);
        Assert.True(pool.HasFree);
        Assert.True(shell.MarkedToRemove);
        Assert.Single(engine.Entities.OfType<ExplosionEffect>());
        Assert.Equal(2, engine.Entities.OfType<X3ShatterPiece>().Count());
    }

    [Theory]
    [InlineData(0, 0, 8, -8)]
    [InlineData(8, 12, 5, -5, -12)]
    [InlineData(7)]
    public void WildTankEmitsEmergenceDustOnTheSharedX3Clock(byte clock, params int[] offsets)
    {
        var tank = SpawnReviewWildTank(100, true);
        StepReviewWildTank(tank, 1);
        engine.Player.AlignX3LogicClock(clock);
        StepReviewWildTank(tank, 1);
        var dust = engine.Entities.OfType<X3MovementTrail>().OrderBy(s => s.Index).ToArray();
        Assert.Equal(offsets.Length, dust.Length);
        for (int i = 0; i < offsets.Length; i++)
        {
            dust[i].NotifySpawn();
            dust[i].PostSpawn();
            Assert.Equal(new Vector(100 + offsets[i], 185), dust[i].Origin);
            Assert.Equal(FixedSingle.FromSubpixels(-80), dust[i].Velocity.Y);
        }
    }

    [Fact]
    public void WildTankRemainsActiveOffscreenOnlyWhileAShellOwnsARecord()
    {
        var tank = SpawnReviewWildTank(150);
        var pool = EnableX3ProjectileSlots(1);
        StepReviewWildTank(tank, 95);
        CompleteSpawns();
        var shell = Assert.Single(engine.Entities.OfType<WildTankShell>());
        StepReviewWildTank(shell, 1);
        engine.Camera.SetOrigin((512, 128), false);
        StepReviewWildTank(tank, 1);
        Assert.False(tank.Visible);
        Assert.Equal(9, tank.CurrentAnimation.CurrentFrame);
        StepReviewWildTank(shell, 1);
        Assert.False(pool.HasFree);
        StepReviewWildTank(tank, 1);
        Assert.Equal(5, tank.CurrentAnimation.CurrentFrame);
        StepReviewWildTank(shell, 1);
        Assert.True(pool.HasFree);
        StepReviewWildTank(tank, 1);
        Assert.False(tank.MarkedToRemove);
        Assert.Equal(5, tank.CurrentAnimation.CurrentFrame);
        StepReviewWildTank(tank, 1);
        Assert.True(tank.MarkedToRemove && tank.KilledOnOffscreen);
        Assert.Empty(engine.Entities.OfType<ExplosionEffect>());
    }

    private static void StepReviewWildTank(ContentEnemy actor, int ticks)
    {
        for (int i = 0; i < ticks; i++)
        {
            actor.PreThink();
            actor.DoFrame();
            actor.PostThink();
        }
    }

    [Theory]
    [InlineData(0, true)]
    [InlineData(1, false)]
    public void WildTankReviewPlacementTranslatesAmbush(int placement, bool buried)
    {
        Prepare(typeof(WildTank));
        var tank = Assert.IsType<WildTank>(ContentEnemyRegistration.Create(engine, WildTank.Data,
            (ushort) placement, (100, 174)));
        Assert.Equal(buried, tank.StartsBuried);
        Assert.Equal((ushort) 0, tank.Subtype);
    }

    [Theory]
    [InlineData(-17, false)]
    [InlineData(-16, true)]
    [InlineData(15, true)]
    [InlineData(16, false)]
    public void WildTankReviewBuriedTriggerUsesHalfOpenInterval(int dx, bool triggered)
    {
        var tank = SpawnReviewWildTank(100 + dx, true);
        Assert.Equal((FixedSingle) 0, tank.ContactDamage);
        Assert.True(tank.Invincible);
        StepReviewWildTank(tank, 1);
        Assert.Equal(triggered ? 4 : 0, (int) tank.ContactDamage);
        Assert.Equal(new Vector(100, 174), tank.Origin);
        Assert.Equal(triggered ? FixedSingle.FromSubpixels(-32) : (FixedSingle) 0, tank.Velocity.Y);
        StepReviewWildTank(tank, 80);
        Assert.Equal(triggered ? 164 : 174, tank.Origin.Y.Floor());
        StepReviewWildTank(tank, 1);
        Assert.Equal(Vector.NULL_VECTOR, tank.Velocity);
        Assert.Equal((FixedSingle) 174 - FixedSingle.FromSubpixels(triggered ? 81 * 32 : 0), tank.Origin.Y);
    }

    [Fact]
    public void WildTankReviewUnsupportedTreadTurnsBeforeAttack()
    {
        var tank = SpawnReviewWildTank(150);
        // GetMapFrom subtracts the scene's WORLD_OFFSET. The support row
        // starts at native Y 192, so the +19 probe needs Y 172 to miss it.
        tank.Origin = (100, 172);
        StepReviewWildTank(tank, 60);
        Assert.Equal(Direction.RIGHT, tank.Direction);
        StepReviewWildTank(tank, 1);
        Assert.Equal(new Vector(100 + FixedSingle.FromSubpixels(128), 172), tank.Origin);
        Assert.Equal(Direction.LEFT, tank.Direction);
        Assert.Equal(FixedSingle.FromSubpixels(-128), tank.Velocity.X);
        StepReviewWildTank(tank, 35);
        Assert.Equal(new Vector(100, 172), tank.Origin);
        Assert.Empty(engine.Entities.OfType<WildTankShell>());
    }

    [Fact]
    public void WildTankReviewTreadOnFirstFloorPixelAllowsAttack()
    {
        var tank = SpawnReviewWildTank(150);
        tank.Origin = (100, 173);
        StepReviewWildTank(tank, 61);
        Assert.Equal(Direction.RIGHT, tank.Direction);
        Assert.Equal(FixedSingle.FromSubpixels(128), tank.Velocity.X);
        StepReviewWildTank(tank, 33);
        Assert.Empty(engine.Entities.OfType<WildTankShell>());
        StepReviewWildTank(tank, 1);
        Assert.Equal(new Vector(100 + FixedSingle.FromSubpixels(128), 173), tank.Origin);
        Assert.Single(engine.Entities.OfType<WildTankShell>());
    }

    [Fact]
    public void WildTankReviewPatrolChecksIntegerDistanceAfterMoving()
    {
        var tank = SpawnReviewWildTank(164);
        StepReviewWildTank(tank, 59);
        Assert.Equal(Vector.NULL_VECTOR, tank.Velocity);
        Assert.Equal(2, tank.CurrentAnimation.CurrentFrame);
        StepReviewWildTank(tank, 1);
        Assert.Equal(new Vector(100, 174), tank.Origin);
        Assert.Equal(FixedSingle.FromSubpixels(128), tank.Velocity.X);
        StepReviewWildTank(tank, 1); // Integer X is still 100, distance 64.
        Assert.Equal(0, tank.CurrentAnimation.CurrentFrame);
        StepReviewWildTank(tank, 2); // Next move reaches 101, then the turret rises.
        Assert.Equal(new Vector(101, 174), tank.Origin);
        Assert.Equal(2, tank.CurrentAnimation.CurrentFrame);
        StepReviewWildTank(tank, 32);
        Assert.Equal(11, tank.CurrentAnimation.CurrentFrame);
        Assert.Empty(engine.Entities.OfType<WildTankShell>());
        StepReviewWildTank(tank, 1);
        Assert.Equal(5, tank.CurrentAnimation.CurrentFrame);
        Assert.Single(engine.Entities.OfType<WildTankShell>());
    }

    [Theory]
    [InlineData(150, 96, 672, Direction.RIGHT)]
    [InlineData(50, 102, -673, Direction.LEFT)]
    public void WildTankReviewLaunchAndArcUseAsymmetricWords(int playerX, int muzzleX, int speed, Direction facing)
    {
        var tank = SpawnReviewWildTank(playerX);
        StepReviewWildTank(tank, 94);
        Assert.Empty(engine.Entities.OfType<WildTankShell>());
        StepReviewWildTank(tank, 1);
        var shell = Assert.Single(engine.Entities.OfType<WildTankShell>());
        shell.NotifySpawn();
        shell.PostSpawn();
        Assert.Equal(new Vector(muzzleX, 141), shell.Origin);
        Assert.Equal(new Vector(FixedSingle.FromSubpixels(speed), -5), shell.Velocity);
        Assert.Equal(12, shell.CurrentAnimation.CurrentFrame);
        StepReviewWildTank(shell, 1);
        Assert.Equal((FixedSingle) muzzleX + FixedSingle.FromSubpixels(speed), shell.Origin.X);
        Assert.Equal(FixedSingle.FromSubpixels(-1216), shell.Velocity.Y);
        // Center the arc in the fixture so the left shot stays inside the map.
        shell.Origin = (128, shell.Origin.Y);
        StepReviewWildTank(shell, 13);
        Assert.Equal(12, shell.CurrentAnimation.CurrentFrame);
        StepReviewWildTank(shell, 1);
        Assert.Equal(13, shell.CurrentAnimation.CurrentFrame);
        StepReviewWildTank(shell, 11);
        Assert.Equal(13, shell.CurrentAnimation.CurrentFrame);
        Assert.Equal(facing, shell.Direction);
        StepReviewWildTank(shell, 1);
        Assert.Equal(12, shell.CurrentAnimation.CurrentFrame);
        Assert.NotEqual(facing, shell.Direction);
        StepReviewWildTank(shell, 13);
        Assert.Equal(12, shell.CurrentAnimation.CurrentFrame);
        StepReviewWildTank(shell, 1);
        Assert.Equal(14, shell.CurrentAnimation.CurrentFrame);
        tank.Kill();
        StepReviewWildTank(shell, 1);
        Assert.True(shell.MarkedToRemove);
    }

    [Fact]
    public void WildTankReviewPlantedShellWaitsForLastRecoilAndExpires()
    {
        PrepareEnemyExplosion();
        var tank = SpawnReviewWildTank(150);
        StepReviewWildTank(tank, 95);
        var shell = Assert.Single(engine.Entities.OfType<WildTankShell>());
        shell.NotifySpawn();
        shell.PostSpawn();
        StepReviewWildTank(shell, 60);
        Assert.Equal(Vector.NULL_VECTOR, shell.Velocity);
        Assert.Equal(23, shell.CurrentAnimation.CurrentFrame);
        StepReviewWildTank(shell, 143);
        Assert.False(shell.MarkedToRemove);
        StepReviewWildTank(tank, 257);
        Assert.Equal(1, tank.RoundsRemaining);
        StepReviewWildTank(tank, 1);
        Assert.Equal(0, tank.RoundsRemaining);
        StepReviewWildTank(shell, 142);
        Assert.False(shell.MarkedToRemove);
        StepReviewWildTank(shell, 1);
        Assert.True(shell.MarkedToRemove);
    }

    [Fact]
    public void WildTankReviewVolleyRefacesAndConsumesThreeShotsBeforeCharge()
    {
        var tank = SpawnReviewWildTank(150);
        StepReviewWildTank(tank, 95);
        Assert.Equal(FixedSingle.FromSubpixels(672), Assert.Single(engine.Entities.OfType<WildTankShell>()).LaunchVelocity.X);
        engine.Player.Origin = (60, 174);
        StepReviewWildTank(tank, 109);
        Assert.Single(engine.Entities.OfType<WildTankShell>());
        StepReviewWildTank(tank, 1);
        Assert.Contains(engine.Entities.OfType<WildTankShell>(), shot => shot.LaunchVelocity.X == FixedSingle.FromSubpixels(-593));
        StepReviewWildTank(tank, 110);
        Assert.Equal(3, engine.Entities.OfType<WildTankShell>().Count());
        Assert.Contains(engine.Entities.OfType<WildTankShell>(), shot => shot.LaunchVelocity.X == FixedSingle.FromSubpixels(-513));
        StepReviewWildTank(tank, 94);
        Assert.Equal(3, tank.CurrentAnimation.CurrentFrame);
        StepReviewWildTank(tank, 1);
        Assert.Equal(0, tank.CurrentAnimation.CurrentFrame);
        Assert.Equal((FixedSingle) (-2), tank.Velocity.X);
        Vector start = tank.Origin;
        StepReviewWildTank(tank, 1);
        Assert.Equal(start + (-2, 0), tank.Origin);
    }
}
