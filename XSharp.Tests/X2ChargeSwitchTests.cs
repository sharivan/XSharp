using System.Globalization;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Players;
using XSharp.Gameplay;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    // CPU visits from tools/parity/test_x2_bank08_charge_switch.py. Source 2
    // remains on the first special with no shoulder edge as a control.
    [Theory]
    [InlineData(0, 19)]
    [InlineData(0, 20)]
    [InlineData(0, 49)]
    [InlineData(0, 79)]
    [InlineData(0, 80)]
    [InlineData(0, 99)]
    [InlineData(0, 139)]
    [InlineData(0, 140)]
    [InlineData(0, 199)]
    [InlineData(0, 200)]
    [InlineData(2, 49)]
    [InlineData(2, 99)]
    [InlineData(2, 140)]
    [InlineData(2, 200)]
    [InlineData(4, 49)]
    [InlineData(4, 99)]
    [InlineData(4, 140)]
    [InlineData(4, 200)]
    public void X2HeldChargeSwitchMatchesNativeVisits(int source, int count)
    {
        string path = Path.Combine(AppContext.BaseDirectory, "Fixtures", "X2", "native-charge-switch.csv");
        string key = $"chargeswitch-{source}-{count},";
        var rows = File.ReadLines(path)
            .Where(line => line.StartsWith(key, StringComparison.Ordinal))
            .Select(line => line.Split(',').Skip(1).Take(10)
                .Select(value => byte.Parse(value, CultureInfo.InvariantCulture)).ToArray())
            .ToArray();
        Assert.Equal(8, rows.Length);

        var shots = new List<bool>();
        var player = ChargeSwitchPlayer(OriginalGame.X2, shots.Add);
        Assert.True(engine.PreserveChargeOnWeaponSwitch);
        if (source != 0)
            Assert.True(engine.TrySelectWeapon(source == 2 ? "charge-a" : "charge-b"));
        // First held visit arms the clock, then each held visit increments it.
        for (int tick = 0; tick <= count; tick++)
            TickOnlyWeaponInput(player, Keys.SHOT);

        for (int visit = 0; visit < rows.Length; visit++)
        {
            if (visit > 0)
            {
                var keys = visit == 7 ? Keys.NONE : Keys.SHOT;
                if (visit == 1)
                    keys |= source switch { 0 => Keys.RWS, 4 => Keys.LWS, _ => Keys.NONE };
                TickOnlyWeaponInput(player, keys);
            }
            var row = rows[visit];
            Assert.Equal(visit, row[0]);
            int selected = engine.SelectedSpecialWeapon?.Id switch
            {
                null => 0, "charge-a" => 2, "charge-b" => 4, _ => -1
            };
            Assert.Equal(row[1], selected);
            var expected = new SnesBusterChargeControl.State(row[2], row[3], row[4], row[5], row[6], row[7], row[8]);
            Assert.True(expected == player.NativeBusterChargeState,
                $"Visit {visit}: expected {expected}, observed {player.NativeBusterChargeState}");
            int release = shots.Count == 0 ? 0 : Assert.Single(shots) ? 2 : 1;
            Assert.Equal(row[9], release);
            Assert.False(player.NativeArmFiringState.Active);
        }
    }

    [Theory]
    [InlineData(OriginalGame.X2, 0, 0, 2)]
    [InlineData(OriginalGame.X3, 4, 1, 2)]
    public void SpecialSelectionAppliesTheGameSpecificBlinkRuleBeforeTicking(
        OriginalGame game, byte level, byte timer, byte selector)
    {
        var player = ChargeSwitchPlayer(game, _ => Assert.Fail("Selection fired a shot."));
        player.RestoreNativeBusterCharge(new(49, 4, 4, 1, 2));
        Assert.True(engine.TrySelectWeapon("charge-a"));
        Assert.Equal(new SnesBusterChargeControl.State(49, 4, level, timer, selector), player.NativeBusterChargeState);
        Assert.Equal(SnesChargePalette.Normal, player.AppliedChargePalette);
        TickOnlyWeaponInput(player, Keys.SHOT);
        Assert.Equal(game == OriginalGame.X2
            ? new SnesBusterChargeControl.State(50, 4, 0, 0, 2)
            : new SnesBusterChargeControl.State(50, 4, 4, 2, 0), player.NativeBusterChargeState);
    }

    [Theory]
    [InlineData(Keys.LWS)]
    [InlineData(Keys.LWS | Keys.RWS)]
    public void X2ReturningToBusterBypassesTheSpecialReset(Keys edge)
    {
        var player = ChargeSwitchPlayer(OriginalGame.X2, _ => Assert.Fail("Selection fired a shot."));
        Assert.True(engine.TrySelectWeapon("charge-a"));
        player.RestoreNativeBusterCharge(new(49, 4, 4, 1, 2));
        TickOnlyWeaponInput(player, Keys.SHOT | edge);
        Assert.Null(engine.SelectedSpecialWeapon);
        Assert.Equal(new SnesBusterChargeControl.State(50, 4, 4, 2, 0), player.NativeBusterChargeState);
    }

    [Fact]
    public void X2SelectionClearsASecondMarkerEvenDuringANewHold()
    {
        var player = ChargeSwitchPlayer(OriginalGame.X2, _ => Assert.Fail("Selection fired a shot."));
        player.RestoreNativeBusterCharge(new(2, 2, 1, 1, 4, 0, 2));
        TickOnlyWeaponInput(player, Keys.SHOT | Keys.RWS);
        Assert.Equal("charge-a", engine.SelectedSpecialWeapon?.Id);
        Assert.Equal(new SnesBusterChargeControl.State(3, 2, 0, 0, 4), player.NativeBusterChargeState);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void X2IdleSelectionChecksTheFirstMarkerBeforeAdvancingTheBlink(bool preserve)
    {
        var player = ChargeSwitchPlayer(OriginalGame.X2, _ => Assert.Fail("Selection fired a shot."));
        engine.PreserveChargeOnWeaponSwitch = preserve;
        player.RestoreNativeBusterCharge(new(140, 0, 1, 2, 6, 1, 1));
        TickOnlyWeaponInput(player, Keys.RWS);
        Assert.Equal("charge-a", engine.SelectedSpecialWeapon?.Id);
        Assert.Equal(preserve ? new SnesBusterChargeControl.State(140, 0, 1, 1, 6, 1, 1) : default,
            player.NativeBusterChargeState);
        Assert.False(player.NativeArmFiringState.Active);
    }

    [Fact]
    public void X2ChargeSwitchCancelsAnArmFiringAnimationAlreadyStarted()
    {
        var player = ChargeSwitchPlayer(OriginalGame.X2, _ => Assert.Fail("Selection fired a shot."));
        player.RestoreNativeBusterCharge(new(150, 8, 1, 2, 4, 1, 1));
        TickOnlyWeaponInput(player, Keys.NONE);
        Assert.True(player.NativeArmFiringState.Active);
        Assert.True(engine.TrySelectWeapon("charge-a"));
        Assert.False(player.NativeArmFiringState.Active);
        Assert.Equal(default, player.NativeBusterChargeState);
    }

    [Fact]
    public void X2ChargeSwitchPreservesBothMarkerBytesWithoutDerivingThemFromThePhase()
    {
        var player = ChargeSwitchPlayer(OriginalGame.X2, _ => Assert.Fail("Selection fired a shot."));
        // Probe the +8E gate with distinguishable markers through both routes.
        var state = new SnesBusterChargeControl.State(140, 8, 1, 2, 6, 1, 2);
        player.RestoreNativeBusterCharge(state);
        Assert.True(engine.TrySelectWeapon("charge-a"));
        Assert.Equal(state, player.NativeBusterChargeState);
        Assert.True(engine.TrySelectWeapon("charge-b"));
        Assert.Equal(state, player.NativeBusterChargeState);
        Assert.True(engine.TrySelectWeapon(null!));
        Assert.Equal(state, player.NativeBusterChargeState);
        TickOnlyWeaponInput(player, Keys.SHOT);
        Assert.Equal(state with { Counter = 141, PaletteTimer = 1 }, player.NativeBusterChargeState);
    }
}
