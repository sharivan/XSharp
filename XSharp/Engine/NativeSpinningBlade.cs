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
            p => FireSpinningBlade(p, false), e => e.PrecacheEntityAssets<X3SpinningBladeWeapon>())
            { ChargedFire = p => FireSpinningBlade(p, true) });
    }

    private bool FireSpinningBlade(Player player, bool charged)
    {
        if (player == null || player.Dying || player.NoClip || player.IsCaptured || player.MountedVehicle != null ||
            ActivePlayerWeapons(player).OfType<X3SpinningBladeWeapon>().Any()) return false;

        var pool = X3WeaponPool();
        var muzzle = X3WeaponMuzzle(player, charged, out var direction);
        if (charged)
        {
            X3SpinningBladeWeapon leader = null;
            foreach (var part in new[] { BladePart.Disc, BladePart.Hub, BladePart.Cable })
            {
                if (!CanAllocateSpinPart(player) || pool is { Pool.HasFree: false }) return leader != null;
                X3SpinningBladeWeapon shot = Entities.Create<X3SpinningBladeWeapon>(new
                {
                    PlayerOwner = player, InitialDirection = player.X3ArmFacing, Part = part,
                    Origin = player.Origin, InventoryFamily = SpinningBladeWeaponId
                });
                if (leader != null) shot.Leader = leader;
                else leader = shot;
                shot.SpawnInSlot(pool);
            }
            return true;
        }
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

    internal static NativeObjectArt.Group ReadSpinningBladeFrames(Stream stream) => ReadX3WeaponPoses(stream, 74);

    internal static NativeObjectArt.Group ReadX3WeaponPoses(Stream stream, int count)
    {
        using var reader = new BinaryReader(stream, System.Text.Encoding.UTF8, true);
        var colors = NativeObjectArt.ReadColors(reader);
        byte[] tiles = new byte[0x70 * 32];
        var frames = new NativeObjectArt.Frame[count];
        for (int image = 0; image < frames.Length; image++)
        {
            int size;
            while ((size = reader.ReadByte() * 16) != 0)
            {
                int address = reader.ReadUInt16() & 0x7FFF;
                stream.ReadExactly(tiles.AsSpan((address - 0x6000) * 2, size));
            }
            frames[image] = NativeObjectArt.ReadFrame(reader, tiles, colors, 192, 192);
        }
        return new("Original", frames);
    }
}
