using XSharp.Engine.Entities.Objects;

namespace XSharp.Engine.Entities;

/// <summary>Mounted X2 controllers own the rider clock, including
/// repeated entries of one image. Presentation reads never advance it.</summary>
public interface IX2PilotPresentation
{
    (byte Image, byte Ticks, bool Rebind)? GetPilotPose(Player player);
}

public partial class Player
{
    internal readonly record struct X2SceneImage(byte Image, byte Ticks, bool Rebind = false);

    // Read the same owners as RenderPlayerPoseEffect and RenderGigaCrushPlayer
    // without resolving graphics, ticking a script or creating a controller.
    internal X2SceneImage? X2ScenePresentation
    {
        get
        {
            if (MountedVehicle is IX2PilotPresentation vehicle && vehicle.GetPilotPose(this) is { } pilot)
                return new X2SceneImage(pilot.Image, pilot.Ticks, pilot.Rebind);
            if (sceneInputOwner?.Target is { Alive: true, MarkedToRemove: false } and IX2PilotPresentation rider &&
                rider.GetPilotPose(this) is { } scripted)
                return new X2SceneImage(scripted.Image, scripted.Ticks, scripted.Rebind);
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
