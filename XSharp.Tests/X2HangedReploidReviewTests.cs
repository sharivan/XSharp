using XSharp.Enemies.X2;
using XSharp.Engine.Collision;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed class X2HangedReploidReviewTests
{
    [Theory]
    [InlineData(false, 111, 128, 192)]
    [InlineData(true, 107, 192, 128)]
    public void HeadlessBodyExplodesOneUpdateBeforeFragmentAllocation(
        bool hitByWeapon, int expectedY, int fraction, int velocity)
    {
        static CollisionData Terrain(Vector point) => point.Y >= 128 ? CollisionData.SOLID : CollisionData.NONE;

        var motion = new HangedReploidMotion((100, 107));
        motion.Advance(0, Terrain);
        motion.QueueHit(HangedReploidHitZone.Head);
        motion.Advance(0, Terrain);
        Assert.Equal(6, motion.State);
        Assert.Equal(0, motion.Step);
        Assert.Equal(HangedReploidEvents.None, motion.Events);

        motion.Advance(0, Terrain);
        Assert.Equal(HangedReploidEvents.Explosion, motion.Events);
        Assert.Equal(2, motion.Step);
        Assert.Equal(1, motion.Health);
        Assert.Equal(Vector.NULL_VECTOR, motion.Velocity);
        var start = motion.Origin;
        motion.Advance(0, Terrain);
        motion.Advance(0, Terrain);
        Assert.Equal(HangedReploidEvents.None, motion.Events);
        Assert.Equal(start + new Vector(0, FixedSingle.FromSubpixels(192)), motion.Origin);

        // The weapon check precedes movement even on the would-be landing update.
        if (hitByWeapon)
            motion.QueueHit(HangedReploidHitZone.Body);
        Assert.Equal(0, motion.Advance(0, Terrain));
        Assert.Equal(HangedReploidEvents.Explosion, motion.Events);
        Assert.Equal(2, motion.State);
        Assert.Equal(2, motion.Step);
        Assert.True(motion.BodyOnly);
        Assert.Equal(HangedReploidHitZone.None,
            HangedReploid.SelectHitZone(motion.Origin + HangedReploid.BodyBox, motion.Origin, motion.State, motion.Step));
        var end = new Vector(start.X, FixedSingle.FromSubpixels(expectedY * 256 + fraction));
        Assert.Equal(end, motion.Origin);
        Assert.Equal(end, motion.ExplosionOrigin);
        Assert.Equal(FixedSingle.FromSubpixels(velocity), motion.Velocity.Y);

        // Selector 19 starts with eight ticks at $2F:AE58. Four active updates elapsed.
        Assert.Equal(0xAE58, motion.Animation.ScriptAddress);
        Assert.Equal(4, motion.Animation.Remaining);
        Assert.Equal(28, motion.Animation.Frame);
        var animation = (motion.Animation.ScriptAddress, motion.Animation.Remaining, motion.Animation.Frame);
        Assert.Equal(0, motion.Advance(0, _ => throw new InvalidOperationException("Cleanup must skip terrain.")));
        Assert.Equal(HangedReploidEvents.Fragments | HangedReploidEvents.Destroy, motion.Events);
        Assert.Equal(end, motion.Origin);
        Assert.Equal(FixedSingle.FromSubpixels(velocity), motion.Velocity.Y);
        Assert.Equal(animation, (motion.Animation.ScriptAddress, motion.Animation.Remaining, motion.Animation.Frame));
    }
}
