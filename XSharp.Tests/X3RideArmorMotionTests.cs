using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Games;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public class X3RideArmorMotionTests
{
    [Theory]
    [InlineData(RideArmorModels.Chimera)]
    [InlineData(RideArmorModels.Kangaroo)]
    [InlineData(RideArmorModels.Hawk)]
    public void WaterDamageUsesTheInitialHitThenTheLowSixBitsOfTheRemainingCounter(RideArmorModels model)
    {
        var motion = new X3RideArmorMotion();
        Assert.False(motion.UpdateWater(model, false, false));
        Assert.False(motion.Flooded);
        int hp = 32;
        for (int wetTick = 0; wetTick <= 300; wetTick++)
        {
            if (wetTick == 63)
            {
                for (int dry = 0; dry < 120; dry++)
                    Assert.False(motion.UpdateWater(model, false, false));
                Assert.False(motion.Submerged);
                Assert.True(motion.Flooded);
            }
            bool damage = motion.UpdateWater(model, true, hp == 0);
            Assert.Equal(wetTick is 0 or 63 or 127 or 191, damage);
            if (damage) hp -= 8;
            Assert.True(motion.Submerged && motion.Flooded);
        }
        Assert.Equal(0, hp);
        motion.Reset();
        Assert.False(motion.Flooded);
        Assert.True(motion.UpdateWater(model, true, false));
    }

    [Fact]
    public void HawkCanPulseThrustForFortyHeldUpdatesAndReplenishesOnTheNextFall()
    {
        var motion = new X3RideArmorMotion();
        motion.BeginFall();
        Assert.False(X3RideArmorMotion.CutAscent(RideArmorModels.Hawk, true));
        Assert.True(X3RideArmorMotion.CutAscent(RideArmorModels.Hawk, false));
        foreach (var model in new[] { RideArmorModels.Chimera, RideArmorModels.Kangaroo, RideArmorModels.Frog })
        {
            Assert.False(X3RideArmorMotion.CutAscent(model, false));
            Assert.Equal((FixedSingle)2, motion.FallImpulse(model, true, 2));
        }
        for (int i = 0; i < 40; i++)
        {
            Assert.Equal((FixedSingle)2, motion.FallImpulse(RideArmorModels.Hawk, false, 2));
            Assert.Equal((FixedSingle)(-1), motion.FallImpulse(RideArmorModels.Hawk, true, 2));
        }
        Assert.Equal((FixedSingle)2, motion.FallImpulse(RideArmorModels.Hawk, true, 2));
        motion.BeginFall();
        Assert.Equal((FixedSingle)(-1), motion.FallImpulse(RideArmorModels.Hawk, true, 2));
        motion.UpdateWater(RideArmorModels.Hawk, true, false);
        Assert.Equal((FixedSingle)2, motion.FallImpulse(RideArmorModels.Hawk, true, 2));
    }

    [Theory]
    [InlineData(-1, true, 0x178, -0x340)]
    [InlineData(1, true, 0x178, -0x340)]
    [InlineData(-1, false, 0x130, -0x553)]
    [InlineData(1, false, 0x130, -0x553)]
    public void FrogSteersOnlyWhileWet(int direction, bool hop, int x, int y)
    {
        var motion = new X3RideArmorMotion();
        var speed = motion.Leap(direction, hop);
        Assert.Equal(FixedSingle.FromSubpixels(direction * x), speed.X);
        Assert.Equal(FixedSingle.FromSubpixels(y), speed.Y);
        Assert.Equal(speed.X, motion.Steer(speed.X, -direction));
        for (int tick = 0; tick < 320; tick++)
            Assert.False(motion.UpdateWater(RideArmorModels.Frog, true, false));
        Assert.False(motion.Flooded);
        Assert.Equal(-speed.X, motion.Steer(speed.X, -direction));
        Assert.Equal((FixedSingle)0, motion.Steer(speed.X, 0));
    }

    [Fact]
    public void FrogRenewsOnTheLastDescentEdgeAtMostFiveTimes()
    {
        var motion = new X3RideArmorMotion();
        motion.UpdateWater(RideArmorModels.Frog, true, false);
        var impulse = motion.StartSwim(-1);
        for (int i = 0; i < 5; i++)
        {
            var speed = impulse;
            for (int rising = 0; rising < 30; rising++)
                Assert.True(motion.Swim(-1, true, ref speed));
            speed = Vector.NULL_VECTOR;
            Assert.True(motion.Swim(-1, true, ref speed));
            Assert.Equal(Vector.NULL_VECTOR, speed);
            speed = (0, FixedSingle.FromSubpixels(1));
            for (int tick = 0; tick < 15; tick++)
                Assert.True(motion.Swim(-1, false, ref speed));
            Assert.True(motion.Swim(-1, true, ref speed));
            Assert.Equal(impulse, speed);
        }
        var descent = new Vector(0, FixedSingle.FromSubpixels(1));
        Assert.False(motion.Swim(-1, true, ref descent));
        motion.StartSwim(1);
        for (int i = 0; i < 16; i++)
            Assert.True(motion.Swim(1, false, ref descent));
        Assert.True(motion.Swim(1, true, ref descent));
        Assert.Equal(new Vector(0, FixedSingle.FromSubpixels(1)), descent);
        Assert.False(motion.Swim(1, true, ref descent));
        motion.StartSwim(1);
        motion.UpdateWater(RideArmorModels.Frog, false, false);
        var apex = Vector.NULL_VECTOR;
        Assert.True(motion.Swim(1, true, ref apex));
        Assert.Equal(Vector.NULL_VECTOR, apex);
        Assert.False(motion.Swim(1, true, ref descent));
    }
}
