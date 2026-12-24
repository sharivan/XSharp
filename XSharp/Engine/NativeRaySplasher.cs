using System;
using System.Linq;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Players;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine;

public abstract partial class BaseEngine
{
    public const string RaySplasherWeaponId = "ray_splasher";
    internal const string RaySplasherSheet = "X3 Ray Splasher";
    internal const string RaySplasherResource = "Weapons/X3/RaySplasher.bin";
    internal X3RayProgram RayProgram { get; private set; }

    private void PrepareNativeRaySplasher()
    {
        const string profile = "Profiles/X3/ray-splasher.json";
        if (specialWeapons.ContainsKey(RaySplasherWeaponId) || !AssetExistsForPrecache(profile) ||
            !AssetExistsForPrecache(RaySplasherResource)) return;
        RegisterSpecialWeapon(LoadSpecialWeaponAsset(profile), new SpecialWeaponController(
            p => FireRaySplasher(p, false), e => e.PrecacheEntityAssets<X3RaySplasherWeapon>())
            { ChargedFire = p => FireRaySplasher(p, true) });
    }

    private bool FireRaySplasher(Player player, bool charged)
    {
        if (player == null || player.Dying || player.NoClip || player.IsCaptured || player.MountedVehicle != null)
            return false;
        // $0A0D counts the emitter. Its individual rays use $1C slots but
        // neither extend the firing pose nor block a subsequent burst.
        if (ActivePlayerWeapons(player).OfType<X3RaySplasherWeapon>().Any(w => !w.IsRay)) return false;
        var muzzle = X3WeaponMuzzle(player, charged, out var direction);
        var source = SpawnRayPart(player, muzzle, direction, charged, -1);
        if (source == null) return false;
        if (charged) player.BeginRayCast(source);
        return true;
    }

    internal X3RaySplasherWeapon SpawnRayPart(Player player, Vector origin, Direction facing, bool charged, int index)
    {
        var pool = X3WeaponPool();
        if (pool is { Pool.HasFree: false } || !CanAllocateSpinPart(player)) return null;
        X3RaySplasherWeapon shot = Entities.Create<X3RaySplasherWeapon>(new
        {
            PlayerOwner = player, InitialDirection = facing, Origin = origin, Charged = charged,
            PatternIndex = index, InventoryFamily = RaySplasherWeaponId
        });
        if (shot != null) shot.SpawnInSlot(pool);
        return shot;
    }

    internal void PrecacheRaySplasherArt()
    {
        PrecacheEntityAssets<X3RayTrail>();
        PrecacheEntityAssets<X3RayFragment>();
        using var stream = OpenAssetForPrecache(RaySplasherResource);
        var poses = ReadX3WeaponPoses(stream, 32);
        RayProgram = new X3RayProgram(stream);
        UploadObjectGroup(CreateSpriteSheet(RaySplasherSheet, true, true), poses);
    }
}
