namespace XSharp.Engine.Entities;

public partial class Player
{
    internal bool HasPendingNativeRecoil => pendingX3ProjectileRecoil.HasValue;

    // X3 $04:8664 selects $7A. With the body upgrade $866D halves
    // the impulse and chooses the separate $83 script instead.
    private bool UsesX23RecoilClock => Engine is { UpdatePlayerPhysicsBeforeActors: true, PlayerProfile: not null } &&
        !IsCaptured && !EncounterHeld && !ScriptedWalking &&
        (UsesX3GroundPresentation && !X3VictoryActive ||
         Physics is MegaManX2PhysicsProfile && Engine.PlayerProfile.SourceGame == Content.OriginalGame.X2 &&
         Engine.PlayerProfile.UsesLegacyVisualProjection && !X2VictoryActive);

    private bool UsesX3RecoilClock => UsesX23RecoilClock && Physics is MegaManX3PhysicsProfile;

    // $04:86AE binds row $55 directly. A later state or firing
    // request reselects the row from +$6F.
    [XSharp.Serialization.NamedSnapshotOnly] private bool x3RecoilFallRow;

    // The unarmored script has a separate trace field.
    internal X1AirPose? X3RecoilPresentation => TakingDamage && UsesX3RecoilClock && !UsesBodyRecoil
        ? RecoilCell(TakingDamageFrameCounter) : null;

    private bool AdvanceX23RecoilTransition()
    {
        if (Engine.Paused || !UsesX23RecoilClock || !TakingDamage)
            return false;
        if (TakingDamageFrameCounter == 0)
            shotFrameCounter = Consts.SHOT_DURATION; // $04:865F clears +$50, retaining +$6F.
        if (TakingDamageFrameCounter != RecoilTerminalAge)
            return false;

        // $04:8207 runs before the recovery request. Keep shot admission
        // disabled until the next visit, even when the charge is released.
        if (AdvancesX3RecoilCharge || AdvancesX2RecoilCharge)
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
            x3WalkIdlePending = Physics is MegaManX3PhysicsProfile;
            x1RequestImage = RecoilInitialImage;
            x2MovementRequestTicks = 4;
        }
        else
        {
            // Airborne recovery binds the initial falling cell immediately.
            // The next dispatch resumes steering and the retained fall speed.
            TakingDamageFrameCounter = 0;
            // X3 leaves +$6F alone. The next regular controller
            // visits consume the remaining +$50 before clearing it.
            if (!UsesX3RecoilClock) Shooting = false;
            SetState(PlayerState.FALL, 0);
            skipGroundSupportLossMotion = true;
        }
        return true;
    }
}
