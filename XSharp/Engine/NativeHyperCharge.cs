using XSharp.Engine.Content;
using XSharp.Gameplay.X3;

namespace XSharp.Engine;

public abstract partial class BaseEngine
{
    public const string HyperChargeWeaponId = "hyper_charge";
    private bool nativeHyperChargeRegistered;
    internal bool UsesX3ArmChip => PlayerArmorEquipment.Arms is { Game: OriginalGame.X3, Enhanced: true };
    internal bool NativeHyperChargeSelected => nativeHyperChargeRegistered && SelectedSpecialWeapon?.Id == HyperChargeWeaponId;
    private bool HyperCostDiscount => PlayerArmorEquipment.Helmet?.Game == OriginalGame.X3 && PlayerArmorEquipment.Body?.Game == OriginalGame.X3;
    private void PrepareNativeHyperCharge()
    {
        if (specialWeapons.ContainsKey(HyperChargeWeaponId))
            return;
        // Continuous input and delayed costs are handled by Player, rather than
        // the generic pay-on-press special-weapon callback.
        RegisterSpecialWeapon(LoadSpecialWeaponAsset("Profiles/NativeWeapons/x3-hyper-charge.json"), _ => false,
            engine => engine.PrecacheNativeSoundContext(OriginalGame.X3));
        nativeHyperChargeRegistered = true;
    }
    private void SynchronizeHyperCharge()
    {
        if (nativeHyperChargeRegistered && UsesX3ArmChip)
            TryUnlockWeapon(HyperChargeWeaponId);
    }
    internal bool CanEmitHyperShot => !NativeHyperChargeSelected || UsesX3ArmChip && Player?.HyperChargeActive == true && GetWeaponEnergy(HyperChargeWeaponId) > 0;
    internal void SpendHyperShot()
    {
        if (NativeHyperChargeSelected && GameManager?.Context is { } context)
            context.WeaponEnergy[HyperChargeWeaponId] = X3HyperChargeControl.Spend(GetWeaponEnergy(HyperChargeWeaponId), HyperCostDiscount);
    }
    internal byte? AbsorbHyperChargeDamage(int damage)
    {
        if (!nativeHyperChargeRegistered || !UsesX3ArmChip || GameManager?.Context is not { } context || !context.WeaponEnergy.ContainsKey(HyperChargeWeaponId))
            return null;
        var result = X3HyperChargeControl.Absorb(GetWeaponEnergy(HyperChargeWeaponId), damage, true, Player?.HyperChargeActive == true);
        context.WeaponEnergy[HyperChargeWeaponId] = result.Energy;
        return result.Sound;
    }
}
