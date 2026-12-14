using System.Linq;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Players;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine;

public abstract partial class BaseEngine
{
    public const string ChameleonStingWeaponId = "chameleon_sting";
    internal const string ChameleonStingSheet = "X1 Chameleon Sting";

    private void PrepareNativeChameleonSting()
    {
        const string profile = "Profiles/X1/chameleon-sting.json";
        if (specialWeapons.ContainsKey(ChameleonStingWeaponId) || !AssetExistsForPrecache(profile)) return;
        RegisterSpecialWeapon(LoadSpecialWeaponAsset(profile), new SpecialWeaponController(
            p => FireSting(p, false), e => e.PrecacheEntityAssets<X1ChameleonStingWeapon>())
            { ChargedFire = p => FireSting(p, true) });
    }

    private bool FireSting(Player player, bool charged)
    {
        if (player == null || player.Dying || player.NoClip || player.IsCaptured || player.MountedVehicle != null ||
            ActivePlayerWeapons(player).OfType<X1ChameleonStingWeapon>().Any()) return false;
        var direction = player.WallSliding ? player.Direction.Oposite() : player.Direction;
        var origin = charged ? player.Origin : X1ShotgunIceControl.Muzzle(player.Origin, player.X1ArmGunPose / 2, direction == Direction.RIGHT);
        if (!SpawnSting(player, origin, direction, charged, 0)) return false;
        PlayNativeSound(OriginalGame.X1, charged ? X1ChameleonStingData.ChargeSound : X1ChameleonStingData.LaunchSound, "Chameleon Sting", "Player");
        return true;
    }

    internal bool SpawnSting(Player owner, Vector origin, Direction direction, bool charged, int fragment)
    {
        var pool = UseOriginalObjectSlots ? SnesObjectPoolController.GetOrCreate(this, 0x1228, 64, 8) : null;
        if (Entities.Count >= Consts.MAX_ENTITIES || pool?.Pool.HasFree == false) return false;
        X1ChameleonStingWeapon shot = Entities.Create<X1ChameleonStingWeapon>(new
        {
            PlayerOwner = owner, Origin = origin, InitialDirection = direction, Charged = charged,
            FragmentNumber = fragment, InventoryFamily = ChameleonStingWeaponId
        });
        if (pool != null)
        {
            if (!pool.TryReserveUntilDeath(shot, out var slot)) { shot.Kill(); return false; }
            shot.NativeSlot = slot;
        }
        shot.Spawn();
        return true;
    }

    internal void PrecacheChameleonStingArt()
    {
        CapsuleAtlasPresentation.Precache(this, "ChameleonStingX1", ChameleonStingSheet, 15, 13, game: "X1", category: "Weapons");
        const string atlas = "Weapons/X1/ChameleonStingX1.json";
        PrecacheNativeWeaponPlayerPalette(atlas, "X1 Chameleon Sting Player");
        for (int i = 0; i < 8; i++)
            PrecacheNativeWeaponPlayerPalette(atlas, ChameleonStingSheet + i, "Cloak" + i);
    }
}
