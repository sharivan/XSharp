using XSharp.Gameplay.X1;
using XSharp.Serialization;
using Xunit;

namespace XSharp.Tests;

public sealed class X1GunVoltControlTests
{
    [Fact]
    public void FirstDecisionUsesTwoDrawsAndMissilesUseReversePatternOrder()
    {
        var control = new X1GunVoltControl();
        var values = new Queue<ushort>([0xF0, 0xFA]);
        for (int tick = 1; tick <= 194; tick++)
        {
            bool emitted = control.Advance(values.Dequeue);
            Assert.Equal(tick is 140 or 183, emitted);
            if (tick < 60)
            {
                Assert.Equal(2, values.Count);
                Assert.Equal(60 - tick, control.IdleTicks);
                Assert.Equal(tick / 4 % 2, control.Image);
            }
            if (tick == 60)
            {
                Assert.Empty(values);
                Assert.Equal((4, 0x81, 2, 1, 0, 3), ((int)control.Phase, control.History,
                    control.Pattern, control.RemainingMissiles, control.Image, control.Remaining));
            }
            if (emitted)
            {
                Assert.Equal(12, control.Image);
                Assert.Equal(tick == 140 ? (8, 6) : (6, -3), control.MissileOffset);
            }
            if (tick == 151)
                Assert.Equal((0, 10, 29), (control.RemainingMissiles, control.Image, control.Remaining));
        }
        Assert.True(control.Recovering);
        Assert.Equal(60, control.IdleTicks);
        Assert.Equal(X1GunVoltControl.Idle, control.Phase);
    }

    [Fact]
    public void SparksFireOnceThenRecoverDuringIdleAndThirdRepeatIsForcedToSwitch()
    {
        var control = new X1GunVoltControl();
        var values = new Queue<ushort>([1, 0, 0, 1, 0, 0, 1, 1, 1, 5]);
        for (int tick = 1; tick <= 422; tick++)
        {
            bool emitted = control.Advance(values.Dequeue);
            Assert.Equal(tick is 140 or 291, emitted);
            if (emitted)
                Assert.Equal(X1GunVoltControl.Sparks, control.Phase);
            if (tick == 151)
                Assert.True(control.Recovering);
            if (tick == 186)
            {
                Assert.False(control.Recovering);
                Assert.Equal((0, 4, 25), (control.Image, control.Remaining, control.IdleTicks));
            }
            if (tick == 211) Assert.Equal(0x82, control.History);
            if (tick == 362) Assert.Equal(1, control.History);
            if (tick == 422) Assert.Equal(2, control.History);
        }
        for (int i = 0; i < 60; i++)
            control.Advance(values.Dequeue);
        Assert.Equal(0x81, control.History);
        Assert.Equal(5, control.Pattern);
        Assert.Empty(values);
    }

    [Fact]
    public void MidVolleySaveResumesAtSameLaunchAndRecovery()
    {
        var body = new X1GunVoltControl();
        for (int i = 0; i < 160; i++)
            body.Advance(() => 0);
        using var stream = new MemoryStream();
        using var serializer = new BinarySerializer(stream);
        serializer.WriteObject(body);
        stream.Position = 0;
        var copy = Assert.IsType<X1GunVoltControl>(serializer.ReadObject());
        for (int i = 0; i < 180; i++)
        {
            Assert.Equal(body.Advance(() => 0), copy.Advance(() => 0));
            Assert.Equal((body.Phase, body.Image, body.Remaining, body.RemainingMissiles, body.History, body.IdleTicks),
                (copy.Phase, copy.Image, copy.Remaining, copy.RemainingMissiles, copy.History, copy.IdleTicks));
        }
    }
}
