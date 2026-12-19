using XSharp.Enemies.X1;
using XSharp.Engine;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed class X1DeathRogumerCannonReviewTests
{
    [Theory]
    [InlineData(Direction.RIGHT, -33, -31, false)]
    [InlineData(Direction.RIGHT, -34, -32, false)]
    [InlineData(Direction.RIGHT, -35, -33, true)]
    [InlineData(Direction.LEFT, 288, 286, false)]
    [InlineData(Direction.LEFT, 289, 287, false)]
    [InlineData(Direction.LEFT, 290, 288, true)]
    public void FirstDrawOutsideTheWindowAllowsOneActiveMoveBeforeCull(
        Direction facing, int startX, int movedX, bool culled)
    {
        var shot = new DeathRogumerCannonShotMotion((startX, 100), facing);
        var draws = new List<Vector>();
        bool Draw()
        {
            draws.Add(shot.Origin);
            return shot.Origin.X.Floor() is >= -32 and < 288;
        }

        shot.Advance(() => throw new InvalidOperationException(), Draw);
        Assert.Equal(new Vector(startX, 100), Assert.Single(draws));
        Assert.Equal(96, shot.Remaining);
        Assert.Equal(6, shot.Animation.Frame);
        Assert.False(shot.Finished);

        shot.Advance(() => false, Draw);
        Assert.Equal(2, draws.Count);
        Assert.Equal(new Vector(movedX, 100), draws[1]);
        Assert.Equal(95, shot.Remaining);
        Assert.Equal(culled, shot.Finished);
        Assert.False(shot.RequestsExplosion);
    }

    [Fact]
    public void FirstActiveContactAfterInvisibleSpawnExplodesBeforeMovementOrCull()
    {
        var shot = new DeathRogumerCannonShotMotion((288, 100), Direction.RIGHT);
        shot.Advance(() => throw new InvalidOperationException(), () => false);
        shot.Advance(() => true, () => throw new InvalidOperationException());
        Assert.True(shot.Finished);
        Assert.True(shot.RequestsExplosion);
        Assert.Equal(95, shot.Remaining);
        Assert.Equal(new Vector(288, 100), shot.Origin);
    }
}
