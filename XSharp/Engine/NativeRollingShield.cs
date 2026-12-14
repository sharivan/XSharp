using System.Linq;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Players;

namespace XSharp.Engine;

public abstract partial class BaseEngine
{
    public const string RollingShieldWeaponId = "rolling_shield";
    internal const string RollingShieldSheet = "X1 Rolling Shield";

    private void PrepareNativeRollingShield()
    {
        const string profile = "Profiles/X1/rolling-shield.json";
        if (specialWeapons.ContainsKey(RollingShieldWeaponId) || !AssetExistsForPrecache(profile)) return;
        RegisterSpecialWeapon(LoadSpecialWeaponAsset(profile), new SpecialWeaponController(
            p => FireRollingShield(p, false), e => e.PrecacheEntityAssets<X1RollingShieldWeapon>())
            { ChargedFire = p => FireRollingShield(p, true) });
    }

    private bool FireRollingShield(Player player, bool charged)
    {
        if (player == null || player.Dying || player.NoClip || player.IsCaptured || player.MountedVehicle != null ||
            ActivePlayerWeapons(player).OfType<X1RollingShieldWeapon>().Any()) return false;
        var direction = player.WallSliding ? player.Direction.Oposite() : player.Direction;
        var origin = charged ? player.Origin : X1ShotgunIceControl.Muzzle(player.Origin, player.X1ArmGunPose / 2, direction == Direction.RIGHT);
        var pool = UseOriginalObjectSlots ? SnesObjectPoolController.GetOrCreate(this, 0x1228, 64, 8) : null;
        if (Entities.Count >= Consts.MAX_ENTITIES || pool?.Pool.HasFree == false) return false;
        X1RollingShieldWeapon shot = Entities.Create<X1RollingShieldWeapon>(new
        {
            PlayerOwner = player, Origin = origin, InitialDirection = direction, Charged = charged,
            InventoryFamily = RollingShieldWeaponId
        });
        if (pool != null)
        {
            if (!pool.TryReserveUntilDeath(shot, out var slot)) { shot.Kill(); return false; }
            shot.NativeSlot = slot;
        }
        shot.Spawn();
        PlayNativeSound(OriginalGame.X1, charged ? X1RollingShieldData.ChargeSound : X1RollingShieldData.LaunchSound,
            "Rolling Shield", "Player");
        return true;
    }

    internal void PrecacheRollingShieldArt()
    {
        CapsuleAtlasPresentation.Precache(this, "RollingShieldX1", RollingShieldSheet, 0x48, 16, game: "X1", category: "Weapons");
        PrecacheNativeWeaponPlayerPalette("Weapons/X1/RollingShieldX1.json", "X1 Rolling Shield Player");
    }
}
