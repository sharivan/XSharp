using System.Linq;
using System.Runtime.InteropServices;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Weapons;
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
            !CanAllocateSpinPart(player) || Entities.OfType<X3FrostShieldWeapon>().Any(s =>
                s.PlayerOwner == player && !s.MarkedToRemove && (s.Alive || s.Spawning)))
            return false;
        var direction = player.WallSliding ? player.Direction.Oposite() : player.Direction;
        Entities.Create<X3FrostShieldWeapon>(new
        {
            PlayerOwner = player, Charged = charged, InitialDirection = direction, Origin = player.SpecialWeaponGunOrigin
        }).Target.Spawn();
        return true;
    }

    internal void PrecacheFrostShieldArt()
    {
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
