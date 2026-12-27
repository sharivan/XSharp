using System.Reflection;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Games;
using XSharp.Engine.Players;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    [Fact]
    public void X1LastArmChargeUpdateDisplaysThePreviousProgramBeforeTheNewLevel()
    {
        var player = PrepareEquippedX3Arms("x1-strict");
        engine.EquipArmor(ArmorParts.Arms, new(OriginalGame.X1));
        player.PushKeys(Keys.SHOT);
        player.RestoreX1BusterCharge(new(2, 4, 2, 1, 0, true));
        var update = typeof(Player).GetMethod("UpdateX1ChargeEffects", BindingFlags.Instance | BindingFlags.NonPublic)!;
        foreach (string expected in new[] { "chargeLevel1Palette", "chargeLevel2Palette",
            "chargeLevel2Palette", engine.NormalPlayerPalette })
        {
            TickOnlyWeaponInput(player, Keys.SHOT);
            update.Invoke(player, null);
            Assert.Equal(expected, player.PaletteName);
        }
    }

    [Theory]
    [InlineData(OriginalGame.X2, 4, "chargeLevel2Palette")]
    [InlineData(OriginalGame.X3, 12, "chargeLevel2Palette")]
    [InlineData(OriginalGame.X3, 4, "chargeLevel4Palette")]
    public void StockedShotAppliesTheRequestedPaletteBeforeAdvancingItsSelector(
        OriginalGame game, byte selector, string expected)
    {
        var player = ChargeSwitchPlayer(game, _ => Assert.Fail("Unexpected shot."));
        var update = typeof(Player).GetMethod("UpdateBusterChargeEffects", BindingFlags.Instance | BindingFlags.NonPublic)!;
        player.RestoreNativeBusterCharge(new(200, 0, 1, 1, selector, 0, 2));
        for (int i = 0; i < 5; i++)
        {
            TickOnlyWeaponInput(player, Keys.NONE);
            update.Invoke(player, null);
            bool bright = i % 4 < 2;
            Assert.Equal(bright ? selector ^ 2 : selector, player.NativeBusterChargeState.PaletteIndex);
            Assert.Equal(2 - i % 2, player.NativeBusterChargeState.PaletteTimer);
            Assert.Equal(bright ? expected : engine.NormalPlayerPalette, player.PaletteName);
        }
    }

    [Theory]
    [InlineData(OriginalGame.X2, 1, 0, 4)]
    [InlineData(OriginalGame.X3, 2, 2, 12)]
    public void ChargeTransitionKeepsTheCurrentProgramUntilTheNextRefreshEvenAfterSave(
        OriginalGame game, byte timer, byte selector, byte next)
    {
        // Moth (begin with neons) 329..331 and Frost Shield 821..823.
        var player = ChargeSwitchPlayer(game, _ => Assert.Fail("Unexpected shot."));
        Assert.True(engine.TrySelectWeapon("charge-a"));
        player.RestoreNativeBusterCharge(new(139, 6, 2, timer, selector));
        const BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic;
        var update = typeof(Player).GetMethod("UpdateBusterChargeEffects", flags)!;
        TickOnlyWeaponInput(player, Keys.SHOT);
        update.Invoke(player, null);
        Assert.Equal(next, player.NativeBusterChargeState.PaletteIndex);
        Assert.Equal("chargeLevel1Palette", player.PaletteName);
        string saved = (string) typeof(BaseEngine).GetMethod("CapturePlayerBusterRuntime", flags)!.Invoke(engine, null)!;
        TickOnlyWeaponInput(player, Keys.SHOT);
        update.Invoke(player, null);
        Assert.Equal("chargeLevel2Palette", player.PaletteName);
        typeof(BaseEngine).GetMethod("RestorePlayerBusterRuntime", flags)!.Invoke(engine, [saved]);
        update.Invoke(player, null);
        Assert.Equal("chargeLevel1Palette", player.PaletteName);
        TickOnlyWeaponInput(player, Keys.SHOT);
        update.Invoke(player, null);
        Assert.Equal("chargeLevel2Palette", player.PaletteName);
    }

    [Fact]
    public void X2SelectionCanDisplayTheNewWeaponsNormalColorsWhileTheSelectorStillSaysSix()
    {
        var player = ChargeSwitchPlayer(OriginalGame.X2, _ => Assert.Fail("Unexpected shot."));
        Assert.True(engine.TrySelectWeapon("charge-a"));
        player.RestoreNativeBusterCharge(new(193, 8, 1, 2, 6, 1, 1));
        Assert.True(engine.TrySelectWeapon("charge-b"));
        var update = typeof(Player).GetMethod("UpdateBusterChargeEffects", BindingFlags.Instance | BindingFlags.NonPublic)!;
        // Moth (reaching the capsule) 117..120, selector 6,4,4,6.
        for (int tick = 0; tick < 4; tick++)
        {
            TickOnlyWeaponInput(player, Keys.SHOT);
            update.Invoke(player, null);
            Assert.Equal(tick == 3 ? "chargeLevel2Palette" : engine.NormalPlayerPalette, player.PaletteName);
        }
    }

    [Theory]
    [InlineData(8, 4)]
    [InlineData(10, 6)]
    public void ChargeSelectionPaletteTracksTheSelectedWeaponThroughBothSaberBlinkPhases(byte saberIndex, byte specialIndex)
    {
        var shots = new List<bool>();
        var player = ChargeSwitchPlayer(OriginalGame.X3, shots.Add);
        const BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic;
        var names = (Dictionary<string, int>)typeof(BaseEngine).GetField("spriteSheetsByName", flags)!.GetValue(engine)!;
        names[BaseEngine.SaberPlayerSheet] = names["X"];
        engine.PlayerHasZSaber = true;
        Assert.True(engine.SaberPrepared);
        var updateEffects = typeof(Player).GetMethod("UpdateBusterChargeEffects", flags)!;
        player.RestoreNativeBusterCharge(new(201, 10, 1, 2, saberIndex, 2, 2, 128));

        Assert.True(engine.TrySelectWeapon("charge-a"));
        Assert.Equal(engine.NormalPlayerPalette, player.PaletteName);
        Assert.Equal(new SnesBusterChargeControl.State(201, 10, 1, 2, specialIndex), player.NativeBusterChargeState);
        TickOnlyWeaponInput(player, Keys.SHOT);
        updateEffects.Invoke(player, null);
        Assert.Equal(engine.NormalPlayerPalette, player.PaletteName);
        TickOnlyWeaponInput(player, Keys.SHOT);
        updateEffects.Invoke(player, null);
        Assert.Equal(specialIndex == 4 ? "chargeLevel4Palette" : engine.NormalPlayerPalette, player.PaletteName);

        Assert.True(engine.TrySelectWeaponFromShoulder(null!));
        Assert.Equal(new SnesBusterChargeControl.State(201, 10, 1, 2, (byte)(saberIndex ^ 2), 2, 2, 128),
            player.NativeBusterChargeState);
        Assert.Empty(shots);
    }

    [Theory]
    [InlineData(OriginalGame.X3)]
    [InlineData(OriginalGame.X2)]
    public void ChargeSelectionPaletteRequiresPreparedSaberResourcesWhenReturningToX3Arms(OriginalGame specialGame)
    {
        var player = ChargeSwitchPlayer(specialGame, _ => { });
        engine.EquipArmor(ArmorParts.Arms, new(OriginalGame.X3));
        engine.PlayerHasZSaber = true;
        Assert.False(engine.SaberPrepared);
        Assert.True(engine.TrySelectWeapon("charge-a"));
        player.RestoreNativeBusterCharge(new(200, 10, 1, 2, 4));

        Assert.True(engine.TrySelectWeapon(null!));
        var state = player.NativeBusterChargeState;
        Assert.Equal(200, state.Counter);
        Assert.Equal(10, state.Phase);
        Assert.Equal(2, state.FirstStored);
        Assert.Equal(2, state.SecondStored);
        Assert.Equal(0, state.SaberStored);
        Assert.Equal(4, state.PaletteIndex);
    }
}
