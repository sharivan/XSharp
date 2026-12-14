using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed class RollingShieldTests
{
    [Theory]
    [InlineData(true, 4)]
    [InlineData(false, -4)]
    public void RollFallsAtCappedSpeedAndReversesOnlyOnce(bool right, int speed)
    {
        var shot = new X1RollingShieldControl();
        shot.Begin(false, right);
        for (int tick = 0; tick < 3; tick++)
        {
            Assert.False(shot.Active);
            shot.Step(false, false);
        }
        Assert.True(shot.Active);
        Assert.Equal(1, shot.Image);
        shot.Step(false, false);
        Assert.Equal(new Vector(speed, FixedSingle.FromSubpixels(64)), shot.Velocity);
        Assert.Equal(2, shot.Image);
        for (int i = 0; i < 20; i++) shot.Step(false, false);
        Assert.Equal(new Vector(speed, 4), shot.Velocity);
        shot.Step(true, true);
        Assert.True(shot.Active);
        Assert.Equal(new Vector(-speed, 0), shot.Velocity);
        shot.Step(true, true);
        Assert.True(shot.Finished);
    }

    [Fact]
    public void ChargedShieldFormsAndRetractsWithoutTranslating()
    {
        var shot = new X1RollingShieldControl();
        shot.Begin(true, false);
        for (int i = 0; i < 36; i++)
        {
            Assert.False(shot.Active);
            shot.Step(true, false);
        }
        Assert.True(shot.Active);
        Assert.Equal(15, shot.Image);
        for (int i = 0; i < 100; i++) shot.Step(true, true);
        Assert.Equal(Vector.NULL_VECTOR, shot.Velocity);
        shot.End();
        Assert.False(shot.Active);
        for (int i = 0; i < 11; i++)
        {
            Assert.False(shot.Finished);
            shot.Step(false, false);
        }
        Assert.True(shot.Finished);
    }
}
