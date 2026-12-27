using XSharp.Engine.Content;
using XSharp.Engine.Graphics;

namespace XSharp.Objects.X2;

public sealed partial class RabbitRideArmor
{
    private static void PrecacheVisuals()
    {
        if (Engine.GetSpriteSheetByName(RabbitRideArmorVisuals.SheetName) != null)
            return;

        var sheet = Engine.CreateSpriteSheet(RabbitRideArmorVisuals.SheetName, true, true);
        sheet.CurrentTexture = Engine.CreateImageTextureFromEmbeddedResource(typeof(RabbitRideArmor).Assembly,
            RabbitRideArmorVisuals.ImagePath);
        try
        {
            sheet.CurrentPalette = Engine.PrecachePalette(RabbitRideArmorVisuals.SheetName,
                RabbitRideArmorVisuals.ReadPalette(sheet.CurrentTexture));
            RabbitRideArmorVisuals.RegisterFrames(sheet);
        }
        finally
        {
            sheet.ReleaseCurrentTexture();
        }
    }

    private void CreateVisuals()
    {
        SpriteSheetName = PaletteName = RabbitRideArmorVisuals.SheetName;
        SetAnimationNames(RabbitRideArmorVisuals.SequenceName);
    }

    protected override void OnAnimationCreated(Animation animation)
    {
        base.OnAnimationCreated(animation);
        // Before the first spawn the editor and placement box need the open cockpit.
        // Keep InitialFrame at zero so the controller can use absolute image IDs.
        animation.CurrentFrame = RabbitRideArmorVisuals.IdleImage;
    }

    private void RefreshVisuals()
    {
        int frame = RabbitRideArmorVisuals.FrameIndex(Control.Image, Control.ThrustThisFrame);
        SetCurrentAnimationByName(RabbitRideArmorVisuals.SequenceName, frame);
        Animating = false;
    }

    protected override void RenderAnimation(IRenderTarget target, Animation animation)
    {
        // $1E and $6A/$6B share the script image. Draw the rider behind the
        // cockpit without a second clock, and never pass a thrust variant ID.
        if (!Engine.Editing && animation.Visible && Rider is { Alive: true, MarkedToRemove: false } pilot &&
            pilot.MountedVehicle == this)
            pilot.RenderRideArmorPilot(target, OriginalGame.X2, Control.Image, animation.DrawOrigin, Direction);
        base.RenderAnimation(target, animation);
    }
}
