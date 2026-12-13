using System.Linq;
using System.Runtime.InteropServices;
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

    private void PrepareNativeFrostShield()
    {
        const string profile = "Profiles/X3/frost-shield.json";
        if (specialWeapons.ContainsKey(FrostShieldWeaponId) || !AssetExistsForPrecache(profile))
            return;
        RegisterSpecialWeapon(LoadSpecialWeaponAsset(profile), new SpecialWeaponController(
            p => FireFrostShield(p, false), e => e.PrecacheEntityAssets<X3FrostShieldWeapon>())
            { ChargedFire = p => FireFrostShield(p, true) });
    }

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
        if (pool != null)
        {
            if (!pool.TryReserveUntilDeath(shot, out var slot))
                throw new System.InvalidOperationException("Frost Shield slot changed during allocation.");
            shot.Origin = slot.ApplyFractions(origin);
        }
        shot.Spawn();
        return true;
    }

    internal const string FrostBubbleSheet = "X3 Frost Bubble";

    internal void EmitFrostFragments(Vector origin, Direction facing, int layer, byte selector)
    {
        var pool = UseOriginalObjectSlots ? SnesObjectPoolController.GetOrCreate(this, 0x1818, 32, 40).Pool : null;
        for (int i = 0; i < 4; i++)
        {
            if (Entities.Count >= Consts.MAX_ENTITIES || pool is { HasFree: false }) break;
            X3FrostFragment shard = Entities.Create<X3FrostFragment>();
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

    internal void EmitX3WeaponImpact(Vector contact, int layer)
    {
        var pool = UseOriginalObjectSlots ? SnesObjectPoolController.GetOrCreate(this, 0x1818, 32, 40).Pool : null;
        if (Entities.Count >= Consts.MAX_ENTITIES || pool is { HasFree: false }) return;
        X3WeaponImpact impact = Entities.Create<X3WeaponImpact>();
        if (pool != null)
        {
            if (!pool.TryAllocate(impact.Index, out var slot))
                throw new System.InvalidOperationException("Weapon impact allocation changed.");
            impact.NativeSlot = slot;
        }
        impact.Origin = contact.RoundToFloor();
        impact.Layer = layer;
        impact.Spawn();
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

    internal void PrecacheFrostBubbleArt()
    {
        if (GetSpriteSheetByName(FrostBubbleSheet) != null) return;
        var sheet = CreateSpriteSheet(FrostBubbleSheet, true, true);
        var texture = CreateAtlasSource(8, 8);
        sheet.CurrentTexture = texture;
        try
        {
            var rect = texture.LockRectangle();
            try
            {
                var row = new int[8];
                for (int y = 0; y < 8; y++)
                {
                    for (int x = 0; x < 8; x++)
                    {
                        int dx = 2 * x - 7, dy = 2 * y - 7;
                        int radius = dx * dx + dy * dy;
                        row[x] = radius is >= 18 and <= 40
                            ? unchecked((int)(dx + dy < 0 ? 0xFFFFFFFF : 0xFF69DBFF)) : 0;
                    }
                    Marshal.Copy(row, 0, rect.DataPointer + y * rect.Pitch, row.Length);
                }
            }
            finally { texture.UnlockRectangle(); }
            sheet.AddFrameSquence("Original").AddFrame(0, 0, 8, 8, 1, true);
        }
        finally { sheet.ReleaseCurrentTexture(); }
    }

    internal void PrecacheFrostShieldArt()
    {
        PrecacheEntityAssets<X3WeaponImpact>();
        PrecacheEntityAssets<X3FrostBubble>();
        PrecacheEntityAssets<X3FrostFragment>();
        PrecacheEntityAssets<X3FrostTrail>();
        if (GetSpriteSheetByName(FrostShieldSheet) != null) return;
        if (AssetExistsForPrecache("Weapons/X3/FrostShieldX3.json"))
        {
            CapsuleAtlasPresentation.Precache(this, "FrostShieldX3", FrostShieldSheet, 0x10, 63, category: "Weapons");
            return;
        }

        // Standalone ice facets for packages without a composed sprite atlas.
        const int size = 48;
        var sheet = CreateSpriteSheet(FrostShieldSheet, true, true);
        var texture = CreateAtlasSource(size * 8, size * 8);
        sheet.CurrentTexture = texture;
        try
        {
            var rect = texture.LockRectangle();
            try
            {
                int[] pixels = new int[size * 8];
                for (int y = 0; y < size * 8; y++)
                {
                    for (int x = 0; x < pixels.Length; x++)
                        pixels[x] = FrostPixel(y / size * 8 + x / size, x % size - 24, y % size - 24);
                    Marshal.Copy(pixels, 0, rect.DataPointer + y * rect.Pitch, pixels.Length);
                }
            }
            finally { texture.UnlockRectangle(); }
            var sequence = sheet.AddFrameSquence("Original");
            for (int i = 0; i < 63; i++)
                sequence.AddFrame(i % 8 * size, i / 8 * size, size, size, 1, i == 0);
        }
        finally { sheet.ReleaseCurrentTexture(); }
    }

    private static int FrostPixel(int image, int x, int y)
    {
        var (w, h) = image switch
        {
            >= 54 and <= 57 => (16, 23),
            >= 50 and <= 53 => (10, 17),
            >= 41 and <= 44 => (5 + (image - 41) * 2, 8 + (image - 41) * 3),
            >= 35 and <= 40 => (15, 9),
            >= 28 and <= 34 => (22, 14),
            >= 24 and <= 27 => (8, 6),
            >= 58 => (11, 7),
            10 or 20 or 21 or 22 => (14, 8),
            _ => (6 + image % 3, 7)
        };
        int u = System.Math.Abs(x) * 100 / w, v = System.Math.Abs(y) * 100 / h;
        int edge = System.Math.Max(System.Math.Max(u, v), (u + v) * 2 / 3);
        uint color = edge switch
        {
            > 100 => 0u,
            > 88 => 0xFF13569F,
            > 72 => 0xFF87EAFE,
            _ when System.Math.Abs(x + y + image % 4) <= 1 => 0xFFFFFFFF,
            _ when y < 0 && u < 65 => 0xFFC6F8FF,
            _ when x < 0 => 0xFF52CEFA,
            _ => 0xFF319AE5
        };
        return unchecked((int)color);
    }
}
