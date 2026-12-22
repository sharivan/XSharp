using System;
using System.IO;
using System.Linq;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Players;
using static System.Math;

namespace XSharp.Engine;

public abstract partial class BaseEngine
{
    public const string TriadThunderWeaponId = "triad_thunder";
    internal const string TriadThunderSheet = "X3 Triad Thunder";

    private void PrepareNativeTriadThunder()
    {
        const string profile = "Profiles/X3/triad-thunder.json";
        if (specialWeapons.ContainsKey(TriadThunderWeaponId) || !AssetExistsForPrecache(profile)) return;
        if (!AssetExistsForPrecache(TriadThunderResource) && !AssetExistsForPrecache("Weapons/X3/TriadThunderX3.json")) return;
        RegisterSpecialWeapon(LoadSpecialWeaponAsset(profile), new SpecialWeaponController(
            p => FireTriad(p, false), e => e.PrecacheEntityAssets<X3TriadThunderWeapon>())
            { ChargedFire = p => FireTriad(p, true) });
    }

    private bool FireTriad(Player player, bool charged)
    {
        if (player == null || player.Dying || player.NoClip || player.IsCaptured || player.MountedVehicle != null)
            return false;
        // $04:A4F3 checks +3C for the charged selection only.
        if (charged && player.InUpdraft) return false;
        foreach (var part in ActivePlayerWeapons(player).OfType<X3TriadThunderWeapon>())
            if (!charged || part.Charged) return false;
        // $04:A44A reserves the leader. $01:9AA1 and $01:B201 allocate
        // each child separately, without rolling back the preceding records.
        if (!UseOriginalObjectSlots && Entities.Count + 3 > Consts.MAX_ENTITIES) return false;
        var leader = SpawnTriadPart(player, charged ? (byte)0x12 : (byte)9, 0, null);
        if (leader == null) return false;
        for (int i = 1; i <= 2; i++)
        {
            var child = SpawnTriadPart(player, charged ? (byte)0x0F : (byte)9, i, leader);
            if (!charged && child != null) leader.AttachSatellite(child);
        }
        if (charged) player.BeginTriadCast(leader);
        return true;
    }

    internal X3TriadThunderWeapon SpawnTriadPart(Player player, byte actor, int index,
        X3TriadThunderWeapon leader, bool flipped = false)
    {
        var pool = X3WeaponPool();
        if (!CanAllocateSpinPart(player) || pool is { Pool.HasFree: false }) return null;
        X3TriadThunderWeapon part = Entities.Create<X3TriadThunderWeapon>(new
        {
            PlayerOwner = player, Actor = actor, PartIndex = index, FlippedShot = flipped,
            Origin = player.Origin, InventoryFamily = TriadThunderWeaponId
        });
        if (leader != null) part.Leader = leader;
        part.SpawnInSlot(pool);
        return part;
    }

    internal bool DebitTriadRepeat()
    {
        int energy = GetWeaponEnergy(TriadThunderWeaponId);
        if (energy <= 0) return false;
        GameManager.Context.WeaponEnergy[TriadThunderWeaponId] = Max(0, energy - GetNativeWeaponEnergyCost(OriginalGame.X3, 256));
        return true;
    }

    internal void ScatterTriadArc(X3TriadArc arc, int layer)
    {
        var table = X3TriadThunderData.Scatter;
        for (int i = X3TriadArc.ScatterStart(arc.Image); table[i] != 255; i += 3)
        {
            var pool = UseOriginalObjectSlots ? SnesObjectPoolController.GetOrCreate(this, 0x1818, 32, 40).Pool : null;
            if (Entities.Count >= Consts.MAX_ENTITIES || pool is { HasFree: false }) break;
            X3TriadParticle particle = Entities.Create<X3TriadParticle>();
            if (pool != null)
            {
                if (!pool.TryAllocate(particle.Index, out var slot))
                    throw new System.InvalidOperationException("Triad particle allocation changed.");
                particle.NativeSlot = slot;
            }
            var fragment = X3TriadArc.Fragment(i, arc.Mirror, arc.Flip);
            particle.Selector = 9;
            particle.Origin = arc.Origin.RoundToFloor() + fragment.Offset;
            particle.LaunchVelocity = fragment.Velocity;
            particle.Layer = layer;
            particle.Spawn();
        }
    }

    internal void PrecacheTriadThunderArt()
    {
        PrecacheEntityAssets<X3TriadParticle>();
        if (GetSpriteSheetByName(TriadThunderSheet) != null) return;
        if (AssetExistsForPrecache("Weapons/X3/TriadThunderX3.json"))
            CapsuleAtlasPresentation.Precache(this, "TriadThunderX3", TriadThunderSheet, 11, 48, category: "Weapons");
        else
        {
            using var stream = OpenAssetForPrecache(TriadThunderResource);
            var frames = ReadTriadThunderFrames(stream);
            UploadObjectGroup(CreateSpriteSheet(TriadThunderSheet, true, true), frames);
        }
    }

    internal const string TriadThunderResource = "Weapons/X3/TriadThunder.bin";

    internal static NativeObjectArt.Group ReadTriadThunderFrames(Stream stream)
    {
        using var reader = new BinaryReader(stream, System.Text.Encoding.UTF8, true);
        var colors = NativeObjectArt.ReadColors(reader);
        byte[] tiles = new byte[0x72 * 32];
        // $04:DCD4 selection 06. Retain the gap between the two transfers.
        stream.ReadExactly(tiles.AsSpan(0x50 * 32, 0x300));
        stream.ReadExactly(tiles.AsSpan(0x70 * 32, 0x40));
        // $01:9A56 loads the ordinary arcs at $6300.
        stream.ReadExactly(tiles.AsSpan(0x30 * 32, 0x400));
        var frames = new NativeObjectArt.Frame[48];
        for (int image = 0; image < frames.Length; image++)
        {
            if (image == 44)
            {
                // $01:B18D replaces the two rows for the ground discharges.
                stream.ReadExactly(tiles.AsSpan(0x30 * 32, 0xE0));
                stream.ReadExactly(tiles.AsSpan(0x40 * 32, 0x80));
            }
            frames[image] = NativeObjectArt.ReadFrame(reader, tiles, colors, 192, 192);
        }
        return new("Original", frames);
    }
}
