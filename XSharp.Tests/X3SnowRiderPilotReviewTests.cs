using XSharp.Enemies.Common;
using XSharp.Enemies.X3;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    private static void StepSnowRiderPilot(Entity actor, int updates)
    {
        for (int i = 0; i < updates; i++)
        {
            actor.PreThink();
            actor.DoFrame();
            actor.PostThink();
        }
    }

    [Theory]
    [InlineData(150, 1)]
    [InlineData(50, -1)]
    [InlineData(100, 1)]
    public void SnowRiderPilotLocksAimAtWindupAndFiresOnTheSingleFlaggedPose(int targetX, int sign)
    {
        Prepare(typeof(SnowRiderPilot));
        var target = Target();
        target.Origin = (targetX, 160);
        var pilot = (SnowRiderPilot) Spawn(typeof(SnowRiderPilot));
        Assert.False(pilot.UsesGenericController);
        Assert.Equal(9, (int) pilot.Health);
        Assert.Equal(3, (int) pilot.ContactDamage);
        Assert.Equal(10, pilot.CurrentAnimation.CurrentFrame);

        // The direct placement begins at the end of the landing script.
        StepSnowRiderPilot(pilot, 61);
        Assert.Equal(10, pilot.CurrentAnimation.CurrentFrame);
        StepSnowRiderPilot(pilot, 1);
        Assert.Equal(sign, pilot.Direction.GetHorizontalSignal());
        target.Origin = (100 - 50 * sign, 160);
        StepSnowRiderPilot(pilot, 2);
        Assert.Equal(11, pilot.CurrentAnimation.CurrentFrame);
        StepSnowRiderPilot(pilot, 4);
        Assert.Equal(12, pilot.CurrentAnimation.CurrentFrame);
        StepSnowRiderPilot(pilot, 8);
        Assert.Equal(13, pilot.CurrentAnimation.CurrentFrame);
        Assert.Empty(engine.Entities.OfType<EnemyShot>());

        StepSnowRiderPilot(pilot, 1);
        Assert.Equal(77, pilot.ControllerAge);
        var shot = Assert.Single(engine.Entities.OfType<EnemyShot>());
        Assert.Equal(new Vector(100 + 22 * sign, 96), shot.Origin);
        Assert.Equal(new Vector(3 * sign, 0), shot.LaunchVelocity);
        Assert.Equal(2, (int) shot.ContactDamage);
        Assert.Equal(13, pilot.CurrentAnimation.CurrentFrame);

        StepSnowRiderPilot(pilot, 24);
        Assert.Equal(10, pilot.CurrentAnimation.CurrentFrame);
        Assert.Equal(sign, pilot.Direction.GetHorizontalSignal());
        StepSnowRiderPilot(pilot, 2);
        Assert.Equal(-sign, pilot.Direction.GetHorizontalSignal());
        StepSnowRiderPilot(pilot, 74);
        Assert.Single(engine.Entities.OfType<EnemyShot>());
        StepSnowRiderPilot(pilot, 1);
        var next = Assert.Single(engine.Entities.OfType<EnemyShot>(), s => s != shot);
        Assert.Equal(new Vector(100 - 22 * sign, 96), next.Origin);
        Assert.Equal(new Vector(-3 * sign, 0), next.LaunchVelocity);
        Assert.Equal(new Vector(100, 100), pilot.Origin);

        shot.NotifySpawn();
        shot.PostSpawn();
        Assert.Equal(shot.Origin.X - 6, shot.Hitbox.Left);
        Assert.Equal(shot.Origin.X + 6, shot.Hitbox.Right);
        Assert.Equal(shot.Origin.Y - 4, shot.Hitbox.Top);
        Assert.Equal(shot.Origin.Y + 4, shot.Hitbox.Bottom);
        shot.KillOnOffscreen = false;
        StepSnowRiderPilot(shot, 65);
        Assert.False(shot.MarkedToRemove);
        Assert.Equal(new Vector(100 + (22 + 65 * 3) * sign, 96), shot.Origin);
        shot.PreThink();
        Assert.True(shot.MarkedToRemove);
    }

    [Fact]
    public void SnowRiderPilotEjectionAcceleratesBeforeMotionAndWaitsForTheLandingPose()
    {
        Prepare(typeof(SnowRiderPilot));
        Floor();
        SnowRiderPilot pilot = engine.Entities.Create<SnowRiderPilot>();
        pilot.Origin = (100, 100);
        pilot.Ejected = true;
        pilot.Spawn();
        pilot.CreateResources();
        pilot.NotifySpawn();
        pilot.PostSpawn();
        Assert.Equal(8, pilot.CurrentAnimation.CurrentFrame);
        Assert.Equal(FixedSingle.FromSubpixels(-0x560), pilot.Velocity.Y);
        StepSnowRiderPilot(pilot, 1);
        Assert.Equal(FixedSingle.FromSubpixels(-0x520), pilot.Velocity.Y);
        Assert.Equal((FixedSingle) 100 + pilot.Velocity.Y, pilot.Origin.Y);
        StepSnowRiderPilot(pilot, 20);
        Assert.Equal(FixedSingle.FromSubpixels(-0x20), pilot.Velocity.Y);
        StepSnowRiderPilot(pilot, 1);
        Assert.Equal(FixedSingle.FromSubpixels(0x20), pilot.Velocity.Y);
        Assert.Equal(8, pilot.CurrentAnimation.CurrentFrame);

        for (int i = 0; i < 50 && !pilot.Landed; i++)
            StepSnowRiderPilot(pilot, 1);
        Assert.True(pilot.Landed);
        Assert.Equal(Vector.NULL_VECTOR, pilot.Velocity);
        Assert.Equal(8, pilot.CurrentAnimation.CurrentFrame);
        StepSnowRiderPilot(pilot, 1);
        Assert.Equal(9, pilot.CurrentAnimation.CurrentFrame);
        StepSnowRiderPilot(pilot, 3);
        Assert.Equal(9, pilot.CurrentAnimation.CurrentFrame);
        StepSnowRiderPilot(pilot, 1);
        Assert.Equal(10, pilot.CurrentAnimation.CurrentFrame);
        StepSnowRiderPilot(pilot, 76);
        Assert.Empty(engine.Entities.OfType<EnemyShot>());
        StepSnowRiderPilot(pilot, 1);
        Assert.Single(engine.Entities.OfType<EnemyShot>());
    }
}
