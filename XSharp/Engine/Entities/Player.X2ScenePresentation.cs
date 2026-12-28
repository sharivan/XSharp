using XSharp.Engine.Entities.Objects;

namespace XSharp.Engine.Entities;

public partial class Player
{
    internal readonly record struct X2SceneImage(byte Image, byte Ticks, bool Rebind = false);

    // Read the same owners as RenderPlayerPoseEffect and RenderGigaCrushPlayer
    // without resolving graphics, ticking a script or creating a controller.
    internal X2SceneImage? X2ScenePresentation
    {
        get
        {
            X2SceneImage? selected = null;
            if (InputLocked)
                foreach (var entity in Engine.Entities)
                    if (entity is X2CapsulePlayerScene { Alive: true, MarkedToRemove: false } scene &&
                        scene.PresentationFor(this) is { } pose)
                        selected = pose;
            if (selected != null) return selected;
            if (X2VictoryPresentation is { } victory) return victory.Pose;
            return GigaCrushInvulnerable ? new X2SceneImage(gigaCrush.Image, gigaCrush.Remaining) : null;
        }
    }
}
