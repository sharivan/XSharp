using XSharp.Enemies.Common;
using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed class X2CrashRoaderReviewTests
{
    [Fact]
    public void BodyUsesItsOwnControllerAndHasNoDamagingShot()
    {
        var enemy = new CrashRoader();
        Assert.False(enemy.UsesGenericController);
        Assert.True(enemy.CanBeCrystallized);
        Assert.Equal(4, enemy.Definition.Profile.Health);
        Assert.Equal(2, enemy.Definition.Profile.Damage);
        Assert.Equal(EnemyAttack.None, enemy.Definition.Profile.Attack);
        Assert.True(enemy.Definition.HasNativeAnimation);
        Assert.Empty(enemy.Definition.Art.Shot);
        Assert.Equal("x2/65-roader", enemy.Definition.Art.SourcePacket);
    }

    [Theory]
    [InlineData(Direction.LEFT, -1)]
    [InlineData(Direction.RIGHT, 1)]
    public void DriveMovesBeforeClampingTheStoredVelocity(Direction direction, int sign)
    {
        var motion = new CrashRoaderMotion((160, 96), direction);
        motion.Advance(Floor);
        Assert.Equal(new Vector(160, 96), motion.Origin);
        Assert.Equal(Vector.NULL_VECTOR, motion.Velocity);
        Assert.Equal(5, motion.Animation.Remaining);
        for (int step = 1; step <= 41; step++)
        {
            motion.Advance(Floor);
            Assert.Equal(FixedSingle.FromSubpixels(160 * 256 + sign * 8 * step * (step + 1)), motion.Origin.X);
            Assert.Equal(FixedSingle.FromSubpixels(96 * 256 + (step & 3) * 64), motion.Origin.Y);
            Assert.Equal(new Vector(FixedSingle.FromSubpixels(sign * System.Math.Min(step * 16, 640)), 0), motion.Velocity);
            Assert.Equal(step / 5 % 2, motion.Animation.Frame);
        }
        motion.Advance(Floor);
        Assert.Equal(FixedSingle.FromSubpixels(160 * 256 + sign * (8 * 41 * 42 + 656)), motion.Origin.X);
    }

    [Fact]
    public void WallJumpReversesOnlyAfterApexAndWaitsForBothEndMarkers()
    {
        static CollisionData Room(Vector point) => point.X < 80 ? CollisionData.SOLID : Floor(point);
        var motion = new CrashRoaderMotion((94, 96), Direction.LEFT);
        motion.Advance(Room);
        motion.Advance(Room);
        Assert.Equal(CrashRoaderPhase.Jump, motion.Phase);
        Assert.Equal(new Vector(FixedSingle.FromSubpixels(94 * 256 + 240), FixedSingle.FromSubpixels(96 * 256 + 64)), motion.Origin);
        Assert.Equal(new Vector(0, -4), motion.Velocity);
        Assert.Equal(7, motion.Animation.Remaining);

        for (int step = 1; step <= 30; step++)
        {
            motion.Advance(Room);
            Assert.Equal(CrashRoaderPhase.Jump, motion.Phase);
            Assert.Equal(step <= 16 ? Direction.LEFT : Direction.RIGHT, motion.Facing);
            Assert.Equal(FixedSingle.FromSubpixels(96 * 256 + 64 + step * (step - 31) * 32), motion.Origin.Y);
            Assert.Equal(FixedSingle.FromSubpixels(64 * step - 1024), motion.Velocity.Y);
            Assert.Equal(step < 7 ? 0 : 2, motion.Animation.Frame);
        }
        motion.Advance(Room);
        Assert.Equal(CrashRoaderPhase.Landing, motion.Phase);
        Assert.Equal(Vector.NULL_VECTOR, motion.Velocity);
        Assert.Equal(3, motion.Animation.Frame);
        Assert.Equal(15, motion.Animation.Remaining);

        var landed = motion.Origin;
        for (int step = 1; step <= 42; step++)
        {
            motion.Advance(Room);
            Assert.Equal(landed, motion.Origin);
            Assert.Equal(step < 16 ? CrashRoaderPhase.Landing : step < 42 ? CrashRoaderPhase.Restart : CrashRoaderPhase.Drive, motion.Phase);
            Assert.Equal(step is 15 or 41, motion.Animation.EndMarker);
            Assert.Equal(step switch { < 15 => 3, >= 31 and < 36 or 41 => 4, _ => 0 }, motion.Animation.Frame);
        }
        motion.Advance(Room);
        Assert.Equal(new Vector(FixedSingle.FromSubpixels(16), 0), motion.Velocity);
        Assert.Equal((FixedSingle) 95, motion.Origin.X);
    }

    [Fact]
    public void CeilingCancelsAscentAndReversalWaitsForTheFollowingUpdate()
    {
        static CollisionData Room(Vector point) => point.X < 80 || point.Y < 80 ? CollisionData.SOLID : Floor(point);
        var motion = new CrashRoaderMotion((94, 96), Direction.LEFT);
        for (int step = 0; step < 3; step++)
            motion.Advance(Room);
        Assert.Equal(CrashRoaderPhase.Jump, motion.Phase);
        Assert.Equal(95, motion.Origin.Y.Floor());
        Assert.Equal(Vector.NULL_VECTOR, motion.Velocity);
        Assert.Equal(Direction.LEFT, motion.Facing);
        motion.Advance(Room);
        Assert.Equal(Direction.RIGHT, motion.Facing);
    }

    [Theory]
    [InlineData(0x32, false)]
    [InlineData(0x33, true)]
    [InlineData(0x40, true)]
    public void EmbeddedBodyChecksTheUnmaskedCenterTileBeforeMoving(int code, bool broken)
    {
        var motion = new CrashRoaderMotion((100, 100), Direction.LEFT);
        motion.Advance(_ => (CollisionData) code);
        motion.Advance(_ => (CollisionData) code);
        Assert.Equal(broken, motion.Phase == CrashRoaderPhase.Destroyed);
        Assert.Equal(broken, motion.Origin == new Vector(100, 100));
    }

    [Fact]
    public void CenterProbeFollowsTheSlopeAndKeepsTheFraction()
    {
        static CollisionData Slope(Vector point) => point.Y >= 112 ? CollisionData.SLOPE_16_8 : CollisionData.NONE;
        var motion = new CrashRoaderMotion((105, 106), Direction.LEFT);
        motion.Advance(Slope);
        motion.Advance(Slope);
        // The leading fraction crosses to x=104. Local column 8 has height 12.
        Assert.Equal(FixedSingle.FromSubpixels(108 * 256 + 64), motion.Origin.Y);
        Assert.Equal(FixedSingle.ZERO, motion.Velocity.Y);
        Assert.Equal(CrashRoaderPhase.Drive, motion.Phase);
    }

    [Fact]
    public void FragmentLaunchConsumesIndependentHorizontalAndUpwardDraws()
    {
        var draws = new Queue<ushort>(new ushort[] { 0xF1, 0xFE, 0x08, 0x05 });
        Assert.Equal(new Vector(-2, -2), CrashRoaderFragment.Launch(draws.Dequeue));
        Assert.Equal(new Vector(FixedSingle.FromSubpixels(-640), FixedSingle.FromSubpixels(-1408)),
            CrashRoaderFragment.Launch(draws.Dequeue));
        Assert.Empty(draws);
    }

    [Fact]
    public void DeathRequestsFourPartsInReverseOrderAndStopsOnAllocationFailure()
    {
        var frames = new List<int>();
        CrashRoaderFragment.Emit(frame => { frames.Add(frame); return true; });
        Assert.Equal(new[] { 8, 7, 6, 5 }, frames);
        Assert.All(frames, frame => Assert.InRange(frame, 0, CrashRoader.Data.Art.Frames.Length - 1));
        frames.Clear();
        CrashRoaderFragment.Emit(frame => { frames.Add(frame); return frames.Count < 2; });
        Assert.Equal(new[] { 8, 7 }, frames);
    }

    private static CollisionData Floor(Vector point) => point.Y >= 112 ? CollisionData.SOLID : CollisionData.NONE;
}
