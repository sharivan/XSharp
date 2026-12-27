using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Players;
using XSharp.Gameplay;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    [Theory]
    [InlineData(true, 12, 12)]
    [InlineData(true, 0, 0)]
    [InlineData(true, 14, 14)]
    [InlineData(false, 12, 0)]
    public void X3IdleReturnToBusterPreservesTheInactiveSelectorOnlyWhenEnabled(
        bool preserve, byte selector, byte expected)
    {
        // Catfish Stage (neons to heart tank) 79..83 and Tornado Fang 1949.
        var player = ChargeSwitchPlayer(OriginalGame.X3, _ => Assert.Fail("Selection fired a shot."));
        Assert.True(engine.TrySelectWeapon("charge-a"));
        engine.PreserveChargeOnWeaponSwitch = preserve;
        player.RestoreNativeBusterCharge(new(0, 0, 0, 0, selector));
        TickOnlyWeaponInput(player, Keys.LWS | Keys.RWS);
        Assert.Null(engine.SelectedSpecialWeapon);
        Assert.Equal(new SnesBusterChargeControl.State(0, 0, 0, 0, expected), player.NativeBusterChargeState);
        Assert.Equal(SnesChargePalette.Normal, player.AppliedChargePalette);
        Assert.False(player.BusterChargeSoundActive);
        Assert.False(player.NativeArmFiringState.Active);

        TickOnlyWeaponInput(player, Keys.NONE);
        player.PushKeys(Keys.SHOT);
        TickOnlyWeaponInput(player, Keys.SHOT);
        Assert.Equal(new SnesBusterChargeControl.State(0, 2, 0, 0, expected), player.NativeBusterChargeState);
        TickOnlyWeaponInput(player, Keys.SHOT);
        Assert.Equal(new SnesBusterChargeControl.State(1, 2, 0, 0, expected), player.NativeBusterChargeState);
    }

    [Theory]
    [InlineData(true, false, 12)]
    [InlineData(true, true, 12)]
    [InlineData(false, true, 0)]
    public void X3IdleSpecialSelectionPrimesTheSelectorWithoutActivatingThePalette(
        bool preserve, bool secondStock, byte selector)
    {
        // Catfish opening 446/458 and Frost Shield 1219. A lone second
        // marker is discarded on entry and the ordinary colors stay visible.
        var player = ChargeSwitchPlayer(OriginalGame.X3, _ => Assert.Fail("Selection fired a shot."));
        engine.PreserveChargeOnWeaponSwitch = preserve;
        player.RestoreNativeBusterCharge(secondStock ? new(0, 0, 1, 1, 6, 0, 2) : default);
        TickOnlyWeaponInput(player, Keys.RWS);
        Assert.Equal("charge-a", engine.SelectedSpecialWeapon?.Id);
        var expected = new SnesBusterChargeControl.State(0, 0, 0, 0, selector);
        Assert.Equal(expected, player.NativeBusterChargeState);
        Assert.Equal(SnesChargePalette.Normal, player.AppliedChargePalette);
        Assert.False(player.BusterChargeSoundActive);
        Assert.True(engine.TrySelectWeapon("charge-b"));
        Assert.Equal(expected, player.NativeBusterChargeState);
    }
}
