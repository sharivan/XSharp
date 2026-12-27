using System.Linq;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Players;

namespace XSharp.Engine;

public abstract partial class BaseEngine
{
    public const string BoomerangCutterWeaponId = "boomerang_cutter";
    internal const string BoomerangCutterSheet = "X1 Boomerang Cutter";

    private void PrepareNativeBoomerangCutter()
    {
        const string profile = "Profiles/X1/boomerang-cutter.json";
        if (specialWeapons.ContainsKey(BoomerangCutterWeaponId) || !AssetExistsForPrecache(profile)) return;
        RegisterSpecialWeapon(LoadSpecialWeaponAsset(profile), new SpecialWeaponController(
            p => FireCutter(p, false), e => e.PrecacheEntityAssets<X1BoomerangCutterWeapon>())
            { ChargedFire = p => FireCutter(p, true) });
    }

    private bool FireCutter(Player player, bool charged)
    {
        if (player == null || player.Dying || player.NoClip || player.CaptureBlocksWeaponInput || player.MountedVehicle != null) return false;
        var active = ActivePlayerWeapons(player).OfType<X1BoomerangCutterWeapon>().ToArray();
        if (active.Length >= X1BoomerangCutterData.Limit || active.Any(w => w.Charged)) return false;
        var direction = player.WallSliding ? player.Direction.Oposite() : player.Direction;
        var pool = UseOriginalObjectSlots ? SnesObjectPoolController.GetOrCreate(this, 0x1228, 64, 8) : null;
        // $83:A27D allocates in reverse quarter-turn order until the pool is full.
        for (int i = 0; i < (charged ? 4 : 1); i++)
        {
            if (Entities.Count >= Consts.MAX_ENTITIES || pool?.Pool.HasFree == false)
            {
                if (i == 0) return false;
                break;
            }
            X1BoomerangCutterWeapon blade = Entities.Create<X1BoomerangCutterWeapon>(new
            {
                PlayerOwner = player, Origin = player.Origin, InitialDirection = direction, Charged = charged,
                HeadingOffset = (-8 * i) & 31, InventoryFamily = BoomerangCutterWeaponId
            });
            if (pool != null)
            {
                if (!pool.TryReserveUntilDeath(blade, out var slot)) { blade.Kill(); return i != 0; }
                blade.NativeSlot = slot;
            }
            blade.Spawn();
        }
        PlayNativeSound(OriginalGame.X1, charged ? (byte)2 : (byte)0x62, "Boomerang Cutter", "Player");
        return true;
    }

    internal void SpawnCutterTrail(X1BoomerangCutterWeapon blade)
    {
        var pool = UseOriginalObjectSlots ? SnesObjectPoolController.GetOrCreate(this, 0xC98, 32, 12) : null;
        if (Entities.Count >= Consts.MAX_ENTITIES || pool?.Pool.HasFree == false) return;
        X1BoomerangCutterTrail trail = Entities.Create<X1BoomerangCutterTrail>();
        if (pool != null && !pool.TryReserveUntilDeath(trail, out _)) { trail.Kill(); return; }
        trail.Bind(blade);
        trail.Spawn();
    }

    internal void PrecacheBoomerangCutterArt()
    {
        PrecacheEntityAssets<X1BoomerangCutterTrail>();
        CapsuleAtlasPresentation.Precache(this, "BoomerangCutterX1", BoomerangCutterSheet, 5, 25, game: "X1", category: "Weapons");
        PrecacheNativeWeaponPlayerPalette("Weapons/X1/BoomerangCutterX1.json", "X1 Boomerang Cutter Player");
    }
}
