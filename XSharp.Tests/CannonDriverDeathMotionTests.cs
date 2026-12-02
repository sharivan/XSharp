using XSharp.Enemies.X2;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed class CannonDriverDeathMotionTests
{
    [Fact]
    public void InitializationReplacesOnlyTheFieldsOwnedByTheNativeDeathInitializer()
    {
        var death = new CannonDriverDeathMotion((100.5, 200.25), 0, 1, 20);
        Assert.Equal(1, death.Fade);
        Assert.Equal(20, death.FadeStep);
        death.Advance(0, () => throw new InvalidOperationException(), _ => Assert.Fail("Initializer allocated an effect."), _ => Assert.Fail("Initializer queued audio."));
        Assert.Equal(2, death.State);
        Assert.Equal(175, death.Timer);
        Assert.Equal(0, death.Fade);
        Assert.Equal(16, death.FadeStep);
        Assert.False(death.RequestsDraw);
        Assert.False(death.RequestsDrop);
    }

    [Fact]
    public void VoiceSelectionPrecedesTheTwoPositionDrawsAndDoesNotDependOnAllocation()
    {
        var death = new CannonDriverDeathMotion((100.5, 200.25), 0, 0, 0);
        death.Advance(1, () => 0, _ => { }, _ => { });
        var order = new List<string>();
        ushort[] values = [1, 2, 3];
        int i = 0;
        Vector requested = Vector.NULL_VECTOR;
        death.Advance(16, () => { order.Add("rng"); return values[i++]; }, p => { requested = p; order.Add("effect"); }, cue => order.Add("cue" + cue));
        Assert.Equal(new[] { "rng", "cue38", "rng", "rng", "effect" }, order);
        Assert.Equal(new Vector(71, 172), requested);
        Assert.Equal(174, death.Timer);
        Assert.True(death.RequestsDraw);
    }

    [Fact]
    public void EightUpdateEffectAndSixteenUpdateSoundSchedulesAreIndependent()
    {
        var death = new CannonDriverDeathMotion((100, 200), 0, 0, 0);
        death.Advance(0, () => 0, _ => { }, _ => { });
        int draws = 0, effects = 0, sounds = 0;
        death.Advance(8, () => { draws++; return 0; }, _ => effects++, _ => sounds++);
        Assert.Equal(2, draws);
        Assert.Equal(1, effects);
        Assert.Equal(0, sounds);
        death.Advance(9, () => throw new InvalidOperationException(), _ => Assert.Fail("Unscheduled effect."), _ => Assert.Fail("Unscheduled sound."));
        Assert.Equal(173, death.Timer);
    }

    [Fact]
    public void FadeLasts175UpdatesAndTheDropIsRequestedOnlyOnce()
    {
        var death = new CannonDriverDeathMotion((100, 200), 0, 0, 0);
        death.Advance(126, () => 0, _ => { }, _ => { });
        int draws = 0, visible = 0;
        for (int tick = 127; tick < 302; tick++)
        {
            death.Advance(unchecked((byte) tick), () => { draws++; return 0; }, _ => { }, _ => { });
            if (death.RequestsDraw)
                visible++;
            if (tick < 301)
                Assert.False(death.Finished);
        }
        Assert.True(death.Finished);
        Assert.True(death.RequestsDrop);
        Assert.False(death.RequestsDraw);
        Assert.Equal(55, draws);
        Assert.Equal(126, visible);
        Assert.Equal(208, death.FadeStep);
        death.Advance(46, () => throw new InvalidOperationException(), _ => { }, _ => { });
        Assert.False(death.RequestsDrop);
    }

    [Fact]
    public void OffscreenRemovalUsesTheImmediateEndBranchWithoutStartingTheFade()
    {
        var death = new CannonDriverDeathMotion((100, 200), 0, 1, 20, culled: true);
        death.Advance(0, () => throw new InvalidOperationException(), _ => Assert.Fail("Culling allocated an effect."), _ => Assert.Fail("Culling queued audio."));
        Assert.True(death.Finished);
        Assert.True(death.RequestsDrop);
        Assert.Equal(4, death.State);
        Assert.False(death.RequestsDraw);
    }
}
