using XSharp.Enemies.Common;
using XSharp.Enemies.X3;
using XSharp.Engine;
using XSharp.Engine.Entities;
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
