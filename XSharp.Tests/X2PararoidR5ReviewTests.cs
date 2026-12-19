using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed class X2PararoidR5ReviewTests
{
    private static CollisionData Floor(Vector point) => point.Y >= 128 ? CollisionData.SOLID : CollisionData.NONE;

    [Theory]
    [InlineData(-129, Direction.LEFT)]
    [InlineData(-128, Direction.LEFT)]
    [InlineData(-1, Direction.LEFT)]
    [InlineData(0, Direction.RIGHT)]
    [InlineData(127, Direction.RIGHT)]
    [InlineData(128, Direction.RIGHT)]
    [InlineData(255, Direction.RIGHT)]
    public void JumpUsesTheSignOfTheWorldCoordinateDifference(int dx, Direction facing)
    {
        var motion = new PararoidR5Motion((256, 123), 0);
        var target = new PararoidR5Target((256 + dx, 100), Direction.LEFT, 0, false, false);
        int draws = 0;
        ushort Draw() { draws++; return 0; }

        for (int i = 0; i < 64 && motion.Mode != 8; i++)
            motion.Advance(target, Draw, Floor);
        Assert.Equal(8, motion.Mode);
        var landing = motion.Origin;
        motion.Advance(target, Draw, Floor);
        Assert.Equal(10, motion.Mode);
        Assert.Equal(0, motion.Step);
        Assert.Equal(facing, motion.Facing);
        Assert.Equal(0, draws);

        motion.Advance(target, Draw, Floor);
        Assert.Equal(2, motion.Step);
        Assert.Equal(1, draws);
        Assert.Equal(landing, motion.Origin);
        Assert.Equal(new Vector(facing == Direction.RIGHT ? 1.25 : -1.25, -3.9375), motion.Velocity);
    }

    private static readonly PararoidR5Target Detached = new((114, 100), Direction.LEFT, 0, false, false);

    private static PararoidR5Motion BeginFirstHop()
    {
        var motion = new PararoidR5Motion((100, 100), 0);
        motion.Advance(Detached with { Eligible = true, Overlap = true }, () => 0, Floor);
        Assert.True(motion.Attached);
        motion.Advance(Detached, () => 0, Floor);
        Assert.Equal(16, motion.Mode);
        for (int i = 0; i < 32 && motion.Substep != 6; i++)
            motion.Advance(Detached, () => 0, Floor);
        Assert.Equal(6, motion.Substep);
        Assert.Equal(new Vector(117, 86.1875), motion.Origin);
        Assert.True(motion.ExpandedCollider);
        return motion;
    }

    [Fact]
    public void SecondDetachedHopReopensTheTerrainColliderOnTheAnimationFlag()
    {
        var motion = BeginFirstHop();
        for (int i = 0; i < 128 && motion.Step != 6; i++)
            motion.Advance(Detached, () => 0, Floor);
        Assert.Equal(6, motion.Step);
        for (int i = 0; i < 64 && motion.Step == 6; i++)
            motion.Advance(Detached, () => 0, Floor);
        Assert.Equal(2, motion.Step);
        Assert.Equal(0, motion.Substep);
        Assert.False(motion.ExpandedCollider);
        var landing = motion.Origin;
        for (int i = 0; i < 32 && (motion.Animation.Flags & 64) == 0; i++)
            motion.Advance(Detached, () => 0, Floor);
        Assert.Equal(2, motion.Substep);
        Assert.NotEqual(0, motion.Animation.Flags & 64);
        Assert.False(motion.ExpandedCollider);

        motion.Advance(Detached, () => 0, Floor);
        Assert.Equal(4, motion.Substep);
        Assert.True(motion.ExpandedCollider);
        Assert.Equal(landing, motion.Origin);
        motion.Advance(Detached, () => 0, Floor);
        Assert.Equal(6, motion.Substep);
        Assert.True(motion.ExpandedCollider);
        Assert.Equal(landing, motion.Origin);
    }

    [Fact]
    public void WallAtTheApexTakesPriorityOverTheDetachedDescent()
    {
        var motion = BeginFirstHop();
        static CollisionData Wall(Vector p) => p.X >= 144 && p.Y >= 48 && p.Y < 64
            ? CollisionData.SOLID : CollisionData.NONE;

        for (int i = 0; i < 16; i++)
            motion.Advance(Detached, () => 0, Wall);
        Assert.Equal(16, motion.Mode);
        Assert.Equal(2, motion.Step);
        Assert.Equal(0, motion.Contact);
        Assert.Equal(new Vector(137, 62.6875), motion.Origin);
        Assert.Equal(new Vector(1.25, -0.0625), motion.Velocity);

        motion.Advance(Detached, () => 0, Wall);
        Assert.Equal(2, motion.Contact);
        Assert.Equal(2, motion.Mode);
        Assert.Equal(0, motion.Step);
        Assert.Equal(6, motion.Substep);
        Assert.Equal(new Vector(137.25, 62.8125), motion.Origin);
        Assert.Equal(new Vector(1.25, 0), motion.Velocity);

        motion.Advance(Detached, () => 0, Wall);
        Assert.Equal(0, motion.Substep);
        Assert.Equal(new Vector(0, 0.1875), motion.Velocity);
    }
}
