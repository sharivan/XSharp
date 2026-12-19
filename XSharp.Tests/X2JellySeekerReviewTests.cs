using XSharp.Enemies.Common.Native;
using XSharp.Enemies.X2;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed class X2JellySeekerReviewTests
{
    private static JellySeekerControl Ready()
    {
        var control = new JellySeekerControl();
        var data = JellySeeker.Data.Art.OriginalAnimation;
        control.Initialize((100, 100), data.Table, data.Read);
        return control;
    }

    private static byte? Step(JellySeekerControl control, ushort random = 0)
    {
        var data = JellySeeker.Data.Art.OriginalAnimation;
        return control.Step((300, 100), () => random, data.Table, data.Read);
    }

    [Fact]
    public void FirstSwimStartsSelectorThreeAndConsecutiveSwimsAdvanceItAcrossDecisions()
    {
        var control = Ready();
        Assert.Null(Step(control));
        Assert.Equal(JellySeekerPhase.Moving, control.Phase);
        Assert.Equal(new Vector(1, 0), control.Velocity);
        Assert.Equal(6, control.Animation.Frame);
        Assert.Equal(15, control.Animation.Remaining);

        // Selector 3 lasts 15 + 15 + 12 updates. Decisions advance it without moving.
        for (int tick = 1; tick <= 42; tick++)
        {
            Assert.Null(Step(control));
            int elapsed = tick % 42;
            Assert.Equal(elapsed < 15 ? 6 : elapsed < 30 ? 7 : 8, (int) control.Animation.Frame);
            Assert.Equal(elapsed >= 30 ? 0x80 : 0, (int) control.Animation.Flags);
            Assert.Equal(tick % 21 == 20 ? JellySeekerPhase.Choosing : JellySeekerPhase.Moving, control.Phase);
            Assert.Equal(new Vector(100 + tick - tick / 21, 100), control.Origin);
        }
        Assert.Equal(15, control.Animation.Remaining);
        Assert.Equal(20, control.Remaining);
    }

    [Fact]
    public void LastDischargeAdvanceKeepsSelectorTwoUntilTheNextSwim()
    {
        var control = Ready();
        Assert.Null(Step(control, 15));
        for (int tick = 1; tick <= 19; tick++)
            Assert.Null(Step(control));
        Assert.Equal(JellySeekerPhase.Discharging, control.Phase);
        for (int tick = 1; tick <= 178; tick++)
            Step(control);
        Assert.Equal((byte?) 0x74, Step(control));
        Assert.Equal(5, control.Animation.Frame);
        Assert.Equal(0x80, control.Animation.Flags);
        Assert.Equal(1, control.Remaining);

        Assert.Null(Step(control));
        Assert.Equal(JellySeekerPhase.Choosing, control.Phase);
        Assert.Equal(4, control.Animation.Frame);
        Assert.Equal(2, control.Animation.Remaining);
        Assert.Equal(0, control.Animation.Flags);
        Assert.Equal(new Vector(100, 100), control.Origin);

        Assert.Null(Step(control));
        Assert.Equal(JellySeekerPhase.Moving, control.Phase);
        Assert.Equal(6, control.Animation.Frame);
        Assert.Equal(15, control.Animation.Remaining);
        Assert.Equal(new Vector(100, 100), control.Origin);
        Assert.Equal(new Vector(1, 0), control.Velocity);
    }
}
