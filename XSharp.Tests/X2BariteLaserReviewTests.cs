using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(0, Direction.LEFT, -28, 0, -512, 0, 16)]
    [InlineData(1, Direction.LEFT, -21, -18, -361, -361, 27)]
    [InlineData(2, Direction.LEFT, -21, 18, -361, 361, 28)]
    [InlineData(0, Direction.RIGHT, 28, 0, 512, 0, 16)]
    [InlineData(1, Direction.RIGHT, 21, -18, 361, -361, 27)]
    [InlineData(2, Direction.RIGHT, 21, 18, 361, 361, 28)]
    public void BariteLaserStoresVelocityAtActivationBeforeMovingAndExpiresBeforeStepSixty(
        byte kind, Direction facing, int offsetX, int offsetY, int speedX, int speedY, int flightFrame)
    {
        Prepare(typeof(BariteLaser));
        var type = typeof(BariteLaserBeam);
        Get<Dictionary<string, PrecacheAction>>("precacheActions")[type.AssemblyQualifiedName!] =
            new PrecacheAction(type) { Called = true };
        Vector start = new(facing == Direction.LEFT ? 180 : 64, 112);
        BariteLaserBeam beam = engine.Entities.Create<BariteLaserBeam>();
        beam.Origin = start;
        beam.Kind = kind;
        beam.Facing = facing;
        beam.Spawn();
        beam.NotifySpawn();
        beam.PostSpawn();
        beam.KillOnOffscreen = false;

        void Tick()
        {
            beam.PreThink();
            beam.DoFrame();
            beam.PostThink();
        }

        Assert.Equal(13, beam.CurrentAnimation.CurrentFrame);
        Assert.Equal((FixedSingle) 0, beam.ContactDamage);
        int lastGrowthFrame = -1;
        for (int frame = 0; frame < 32 && beam.ContactDamage == 0; frame++)
        {
            Assert.Equal(start, beam.Origin);
            Assert.Equal(Vector.NULL_VECTOR, beam.Velocity);
            lastGrowthFrame = beam.CurrentAnimation.CurrentFrame;
            Tick();
        }

        // $02:DEB3 runs both launch helpers and changes the selector without a movement tick.
        Assert.Equal(15, lastGrowthFrame);
        Assert.Equal((FixedSingle) 2, beam.ContactDamage);
        Assert.False(beam.Invincible);
        Assert.Equal(flightFrame, beam.CurrentAnimation.CurrentFrame);
        Vector position = start + new Vector(offsetX, offsetY);
        Vector velocity = new(FixedSingle.FromSubpixels(speedX), FixedSingle.FromSubpixels(speedY));
        Assert.Equal(position, beam.Origin);
        Assert.Equal(velocity, beam.Velocity);

        for (int remaining = 59; remaining > 0; remaining--)
        {
            Tick();
            position += velocity;
            Assert.False(beam.MarkedToRemove);
            Assert.Equal(position, beam.Origin);
            Assert.Equal(velocity, beam.Velocity);
            Assert.Equal(flightFrame, beam.CurrentAnimation.CurrentFrame);
            Assert.Equal(remaining >= 20 || remaining % 2 == 1, beam.Visible);
        }
        Tick();
        Assert.True(beam.MarkedToRemove);
        Assert.Equal(position, beam.Origin);
    }
}
