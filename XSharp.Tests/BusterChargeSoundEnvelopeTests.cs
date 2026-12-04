using XSharp.Engine.Sound;
using Xunit;

namespace XSharp.Tests;

public sealed class BusterChargeSoundEnvelopeTests
{
    [Theory]
    [InlineData(0, .5f)] [InlineData(1, .125f)] [InlineData(2, 0f)]
    public void MaximumChargeCanKeepReduceOrSilenceWithoutChangingTheInitialGain(int mode, float final)
    {
        var control = new BusterChargeSoundEnvelope();
        for (int i = 0; i < 90; i++)
        {
            control.Advance(false);
            Assert.Equal(.5f, control.Gain(.5f, mode, .25f, 30));
        }
        float previous = .5f;
        for (int i = 0; i <= 30; i++)
        {
            control.Advance(true);
            float gain = control.Gain(.5f, mode, .25f, 30);
            Assert.InRange(gain, final, previous);
            previous = gain;
        }
        Assert.Equal(final, previous);
        control.Advance(false);
        Assert.Equal(.5f, control.Gain(.5f, mode, .25f, 30));
    }
    [Fact]
    public void ZeroDurationIsImmediateAndSavedMidFadeResumesAtTheSameGain()
    {
        var control = new BusterChargeSoundEnvelope();
        control.Advance(true);
        Assert.Equal(0, control.Gain(.5f, 2, .25f, 0));
        for (int i = 0; i < 12; i++) control.Advance(true);
        var restored = new BusterChargeSoundEnvelope(); restored.Restore(control.Snapshot);
        for (int i = 0; i < 40; i++)
        {
            Assert.Equal(control.Gain(.5f, 1, .25f, 30), restored.Gain(.5f, 1, .25f, 30));
            control.Advance(true); restored.Advance(true);
        }
        restored.Reset(); Assert.Equal(new(-1), restored.Snapshot);
    }
    [Fact]
    public void ALongHoldSaturatesAndInvalidStatesOrMixSettingsAreRejected()
    {
        var c = new BusterChargeSoundEnvelope(); c.Restore(new(1000000)); c.Advance(true);
        Assert.Equal(1000000, c.Snapshot.FullUpdates);
        Assert.Throws<ArgumentException>(() => c.Restore(new(-2)));
        Assert.Throws<ArgumentException>(() => c.Restore(new(1000001)));
        Assert.Throws<ArgumentOutOfRangeException>(() => c.Gain(float.NaN, 1, .25f, 30));
        Assert.Throws<ArgumentOutOfRangeException>(() => c.Gain(.5f, 3, .25f, 30));
        Assert.Throws<ArgumentOutOfRangeException>(() => c.Gain(.5f, 1, 2, 30));
        Assert.Throws<ArgumentOutOfRangeException>(() => c.Gain(.5f, 1, .25f, 601));
    }
}
