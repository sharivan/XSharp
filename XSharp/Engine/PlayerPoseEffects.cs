using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;

namespace XSharp.Engine;

public abstract partial class BaseEngine
{
    internal (IPlayerPoseEffect Owner, PlayerPoseOverlay Frames)? SelectPlayerPoseEffect(Player player)
    {
        (IPlayerPoseEffect, PlayerPoseOverlay)? selected = null;
        foreach (var entity in Entities)
            if (entity.Alive && !entity.MarkedToRemove && entity is IPlayerPoseEffect provider && provider.GetPlayerPose(player) is { } pose)
                selected = (provider, pose);
        return selected;
    }

    internal bool RenderPlayerPoseEffect(Player player, Animation animation, IRenderTarget target)
    {
        if (SelectPlayerPoseEffect(player) is not { } selected) return false;
        RenderScenePose(animation, target, selected.Frames);
        return true;
    }

    /// <summary>Draw a scripted player or its fixed stand-in without changing the active pilot.</summary>
    public void RenderScenePose(Animation animation, IRenderTarget target, PlayerPoseOverlay frames)
    {
        var sheet = GetSpriteSheetByName(frames.Sheet);
        var body = sheet.GetFrame(frames.Base);
        if (frames.UseEquipment && RenderPlayerArmor(animation, target, body))
            return;
        var gold = frames.UseX3HyperChipPalette && UsesX3HyperChipPalette
            ? GetPaletteByName(X3CapsulePalettes.Key(0x90, 0x1B8)) : null;
        animation.Render(target, body, presentationPalette: gold ?? (frames.UseSheetPalette ? sheet.CurrentPalette : null));
        Render(frames.Arms, frames.ArmsSheet);
        Render(frames.Legs, frames.LegsSheet);
        Render(frames.Body, frames.BodySheet);

        void Render(int? frame, string source)
        {
            if (frame is not { } index) return;
            var layer = source == null ? sheet : GetSpriteSheetByName(source);
            animation.Render(target, layer.GetFrame(index),
                presentationPalette: gold ?? (frames.UseSheetPalette ? layer.CurrentPalette : null));
        }
    }
}
