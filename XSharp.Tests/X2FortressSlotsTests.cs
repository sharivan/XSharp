using XSharp.Bosses.X2;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed class X2FortressSlotsTests
{
    [Fact]
    public void TwoIndependentDrawsSelectTheHorizontalAndVerticalComponents()
    {
        int[] x = [-512, -256, 128, 384, -640, -384, 256, 512];
        int[] y = [-768, -1024, -1408, -640, -896, -1152, -1280, -512];
        for (int i = 0; i < 8; i++)
        for (int j = 0; j < 8; j++)
        {
            var expected = new Vector(FixedSingle.FromSubpixels(x[i]), FixedSingle.FromSubpixels(y[j]));
            Assert.Equal(expected, X2FortressSlots.FragmentKick((ushort)(i * 2), (ushort)(j * 2)));
            Assert.Equal(expected, X2FortressSlots.FragmentKick((ushort)(0xFFF1 + i * 2), (ushort)(0xFFF1 + j * 2)));
        }
    }

    [Theory]
    [InlineData(-65, 0, false, false)]
    [InlineData(-64, 0, true, false)]
    [InlineData(-33, 0, true, false)]
    [InlineData(-32, 0, true, true)]
    [InlineData(287, 0, true, true)]
    [InlineData(288, 0, true, false)]
    [InlineData(319, 0, true, false)]
    [InlineData(320, 0, false, false)]
    [InlineData(0, -65, false, false)]
    [InlineData(0, -64, true, false)]
    [InlineData(0, -17, true, false)]
    [InlineData(0, -16, true, true)]
    [InlineData(0, 239, true, true)]
    [InlineData(0, 240, true, false)]
    [InlineData(0, 287, true, false)]
    [InlineData(0, 288, false, false)]
    public void RetentionAndSubmissionUseDifferentWindows(int dx, int dy, bool alive, bool visible)
    {
        var camera = new Vector(2688.75, 256.5);
        var position = new Vector(2688 + dx, 256 + dy);
        var step = X2FortressSlots.AdvanceFragment(position, (0, 0), camera, 1, 0x1818);
        Assert.Equal((alive, visible), (step.Alive, step.Visible));
        Assert.False(X2FortressSlots.AdvanceFragment(position, (0, 0), camera, 1, 0x1838).Visible);
        Assert.Equal(visible, X2FortressSlots.AdvanceFragment(position, (0, 0), camera, 2, 0x1838).Visible);
    }

    [Fact]
    public void RemovalReadsThePreviousPointAndLeavesItsFractionUntouched()
    {
        var origin = new Vector(2816, 352);
        var speed = new Vector(-1.5, -5);
        for (int age = 1; age <= 80; age++)
        {
            var step = X2FortressSlots.AdvanceFragment(origin, speed, (2688, 256), age, 0x1818);
            Assert.Equal(age < 80, step.Alive);
            if (age == 80) Assert.Equal((origin, speed), (step.Origin, step.Velocity));
            origin = step.Origin;
            speed = step.Velocity;
        }
        Assert.Equal(new Vector(2697.5, 549.5), origin);
    }
}
