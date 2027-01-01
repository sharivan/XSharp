using XSharp.Engine.Parity;
using Xunit;

namespace XSharp.Tests;

public sealed class X3JumpReleaseClockTests
{
    [Fact]
    public void FirstFallReentersSteeringOnceAndStartsFromZeroVerticalSpeed()
    {
        var left = new X3AirActionClock(8, 2, 0, 376, -376, 0, -1408, 0);
        Assert.Equal(4110, left.JumpRelease(false));
        Assert.Equal(4042, left.JumpRelease(false, pastApex: true));
        Assert.Equal(3840, (left with { Direction = 0 }).JumpRelease(true, pastApex: true));
        Assert.Equal(4100, (left with { Direction = 1, XSpeed = 376 }).JumpRelease(true));
        Assert.Equal(3940, (left with { Direction = 0 }).JumpRelease(false));
        Assert.Equal(4110, (left with { Direction = 3 }).JumpRelease(false));
        Assert.Throws<System.NotSupportedException>(() => (left with { Action = 6 }).JumpRelease(false));
        Assert.Throws<System.NotSupportedException>(() => (left with { YSpeed = -64 }).JumpRelease(false));
        Assert.Throws<System.NotSupportedException>(() => (left with { Direction = 4 }).JumpRelease(false));
    }
}
