using System;
using XSharp.Engine.Parity;
using Xunit;

namespace XSharp.Tests;

public sealed class X3RotorClockTests
{
    [Theory]
    [InlineData(0x1318)]
    [InlineData(0x1358)]
    [InlineData(0x13D8)]
    [InlineData(0x14D8)]
    public void OwnerDeathBypassesTheScanBeforeTheDrawWindow(ushort page)
    {
        var rotor = new X3RotorClock(page, 2, 0);
        Assert.Equal(new X3ActorBodyStep(1, 2, 0, 750), rotor.Advance(2, true, 0, true));
        Assert.Equal(new X3ActorBodyStep(1, 4, 4, 820), rotor.Advance(2, true, 0, false));
        Assert.Equal(new X3ActorBodyStep(1, 4, 4, 634), rotor.Advance(4, true));
    }

    [Theory]
    [InlineData(1, 2)]
    [InlineData(4, 4)]
    [InlineData(4, 0)]
    public void ReleaseDoesNotRepeatTheRotorScan(byte phase, byte owner)
    {
        var rotor = new X3RotorClock(0x1318, 4, phase);
        Assert.Equal(new X3ActorBodyStep(0, 0, 0, 554), rotor.Advance(owner));
        Assert.Throws<NotSupportedException>(() => rotor.Advance(owner, true, 0, true));
    }

    [Fact]
    public void InitializationAndUnmodeledHitsStayDistinct()
    {
        var rotor = new X3RotorClock(0x1318, 0, 0);
        Assert.Equal(new X3ActorBodyStep(1, 2, 0, 2086), rotor.Advance(2));
        Assert.Throws<ArgumentOutOfRangeException>(() => (rotor with { Page = 0x1518 }).Advance(2));
        Assert.Throws<ArgumentOutOfRangeException>(() => (rotor with { Page = 0x1359 }).Advance(2));
        rotor = rotor with { Routine = 2 };
        Assert.Throws<NotSupportedException>(() => rotor.Advance(2, true, 0x10D8));
        Assert.Throws<NotSupportedException>(() => rotor.Advance(2, true, 0));
        Assert.Throws<NotSupportedException>(() => rotor.Advance(2, false));
        Assert.Throws<NotSupportedException>(() => rotor.Advance(4, true, 0, false));
        Assert.Throws<NotSupportedException>(() => (rotor with { Routine = 4 }).Advance(2));
    }

    [Theory]
    [InlineData(0x1818)]
    [InlineData(0x1958)]
    [InlineData(0x1AD8)]
    [InlineData(0x1CF8)]
    public void ExplosionUsesTheCompletedTickFlag(ushort page)
    {
        var effect = new X3SmallExplosionClock(page, 0);
        Assert.Equal(new X3ActorBodyStep(1, 1, 0, 1586), effect.Advance(null));
        Assert.Throws<NotSupportedException>(() => effect.Advance(0));
        effect = effect with { Routine = 1 };
        Assert.Equal(new X3ActorBodyStep(1, 1, 0, 238), effect.Advance(0));
        Assert.Equal(new X3ActorBodyStep(0, 0, 0, 446), effect.Advance(128));
        Assert.Throws<NotSupportedException>(() => effect.Advance(null));
        Assert.Throws<ArgumentOutOfRangeException>(() => (effect with { Page = 0x1D18 }).Advance(0));
        Assert.Throws<ArgumentOutOfRangeException>(() => (effect with { Page = 0x1800 }).Advance(0));
    }
}
