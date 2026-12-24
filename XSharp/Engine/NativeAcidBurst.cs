using System;
using System.Buffers.Binary;
using System.Linq;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Players;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine;

public abstract partial class BaseEngine
{
    public const string AcidBurstWeaponId = "acid_burst";
    internal const string AcidBurstSheet = "X3 Acid Burst";
    internal const string AcidBurstResource = "Weapons/X3/AcidBurst.bin";
    private byte[] acidBurstProgram;

    private void PrepareNativeAcidBurst()
    {
        const string profile = "Profiles/X3/acid-burst.json";
        if (specialWeapons.ContainsKey(AcidBurstWeaponId) || !AssetExistsForPrecache(profile) ||
            !AssetExistsForPrecache(AcidBurstResource)) return;
        RegisterSpecialWeapon(LoadSpecialWeaponAsset(profile), new SpecialWeaponController(
            p => FireAcidBurst(p, false), e => e.PrecacheEntityAssets<X3AcidBurstWeapon>())
            { ChargedFire = p => FireAcidBurst(p, true) });
    }

    private bool FireAcidBurst(Player player, bool charged)
    {
        if (player == null || player.Dying || player.NoClip || player.IsCaptured || player.MountedVehicle != null)
            return false;
        // $04:A412 and $04:A4CA count the splash and droplet records too.
        int count = 0;
        foreach (var shot in ActivePlayerWeapons(player).OfType<X3AcidBurstWeapon>())
            if (charged || shot.Charged || ++count >= 2) return false;

        var muzzle = X3WeaponMuzzle(player, false, out var facing);
        return SpawnAcid(player, muzzle, facing, charged ? AcidPart.High : AcidPart.Normal);
    }

    internal bool SpawnAcid(Player player, Vector origin, Direction direction, AcidPart part,
        AcidSurface surface = default, int index = 0)
    {
        var pool = X3WeaponPool();
        if (pool is { Pool.HasFree: false } || !CanAllocateSpinPart(player)) return false;
        X3AcidBurstWeapon shot = Entities.Create<X3AcidBurstWeapon>(new
        {
            PlayerOwner = player, Origin = origin, InitialDirection = direction, Part = part,
            Surface = surface, Droplet = index, InventoryFamily = AcidBurstWeaponId
        });
        if (shot == null) return false;
        shot.SpawnInSlot(pool);
        return true;
    }

    internal void PrecacheAcidBurstArt()
    {
        PrecacheEntityAssets<X3FrostBubble>();
        PrecacheEntityAssets<X3HawkVapor>();
        using var stream = OpenAssetForPrecache(AcidBurstResource);
        var poses = ReadX3WeaponPoses(stream, 57);
        acidBurstProgram = new byte[0xEE];
        stream.ReadExactly(acidBurstProgram);
        UploadObjectGroup(CreateSpriteSheet(AcidBurstSheet, true, true), poses);
    }

    internal int ReadAcidBurst(int address, bool single)
    {
        int offset = address - 0x3F836B;
        return single ? acidBurstProgram[offset] : BinaryPrimitives.ReadUInt16LittleEndian(acidBurstProgram.AsSpan(offset));
    }
}
