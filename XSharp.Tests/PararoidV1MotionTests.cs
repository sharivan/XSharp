using XSharp.Enemies.X2;
using XSharp.Engine;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed class PararoidV1MotionTests
{
    [Theory]
    [InlineData(false, -0.5)]
    [InlineData(true, 0.5)]
    public void FirstArcUsesNativeFractionResetSpeedAndAcceleration(bool startFacingRight, double dx)
    {
        var c = new PararoidV1Motion((100.25, 100.75), startFacingRight);
        Assert.Equal(new Vector(100.25, 100), c.Origin);
        // $01:BC3B starts at -0280; $01:BCE1/D9A0 adds 0080 before movement.
        c.Advance((500, 500));
        Assert.Equal(new Vector(100.25 + dx, 102), c.Origin);
        for (int i = 0; i < 4; i++)
            c.Advance((500, 500));
        Assert.Equal((FixedSingle) 105, c.Origin.Y);
        Assert.Equal(2, c.Phase);
        Assert.Equal(0, c.Step);
        Assert.Equal((FixedSingle) 0, c.Velocity.Y);
    }

    [Fact]
    public void TrackingChangesHalfPixelSpeedEveryTwentyOneUpdates()
    {
        var c = new PararoidV1Motion((100, 100), startFacingRight: false);
        c.Advance((500, 500));
        Assert.Equal(Direction.RIGHT, c.Facing);
        for (int i = 0; i < 20; i++)
            c.Advance((-500, 500));
        Assert.Equal(Direction.RIGHT, c.Facing);
        c.Advance((-500, 500));
        Assert.Equal(Direction.LEFT, c.Facing);
        Assert.Equal((FixedSingle) (-0.5), c.Velocity.X);
    }

    [Fact]
    public void ChargeSuspendsTheArcForTwentyFiveHorizontalUpdatesThenResumesIt()
    {
        var c = new PararoidV1Motion((100, 100), startFacingRight: false);
        c.Advance((130, 108));
        Assert.Equal(4, c.State);
        var before = c.Origin;
        byte phase = c.Phase, step = c.Step;
        for (int i = 1; i <= 25; i++)
        {
            c.Advance((-500, -500));
            Assert.Equal(before + (5 * i, 0), c.Origin);
            Assert.Equal(Direction.RIGHT, c.Facing);
        }
        Assert.Equal(2, c.State);
        Assert.Equal(phase, c.Phase);
        Assert.Equal(step, c.Step);
        Assert.Equal(10, c.AttackTimer);
        Assert.Equal((FixedSingle) 0.5, c.Velocity.X);
        c.Advance((-500, -500));
        Assert.NotEqual(before.Y, c.Origin.Y);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(15)]
    [InlineData(40)]
    [InlineData(120)]
    public void SerializedFlightAndChargeContinueWithIdenticalFutureState(int updates)
    {
        var c = new PararoidV1Motion((100, 100), startFacingRight: true);
        for (int i = 0; i < updates; i++)
            c.Advance((130, 108));
        using var bytes = new MemoryStream();
        using var serializer = new EngineBinarySerializer(bytes);
        serializer.WriteObject(c);
        bytes.Position = 0;
        var restored = Assert.IsType<PararoidV1Motion>(serializer.ReadObject());
        for (int i = 0; i < 240; i++)
        {
            var target = new Vector(i % 80 + 100, i % 40 + 90);
            c.Advance(target);
            restored.Advance(target);
            Assert.Equal(c.Origin, restored.Origin);
            Assert.Equal(c.Velocity, restored.Velocity);
            Assert.Equal((c.State, c.Phase, c.Step, c.TurnTimer, c.AttackTimer, c.Gravity, c.Facing),
                (restored.State, restored.Phase, restored.Step, restored.TurnTimer, restored.AttackTimer, restored.Gravity, restored.Facing));
            Assert.Equal((c.Animation.ScriptAddress, c.Animation.Remaining, c.Animation.Frame, c.Animation.Flags),
                (restored.Animation.ScriptAddress, restored.Animation.Remaining, restored.Animation.Frame, restored.Animation.Flags));
        }
    }
}
