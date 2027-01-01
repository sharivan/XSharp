using System.Linq;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Entities.Effects;
using XSharp.Math.Fixed.Geometry;
using XSharp.Engine.Players;

namespace XSharp.Engine;

public abstract partial class BaseEngine
{
    public const string FrostShieldWeaponId = "frost_shield";
    internal const string FrostShieldSheet = "X3 Frost Shield";

    private const string FrostShieldResource = "Weapons/X3/FrostShield.bin";
    private const string FrostShieldAtlas = "Weapons/X3/FrostShieldX3.json";

    private void PrepareNativeFrostShield()
    {
        const string profile = "Profiles/X3/frost-shield.json";
        if (specialWeapons.ContainsKey(FrostShieldWeaponId) || !AssetExistsForPrecache(profile))
            return;
        if (!AssetExistsForPrecache(FrostShieldResource) && !AssetExistsForPrecache(FrostShieldAtlas)) return;
        RegisterSpecialWeapon(LoadSpecialWeaponAsset(profile), new SpecialWeaponController(
            p => FireFrostShield(p, false), e => e.PrecacheEntityAssets<X3FrostShieldWeapon>())
            { ChargedFire = p => FireFrostShield(p, true) });
    }

    internal bool HasChargedFrostShield(Player player) =>
        ActivePlayerWeapons(player).Any(shot => shot is X3FrostShieldWeapon { Charged: true });

    private bool FireFrostShield(Player player, bool charged)
    {
        if (player == null || player.Dying || player.NoClip || player.IsCaptured || player.MountedVehicle != null ||
            !CanAllocateSpinPart(player))
            return false;
        // $04:A412 checks the active count against $06:B380[7] before
        // $04:A4CA checks charged admission. The arm shield owns the shot.
        int count = 0;
        foreach (var shot in Entities.OfType<X3FrostShieldWeapon>())
        {
            if (shot.PlayerOwner != player || shot.MarkedToRemove || !(shot.Alive || shot.Spawning)) continue;
            if (charged || shot.Charged || ++count >= 2) return false;
        }
        var muzzle = X3WeaponMuzzle(player, charged, out var direction);
        return SpawnFrostShield(player, charged, false, direction, muzzle);
    }

    internal bool SpawnFrostShield(Player player, bool charged, bool detached, Direction direction, Vector origin)
    {
        var pool = X3WeaponPool();
        if (pool is { Pool.HasFree: false } || !CanAllocateSpinPart(player)) return false;
        X3FrostShieldWeapon shot = Entities.Create<X3FrostShieldWeapon>(new
        {
            PlayerOwner = player, Charged = charged, Detached = detached, InitialDirection = direction,
            Origin = origin, InventoryFamily = FrostShieldWeaponId
        });
        shot.SpawnInSlot(pool);
        return true;
    }

    internal const string FrostBubbleSheet = "X3 Frost Bubble";

    internal void EmitFrostFragments(Vector origin, Direction facing, int layer, byte selector) =>
        EmitWeaponFragments<X3FrostFragment>(origin, facing, layer, selector, 4);

    internal void EmitWeaponFragments<T>(Vector origin, Direction facing, int layer, byte selector, int count)
        where T : X3WeaponFragment, new()
    {
        var pool = UseOriginalObjectSlots ? SnesObjectPoolController.GetOrCreate(this, 0x1818, 32, 40).Pool : null;
        for (int i = 0; i < count; i++)
        {
            if (Entities.Count >= Consts.MAX_ENTITIES || pool is { HasFree: false }) break;
            T shard = Entities.Create<T>().Target;
            if (pool != null)
            {
                if (!pool.TryAllocate(shard.Index, out var slot))
                    throw new System.InvalidOperationException("Frost fragment allocation changed.");
                shard.NativeSlot = slot;
            }
            shard.AlternateSlot = (i & 1) != 0;
            shard.Origin = origin.RoundToFloor();
            shard.Layer = layer;
            shard.InitialDirection = facing;
            shard.Selector = selector;
            shard.Spawn();
        }
    }

    internal void EmitFrostTrail(X3FrostShieldWeapon emitter)
    {
        var pool = UseOriginalObjectSlots ? SnesObjectPoolController.GetOrCreate(this, 0x1818, 32, 40).Pool : null;
        if (Entities.Count >= Consts.MAX_ENTITIES || pool is { HasFree: false }) return;
        X3FrostTrail trail = Entities.Create<X3FrostTrail>();
        if (pool != null)
        {
            if (!pool.TryAllocate(trail.Index, out var slot))
                throw new System.InvalidOperationException("Frost trail allocation changed.");
            trail.NativeSlot = slot;
            StoreX3TrailOwner(pool, trail, emitter);
            // $02:F299 initializes +$12 even when the slot retains an
            // older selector. $02:F36F first submits on the next pass.
            pool.WriteRetainedByte(trail.Index, 0x12, X3FrostTrail.NativeQueue);
        }
        trail.Emitter = emitter;
        trail.Origin = emitter.Origin.RoundToFloor();
        trail.Spawn();
    }

    internal void EmitFrostBubble(Vector origin, Direction facing, int layer)
    {
        var pool = UseOriginalObjectSlots ? SnesObjectPoolController.GetOrCreate(this, 0x1818, 32, 40).Pool : null;
        if (Entities.Count >= Consts.MAX_ENTITIES || pool is { HasFree: false }) return;
        X3FrostBubble bubble = Entities.Create<X3FrostBubble>();
        if (pool != null)
        {
            if (!pool.TryAllocate(bubble.Index, out var slot))
                throw new System.InvalidOperationException("Frost bubble allocation changed.");
            bubble.NativeSlot = slot;
        }
        // $01:A962 draws only after allocation, before the projectile moves.
        bubble.Layer = layer;
        bubble.Direction = facing;
        bubble.Origin = origin.RoundToFloor() + (facing == Direction.RIGHT ? -12 : 12, 0);
        bubble.LaunchIndex = RNG.NextValue() & 3;
        bubble.Spawn();
    }

    internal void PrecacheFrostShieldArt()
    {
        PrecacheEntityAssets<X3WeaponImpact>();
        PrecacheEntityAssets<X3FrostBubble>();
        PrecacheEntityAssets<X3FrostFragment>();
        PrecacheEntityAssets<X3FrostTrail>();
        if (GetSpriteSheetByName(FrostShieldSheet) != null) return;
        if (AssetExistsForPrecache(FrostShieldAtlas))
            CapsuleAtlasPresentation.Precache(this, "FrostShieldX3", FrostShieldSheet, 16, 63, category: "Weapons");
        else
        {
            using var stream = OpenAssetForPrecache(FrostShieldResource);
            var group = NativeObjectArt.ReadProjectile(stream, 63);
            UploadObjectGroup(CreateSpriteSheet(FrostShieldSheet, true, true), group);
        }
    }
}
