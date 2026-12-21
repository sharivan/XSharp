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

        var sheet = CreateSpriteSheet(FrostShieldSheet, true, true);
        sheet.CurrentTexture = CreateImageTextureFromEmbeddedResource("Sprites.X.Weapons.png");
        try { AddFrostShieldFrames(sheet); }
        finally { sheet.ReleaseCurrentTexture(); }
    }

    // Sprite $10, indexed by the animation scripts at $3F:8B07. Weapons.png
    // stores the dry rocket and the forming ice as separate, overlapping cells.
    internal static void AddFrostShieldFrames(Graphics.SpriteSheet sheet)
    {
        var texture = sheet.CurrentTexture;
        // Only the loose white shards and the skid trail use a teal color key.
        var data = texture.LockRectangle();
        try
        {
            for (int y = 1563; y < 1653; y++)
            {
                int first = y < 1580 ? 857 : y >= 1637 ? 758 : 874;
                for (int x = first; x < 874; x++)
                {
                    var pixel = data.DataPointer + y * data.Pitch + x * 4;
                    if (Marshal.ReadInt32(pixel) == unchecked((int)0xFF206060))
                        Marshal.WriteInt32(pixel, 0);
                }
            }
        }
        finally { texture.UnlockRectangle(); }

        var frames = sheet.AddFrameSquence("Original");
        void Cell(int x, int y, int width, int height, int pivotX, int pivotY)
            => frames.AddFrame(pivotX, pivotY, x, y, width, height, 1, frames.Count == 0);

        Cell(468, 1488, 20, 11, 4, 6); // 00
        Cell(493, 1488, 28, 11, 4, 6);
        Cell(558, 1496, 38, 15, 30, 8);
        Cell(600, 1497, 38, 13, 30, 7);
        Cell(642, 1496, 38, 15, 30, 8);
        Cell(684, 1496, 32, 15, 27, 8);
        Cell(450, 1488, 12, 11, 4, 6);
        Cell(720, 1496, 32, 15, 27, 8);
        Cell(756, 1496, 32, 15, 27, 8);
        Cell(792, 1496, 32, 15, 27, 8);
        Cell(828, 1496, 32, 15, 27, 8);
        frames.Add(frames[1]);
        Cell(864, 1491, 8, 8, 4, 4); // 12, shard
        frames.Add(frames[0]);
        Cell(608, 1478, 30, 15, 22, 8);
        frames.Add(frames[0]);
        frames.Add(frames[0]);
        frames.Add(frames[1]);
        frames.Add(frames[0]);
        frames.Add(frames[12]);
        frames.Add(frames[0]);
        frames.Add(frames[1]);
        Cell(526, 1488, 28, 11, 4, 6);
        Cell(731, 1637, 23, 16, 12, 9);
        Cell(444, 1535, 11, 12, 5, 6); // 24, falling core
        Cell(459, 1535, 11, 12, 5, 6);
        Cell(474, 1535, 15, 12, 7, 6);
        Cell(493, 1535, 15, 13, 7, 7);
        Cell(443, 1555, 47, 32, 23, 26);
        Cell(494, 1556, 45, 31, 22, 25);
        Cell(543, 1555, 47, 32, 23, 26);
        Cell(594, 1553, 46, 31, 22, 26);
        Cell(644, 1553, 47, 31, 23, 26);
        Cell(695, 1553, 47, 31, 23, 26);
        Cell(797, 1553, 47, 31, 23, 26);
        Cell(511, 1524, 31, 24, 15, 18); // 35, dry ground
        Cell(546, 1525, 29, 23, 14, 17);
        Cell(579, 1524, 31, 24, 15, 18);
        Cell(614, 1523, 31, 21, 15, 18);
        Cell(649, 1523, 31, 21, 15, 18);
        Cell(684, 1523, 31, 21, 15, 18);
        Cell(440, 1608, 55, 56, 28, 29); // 41, charge
        Cell(500, 1616, 39, 40, 20, 21);
        Cell(546, 1619, 34, 35, 17, 18);
        Cell(585, 1623, 27, 26, 14, 14);
        // The sheet lacks the unused selector 11. Keep the corresponding
        // formation cells in these slots so later image numbers stay stable.
        for (int i = 41; i <= 44; i++) frames.Add(frames[i]);
        frames.Add(frames[44]);
        Cell(616, 1629, 12, 15, 7, 8); // 50, arm shield
        Cell(640, 1625, 19, 23, 11, 12);
        Cell(664, 1621, 27, 31, 16, 16);
        Cell(698, 1621, 27, 31, 16, 16);
        Cell(758, 1610, 16, 24, 8, 12);
        Cell(776, 1602, 24, 32, 12, 16);
        Cell(802, 1588, 32, 44, 16, 20);
        Cell(836, 1588, 32, 44, 16, 20);
        Cell(758, 1637, 25, 16, 0, 8); // 58, detached shield trail
        Cell(784, 1637, 24, 16, 0, 8);
        Cell(810, 1637, 24, 16, 0, 8);
        Cell(836, 1637, 32, 16, 0, 8);
        Cell(857, 1563, 8, 8, 4, 4);

        var ice = sheet.AddFrameSquence("RocketIce");
        ice.AddFrame(22, 8, 566, 1478, 16, 15, 1);
        ice.AddFrame(22, 8, 650, 1478, 16, 15, 1);
        foreach (int x in new[] { 692, 728, 764, 836 })
            ice.AddFrame(19, 6, x, 1480, 24, 11, 1);
    }
}
