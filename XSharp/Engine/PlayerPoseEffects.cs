using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;

namespace XSharp.Engine;

public abstract partial class BaseEngine
{
    internal bool RenderPlayerPoseEffect(Player player, Animation animation, IRenderTarget target)
    {
        PlayerPoseOverlay? selected = null;
        foreach (var entity in Entities)
            if (entity.Alive && !entity.MarkedToRemove && entity is IPlayerPoseEffect provider && provider.GetPlayerPose(player) is { } pose)
                selected = pose;
        if (selected is not { } frames) return false;
        var sheet = GetSpriteSheetByName(frames.Sheet);
        var body = sheet.GetFrame(frames.Base);
        if (frames.UseEquipment && RenderPlayerArmor(animation, target, body))
            return true;
        animation.Render(target, body);
        Render(frames.Arms, frames.ArmsSheet);
        Render(frames.Legs, frames.LegsSheet);
        Render(frames.Body, frames.BodySheet);
        return true;
        void Render(int? frame, string source)
        {
            if (frame is { } index)
                animation.Render(target, (source == null ? sheet : GetSpriteSheetByName(source)).GetFrame(index));
        }
    }
}
