using XSharp.Engine.Content;

namespace XSharp.Engine.Entities;

public partial class Player
{
    internal void AdvanceX3HeartTankPalette()
    {
        if (nativeChargeControl is not { Game: OriginalGame.X3, VisibleCharge: true }) return;
        nativeChargeControl.AdvancePalette();
        ApplyNativeChargePalette();
    }

    internal void ResumeX3HeartTankMotion()
    {
        // $04:D13D..D15C restores dash substates but requests a fresh
        // $08/00 for an interrupted fall. Keep the saved speed and image
        // through the release sample, then re-enter the first fall cell.
        if (!Falling || Physics is not MegaManX3PhysicsProfile || NativeArmFiringState.Active) return;
        initializeFallAfterTransition = true;
        x1FallGunAge = 0;
    }
}
