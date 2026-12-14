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
    public void PaletteCycleStartsAfterFormationAndFreezesDuringDissipation()
    {
        var shot = new X1RollingShieldControl();
        shot.Begin(true, true);
        for (int i = 0; i < 36; i++)
        {
            shot.Step(false, false);
            Assert.Equal(0, shot.PaletteIndex);
        }
        foreach (int expected in new[] { 0, 1, 1, 2, 2, 3, 3, 4, 4, 0, 0, 1 })
        {
            shot.Step(false, false);
            Assert.Equal(expected, shot.PaletteIndex);
        }
        shot.End();
        for (int i = 0; i < 11; i++)
        {
            shot.Step(false, false);
            Assert.Equal(1, shot.PaletteIndex);
        }
        shot.Begin(false, false);
        for (int i = 0; i < 40; i++) shot.Step(false, true);
        Assert.Equal(0, shot.PaletteIndex);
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
