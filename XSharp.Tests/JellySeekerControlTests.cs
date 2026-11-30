using XSharp.Enemies.Common.Native;
using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed class JellySeekerControlTests
{
    private static JellySeekerControl Ready()
    {
        var c = new JellySeekerControl();
        var data = JellySeeker.Data.Art.OriginalAnimation;
        c.Initialize((100, 100), data.Table, data.Read);
        return c;
    }
    private static byte? Step(JellySeekerControl c, Vector target, ushort random = 15)
    {
        var data = JellySeeker.Data.Art.OriginalAnimation;
        return c.Step(target, () => random, data.Table, data.Read);
    }

    [Fact]
    public void PreparationIsSilentAnd180UpdateDischargeRequestsExactly60AnimationPulses()
    {
        var c = Ready();
        Assert.Null(Step(c, (300, 100)));
        Assert.Equal(JellySeekerPhase.Preparing, c.Phase);
        for (int i = 0; i < 18; i++)
        {
            Assert.Null(Step(c, (300, 100)));
            Assert.Equal(JellySeekerPhase.Preparing, c.Phase);
        }
        Assert.Null(Step(c, (300, 100)));
        Assert.Equal(JellySeekerPhase.Discharging, c.Phase);
        Assert.Equal(180, c.Remaining);
        for (int tick = 1; tick <= 180; tick++)
        {
            Assert.Equal(tick % 3 == 2 ? (byte?) 0x74 : null, Step(c, (300, 100)));
            Assert.Equal(new Vector(100, 100), c.Origin);
        }
        Assert.Equal(JellySeekerPhase.Choosing, c.Phase);
    }

    [Theory]
    [InlineData(31, 0.25)]
    [InlineData(32, 1.0)]
    [InlineData(-32, -1.0)]
    public void HorizontalProximityControlsNativeSwimSpeedAndTheDecisionTickDoesNotMove(int delta, double speed)
    {
        var c = Ready();
        var target = new Vector(100 + delta, 100);
        Assert.Null(Step(c, target, 0));
        Assert.Equal(JellySeekerPhase.Moving, c.Phase);
        Assert.Equal(new Vector(100, 100), c.Origin);
        for (int i = 0; i < 20; i++)
            Assert.Null(Step(c, target, 15));
        Assert.Equal((FixedSingle) (100 + speed * 20), c.Origin.X);
        Assert.Equal((FixedSingle) 100, c.Origin.Y);
        Assert.Equal(JellySeekerPhase.Choosing, c.Phase);
    }

    [Theory]
    [InlineData(31, 5, JellySeekerPhase.Moving)]
    [InlineData(31, 6, JellySeekerPhase.Preparing)]
    [InlineData(32, 11, JellySeekerPhase.Moving)]
    [InlineData(32, 12, JellySeekerPhase.Preparing)]
    public void NearAndFarChoicesUseDifferentNativeRandomThresholds(int delta, ushort random, JellySeekerPhase phase)
    {
        var c = Ready();
        Step(c, (100 + delta, 100), random);
        Assert.Equal(phase, c.Phase);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(23)]
    [InlineData(90)]
    [InlineData(200)]
    public void SerializedControlsKeepMovementAnimationAndFutureCueSchedule(int updates)
    {
        var c = Ready();
        for (int i = 0; i < updates; i++)
            Step(c, (300, 100));
        using var bytes = new MemoryStream();
        using var serializer = new EngineBinarySerializer(bytes);
        serializer.WriteObject(c);
        bytes.Position = 0;
        var restored = Assert.IsType<JellySeekerControl>(serializer.ReadObject());
        for (int i = 0; i < 240; i++)
        {
            Assert.Equal(Step(c, (300, 100)), Step(restored, (300, 100)));
            Assert.Equal(c.Origin, restored.Origin);
            Assert.Equal(c.Phase, restored.Phase);
            Assert.Equal(c.Animation.Frame, restored.Animation.Frame);
            Assert.Equal(c.Remaining, restored.Remaining);
        }
    }
}
