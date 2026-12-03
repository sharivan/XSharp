using XSharp.Gameplay.X1;
using XSharp.Serialization;
using Xunit;

namespace XSharp.Tests;

/// <summary>Static-ROM branch/boundary checks; not original-emulator trace parity.</summary>
public sealed class X1BusterChargeTests
{
    [Theory]
    [InlineData(20, false, 0)] [InlineData(21, false, 2)]
    [InlineData(80, false, 2)] [InlineData(81, false, 8)]
    [InlineData(140, true, 8)] [InlineData(141, true, 4)]
    public void RelaxedClockUsesX2X3ThresholdsButKeepsX1ProjectileRequests(int held, bool arms, byte request)
    {
        var control = new X1BusterChargeControl();
        for (int i = 0; i < held; i++) control.Step(true, arms, originalTiming: false);
        Assert.Equal(request, control.Step(false, arms, originalTiming: false).WeaponRequest);
        Assert.False(control.Charging);
    }

    [Theory]
    [InlineData(30, false, 0)]
    [InlineData(31, false, 2)]
    [InlineData(100, false, 2)]
    [InlineData(101, false, 8)]
    [InlineData(178, true, 8)]
    [InlineData(179, true, 4)]
    [InlineData(300, true, 4)]
    [InlineData(300, false, 8)]
    public void CountdownBoundariesSelectX1RequestsRatherThanX2StoredShots(int held, bool arms, byte request)
    {
        var control = new X1BusterChargeControl();
        for (int i = 0; i < held; i++)
            control.Step(true, arms);
        var result = control.Step(false, arms);
        Assert.Equal(request, result.WeaponRequest);
        Assert.Equal(held >= 31, result.StopSound);
        Assert.False(control.Charging);
        Assert.Equal(0, control.Snapshot.PaletteLevel);
    }

    [Fact]
    public void VisibleChargeEntryFallsThroughAndStartsX1SoundOnlyOnce()
    {
        var control = new X1BusterChargeControl();
        int starts = 0;
        for (int i = 0; i < 31; i++)
            if (control.Step(true, true).StartSound)
                starts++;
        Assert.Equal(1, starts);
        Assert.Equal(new X1BusterChargeControl.State(149, 4, 3, 3, 0, true), control.Snapshot);
        Assert.False(control.Step(true, true).StartSound);
        Assert.Equal(148, control.Snapshot.Countdown);
    }

    [Fact]
    public void FrozenGatePrecedesPaletteButControlLockFollowsIt()
    {
        var control = new X1BusterChargeControl();
        var initial = new X1BusterChargeControl.State(70, 4, 2, 1, 0, true);
        control.Restore(initial);
        control.Step(true, true, frozen: true);
        Assert.Equal(initial, control.Snapshot);
        control.Step(true, true, controlLocked: true);
        Assert.Equal(initial with
        {
            PaletteTimer = 2,
            PaletteIndex = 2
        }, control.Snapshot);
        control.Restore(initial);
        control.Step(true, true, controlLocked: true, visible: false);
        Assert.Equal(initial, control.Snapshot);
    }

    [Fact]
    public void RejectedEmissionConsumesChargeAndCancellationRetainsTheNativeCountdown()
    {
        var control = new X1BusterChargeControl();
        control.Restore(new(1, 4, 1, 1, 4, true));
        var result = control.Step(false, true, canEmit: false);
        Assert.Equal(0, result.WeaponRequest);
        Assert.True(result.StopSound);
        Assert.False(control.Charging);
        control.Restore(new(17, 4, 2, 2, 0, true));
        result = control.Step(true, true, cancelled: true);
        Assert.True(result.StopSound);
        Assert.False(result.RestorePalette);
        Assert.Equal(new X1BusterChargeControl.State(17, 0, 0, 0, 0, false), control.Snapshot);
    }

    [Fact]
    public void IndependentControllerSerializesWithoutAHostOrDevice()
    {
        var control = new X1BusterChargeControl();
        for (int i = 0; i < 112; i++)
            control.Step(true, true);
        using var stream = new MemoryStream();
        using var serializer = new BinarySerializer(stream);
        serializer.WriteObject(control);
        stream.Position = 0;
        var restored = (X1BusterChargeControl) serializer.ReadObject();
        for (int i = 0; i < 90; i++)
        {
            Assert.Equal(control.Step(true, true), restored.Step(true, true));
            Assert.Equal(control.Snapshot, restored.Snapshot);
        }
        Assert.Equal(control.Step(false, true), restored.Step(false, true));
        Assert.Throws<ArgumentException>(() => restored.Restore(new(181, 2, 0, 0, 0, false)));
    }
}
