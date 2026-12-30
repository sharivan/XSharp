using XSharp.Engine.Parity;
using XSharp.Gameplay.X2;
using Xunit;

namespace XSharp.Tests;

public sealed class X3FragmentClockTests
{
    // X3 USA $02:FD23 and $FD2B caller clocks, with the nested services
    // removed. Each pair covers unaligned and aligned direct pages.
    [Theory]
    [InlineData(48, 768, 0, true, 624, 588, 570, 534)]
    [InlineData(48, 768, 255, true, 876, 810, 822, 756)]
    [InlineData(48, 768, 256, true, 678, 636, 624, 582)]
    [InlineData(48, 768, 4312, true, 678, 636, 624, 582)]
    [InlineData(48, -256, 0, true, 646, 610, 646, 604)]
    [InlineData(48, 0, 0, true, 686, 644, 686, 638)]
    [InlineData(0, 768, 0, true, 600, 570, 600, 564)]
    [InlineData(48, 768, 0, false, 634, 592, 540, 498)]
    [InlineData(48, 0, 255, false, 948, 870, 908, 824)]
    public void FragmentTestsMotionBeforeItReachesTheVisibilityCall(
        byte gravity, short speed, ushort limit, bool inside, int ice, int alignedIce, int common, int alignedCommon)
    {
        foreach (bool special in new[] { true, false })
        foreach (ushort page in new ushort[] { 0x1818, 0x1900 })
        {
            var clock = new X3FragmentClock(page, special, (byte)(special ? 0x37 : 0x2B), 0,
                (ushort)(inside ? 447 : 448), 128, 128, gravity);
            var before = new X3FragmentState(1, 255, 256, limit, speed, 0);
            var (after, moves) = clock.Advance(before, out int clocks);
            Assert.Equal(inside, moves);
            Assert.Equal(special ? (page == 0x1818 ? ice : alignedIce) : (page == 0x1818 ? common : alignedCommon), clocks);
            Assert.Equal(!special && (gravity == 0 || speed <= 0) ? 0x41 : 1, after.Active);
            Assert.Equal(0, after.Age);
            Assert.Equal(!inside && special ? 255 : 0, after.Count);
            Assert.Equal(limit == 255 ? 255 : 256, after.Y);
            Assert.Equal(limit == 255 ? 0 : limit, after.Limit);
            Assert.Equal(limit == 255 ? (speed == 0 ? 0 : 32384) : speed, after.Vy);
        }
    }

    [Fact]
    public void OnlyIceHasTheGlobalReleaseBeforeGravityAndLimit()
    {
        var clock = new X3FragmentClock(0x1818, true, 0x37, 0x40, 128, 0, 0, 48);
        var before = new X3FragmentState(0x88, 12, 288, 287, -30, 3);
        Assert.Equal((before with { Count = 2 }, false), clock.Advance(before, out int clocks));
        Assert.Equal(150, clocks);
        var plain = clock with { Checked = false, Family = 0x2B };
        Assert.Equal((new X3FragmentState(0xC8, 13, 287, 0, 15, 3), true), plain.Advance(before, out _));
        var (_, moves) = plain.Advance(before with { Limit = 288 }, out _);
        Assert.False(moves);
    }

    [Fact]
    public void TheUnsignedLimitRetainsTheFractionAndUsesLogicalHalving()
    {
        var fragment = new X2CrystalHunterFragmentControl();
        fragment.Begin((128, -1.25), false, 0, 0);
        short speed = (short)-(fragment.Velocity.Y.RawValue >> 8);
        Assert.False(fragment.TryApplyVerticalLimit(65534));
        Assert.True(fragment.TryApplyVerticalLimit(65533));
        Assert.Equal(-2.25, (fragment.Origin.Y.RawValue >> 8) / 256.0);
        Assert.Equal(unchecked((ushort)-speed) >> 1, -(fragment.Velocity.Y.RawValue >> 8));
    }
}
