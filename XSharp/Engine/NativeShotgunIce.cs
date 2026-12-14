using System.Linq;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Players;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine;

public abstract partial class BaseEngine
{
    public const string ShotgunIceWeaponId = "shotgun_ice";
    internal const string ShotgunIceSheet = "X1 Shotgun Ice";

    private void PrepareNativeShotgunIce()
    {
        const string profile = "Profiles/X1/shotgun-ice.json";
        if (specialWeapons.ContainsKey(ShotgunIceWeaponId) || !AssetExistsForPrecache(profile)) return;
        RegisterSpecialWeapon(LoadSpecialWeaponAsset(profile), new SpecialWeaponController(
            p => FireIce(p, false), e => e.PrecacheEntityAssets<X1ShotgunIceWeapon>())
            { ChargedFire = p => FireIce(p, true) });
    }

    private bool FireIce(Player player, bool charged)
    {
        if (player == null || player.Dying || player.NoClip || player.IsCaptured || player.MountedVehicle != null ||
            ActivePlayerWeapons(player).OfType<X1ShotgunIceWeapon>().Any()) return false;
        var direction = player.WallSliding ? player.Direction.Oposite() : player.Direction;
        var origin = X1ShotgunIceControl.Muzzle(player.Origin, player.X1ArmGunPose / 2, direction == Direction.RIGHT);
        if (!SpawnIce(player, origin, direction, charged, 0)) return false;
        // $81:9FFA indexes $86:BB0E by weapon byte $10 plus the charge bit.
        PlayNativeSound(OriginalGame.X1, charged ? (byte)2 : (byte)1, "Shotgun Ice", "Player");
        return true;
    }

    internal bool SpawnIce(Player owner, Vector origin, Direction direction, bool charged, int fragment)
    {
        var pool = UseOriginalObjectSlots ? SnesObjectPoolController.GetOrCreate(this, 0x1228, 64, 8) : null;
        if (Entities.Count >= Consts.MAX_ENTITIES || pool?.Pool.HasFree == false) return false;
        X1ShotgunIceWeapon shot = Entities.Create<X1ShotgunIceWeapon>(new
        {
            PlayerOwner = owner, Origin = origin, InitialDirection = direction, Charged = charged,
            FragmentNumber = fragment, InventoryFamily = ShotgunIceWeaponId
        });
        if (pool != null)
        {
            if (!pool.TryReserveUntilDeath(shot, out var slot)) { shot.Kill(); return false; }
            shot.NativeSlot = slot;
        }
        shot.Spawn();
        return true;
    }

    internal void SpawnIceParticle(X1ShotgunIceWeapon shot, int debrisIndex)
    {
        var pool = UseOriginalObjectSlots ? SnesObjectPoolController.GetOrCreate(this, 0xC98, 32, 12) : null;
        if (Entities.Count >= Consts.MAX_ENTITIES || pool?.Pool.HasFree == false) return;
        X1ShotgunIceEffect effect = Entities.Create<X1ShotgunIceEffect>();
        if (pool != null)
        {
            if (!pool.TryReserveUntilDeath(effect, out var slot)) { effect.Kill(); return; }
            effect.NativeSlot = slot;
        }
        effect.Origin = shot.Origin;
        effect.Layer = shot.Layer;
        effect.DebrisIndex = debrisIndex;
        effect.Right = shot.InitialDirection == Direction.RIGHT;
        effect.Spawn();
    }

    internal X1ShotgunIceControl.View X1WeaponView => new(Camera.Left.Floor(), Camera.Top.Floor(),
        Camera.Width.Floor(), Camera.Height.Floor());

    internal void PrecacheShotgunIceArt()
    {
        PrecacheEntityAssets<X1ShotgunIceEffect>();
        CapsuleAtlasPresentation.Precache(this, "ShotgunIceX1", ShotgunIceSheet, 0x44, 20, game: "X1", category: "Weapons");
        PrecacheNativeWeaponPlayerPalette("Weapons/X1/ShotgunIceX1.json", "X1 Shotgun Ice Player");
    }
}
