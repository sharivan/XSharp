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
