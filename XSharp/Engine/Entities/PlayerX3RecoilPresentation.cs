namespace XSharp.Engine.Entities;

public partial class Player
{
    // X3 $04:8664 selects $7A. With the body upgrade $866D halves
    // the impulse and chooses the separate $83 script instead.
    private bool UsesX3RecoilScript => UsesX3GroundPresentation && Engine.UpdatePlayerPhysicsBeforeActors &&
        Engine.PlayerArmorEquipment.Body == null && !IsCaptured && !EncounterHeld && !ScriptedWalking &&
        !X3VictoryActive;

    internal X1AirPose? X3RecoilPresentation => TakingDamage && UsesX3RecoilScript
        ? RecoilCell(TakingDamageFrameCounter) : null;

    private bool AdvanceX3RecoilTransition()
    {
        if (Engine.Paused || !UsesX3RecoilScript || !TakingDamage)
            return false;
        if (TakingDamageFrameCounter == 0)
            shotFrameCounter = Consts.SHOT_DURATION; // $04:865F clears +$50, retaining +$6F.
        if (TakingDamageFrameCounter != 30)
            return false;

        // $04:8207 runs before the recovery request. Keep shot admission
        // disabled until the next visit, even when the charge is released.
        if (AdvancesX3RecoilCharge)
        {
            UpdateWeaponInput();
            UpdateBusterChargeEffects();
        }

        // $04:868D tests the final animation marker before $86CD can
        // clear grounded speed. $8696 installs sixty protected updates.
        RecoverBodyBarrier();
        MakeInvincible(60, true);
        startedRecoilProtection = true;
        if (Landed)
        {
            SetStandState(0, false);
            skipIdleTransitionMotion = true;
            x3WalkIdlePending = true;
            x1RequestImage = 0x33;
            x2MovementRequestTicks = 4;
        }
        else
        {
            // Airborne recovery binds the initial falling cell immediately.
            // The next dispatch resumes steering and the retained fall speed.
            TakingDamageFrameCounter = 0;
            Shooting = false;
            SetState(PlayerState.FALL, 0);
            skipGroundSupportLossMotion = true;
        }
        return true;
    }
}
