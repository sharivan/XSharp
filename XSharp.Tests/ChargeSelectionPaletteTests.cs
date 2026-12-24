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
        Assert.Equal(specialIndex == 4 ? "chargeLevel4Palette" : engine.NormalPlayerPalette, player.PaletteName);
        TickOnlyWeaponInput(player, Keys.SHOT);
        updateEffects.Invoke(player, null);
        Assert.Equal(specialIndex == 4 ? engine.NormalPlayerPalette : "chargeLevel4Palette", player.PaletteName);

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
