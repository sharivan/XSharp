using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Parity;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed class X2HunterApproachTests
{
    [Theory]
    [InlineData(0, 0)]
    [InlineData(0, 1)]
    [InlineData(1, 0)]
    [InlineData(1, 1)]
    [InlineData(127, 3)]
    [InlineData(20, 54)]
    public void X2HunterWaterLineRetainsTheLowByteWhileWaitingForBothMaxima(int xWait, int yWait)
    {
        ushort line = 688;
        var requested = new X2CameraLimits(3072, 3072, 512, 512);
        int elapsed = 48 + System.Math.Max(xWait, yWait);
        for (int t = 1; t <= elapsed; t++)
        {
            var effective = new X2CameraLimits(2560, 3072 + (t < 48 + xWait ? 1 : 0),
                0, 512 + (t < 48 + yWait ? 1 : 0));
            int actual = X2HunterGate.AdvanceLine(ref line, requested, effective, out bool finished);
            Assert.Equal(t == elapsed, finished);
            Assert.Equal(finished ? 0x1000 | ((688 + t) & 255) : 688 + t, actual);
            Assert.Equal(actual, line);
        }
    }

    [Fact]
    public void X2HunterApproachSamplesSupportBeforeTheAirStep()
    {
        var control = new X2HunterApproach();
        var step = control.Advance(3176, 3072, new Vector(4, -2), false);
        Assert.Equal((PlayerState.FALL, default(Vector), default(Vector), true),
            (step.Pose, step.Motion, step.Velocity, step.ResetMovement));
        int y = 655 * 256;
        for (int t = 1; t <= 8; t++)
        {
            step = control.Advance(3176, 3072, step.Velocity, false);
            Assert.Equal(FixedSingle.FromSubpixels(64 * t), step.Velocity.Y);
            Assert.Equal(step.Motion, step.Velocity);
            y += step.Motion.Y.RawValue >> 8;
            Assert.Equal(655 * 256 + t * (t + 1) * 32, y);
        }
        step = control.Advance(3176, 3072, step.Velocity, true);
        Assert.Equal(default, step.Motion);
        Assert.Equal(X2HunterApproach.Phase.ChooseSide, control.State);
        step = control.Advance(3176, 3072, step.Velocity, true);
        Assert.Equal(FixedSingle.FromSubpixels(-376), step.Velocity.X);
        Assert.Equal(PlayerState.WALK, step.Pose);
        Assert.False(control.FacingRight);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(127)]
    [InlineData(255)]
    public void X2HunterApproachStopsWithinOnePixelUsingThePreviousPosition(int fraction)
    {
        foreach (int initial in new[] { 0, 28, 46, 47, 48, 49, 50, 91, 144, 204 })
        {
            var control = new X2HunterApproach();
            var step = control.Advance(3072 + initial, 3072, default, true);
            Assert.Equal(X2HunterApproach.Phase.ChooseSide, control.State);
            step = control.Advance(3072 + initial, 3072, step.Velocity, true);
            Assert.Equal(X2HunterApproach.Phase.Walk, control.State);
            int speed = initial < 48 ? 376 : -376;
            Assert.Equal(FixedSingle.FromSubpixels(speed), step.Velocity.X);
            Assert.Equal(speed > 0, control.FacingRight);
            int x = initial * 256 + fraction;
            for (int t = 0; t < 110; t++)
            {
                bool done = System.Math.Abs((x >> 8) - 48) < 2;
                step = control.Advance(3072 + (x >> 8), 3072, step.Velocity, true);
                Assert.Equal(done, control.State == X2HunterApproach.Phase.Ready);
                Assert.Equal(FixedSingle.FromSubpixels(done ? 0 : speed), step.Motion.X);
                x += step.Motion.X.RawValue >> 8;
                if (done) break;
            }
            Assert.Equal(X2HunterApproach.Phase.Ready, control.State);
            Assert.Equal(PlayerState.STAND, step.Pose);
            Assert.True(control.FacingRight);
        }
    }
}
