using System;
using System.Buffers.Binary;
using System.IO;
using System.Linq;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine;

public abstract partial class BaseEngine
{
    public const string ParasiticBombWeaponId = "parasitic_bomb";
    internal const string BombSheet = "X3 Parasitic Bomb";
    internal const string BombResource = "Weapons/X3/ParasiticBomb.bin";
    private byte[] bombProgram;

    private void PrepareNativeParasiticBomb()
    {
        const string profile = "Profiles/X3/parasitic-bomb.json";
        if (specialWeapons.ContainsKey(ParasiticBombWeaponId) || !AssetExistsForPrecache(profile) ||
            !AssetExistsForPrecache(BombResource)) return;
        RegisterSpecialWeapon(LoadSpecialWeaponAsset(profile), new SpecialWeaponController(
            p => FireBomb(p, false), e => e.PrecacheEntityAssets<X3ParasiticBombWeapon>())
        {
            ChargedFire = p => FireBomb(p, true),
            // $01:AE1C charges for the bee, never for a targeting cursor.
            ShotCost = (_, charged) => charged ? 0 : GetNativeWeaponEnergyCost(OriginalGame.X3, 256)
        });
    }

    // $04:B773 admits the cursors as one group. Stop at the first
    // unavailable slot and retain any reservations already made.
    internal void BeginBombBatch(Player player)
    {
        if (GetWeaponEnergy(ParasiticBombWeaponId) < 256 ||
            ActivePlayerWeapons(player).Any(w => w is X3ParasiticBombWeapon)) return;
        for (int cursor = 0; cursor < 4; cursor++)
            if (!TryFireSelectedWeapon(player, true)) break;
        // $04:B7AF is shared by a completed batch and an exhausted pool.
        EndX3WeaponChargeSound("Parasitic Bomb targeting");
    }

    private bool FireBomb(Player player, bool charged)
    {
        if (player == null || player.Dying || player.NoClip || player.IsCaptured || player.MountedVehicle != null)
            return false;
        int slot = -1;
        if (charged)
        {
            if (GetWeaponEnergy(ParasiticBombWeaponId) < 256) return false;
            int occupied = 0;
            foreach (var shot in ActivePlayerWeapons(player).OfType<X3ParasiticBombWeapon>())
                if (shot.Cursor >= 0) occupied |= 1 << shot.Cursor;
            for (int i = 0; i < 4; i++)
                if ((occupied & (1 << i)) == 0) { slot = i; break; }
            if (slot < 0) return false;
        }
        else if (ActivePlayerWeapons(player).OfType<X3ParasiticBombWeapon>().Any(b => b.NativeWeaponIndex == 8))
            return false;
        return SpawnBomb(player, slot, null) != null;
    }

    // $01:AE2C commits the request before consulting the allocator. Once
    // locked, a second cursor can still launch after the first empties the bar.
    // $04:A556 debits on a failed allocation too and clamps fractions to zero.
    internal X3ParasiticBombWeapon LaunchBombBee(Player player, X3ParasiticBombWeapon parent)
    {
        var child = SpawnBomb(player, -1, parent);
        int energy = GetWeaponEnergy(ParasiticBombWeaponId);
        if (energy != 0)
            TrySetWeaponEnergy(ParasiticBombWeaponId, System.Math.Max(0,
                energy - GetNativeWeaponEnergyCost(OriginalGame.X3, 256, 0, true)));
        return child;
    }

    private X3ParasiticBombWeapon SpawnBomb(Player player, int cursor, X3ParasiticBombWeapon parent)
    {
        if (!CanAllocateSpinPart(player)) return null;
        var pool = X3WeaponPool();
        if (pool is { Pool.HasFree: false }) return null;
        var muzzle = X3WeaponMuzzle(player, parent != null, out var direction);
        X3ParasiticBombWeapon shot = Entities.Create<X3ParasiticBombWeapon>(new
        {
            PlayerOwner = player, InitialDirection = direction, Cursor = cursor,
            Origin = cursor >= 0 ? player.Origin : muzzle, InventoryFamily = ParasiticBombWeaponId
        });
        if (shot == null) return null;
        if (parent != null) shot.SetLauncher(parent);
        shot.SpawnInSlot(pool);
        return shot;
    }

    internal void PrecacheBombArt()
    {
        using var stream = OpenAssetForPrecache(BombResource);
        var poses = ReadWeaponPoses(stream, 49);
        bombProgram = new byte[0x1F0];
        stream.ReadExactly(bombProgram);
        UploadObjectGroup(CreateSpriteSheet(BombSheet, true, true), poses);
    }

    internal int ReadBomb(int address, bool single)
    {
        int offset = address - 0x3F8459;
        return single ? bombProgram[offset] : BinaryPrimitives.ReadUInt16LittleEndian(bombProgram.AsSpan(offset));
    }

    internal static Vector BombVelocity(byte[] program, int angle, bool locked)
    {
        int index = 0xF0 + (locked ? 128 : 0) + 4 * (angle & 31);
        int Speed(int at)
        {
            int v = BinaryPrimitives.ReadInt16LittleEndian(program.AsSpan(at));
            return locked ? v * 2 : v >> 1;
        }
        return new(FixedSingle.FromSubpixels(Speed(index)), FixedSingle.FromSubpixels(-Speed(index + 2)));
    }

    internal Vector BombVelocity(int angle, bool locked) => BombVelocity(bombProgram, angle, locked);
}
