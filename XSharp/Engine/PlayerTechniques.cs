using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Engine.Games;
using XSharp.Engine.Content;
using XSharp.Engine.Entities.Effects;
using System.Linq;

namespace XSharp.Engine;

public abstract partial class BaseEngine
{
    internal const string HadoukenPlayerSheet = "Hadouken Player X1";
    internal const string HadoukenProjectileSheet = "Hadouken Projectile X1";
    internal const string ShoryukenPlayerSheet = "Shoryuken Player X2";
    internal const string ShoryukenFlameSheet = "Shoryuken Flame X2";
    internal const string SaberPlayerSheet = "Z-Saber Player X3";
    internal const string SaberWeaponSheet = "Z-Saber Weapon X3";
    internal const string SaberReadyPalette = "Z-Saber Ready X3";
    public bool PlayerHasZSaber
    {
        get => GameManager?.Context.ZSaber == true;
        set
        {
            // Snapshot restore applies the inventory and buster before the console
            // refreshes its stored value. Only an actual removal cancels a charge.
            if (GameManager?.Context is not { } session || session.ZSaber == value)
                return;
            if (!value)
                Player?.OnArmorEquipmentChanging();
            session.ZSaber = value;
        }
    }
    internal bool SaberPrepared => GetSpriteSheetByName(SaberPlayerSheet) != null;
    internal bool SaberWeaponsActive => Entities.OfType<X3SaberWeapon>().Any(weapon => !weapon.MarkedToRemove && (weapon.Alive || weapon.Spawning));
    public bool PlayerHasShoryuken
    {
        get => GameManager?.Context.Shoryuken == true;
        set { if (GameManager != null) GameManager.Context.Shoryuken = value; }
    }
    public bool PlayerHasHadouken
    {
        get => GameManager?.Context.Hadouken == true;
        set
        {
            if (GameManager != null) GameManager.Context.Hadouken = value;
        }
    }
    internal void PrecachePlayerTechniquesForEntity()
    {
        if (AssetExistsForPrecache("Techniques/X3/SaberPlayerX3.json"))
        {
            CapsuleAtlasPresentation.Precache(this, "SaberPlayerX3", SaberPlayerSheet, 0, 110, true, "X3", "Techniques");
            CapsuleAtlasPresentation.Precache(this, "SaberWeaponX3", SaberWeaponSheet, 0x4F, 30, false, "X3", "Techniques");
            using var source = OpenAssetForPrecache("Techniques/X3/SaberReadyPaletteX3.json");
            using var doc = System.Text.Json.JsonDocument.Parse(source);
            var root = doc.RootElement;
            if (root.GetProperty("Schema").GetInt32() != 1 || root.GetProperty("Game").GetString() != "X3") throw new System.IO.InvalidDataException("Invalid saber palette.");
            var colors = root.GetProperty("Palette").EnumerateArray().Select(c => new XSharp.Graphics.Color(c[0].GetInt32(), c[1].GetInt32(), c[2].GetInt32(), c[3].GetInt32())).ToArray();
            if (colors.Length != 16) throw new System.IO.InvalidDataException("Invalid saber palette size.");
            PrecachePalette(SaberReadyPalette, colors);
            PrecacheEntityAssets<X3SaberWeapon>(); PrecacheEntityAssets<X3SaberImpactEffect>(); PrecacheNativeSoundContext(OriginalGame.X3);
        }
        if (AssetExistsForPrecache("Techniques/X2/ShoryukenPlayerX2.json"))
        {
            CapsuleAtlasPresentation.Precache(this, "ShoryukenPlayerX2", ShoryukenPlayerSheet, 0, 20, true, "X2", "Techniques");
            CapsuleAtlasPresentation.Precache(this, "ShoryukenFlameX2", ShoryukenFlameSheet, 0x40, 5, false, "X2", "Techniques");
            PrecacheEntityAssets<X2ShoryukenWeapon>(); PrecacheEntityAssets<X2ShoryukenTrailEffect>();
        }
        if (!AssetExistsForPrecache("Techniques/X1/HadoukenPlayerX1.json")) return;
        CapsuleAtlasPresentation.Precache(this, "HadoukenPlayerX1", HadoukenPlayerSheet, 0, 15, true, "X1", "Techniques");
        CapsuleAtlasPresentation.Precache(this, "HadoukenProjectileX1", HadoukenProjectileSheet, 0xAB, 6, false, "X1", "Techniques");
        PrecacheEntityAssets<X1HadoukenWeapon>();
        PrecacheNativeSoundContext(OriginalGame.X1);
    }
    internal bool HadoukenPrepared => GetSpriteSheetByName(HadoukenPlayerSheet) != null;
    internal bool SpawnSaberWeapon(Player owner, bool wave, XSharp.Math.Fixed.Geometry.Vector origin, Direction direction)
    {
        if (!CanAllocateX3ArmPart(owner)) return false;
        X3SaberWeapon sword = Entities.Create<X3SaberWeapon>(new { PlayerOwner = owner, Wave = wave, Origin = origin, InitialDirection = direction });
        owner.shots++;
        sword.SpawnInSlot(X3WeaponPool());
        return true;
    }
    internal void SpawnSaberImpact(XSharp.Math.Fixed.Geometry.Vector origin, Direction direction)
    {
        if (Entities.Count >= Consts.MAX_ENTITIES) return;
        X3SaberImpactEffect effect = Entities.Create<X3SaberImpactEffect>(new { Origin = origin, InitialDirection = direction }); effect.Spawn();
    }
    internal bool RenderSaberPlayer(Animation animation, IRenderTarget target, byte image)
    {
        var sheet = GetSpriteSheetByName(SaberPlayerSheet); if (sheet == null || image >= 22) return false;
        int start = image * 5; var equipment = PlayerArmorEquipment;
        animation.Render(target, sheet.GetFrame(start + (equipment.Helmet?.Game == OriginalGame.X3 ? 1 : 0)));
        if (equipment.Arms?.Game == OriginalGame.X3) animation.Render(target, sheet.GetFrame(start + 2));
        if (equipment.Body?.Game == OriginalGame.X3) animation.Render(target, sheet.GetFrame(start + 3));
        if (equipment.Legs?.Game == OriginalGame.X3) animation.Render(target, sheet.GetFrame(start + 4));
        return true;
    }
    internal bool ShoryukenPrepared => GetSpriteSheetByName(ShoryukenPlayerSheet) != null;
    internal bool HadoukenInFlight => Entities.OfType<X1HadoukenWeapon>().Any(weapon => !weapon.MarkedToRemove && (weapon.Alive || weapon.Spawning));
    internal bool ShoryukenWeaponActive => Entities.OfType<X2ShoryukenWeapon>().Any(weapon => !weapon.MarkedToRemove && (weapon.Alive || weapon.Spawning));
    internal void FireShoryuken(Player player)
    {
        if (!CanAllocateGigaWeapon) return;
        X2ShoryukenWeapon attack = Entities.Create<X2ShoryukenWeapon>(new { PlayerOwner = player }); attack.Spawn();
    }
    internal void EmitShoryukenTrail(Player owner, XSharp.Math.Fixed.Geometry.Vector origin, Direction direction)
    {
        if (Entities.Count >= Consts.MAX_ENTITIES) return;
        var pool = UseOriginalObjectSlots ? SnesObjectPoolController.GetOrCreate(this, 0xB48, 32, 12).Pool : null;
        if (pool is { HasFree: false }) return;
        X2ShoryukenTrailEffect effect = Entities.Create<X2ShoryukenTrailEffect>(new { PlayerOwner = owner, Origin = origin, Direction = direction });
        if (pool != null)
        {
            if (!pool.TryAllocate(effect.Index, out var slot)) throw new System.InvalidOperationException("Shoryuken small allocation changed.");
            effect.NativeSlot = slot;
        }
        effect.Layer = owner.Layer; effect.Spawn();
    }
    internal bool RenderShoryuken(Animation animation, IRenderTarget target, byte image)
    {
        var sheet = GetSpriteSheetByName(ShoryukenPlayerSheet); if (sheet == null) return false;
        int start = image switch { 29 => 0, 109 => 5, 110 => 10, 111 => 15, _ => -1 }; if (start < 0) return false;
        var equipment = PlayerArmorEquipment;
        animation.Render(target, sheet.GetFrame(start + (equipment.Helmet?.Game == OriginalGame.X2 ? 1 : 0)));
        if (equipment.Arms?.Game == OriginalGame.X2) animation.Render(target, sheet.GetFrame(start + 2));
        if (equipment.Body?.Game == OriginalGame.X2) animation.Render(target, sheet.GetFrame(start + 3));
        if (equipment.Legs?.Game == OriginalGame.X2) animation.Render(target, sheet.GetFrame(start + 4));
        return true;
    }
    internal void FireHadouken(Player player)
    {
        // The cue precedes slot allocation in81:9025, including allocation failure.
        PlayNativeSound(OriginalGame.X1, 0xAF, "Hadouken", "Player", channelIndex: 1);
        if (!CanAllocateX1ArmPart(player)) return;
        X1HadoukenWeapon shot = Entities.Create<X1HadoukenWeapon>(new { PlayerOwner = player, Origin = player.Origin, InitialDirection = player.Direction });
        player.shots++;
        shot.Spawn();
    }
    internal bool RenderHadouken(Player player, Animation animation, IRenderTarget target, byte image)
    {
        var sheet = GetSpriteSheetByName(HadoukenPlayerSheet);
        if (sheet == null || image is < 82 or > 84) return false;
        int start = (image - 82) * 5;
        var equipment = PlayerArmorEquipment;
        animation.Render(target, sheet.GetFrame(start));
        if (equipment.Helmet?.Game == OriginalGame.X1) animation.Render(target, sheet.GetFrame(start + 1));
        if (equipment.Arms?.Game == OriginalGame.X1) animation.Render(target, sheet.GetFrame(start + 2));
        if (equipment.Body?.Game == OriginalGame.X1) animation.Render(target, sheet.GetFrame(start + 3));
        if (equipment.Legs?.Game == OriginalGame.X1) animation.Render(target, sheet.GetFrame(start + 4));
        return true;
    }
}
