using System.Linq;
using System.Runtime.InteropServices;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Players;

namespace XSharp.Engine;

public abstract partial class BaseEngine
{
    public const string GravityWellWeaponId = "gravity_well";
    internal const string GravityWellSheet = "X3 Gravity Well";

    private void PrepareNativeGravityWell()
    {
        const string profile = "Profiles/X3/gravity-well.json";
        if (specialWeapons.ContainsKey(GravityWellWeaponId) || !AssetExistsForPrecache(profile)) return;
        RegisterSpecialWeapon(LoadSpecialWeaponAsset(profile), new SpecialWeaponController(
            p => FireGravityWell(p, false), e => e.PrecacheEntityAssets<X3GravityWellWeapon>())
            { ChargedFire = p => FireGravityWell(p, true) });
    }

    internal bool FireGravityWell(Player player, bool charged)
    {
        if (player == null || player.Dying || player.NoClip || player.IsCaptured || player.MountedVehicle != null ||
            !CanAllocateSpinPart(player)) return false;
        foreach (var shot in Entities.OfType<X3GravityWellWeapon>())
            if (shot.PlayerOwner == player && !shot.MarkedToRemove && (shot.Alive || shot.Spawning)) return false;
        var pool = X3WeaponPool();
        if (pool is { Pool.HasFree: false }) return false;
        var origin = X3WeaponMuzzle(player, charged, out var direction);
        X3GravityWellWeapon field = Entities.Create<X3GravityWellWeapon>(new
        {
            PlayerOwner = player, Charged = charged, InitialDirection = direction,
            Origin = origin, InventoryFamily = GravityWellWeaponId
        });
        if (pool != null)
        {
            if (!pool.TryReserveUntilDeath(field, out var slot))
                throw new System.InvalidOperationException("Gravity Well slot changed during allocation.");
            field.Origin = slot.ApplyFractions(origin);
        }
        field.Spawn();
        return true;
    }

    internal void EmitGravityParticle(int half, int layer)
    {
        var pool = UseOriginalObjectSlots ? SnesObjectPoolController.GetOrCreate(this, 0x1818, 32, 40).Pool : null;
        if (Entities.Count >= Consts.MAX_ENTITIES || pool is { HasFree: false }) return;
        X3GravityParticle particle = Entities.Create<X3GravityParticle>();
        if (pool != null)
        {
            if (!pool.TryAllocate(particle.Index, out var slot))
                throw new System.InvalidOperationException("Gravity particle allocation changed.");
            particle.NativeSlot = slot;
        }
        // $01:BA0C consumes both draws only when an effect record was available.
        particle.Selector = (byte)(5 + (RNG.NextValue() & 3));
        int sample = half * 128 + (RNG.NextValue() & 127);
        int x = Camera.Left.Floor() + sample * Camera.Width.Floor() / 256;
        particle.Origin = (x, Camera.Top.Floor() + Camera.Height.Floor());
        particle.Layer = layer;
        particle.Spawn();
    }

    internal void PrecacheGravityWellArt()
    {
        PrecacheEntityAssets<X3GravityParticle>();
        if (GetSpriteSheetByName(GravityWellSheet) != null) return;
        if (AssetExistsForPrecache("Weapons/X3/GravityWellX3.json"))
        {
            CapsuleAtlasPresentation.Precache(this, "GravityWellX3", GravityWellSheet, 15, 31, category: "Weapons");
            return;
        }
        // Procedural vortex for packages without a composed atlas.
        CreateGeneratedWeaponSheet(GravityWellSheet, 31, 64, GravityWellPixel);
    }

    private void CreateGeneratedWeaponSheet(string name, int count, int size, System.Func<int, int, int, int> pixel)
    {
        int rows = (count + 7) / 8;
        var sheet = CreateSpriteSheet(name, true, true);
        var texture = CreateAtlasSource(size * 8, size * rows);
        sheet.CurrentTexture = texture;
        try
        {
            var rect = texture.LockRectangle();
            try
            {
                int[] pixels = new int[size * 8];
                for (int y = 0; y < size * rows; y++)
                {
                    for (int x = 0; x < pixels.Length; x++)
                        pixels[x] = pixel(y / size * 8 + x / size, x % size - size / 2, y % size - size / 2);
                    Marshal.Copy(pixels, 0, rect.DataPointer + y * rect.Pitch, pixels.Length);
                }
            }
            finally { texture.UnlockRectangle(); }
            var sequence = sheet.AddFrameSquence("Original");
            for (int i = 0; i < count; i++)
                sequence.AddFrame(i % 8 * size, i / 8 * size, size, size, 1, i == 0);
        }
        finally { sheet.ReleaseCurrentTexture(); }
    }

    private static int GravityWellPixel(int frame, int x, int y)
    {
        // Particle OAM footprints are 8x32, 8x24, 8x16, then three 8x8 frames.
        if (frame >= 25)
        {
            int height = frame <= 27 ? (29 - frame) * 4 : 4;
            int spread = frame <= 27 ? 2 : frame - 27;
            int distance = System.Math.Abs(x * 2 + 1) * height + System.Math.Abs(y * 2 + 1) * spread;
            if (distance > 2 * spread * height) return 0;
            return unchecked((int)(distance <= spread * height ? 0xffffffffu : 0xffcb93ffu));
        }
        int radius = frame switch
        {
            < 8 => 7, 10 => 9, 9 => 12, 8 => 15, < 15 => 18 + 3 * (frame - 11),
            < 22 => 29, < 25 => 13, _ => 4
        };
        double r = System.Math.Sqrt(x * x + y * y) / radius;
        if (r > 1) return 0;
        double wave = System.Math.Sin(3 * System.Math.Atan2(y, x) + r * 9 - frame * 0.9);
        uint color = r < .25 ? 0xff140c30u : r > .93 ? 0xff673ca7u :
            wave > .88 ? 0xfffffaffu : wave > .42 ? 0xffddaaffu :
            wave > -.25 ? 0xff9953dfu : 0xff34216eu;
        return unchecked((int)color);
    }
}
