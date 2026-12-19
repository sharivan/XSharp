using XSharp.Enemies.Common;
using XSharp.Enemies.X1;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed class X1SlideCannonBaseReviewTests
{
    [Theory]
    [InlineData(false, -1)]
    [InlineData(true, 1)]
    public void PlatformReversesOnlyAfterEachDwellAndNeverRequestsALaser(bool right, int sign)
    {
        var control = new X1SlideCannonControl();
        control.Initialize((180, 96), right, platform: true);
        int tick = 0;

        void Check(int update, X1SlideCannonPhase phase, int timer, int distance, int velocity, int frame = 0)
        {
            while (tick < update)
            {
                Assert.False(control.Advance());
                tick++;
            }
            Assert.Equal(phase, control.Phase);
            Assert.Equal(timer, control.Timer);
            Assert.Equal(new Vector(180 + sign * distance, 96), control.Origin);
            Assert.Equal(new Vector(sign * velocity, 0), control.Velocity);
            Assert.Equal(right, control.FacesRight);
            Assert.Equal(frame, control.Frame);
        }

        Check(0, X1SlideCannonPhase.Waiting, 90, 0, 1);
        Check(89, X1SlideCannonPhase.Waiting, 1, 0, 1);
        Check(90, X1SlideCannonPhase.Sliding, 69, 0, 1);
        Check(91, X1SlideCannonPhase.Sliding, 68, 1, 1);
        Check(158, X1SlideCannonPhase.Sliding, 1, 68, 1);
        Check(159, X1SlideCannonPhase.Flashing, 3, 68, 1, 7);
        Check(160, X1SlideCannonPhase.Flashing, 2, 68, 1);
        Check(161, X1SlideCannonPhase.Flashing, 1, 68, 1, 7);
        Check(162, X1SlideCannonPhase.Waiting, 82, 68, 1);
        Check(243, X1SlideCannonPhase.Waiting, 1, 68, 1);
        Check(244, X1SlideCannonPhase.Sliding, 69, 68, -1);
        Check(245, X1SlideCannonPhase.Sliding, 68, 67, -1);
        Check(312, X1SlideCannonPhase.Sliding, 1, 0, -1);
        Check(313, X1SlideCannonPhase.Flashing, 3, 0, -1, 7);
        Check(316, X1SlideCannonPhase.Waiting, 30, 0, -1);
        Check(345, X1SlideCannonPhase.Waiting, 1, 0, -1);
        Check(346, X1SlideCannonPhase.Sliding, 69, 0, 1);
        Check(347, X1SlideCannonPhase.Sliding, 68, 1, 1);
    }
}

public partial class CommonEnemyIntegrationTests
{
    [Fact]
    public void SlideCannonBaseUsesItsOwnSolidBoxAndAppliesOnlyActualDisplacement()
    {
        Prepare(typeof(SlideCannonBase));
        var platform = (SlideCannonBase) Spawn(typeof(SlideCannonBase));
        platform.KillOnOffscreen = false;
        var start = platform.Origin;
        Assert.False(platform.UsesGenericController);
        Assert.Equal(CollisionData.SOLID, platform.CollisionData);
        Assert.Equal(66, platform.Hitbox.Width.Floor());
        Assert.Equal(18, platform.Hitbox.Height.Floor());
        Assert.Equal(0, platform.ContactDamage.Floor());
        Assert.Equal(6, platform.Health.Floor());
        Assert.True(platform.IgnoreShots);

        var clock = typeof(BaseEngine).GetProperty(nameof(BaseEngine.FrameCounter))!;
        for (int update = 0; update <= 245; update++)
        {
            if (update != 0)
                clock.SetValue(engine, engine.FrameCounter + 1);
            platform.PreThink();
            platform.DoFrame();
            platform.PostThink();
            int offset = update switch
            {
                <= 90 => 0,
                <= 158 => update - 90,
                <= 244 => 68,
                _ => 67
            };
            Assert.Equal(start - new Vector(offset, 0), platform.Origin);
            Assert.Equal(new Vector(update < 244 ? -1 : 1, 0), platform.Velocity);
            Assert.Equal("Original", platform.CurrentAnimationName);
            Assert.Equal(update is 159 or 161 ? 7 : 0, platform.CurrentAnimation.CurrentFrame);
        }

        Assert.Empty(engine.Entities.OfType<EnemyShot>());
    }
}
