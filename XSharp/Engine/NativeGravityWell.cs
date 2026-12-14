using System.Linq;
using System.Runtime.InteropServices;
using XSharp.Engine.Entities;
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

    internal void PrecacheGravityWellArt()
    {
        if (GetSpriteSheetByName(GravityWellSheet) != null) return;
        if (AssetExistsForPrecache("Weapons/X3/GravityWellX3.json"))
        {
            CapsuleAtlasPresentation.Precache(this, "GravityWellX3", GravityWellSheet, 15, 31, category: "Weapons");
            return;
        }
        // Procedural vortex for packages without a composed atlas.
        const int size = 64;
        var sheet = CreateSpriteSheet(GravityWellSheet, true, true);
        var texture = CreateAtlasSource(size * 8, size * 4);
        sheet.CurrentTexture = texture;
        try
        {
            var rect = texture.LockRectangle();
            try
            {
                int[] pixels = new int[size * 8];
                for (int y = 0; y < size * 4; y++)
                {
                    for (int x = 0; x < pixels.Length; x++)
                        pixels[x] = GravityWellPixel(y / size * 8 + x / size, x % size - 32, y % size - 32);
                    Marshal.Copy(pixels, 0, rect.DataPointer + y * rect.Pitch, pixels.Length);
                }
            }
            finally { texture.UnlockRectangle(); }
            var sequence = sheet.AddFrameSquence("Original");
            for (int i = 0; i < 31; i++)
                sequence.AddFrame(i % 8 * size, i / 8 * size, size, size, 1, i == 0);
        }
        finally { sheet.ReleaseCurrentTexture(); }
    }

    private static int GravityWellPixel(int frame, int x, int y)
    {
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
