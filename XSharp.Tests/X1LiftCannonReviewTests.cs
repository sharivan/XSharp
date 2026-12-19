using XSharp.Gameplay.X1;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed class X1LiftCannonReviewTests
{
    [Theory]
    [InlineData(400, 4, -1.5, 498, 497)]
    [InlineData(600, 6, 1.5, 501, 503)]
    public void PartsFollowTheIntegerDeltaWhileThePlatformRetainsItsFraction(
        int playerY, int phase, double speed, int firstY, int secondY)
    {
        var lift = new X1LiftCannonControl();
        lift.Initialize((100, 500));
        Step();
        Assert.Equal(phase, lift.Phase);
        Assert.Equal(new Vector(100, 500), lift.Origin);

        Step();
        Assert.Equal(new Vector(100, 500 + speed), lift.Origin);
        Assert.Equal(new Vector(0, speed), lift.Velocity);
        Assert.Equal(new Vector(100, firstY - 14), lift.HeadOrigin);
        Assert.Equal(new Vector(100, firstY + 83), lift.ColumnOrigin);

        Step();
        Assert.Equal(new Vector(100, secondY), lift.Origin);
        Assert.Equal(new Vector(100, secondY - 14), lift.HeadOrigin);
        Assert.Equal(new Vector(100, secondY + 83), lift.ColumnOrigin);

        void Step() => lift.Advance((ushort)playerY, false, _ => 0, _ => true, _ => true);
    }

    [Fact]
    public void BothVolleysAndSmokeCopyGunCoordinatesWithoutBorrowingPlatformFractions()
    {
        var lift = new X1LiftCannonControl();
        lift.Initialize(new Vector(100.75, 500.25));
        Assert.Equal(new Vector(100, 486), lift.HeadOrigin);
        Assert.Equal(new Vector(100, 583), lift.ColumnOrigin);
        int shots = 0, smoke = 0;

        for (int i = 0; i < 220 && shots < 4; i++)
        {
            lift.Advance(0, false, _ => 0, emission =>
            {
                bool diagonal = shots >= 2;
                int side = shots % 2 == 0 ? -1 : 1;
                int y = lift.Origin.Y.Floor() - 14;
                Assert.Equal(diagonal, emission.Diagonal);
                Assert.Equal(new Vector(100 + side * (diagonal ? 8 : 16), y - (diagonal ? 8 : 0)), emission.Origin);
                shots++;
                return true;
            }, origin =>
            {
                bool diagonal = smoke >= 2;
                int side = smoke % 2 == 0 ? -1 : 1;
                int y = lift.Origin.Y.Floor() - 14;
                Assert.Equal(new Vector(100 + side * (diagonal ? 12 : 20), y - (diagonal ? 12 : 0)), origin);
                smoke++;
                return true;
            });
        }

        Assert.Equal(4, shots);
        Assert.Equal(4, smoke);
    }
}
