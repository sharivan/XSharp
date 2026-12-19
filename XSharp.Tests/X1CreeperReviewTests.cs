using XSharp.Enemies.X1;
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
    [InlineData(0, -512, false)]
    [InlineData(0, 512, true)]
    [InlineData(1, -256, true)]
    [InlineData(1, 256, false)]
    [InlineData(2, -128, false)]
    [InlineData(2, 128, true)]
    public void CreeperReleasePreservesLaunchSpeedAndStartsTheAirLoopOnce(int subtype, int speed, bool releaseBeforeSpawn)
    {
        Prepare(typeof(Creeper));
        Floor();
        Target();
        Vector held = new(100, 100);
        Vector released = held + (speed > 0 ? 18 : -18, 0);
        Creeper child = engine.Entities.Create<Creeper>();
        child.Origin = held;
        child.Subtype = (ushort) subtype;
        child.NativeSpawnFacingRight = speed > 0;
        child.HeldByParent = true;
        child.Spawn();
        child.CreateResources();
        if (releaseBeforeSpawn)
            child.ReleaseFromParent(released);
        child.NotifySpawn();
        child.PostSpawn();

        void Step()
        {
            child.PreThink();
            child.DoFrame();
            child.PostThink();
        }

        if (!releaseBeforeSpawn)
        {
            // Mode 2 returns immediately, even across a full six-tick air loop.
            for (int tick = 0; tick < 7; tick++)
            {
                Step();
                Assert.True(child.HeldByParent);
                Assert.Equal(held, child.Origin);
                Assert.Equal(2, child.NativeState.Mode);
                Assert.Equal(speed, child.NativeState.VelocityX);
                Assert.Equal(0, child.NativeState.VelocityY);
                Assert.Equal(8, child.NativeState.Frame);
                Assert.Equal(2, child.NativeState.AnimationRemaining);
            }
            child.ReleaseFromParent(released);
        }

        Assert.False(child.HeldByParent);
        Assert.Equal(released, child.Origin);
        Assert.Equal(4, child.NativeState.Mode);
        Assert.Equal(8, child.NativeState.Frame);
        Assert.Equal(2, child.NativeState.AnimationRemaining);

        Vector position = released;
        for (int tick = 1; tick <= 7; tick++)
        {
            Step();
            Vector velocity = new(FixedSingle.FromSubpixels(speed), FixedSingle.FromSubpixels(64 * tick));
            position += velocity;
            Assert.Equal(4, child.NativeState.Mode);
            Assert.Equal(speed, child.NativeState.VelocityX);
            Assert.Equal(-64 * tick, child.NativeState.VelocityY);
            Assert.Equal(speed > 0 ? Direction.RIGHT : Direction.LEFT, child.Direction);
            Assert.Equal(velocity, child.Velocity);
            Assert.Equal(position, child.Origin);
            Assert.Equal(8 + tick / 2 % 3, child.NativeState.Frame);
            Assert.Equal(2 - tick % 2, child.NativeState.AnimationRemaining);
        }
    }
}
