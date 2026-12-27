using XSharp.Engine.Content;
using XSharp.Engine.Graphics;
using XSharp.Serialization;

namespace XSharp.Engine.Entities.Objects;

public sealed partial class ChimeraRideArmor
{
    [NamedSnapshotOnly] private RidePose pilotSelector;
    [NamedSnapshotOnly] private int pilotAge;

    private void AttachPilot(Player pilot)
    {
        rider = Engine.Entities.GetReferenceTo(pilot);
        // $03:A170 clears the player's +$6B countdown and $03:A178 restores
        // submission. Only the chassis damage handler can blink a seated X.
        pilot.Blinking = false;
        pilot.InvisibleOnNextFrame = false;
    }

    // $03:A267 restarts the player's clock independently of the chassis.
    // The boarding request at $03:967C is repeated on entry at $03:9CE0.
    // A sustained stationary or falling pose is submitted every update.
    private void SelectPilotPose(RidePose selector, int age = 0)
    {
        if (Rider == null || Overheating)
            return;
        if (StationHeld)
            pilotAge = age + 1;
        else if (selector != pilotSelector || age == 0 && selector is not (RidePose.Idle or RidePose.Fall))
            pilotAge = 0;
        pilotSelector = selector;
    }

    // $04:A009 advances even on the installation visit. This also runs
    // while a recoil temporarily holds the ordinary chassis animation.
    private void AdvancePilot()
    {
        if (Rider != null)
            pilotAge++;
    }

    internal int? PilotImage => Rider is { Alive: true, MarkedToRemove: false } pilot && pilot.MountedVehicle == this
        ? RideArmorArt.Image(Engine.RideArmorScripts, pilotSelector, pilotAge) : null;

    public override void Render(IRenderTarget target)
    {
        // $03:A4A3 suppresses both submissions on odd damage ticks. The
        // independent warning at $03:A4B7 suppresses only the chassis.
        bool warningFlash = Overheating && warningTicks == warningInterval + 1;
        if (!Engine.Editing && Alive && !MarkedToRemove && Visible &&
            (!InvisibleOnNextFrame || warningFlash) && CurrentAnimation is { Visible: true } body &&
            PilotImage is int image)
            Rider.RenderRideArmorPilot(target, OriginalGame.X3, image, body.DrawOrigin, Direction);
        base.Render(target);
    }
}
