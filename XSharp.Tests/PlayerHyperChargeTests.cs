using System.Reflection;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Games;
using XSharp.Engine.Sound;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    private Probe HyperPlayer(bool discount = false)
    {
        var player = PrepareEquippedX3Arms();
        engine.PrepareNativeArmorWeapons();
        engine.EquipArmor(ArmorParts.Arms, new(OriginalGame.X3, true));
        if (discount)
        {
            engine.EquipArmor(ArmorParts.Helmet, new(OriginalGame.X3));
            engine.EquipArmor(ArmorParts.Body, new(OriginalGame.X3));
        }
        Assert.True(engine.TrySelectWeapon(BaseEngine.HyperChargeWeaponId));
        return player;
    }

    [Theory]
    [InlineData(false, 1024)]
    [InlineData(true, 512)]
    public void HyperUsesActualArmPosesAndPaysOnlyWhenTheProjectileIsAllocated(bool discount, int cost)
    {
        var player = HyperPlayer(discount);
        engine.TrySetWeaponEnergy(BaseEngine.HyperChargeWeaponId, 7168);
        TickOnlyWeaponInput(player, Keys.NONE);
        Assert.True(player.HyperChargeActive);
        TickOnlyWeaponInput(player, Keys.SHOT);
        Assert.True(player.NativeArmFiringState.Active);
        Assert.Empty(engine.Entities.OfType<X3ArmOrbWeapon>());
        Assert.Equal(7168, engine.GetWeaponEnergy(BaseEngine.HyperChargeWeaponId));
        for (int i = 0; i < 8; i++)
            TickOnlyWeaponInput(player, Keys.NONE);
        Assert.Single(engine.Entities.OfType<X3ArmOrbWeapon>());
        Assert.Equal(7168 - cost, engine.GetWeaponEnergy(BaseEngine.HyperChargeWeaponId));
        Assert.Equal(2, player.NativeBusterChargeState.SecondStored);
        Assert.True(engine.TrySelectWeapon(null!));
        Assert.False(player.HyperChargeActive);
        Assert.Equal(default, player.NativeBusterChargeState);
        engine.TrySelectWeapon(BaseEngine.HyperChargeWeaponId);
        TickOnlyWeaponInput(player, Keys.SHOT);
        Assert.False(player.HyperChargeActive);
        Assert.Equal(7168 - cost, engine.GetWeaponEnergy(BaseEngine.HyperChargeWeaponId));
    }

    [Fact]
    public void HyperSaveRestoreAndPartChangesKeepTheModeAndChargeClocksConsistent()
    {
        var player = HyperPlayer();
        engine.TrySetWeaponEnergy(BaseEngine.HyperChargeWeaponId, 7168);
        TickOnlyWeaponInput(player, Keys.NONE);
        TickOnlyWeaponInput(player, Keys.SHOT);
        const BindingFlags hidden = BindingFlags.Instance | BindingFlags.NonPublic;
        var capture = typeof(BaseEngine).GetMethod("CapturePlayerBusterRuntime", hidden)!;
        var restore = typeof(BaseEngine).GetMethod("RestorePlayerBusterRuntime", hidden)!;
        string json = (string) capture.Invoke(engine, null)!;
        var mode = player.HyperChargeState;
        var charge = player.NativeBusterChargeState;
        var firing = player.NativeArmFiringState;
        restore.Invoke(engine, [null]);
        Assert.False(player.HyperChargeActive);
        restore.Invoke(engine, [json]);
        Assert.Equal(mode, player.HyperChargeState);
        Assert.Equal(charge, player.NativeBusterChargeState);
        Assert.Equal(firing, player.NativeArmFiringState);
        var invalid = System.Text.Json.Nodes.JsonNode.Parse(json)!;
        invalid["Hyper"]!["Phase"] = 1;
        Assert.Throws<TargetInvocationException>(() => restore.Invoke(engine, [invalid.ToJsonString()]));
        Assert.Equal(mode, player.HyperChargeState);
        Assert.Equal(charge, player.NativeBusterChargeState);
        Assert.Equal(firing, player.NativeArmFiringState);
        player.ResumeHyperChargeMenu();
        Assert.Equal(6, player.HyperChargeState.Phase);
        Assert.Equal(charge.FirstStored, player.NativeBusterChargeState.FirstStored);
        Assert.Equal(0, player.NativeBusterChargeState.PaletteLevel);
        TickOnlyWeaponInput(player, Keys.NONE);
        Assert.Equal(4, player.NativeBusterChargeState.PaletteLevel);
        engine.EquipArmor(ArmorParts.Arms, new(OriginalGame.X3));
        Assert.False(player.HyperChargeActive);
        Assert.Throws<TargetInvocationException>(() => restore.Invoke(engine, [json]));
    }

    [Fact]
    public void HyperReadyModeAcceptsHeldShotWithoutRequiringAnotherPressedEdge()
    {
        var player = HyperPlayer();
        engine.TrySetWeaponEnergy(BaseEngine.HyperChargeWeaponId, 7168);
        TickOnlyWeaponInput(player, Keys.SHOT);
        Assert.True(player.HyperChargeActive);
        Assert.False(player.NativeArmFiringState.Active);
        TickOnlyWeaponInput(player, Keys.SHOT);
        Assert.True(player.NativeArmFiringState.Active);
    }

    [Fact]
    public void EnteringAnUnchargedHyperModeCannotSpendAnInheritedNormalBusterStock()
    {
        var player = HyperPlayer();
        engine.TrySelectWeapon(null!);
        player.RestoreNativeBusterCharge(new(201, 10, 1, 1, 4, 2, 2));
        engine.TrySetWeaponEnergy(BaseEngine.HyperChargeWeaponId, 1024);
        engine.TrySelectWeapon(BaseEngine.HyperChargeWeaponId);
        Assert.Equal(default, player.NativeBusterChargeState);
        TickOnlyWeaponInput(player, Keys.SHOT);
        Assert.False(player.HyperChargeActive);
        Assert.False(player.NativeArmFiringState.Active);
        Assert.False(engine.CanEmitHyperShot);
        Assert.Equal(1024, engine.GetWeaponEnergy(BaseEngine.HyperChargeWeaponId));
    }

    [Fact]
    public void HyperAcceptedDamageChargesFromTheRawHitBeforeBodyReductionAndUsesTheAbsorptionCue()
    {
        var player = HyperPlayer(true);
        player.EnableDamage();
        player.KnockPlayerOnHurt = false;
        var cues = new List<NativeSoundRequest>();
        engine.NativeSoundRequested += cues.Add;
        var health = player.Health;
        player.Hurt(player, 8);
        Assert.Equal(health - 4, player.Health);
        Assert.Equal(512, engine.GetWeaponEnergy(BaseEngine.HyperChargeWeaponId));
        Assert.Contains(cues, cue => cue.Game == OriginalGame.X3 && cue.Command == 14);
    }
}
