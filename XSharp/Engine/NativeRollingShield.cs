using System;
using System.IO;
using System.Linq;
using System.Text.Json;
using XSharp.Graphics;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Players;

namespace XSharp.Engine;

public abstract partial class BaseEngine
{
    public const string RollingShieldWeaponId = "rolling_shield";
    internal const string RollingShieldSheet = "X1 Rolling Shield";

    internal static readonly string[] RollingShieldPalettes =
        [RollingShieldSheet, RollingShieldSheet + " 1", RollingShieldSheet + " 2", RollingShieldSheet + " 3", RollingShieldSheet + " 4"];

    private void PrepareNativeRollingShield()
    {
        const string profile = "Profiles/X1/rolling-shield.json";
        if (specialWeapons.ContainsKey(RollingShieldWeaponId) || !AssetExistsForPrecache(profile)) return;
        RegisterSpecialWeapon(LoadSpecialWeaponAsset(profile), new SpecialWeaponController(
            p => FireRollingShield(p, false), e => e.PrecacheEntityAssets<X1RollingShieldWeapon>())
            { ChargedFire = p => FireRollingShield(p, true) });
    }

    private bool FireRollingShield(Player player, bool charged)
    {
        if (player == null || player.Dying || player.NoClip || player.CaptureBlocksWeaponInput || player.MountedVehicle != null ||
            ActivePlayerWeapons(player).OfType<X1RollingShieldWeapon>().Any()) return false;
        var direction = player.WallSliding ? player.Direction.Oposite() : player.Direction;
        var origin = charged ? player.Origin : X1ShotgunIceControl.Muzzle(player.Origin, player.X1ArmGunPose / 2, direction == Direction.RIGHT);
        var pool = UseOriginalObjectSlots ? SnesObjectPoolController.GetOrCreate(this, 0x1228, 64, 8) : null;
        if (Entities.Count >= Consts.MAX_ENTITIES || pool?.Pool.HasFree == false) return false;
        X1RollingShieldWeapon shot = Entities.Create<X1RollingShieldWeapon>(new
        {
            PlayerOwner = player, Origin = origin, InitialDirection = direction, Charged = charged,
            InventoryFamily = RollingShieldWeaponId
        });
        if (pool != null)
        {
            if (!pool.TryReserveUntilDeath(shot, out var slot)) { shot.Kill(); return false; }
            shot.NativeSlot = slot;
        }
        shot.Spawn();
        PlayNativeSound(OriginalGame.X1, charged ? X1RollingShieldData.ChargeSound : X1RollingShieldData.LaunchSound,
            "Rolling Shield", "Player");
        return true;
    }

    internal void PrecacheRollingShieldArt()
    {
        const string asset = "Weapons/X1/RollingShieldX1.json";
        using var source = OpenAssetForPrecache(asset);
        using var document = JsonDocument.Parse(source);
        if (GetSpriteSheetByName(RollingShieldSheet) == null && !TryPrepareRollingShieldPieces(document.RootElement))
            CapsuleAtlasPresentation.Precache(this, "RollingShieldX1", RollingShieldSheet, 0x48, 16, game: "X1", category: "Weapons");
        PrecacheNativeWeaponPlayerPalette(asset, "X1 Rolling Shield Player");
        // Older local asset packages can still render with the base palette.
        if (!document.RootElement.TryGetProperty("PulsePalettes", out var rows)) return;
        var palettes = rows.Deserialize<int[][][]>();
        if (palettes?.Length != RollingShieldPalettes.Length)
            throw new InvalidDataException("Expected five Rolling Shield palettes.");
        for (int i = 1; i < palettes.Length; i++)
        {
            if (GetPaletteByName(RollingShieldPalettes[i]) != null) continue;
            if (palettes[i]?.Length != 16 || palettes[i].Any(c => c?.Length != 4 || c.Any(v => (uint)v > 255)))
                throw new InvalidDataException("Invalid Rolling Shield palette.");
            var colors = Array.ConvertAll(palettes[i], c => new Color(c[0], c[1], c[2], c[3]));
            colors[0] = Color.Transparent;
            PrecachePalette(RollingShieldPalettes[i], colors);
        }
    }

    private bool TryPrepareRollingShieldPieces(JsonElement metadata)
    {
        // Respect replacement atlases and keep the original package usable
        // when a reduced common package omits the weapons sheet.
        const string art = X1RollingShieldPresentation.Art;
        if (!metadata.TryGetProperty("Source", out var source) ||
            !source.TryGetProperty("Art", out var kind) || kind.GetString() != "Procedural" ||
            !AssetExistsForPrecache(art)) return false;
        var atlas = metadata.Deserialize<CapsuleAtlasMetadata>() ?? throw new InvalidDataException("Missing Rolling Shield metadata.");
        CapsuleAtlasPresentation.Validate(atlas, 0x48, 16, "X1");
        using var texture = CreateImageTextureFromAsset(art);
        if (texture.Width != 1024 || texture.Height != 2048) return false;
        var colors = Array.ConvertAll(atlas.Palette, c => new Color(c[0], c[1], c[2], c[3]));
        colors[0] = Color.Transparent;
        var palette = PrecachePalette(RollingShieldSheet, colors);
        var sheet = CreateSpriteSheet(RollingShieldSheet, true, true);
        sheet.CurrentPalette = palette;
        sheet.CurrentTexture = texture;
        try { X1RollingShieldPresentation.Bind(sheet); }
        finally { sheet.CurrentTexture = null; }
        return true;
    }
}
