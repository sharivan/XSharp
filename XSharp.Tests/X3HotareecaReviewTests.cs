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
    private Hotareeca SpawnHotareeca()
    {
        Prepare(typeof(Hotareeca));
        var type = typeof(HotareecaProjectile);
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] = new(type) { Called = true };
        return (Hotareeca) Spawn(typeof(Hotareeca));
    }

    private static void RunHotareeca(Sprite sprite, int ticks)
    {
        for (int i = 0; i < ticks; i++)
        {
            sprite.PreThink();
            sprite.DoFrame();
            sprite.PostThink();
        }
    }

    [Fact]
    public void HotareecaStartsSwimmingOnlyAfterTheSignedCountdown()
    {
        var body = SpawnHotareeca();
        RunHotareeca(body, 30);
        Assert.Equal(new Vector(100, 100), body.Origin);
        Assert.Equal(Vector.NULL_VECTOR, body.Velocity);
        RunHotareeca(body, 1);
        Assert.Equal(new Vector(100, 100), body.Origin);
        Assert.Equal(new Vector(-0.75, -0.75), body.Velocity);
        RunHotareeca(body, 1);
        Assert.Equal(new Vector(99.25, 99.25), body.Origin);
        Assert.Equal(new Vector(-0.75, -0.6875), body.Velocity);
        Assert.Equal(0, body.CurrentAnimation.CurrentFrame);
        RunHotareeca(body, 3);
        Assert.Equal(23, body.CurrentAnimation.CurrentFrame);
        Assert.Empty(engine.Entities.OfType<HotareecaProjectile>());
    }

    [Fact]
    public void HotareecaWaitsForAllThreeHomingShotsBeforeSwitchingToBallisticFire()
    {
        Target();
        var body = SpawnHotareeca();
        body.KillOnOffscreen = false;
        RunHotareeca(body, 90);
        Assert.Empty(engine.Entities.OfType<HotareecaProjectile>());
        for (int i = 0; i < 3; i++)
        {
            RunHotareeca(body, 1);
            var shot = Assert.Single(engine.Entities.OfType<HotareecaProjectile>(), s => s.Spawning);
            shot.CreateResources();
            shot.NotifySpawn();
            shot.PostSpawn();
            Assert.True(shot.Homing);
            Assert.Equal(body.Origin + (0, -56), shot.Origin);
            Assert.Equal(new Vector(0, -2), shot.Velocity);
            Assert.Equal(22, shot.CurrentAnimation.CurrentFrame);
            RunHotareeca(body, 29);
            Assert.Equal(i + 1, engine.Entities.OfType<HotareecaProjectile>().Count());
        }
        var active = engine.Entities.OfType<HotareecaProjectile>().ToArray();
        active[0].Kill();
        active[1].Kill();
        RunHotareeca(body, 61);
        Assert.DoesNotContain(engine.Entities.OfType<HotareecaProjectile>(), s => !s.Homing);
        active[2].Kill();
        RunHotareeca(body, 59);
        Assert.DoesNotContain(engine.Entities.OfType<HotareecaProjectile>(), s => !s.Homing);
        foreach (double speed in new[] { 2.0, 1.5, 1.0, -1.0, -1.5, -2.0 })
        {
            RunHotareeca(body, 1);
            var shot = Assert.Single(engine.Entities.OfType<HotareecaProjectile>(), s => s.Spawning);
            shot.CreateResources();
            shot.NotifySpawn();
            shot.PostSpawn();
            Assert.False(shot.Homing);
            Assert.Equal(new Vector(speed, -2), shot.Velocity);
            Assert.Equal(24, shot.CurrentAnimation.CurrentFrame);
            RunHotareeca(body, 29);
        }
        RunHotareeca(body, 31);
        Assert.Equal(6, engine.Entities.OfType<HotareecaProjectile>().Count(s => !s.Homing));
    }

    [Fact]
    public void HotareecaSteersAfterMovingEveryOtherUpdateAndExpiresWithItsOwner()
    {
        var player = Target();
        var body = SpawnHotareeca();
        RunHotareeca(body, 91);
        var shot = Assert.Single(engine.Entities.OfType<HotareecaProjectile>());
        shot.CreateResources();
        shot.NotifySpawn();
        shot.PostSpawn();
        Vector start = shot.Origin;
        player.Origin = start + (96, 0);
        RunHotareeca(shot, 1);
        Assert.Equal(start + (0, -2), shot.Origin);
        Assert.Equal(new Vector(0, -2), shot.Velocity);
        RunHotareeca(shot, 1);
        Assert.Equal(start + (0, -4), shot.Origin);
        Assert.Equal(new Vector(FixedSingle.FromSubpixels(124), FixedSingle.FromSubpixels(-496)), shot.Velocity);
        RunHotareeca(shot, 2);
        Assert.Equal(new Vector(FixedSingle.FromSubpixels(228), FixedSingle.FromSubpixels(-457)), shot.Velocity);
        Assert.Equal(20, shot.CurrentAnimation.CurrentFrame);
        body.Kill();
        RunHotareeca(shot, 1);
        Assert.True(shot.MarkedToRemove);
    }

    [Fact]
    public void HotareecaLocksOntoAnAlignedTargetThenDoublesSpeed()
    {
        var player = Target();
        var body = SpawnHotareeca();
        RunHotareeca(body, 91);
        var shot = Assert.Single(engine.Entities.OfType<HotareecaProjectile>());
        shot.CreateResources();
        shot.NotifySpawn();
        shot.PostSpawn();
        Vector start = shot.Origin;
        player.Origin = start + (0, -32);
        RunHotareeca(shot, 2);
        Assert.Equal(start + (0, -4), shot.Origin);
        Assert.Equal(new Vector(0, -4), shot.Velocity);
        player.Origin = start + (64, 0);
        RunHotareeca(shot, 2);
        Assert.Equal(start + (0, -12), shot.Origin);
        Assert.Equal(new Vector(0, -4), shot.Velocity);
    }

    [Fact]
    public void HotareecaBallisticDragStartsAfterTheGravityStepCrossesTheTerminalThreshold()
    {
        var body = SpawnHotareeca();
        HotareecaProjectile shot = engine.Entities.Create<HotareecaProjectile>();
        shot.Owner = engine.Entities.GetReferenceTo(body);
        shot.Homing = false;
        shot.Origin = body.Origin + (0, -56);
        shot.LaunchVelocity = new Vector(2, -2);
        shot.Spawn();
        shot.CreateResources();
        shot.NotifySpawn();
        shot.PostSpawn();
        shot.KillOnOffscreen = false;
        RunHotareeca(shot, 13);
        Assert.Equal(new Vector(2, 1.25), shot.Velocity);
        RunHotareeca(shot, 1);
        Assert.Equal(new Vector(1.9375, 1.5), shot.Velocity);
        RunHotareeca(shot, 1);
        Assert.Equal(new Vector(1.875, 1.5), shot.Velocity);
    }
}
