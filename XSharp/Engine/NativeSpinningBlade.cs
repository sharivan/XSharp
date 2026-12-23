using System;
using System.IO;
using System.Linq;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Players;

namespace XSharp.Engine;

public abstract partial class BaseEngine
{
    public const string SpinningBladeWeaponId = "spinning_blade";
    internal const string SpinningBladeSheet = "X3 Spinning Blade";
    internal const string SpinningBladeResource = "Weapons/X3/SpinningBlade.bin";

    private void PrepareNativeSpinningBlade()
    {
        const string profile = "Profiles/X3/spinning-blade.json";
        if (specialWeapons.ContainsKey(SpinningBladeWeaponId) || !AssetExistsForPrecache(profile) ||
            !AssetExistsForPrecache(SpinningBladeResource)) return;
        RegisterSpecialWeapon(LoadSpecialWeaponAsset(profile), new SpecialWeaponController(
            FireSpinningBlade, e => e.PrecacheEntityAssets<X3SpinningBladeWeapon>()));
    }

    private bool FireSpinningBlade(Player player)
    {
        if (player == null || player.Dying || player.NoClip || player.IsCaptured || player.MountedVehicle != null ||
            ActivePlayerWeapons(player).OfType<X3SpinningBladeWeapon>().Any()) return false;

        var pool = X3WeaponPool();
        var muzzle = X3WeaponMuzzle(player, false, out var direction);
        // $01:A046 allocates the second blade independently of the initial shot.
        for (int i = 0; i < 2; i++)
        {
            if (!CanAllocateSpinPart(player) || pool is { Pool.HasFree: false }) return i != 0;
            X3SpinningBladeWeapon blade = Entities.Create<X3SpinningBladeWeapon>(new
            {
                PlayerOwner = player, InitialDirection = direction, Upper = i != 0,
                Origin = muzzle, InventoryFamily = SpinningBladeWeaponId
            });
            blade.SpawnInSlot(pool);
        }
        return true;
    }

    internal void PrecacheSpinningBladeArt()
    {
        using var stream = OpenAssetForPrecache(SpinningBladeResource);
        UploadObjectGroup(CreateSpriteSheet(SpinningBladeSheet, true, true), ReadSpinningBladeFrames(stream));
    }

    internal static NativeObjectArt.Group ReadSpinningBladeFrames(Stream stream)
    {
        using var reader = new BinaryReader(stream, System.Text.Encoding.UTF8, true);
        var colors = NativeObjectArt.ReadColors(reader);
        byte[] tiles = new byte[0x50 * 32];
        stream.ReadExactly(tiles.AsSpan(0x30 * 32));
        var frames = new NativeObjectArt.Frame[8];
        for (int image = 0; image < frames.Length; image++)
            frames[image] = NativeObjectArt.ReadFrame(reader, tiles, colors);
        return new("Original", frames);
    }
}
