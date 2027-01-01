using XSharp.Engine.Content;

namespace XSharp.Engine.Entities;

public partial class Player
{
    internal void AdvancePickupPalette(OriginalGame game)
    {
        if (nativeChargeControl is not { VisibleCharge: true } || nativeChargeControl.Game != game) return;
        nativeChargeControl.AdvancePalette();
        ApplyNativeChargePalette();
    }

    internal void ResumeX3PickupMotion()
    {
        if (Physics is not MegaManX3PhysicsProfile || NativeArmFiringState.Active) return;
        // $04:D130 returns the walking action through its entry at
        // $04:83EC. The held release still shows the old cell. On this
        // next player visit the normal walk clock consumes the first tick.
        if (WalkingOnly && !Shooting && !IsCaptured && !EncounterHeld && !ScriptedWalking && UsesX3GroundPresentation)
        {
            x1WalkGunFrame = 0;
            x1WalkGunRemaining = X1WalkingDurations[0];
            CurrentAnimation?.Start(0);
            return;
        }
        // $04:D15C clears the saved-phase bit for ordinary idle.
        // $04:82F4 binds the current row without advancing the first cell.
        if (Standing && !Shooting && !IsCaptured && !EncounterHeld && !ScriptedWalking &&
            UsesX3GroundPresentation && CurrentAnimationName is "Tired" or "Stand")
        {
            SetState(PlayerState.STAND, 0);
            CurrentAnimation?.Start(0);
            x3WalkIdlePending = true;
            return;
        }
        // $04:D13D..D15C restores dash substates but requests a fresh
        // $08/00 for an interrupted fall. Keep the saved speed and image
        // through the release sample, then re-enter the first fall cell.
        if (!Falling) return;
        initializeFallAfterTransition = true;
        x1FallGunAge = 0;
    }
}
