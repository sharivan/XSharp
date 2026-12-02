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
        animation.Render(target, sheet.GetFrame(frames.Base));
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
