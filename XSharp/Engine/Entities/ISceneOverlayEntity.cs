using XSharp.Engine.Graphics;

namespace XSharp.Engine.Entities;

/// <summary>Presentation-only scene overlays draw after world layers and before
/// the gameplay HUD. Simulation remains in the entity lifecycle.</summary>
public interface ISceneOverlayEntity
{
    void RenderSceneOverlay(IRenderTarget target);

    // BG overlays can share this frame's map colors after the world pass
    // has cleared its temporary lighting state.
    void RenderSceneOverlay(IRenderTarget target, Palette foreground) => RenderSceneOverlay(target);
}
