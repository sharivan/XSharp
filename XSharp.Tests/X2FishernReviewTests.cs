using XSharp.Enemies.Common;
using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Fact]
    public void X2FishernReviewStartsSwimmingOnTheSecondUpdateWithoutAnExtraPhysicsStep()
    {
        Prepare(typeof(Fishern));
        Target();
        var fish = (Fishern) Spawn(typeof(Fishern));
        Assert.False(fish.UsesGenericController);
        Assert.Equal((FixedSingle) 1, fish.Health);
        Assert.Equal((FixedSingle) 1, fish.ContactDamage);
        for (int i = 0; i < 3; i++)
        {
            fish.PreThink();
            fish.DoFrame();
            fish.PostThink();
            Assert.Equal(new Vector(100 + 2 * i, 100), fish.Origin);
            Assert.Equal(new Vector(2, 0), fish.Velocity);
            Assert.Equal(Direction.RIGHT, fish.Direction);
            Assert.Equal("Original", fish.CurrentAnimationName);
        }
        Assert.Empty(engine.Entities.OfType<EnemyShot>());
    }

    [Theory]
    [InlineData(0, false)]
    [InlineData(1, true)]
    [InlineData(64, true)]
    [InlineData(256, false)]
    public void X2FishernReviewTranslatesThePlacementByte(int source, bool expected)
    {
        Prepare(typeof(Fishern));
        object placement = Fishern.Data.PlacementParameters((ushort) source, (400, 100));
        Assert.Null(placement.GetType().GetProperty("Subtype"));
        Fishern actor = engine.Entities.Create<Fishern>(placement);
        Assert.Equal(expected, actor.ShiftOnApproach);
    }
}

public sealed class X2FishernReviewTests
{
    private static FishernMotion Ready() => new((100, 100), (400, 100), false);

    private static void Run(FishernMotion fish, int ticks, int deltaY = 0, ushort random = 0)
    {
        for (int i = 0; i < ticks; i++)
            fish.Advance((400, 100 + deltaY), () => random, _ => 0);
    }

    [Theory]
    [InlineData(false, 399, 400, Direction.LEFT)]
    [InlineData(true, 401, 400, Direction.RIGHT)]
    [InlineData(true, 400, 112, Direction.RIGHT)]
    [InlineData(true, 112, 112, Direction.LEFT)]
    public void ApproachAdjustmentPrecedesTheFacingComparison(bool shift, int playerX, int x, Direction facing)
    {
        var fish = new FishernMotion((400, 100), (playerX, 100), shift);
        Assert.Equal(new Vector(x, 100), fish.Origin);
        Assert.Equal(facing, fish.Facing);
        Assert.Equal(Vector.NULL_VECTOR, fish.Velocity);
    }

    [Theory]
    [InlineData(55, 2, 2)]
    [InlineData(-55, 2, -2)]
    [InlineData(55, 9, -2)]
    [InlineData(-55, 9, 2)]
    [InlineData(56, 9, 2)]
    [InlineData(-56, 9, -2)]
    public void OnlyCruisingConsumesTheTwentyTickDecisionBudget(int deltaY, int random, int speedY)
    {
        var fish = Ready();
        Run(fish, 19);
        Assert.Equal(new Vector(136, 100), fish.Origin);
        Assert.Equal(1, fish.Frame);
        Assert.Equal(1, fish.CruiseRemaining);
        Run(fish, 1, deltaY, (ushort) random);
        Assert.Equal(new Vector(138, 100), fish.Origin);
        Assert.Equal(new Vector(2, 0), fish.Velocity);
        Run(fish, 6);
        Assert.Equal(new Vector(145, 100 + 5 * speedY), fish.Origin);
        Assert.Equal(new Vector(1, speedY), fish.Velocity);
        Assert.Equal(20, fish.CruiseRemaining);
        Run(fish, 1);
        Assert.Equal(new Vector(146, 100 + 6 * speedY), fish.Origin);
        Assert.Equal(new Vector(2, 0), fish.Velocity);
        Assert.Equal(19, fish.CruiseRemaining);
    }

    [Theory]
    [InlineData(7, 19)]
    [InlineData(8, 20)]
    public void TrackingUsesTheRememberedDepthAndAnExclusiveEightPixelWindow(int delta, int budget)
    {
        var fish = Ready();
        Run(fish, 20, delta);
        Run(fish, 2, -80);
        Assert.Equal(new Vector(141, 102), fish.Origin);
        Assert.Equal(budget, fish.CruiseRemaining);
    }

    [Theory]
    [InlineData(55, 6, 2, 0)]
    [InlineData(56, 10, 2, 0)]
    [InlineData(55, 13, 1, -2)]
    public void CoastingAndLongEvasionRunFourteenUpdates(int depth, int random, int vx, int vy)
    {
        var fish = Ready();
        Run(fish, 20, depth, (ushort) random);
        Run(fish, 14);
        Assert.Equal(20, fish.CruiseRemaining);
        Assert.Equal(new Vector(140 + 13 * vx, 100 + 13 * vy), fish.Origin);
        Assert.Equal(new Vector(vx, vy), fish.Velocity);
        Run(fish, 1);
        Assert.Equal(19, fish.CruiseRemaining);
        Assert.Equal(new Vector(140 + 14 * vx, 100 + 14 * vy), fish.Origin);
        Assert.Equal(new Vector(2, 0), fish.Velocity);
    }

    [Theory]
    [InlineData(13, -2, -2)]
    [InlineData(14, -2, 0)]
    [InlineData(14, 2, 2)]
    [InlineData(15, -2, -2)]
    public void UpperProbeOnlyCancelsRisingAtTheSurface(int code, int requested, int expected)
    {
        var fish = Ready();
        Run(fish, 20, requested * 10, 2);
        fish.Advance((400, 100), () => 0, p => p == new Vector(140, 84) ? (byte) code : (byte) 0);
        Assert.Equal(new Vector(1, expected), fish.Velocity);
    }

    [Fact]
    public void ThirdChoiceTurnsTowardAPlayerBehindWithoutDrawingRandom()
    {
        var fish = Ready();
        int draws = 0;
        for (int i = 0; i < 62; i++)
            fish.Advance((0, 100), () => { draws++; return 0; }, _ => 0);
        Assert.Equal(2, draws);
        Assert.True(fish.Turning);
    }

    [Theory]
    [InlineData(64, 14, true)]
    [InlineData(16, 14, true)]
    [InlineData(16, 13, false)]
    [InlineData(32, 14, false)]
    public void ForwardProbesUseTheNativeThreshold(int distance, int code, bool turn)
    {
        var fish = Ready();
        fish.Advance((400, 100), () => 0, p => p == new Vector(100 + distance, 100) ? (byte) code : (byte) 0);
        Assert.Equal(turn, fish.Turning);
    }

    [Fact]
    public void BrakeAndRestartStraddleTheLastTurnFrame()
    {
        var fish = Ready();
        fish.Advance((400, 100), () => 0, _ => 14);
        Run(fish, 15);
        Assert.Equal(new Vector(FixedSingle.FromSubpixels(32), 0), fish.Velocity);
        Assert.Equal(new Vector(115, 100), fish.Origin);
        Run(fish, 1);
        Assert.Equal(Vector.NULL_VECTOR, fish.Velocity);
        Assert.Equal(6, fish.Frame);
        Run(fish, 18);
        Assert.Equal(8, fish.Frame);
        Run(fish, 1);
        Assert.Equal(9, fish.Frame);
        Assert.Equal(Direction.RIGHT, fish.Facing);
        Run(fish, 1);
        Assert.Equal(Direction.LEFT, fish.Facing);
        Assert.Equal(3, fish.Frame);
        Assert.Equal(new Vector(115, 100), fish.Origin);
        Run(fish, 16);
        Assert.False(fish.Turning);
        Assert.Equal(new Vector(98, 100), fish.Origin);
        Assert.Equal(new Vector(-2, 0), fish.Velocity);
    }
}
