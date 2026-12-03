using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Engine.Games;
using XSharp.Engine.Content;

namespace XSharp.Engine;

public abstract partial class BaseEngine
{
    internal const string HadoukenPlayerSheet = "Hadouken Player X1";
    internal const string HadoukenProjectileSheet = "Hadouken Projectile X1";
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
        if (!AssetExistsForPrecache("Techniques/X1/HadoukenPlayerX1.json")) return;
        CapsuleAtlasPresentation.Precache(this, "HadoukenPlayerX1", HadoukenPlayerSheet, 0, 15, true, "X1", "Techniques");
        CapsuleAtlasPresentation.Precache(this, "HadoukenProjectileX1", HadoukenProjectileSheet, 0xAB, 6, false, "X1", "Techniques");
        PrecacheEntityAssets<X1HadoukenWeapon>();
        PrecacheNativeSoundContext(OriginalGame.X1);
    }
    internal bool HadoukenPrepared => GetSpriteSheetByName(HadoukenPlayerSheet) != null;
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
