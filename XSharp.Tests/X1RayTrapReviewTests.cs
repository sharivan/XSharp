using XSharp.Enemies.Common;
using XSharp.Enemies.X1;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Fact]
    public void RayTrapBodyKeepsItsCenteredCombatShapeWhileCharging()
    {
        Prepare(typeof(RayTrap));
        var trap = (RayTrap) Spawn(typeof(RayTrap));
        Assert.Equal(20, trap.Hitbox.Width.Floor());
        Assert.Equal(20, trap.Hitbox.Height.Floor());
        Assert.Equal(trap.Origin, trap.Hitbox.Center);

        trap.Trigger();
        UpdateRayTrapActor(trap, 3);
        Assert.Equal(4, trap.CurrentAnimation.CurrentFrame);
        Assert.Equal(20, trap.Hitbox.Width.Floor());
        Assert.Equal(trap.Origin, trap.Hitbox.Center);
    }

    [Theory]
    [InlineData(-1, 48)]
    [InlineData(1, 128)]
    public void RayTrapLaserLeadsInBothDirectionsAndRetainsVelocityDuringImpact(int sign, int tileX)
    {
        Prepare(typeof(RayTrap));
        Floor(); // Registers the scene factory used by the impact tile.
        var shotType = typeof(RayTrap).Assembly.GetType("XSharp.Enemies.X1.RayTrapLaser")!;
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[shotType.AssemblyQualifiedName!] =
            new PrecacheAction(shotType) { Called = true };
        var trap = (RayTrap) Spawn(typeof(RayTrap));
        var player = Target();
        player.Origin = trap.Origin + (-sign * 80, 0);

        trap.Trigger();
        UpdateRayTrapActor(trap, 28);
        player.Origin = trap.Origin + (sign * 80, 0);
        UpdateRayTrapActor(trap, 1); // The timer just reached four. Aim is now locked.
        player.Origin = trap.Origin + (-sign * 80, 0);
        UpdateRayTrapActor(trap, 4);
        Assert.Single(engine.Entities.OfType<ContentEnemy>());
        UpdateRayTrapActor(trap, 1);
        var shot = Assert.Single(engine.Entities.OfType<ContentEnemy>(), actor => actor != trap);
        shot.NotifySpawn();
        shot.PostSpawn();

        Vector launch = new(sign * 16, 0);
        Assert.Equal(launch, shot.LaunchVelocity);
        Assert.Equal(shot.Origin + (sign * 24, -5), shot.Hitbox.Center);
        Assert.Equal(10, shot.Hitbox.Width.Floor());
        Assert.Equal(10, shot.Hitbox.Height.Floor());

        // At (100, 100) the probe is one block short. After one step it reaches the wall.
        engine.World.ForegroundLayout.AddMap((tileX, 80), CollisionData.SOLID);
        UpdateRayTrapActor(shot, 1);
        Assert.Equal(trap.Origin + launch, shot.Origin);
        Assert.Equal(9, shot.CurrentAnimation.CurrentFrame);
        Assert.Equal(2, (int) shot.ContactDamage);
        Vector impact = shot.Origin + (sign * 25, -5);
        UpdateRayTrapActor(shot, 1);
        Assert.Equal(impact, shot.Origin);
        Assert.Equal(launch, shot.Velocity);
        Assert.Equal(0, (int) shot.ContactDamage);
        Assert.Equal(14, shot.CurrentAnimation.CurrentFrame);

        UpdateRayTrapActor(shot, 23);
        Assert.Equal(18, shot.CurrentAnimation.CurrentFrame);
        UpdateRayTrapActor(shot, 1);
        Assert.Equal(2, shot.CurrentAnimation.CurrentFrame);
        Assert.Equal(impact, shot.Origin);
        Assert.Equal(launch, shot.Velocity);
        Assert.False(shot.MarkedToRemove);
        UpdateRayTrapActor(shot, 1);
        Assert.True(shot.MarkedToRemove);
    }

    private static void UpdateRayTrapActor(ContentEnemy actor, int ticks)
    {
        for (int i = 0; i < ticks; i++)
        {
            actor.PreThink();
            actor.DoFrame();
            actor.PostThink();
        }
    }
}
