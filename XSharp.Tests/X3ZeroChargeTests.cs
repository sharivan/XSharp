using XSharp.Engine.Players;
using Xunit;

namespace XSharp.Tests;

public sealed class X3ZeroChargeTests
{
    [Theory]
    [InlineData(true, false, false, 2)]
    [InlineData(true, true, true, 2)]
    [InlineData(false, false, false, 0)]
    [InlineData(false, true, false, 0)]
    [InlineData(false, true, true, 128)]
    public void TheActiveCharacterSuppliesTheSaberMarker(bool zero, bool arms, bool saber, byte marker)
    {
        var charge = new X3BusterChargeControl();
        SnesBusterChargeControl.Result Step(bool held, bool pressed = false) =>
            zero ? charge.StepZero(held, pressed, false, true, false, 0) :
            charge.Step(held, pressed, false, true, arms, saberOwned: saber);

        for (int tick = 0; tick <= 203; tick++)
        {
            Step(true);
            byte stock = tick < 140 || !zero && !arms ? (byte)0 : tick < 200 ? (byte)1 : (byte)2;
            var state = charge.Snapshot;
            Assert.Equal(stock == 2 ? System.Math.Min(tick, 201) : tick, state.Counter);
            Assert.Equal(tick < 20 ? 2 : tick < 80 ? 4 : 6 + stock * 2, state.Phase);
            Assert.Equal(stock, state.FirstStored);
            Assert.Equal(stock, state.SecondStored);
            Assert.Equal(stock == 2 ? marker : 0, state.SaberStored);
            if (tick == 200 && stock == 2) Assert.Equal(marker == 0 ? 4 : 8, state.PaletteIndex);
            var saved = new X3BusterChargeControl();
            saved.Restore(state, charge.AppliedPaletteIndex);
            Assert.Equal(state, saved.Snapshot);
            charge = saved;
        }
        var release = Step(false);
        Assert.Equal(marker == 0 ? 0 : 12, charge.Snapshot.Phase);
        Assert.Equal(marker, charge.Snapshot.SaberStored);
        if (!zero && !arms) return;
        Assert.Equal(1, release.ArmRequest);
        Assert.Equal(2, charge.ConsumeStored(false));
        Assert.Equal(2, Step(true, true).ArmRequest);
        Assert.Equal(2, charge.ConsumeStored(true));
        Assert.Equal(marker != 0, Step(true, true).SaberRequest);
        Assert.Equal(0, charge.Snapshot.SaberStored);
    }

    [Fact]
    public void ZeroCannotBeRestoredIntoThePreviousGame()
    {
        var x2 = new X2BusterChargeControl();
        var x3 = new X3BusterChargeControl();
        var stock = new SnesBusterChargeControl.State(200, 10, 1, 1, 8, 2, 2, 2);
        Assert.Throws<ArgumentException>(() => x2.Restore(stock));
        Assert.Throws<ArgumentException>(() => x3.Restore(stock with { SaberStored = 3 }));
        x3.Restore(stock);
        Assert.Equal(stock, x3.Snapshot);
    }
}
