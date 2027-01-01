using XSharp.Engine.Parity;
using Xunit;

namespace XSharp.Tests;

public sealed class X3RotatingArcClockTests
{
    [Fact]
    public void ClockReadsTheOldFacingSubmissionAndSegmentBeforeReloading()
    {
        var arc = new X3EarthArcClock(0x1398, 2, 5, false);
        Assert.Equal(new X3ArcStep(1, 2, 4, 2308), arc.Rotate(false, 2, 0, -384));
        Assert.Equal(new X3ArcStep(1, 2, 4, 2408), arc.Rotate(true, 2, 0, -384));

        var visible = arc with { Submitted = true, Timer = 1 };
        Assert.Equal(new X3ArcStep(1, 2, 6, 4374), visible.Rotate(false, 2, 0, -384));
        Assert.Equal(new X3ArcStep(1, 2, 6, 4344), visible.Rotate(false, 3, 0, -384));
        Assert.Equal(new X3ArcStep(1, 2, 6, 4342), visible.Rotate(false, 0, -256, 0));
        Assert.Throws<System.NotSupportedException>(() => visible.Rotate(false, 4, 0, 0));
        Assert.Throws<System.NotSupportedException>(() => (arc with { Timer = 0 }).Rotate(false, 2, 0, 0));
        Assert.Throws<System.NotSupportedException>(() => (arc with { Timer = 7 }).Rotate(false, 2, 0, 0));
        Assert.Throws<System.NotSupportedException>(() => (arc with { Routine = 4 }).Rotate(false, 2, 0, 0));
    }
}
