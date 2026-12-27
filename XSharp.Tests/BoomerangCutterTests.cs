using XSharp.Engine.Players;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public class BoomerangCutterTests
{
    [Theory]
    [InlineData(0, -8, 0)]
    [InlineData(1, -8, 0)]
    [InlineData(2, -8, 1)]
    [InlineData(8, -8, 4)]
    [InlineData(8, 0, 8)]
    [InlineData(8, 8, 12)]
    [InlineData(0, 8, 16)]
    [InlineData(-8, 8, 20)]
    [InlineData(-8, 0, 24)]
    [InlineData(-8, -8, 28)]
    public void QuantizesOctantsWithStrictOddThresholds(int x, int y, int angle) =>
        Assert.Equal(angle, X1BoomerangCutterControl.DirectionTo(Vector.NULL_VECTOR, new(x, y)));

    [Theory]
    [InlineData(true, 7, 6, 1028)]
    [InlineData(false, 25, 26, -1029)]
    public void SteeringCommitsTwoUpdatesAfterTheOutboundTimer(bool right, int bias, int next, int vx)
    {
        var blade = new X1BoomerangCutterControl();
        blade.Begin(Vector.NULL_VECTOR, right, false, 0);
        for (int i = 0; i < 17; i++) blade.Step(Vector.NULL_VECTOR);
        Assert.True(blade.Returning);
        Assert.Equal(bias, blade.Heading);
        blade.Step(Vector.NULL_VECTOR);
        Assert.Equal(new Vector(right ? 81 : -81, 0), blade.Origin);
        blade.Step(Vector.NULL_VECTOR);
        Assert.Equal(next, blade.Heading);
        Assert.Equal(XSharp.Math.Fixed.FixedSingle.FromSubpixels(vx), blade.Velocity.X);
        Assert.True(blade.Velocity.Y < 0);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void TrailUsesThePreviousMarkerButSubmitsTheAdvancedImage(bool right)
    {
        var blade = new X1BoomerangCutterControl();
        var player = new Vector(128, 112);
        blade.Begin(player, right, true, 0);
        var history = new List<Vector> { player };
        for (int move = 1; move <= 40; move++)
        {
            blade.Step(player);
            int sample = System.Math.Max(0, move - (move % 2 == 0 ? 1 : 3));
            Assert.Equal(8 + move % 8, blade.TrailImage);
            Assert.Equal(history[sample], blade.TrailPosition);
            if (move == 2) Assert.Equal(new Vector(right ? 136 : 120, 112), blade.TrailPosition);
            if (move == 3) Assert.Equal(player, blade.TrailPosition);
            history.Add(blade.Origin.RoundToFloor());
        }
    }

    [Fact]
    public void ChargedBladesTurnForTwentyEightTicksAndThenFlyStraight()
    {
        foreach (int offset in new[] { 0, 24, 16, 8 })
        {
            var blade = new X1BoomerangCutterControl();
            blade.Begin(Vector.NULL_VECTOR, true, true, offset);
            for (int i = 0; i < 10; i++) blade.Step(Vector.NULL_VECTOR);
            Assert.Equal(2, blade.Phase);
            Assert.Equal((8 + offset) & 31, blade.Heading);
            for (int i = 0; i < 28; i++) blade.Step(Vector.NULL_VECTOR);
            Assert.Equal(4, blade.Phase);
            Assert.Equal((4 + offset) & 31, blade.Heading);
            var velocity = blade.Velocity;
            blade.Step(Vector.NULL_VECTOR);
            Assert.Equal(velocity, blade.Velocity);
        }
    }
}
