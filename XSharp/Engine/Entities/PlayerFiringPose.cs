namespace XSharp.Engine.Entities;
public partial class Player
{
    private bool UsesX2ChainFiringTimer => Physics is MegaManX2PhysicsProfile &&
        Engine.SelectedSpecialWeapon?.Id == BaseEngine.StrikeChainWeaponId;

    private void RefreshX2ChainOnCeilingRequest()
    {
        // The rise controller processes the injected Shot before $08:9856
        // takes the ceiling branch. The fall request bypasses $B930.
        if (UsesX2ChainFiringTimer && Shooting && (NormalJumping || GoingUp) &&
            !WallJumping && Engine.HasPlayerFiringPoseSource(this))
            shotFrameCounter = 0;
    }

    private bool UsesX3FrostArmTimer => UsesX3GroundPresentation && UsesNativeX3SpecialCharge &&
        Engine.SelectedSpecialWeapon?.Id == BaseEngine.FrostShieldWeaponId;

    private bool HoldX3FrostArmTimer => HoldX3FiringTimer() ||
        NormalJumping && jumping && !WallJumping && !immediateWalkingJump && JumpScriptAge == 0 ||
        WalkingOnly && initializeWalkingAfterTransition;

    // $01:BB7A/$BBF1 run after the player. A request that bypassed
    // $04:A5E0/$A61B therefore extends +$50 above the initial 16.
    // Store elapsed age relative to 16, including its negative range.
    // $01:BC1B clears the timer only on the child allocation path.
    internal void AdvanceX3FrostArm(bool releaseChild)
    {
        if (!UsesX3FrostArmTimer || !Shooting) return;
        int timer = releaseChild ? 0 : unchecked((byte)(Consts.SHOT_DURATION - shotFrameCounter + 1));
        shotFrameCounter = Consts.SHOT_DURATION - timer;
    }

    private void AdvanceWeaponFiringPoseClock()
    {
        bool x2Chain = UsesX2ChainFiringTimer;
        bool preparingJump = NormalJumping && jumping && !WallJumping && JumpScriptAge == 0;
        // $08:980C stops walking and $08:9717 resumes it. Both return
        // through a state setter. $08:9CCC likewise prepares a ground
        // jump before the firing timer can advance.
        bool holdChainTimer = x2Chain && (preparingJump || X2WalkingIdleRequest ||
            WalkingOnly && initializeWalkingAfterTransition && WalkingResumeUpdatesRemaining > 0 &&
            !skipDashTransitionMotion);
        // $08:9D6D goes to recovery before $B930. The recovery exit at
        // $9E10 requests fall before $B957. Ordinary recovery still ticks.
        bool holdSpecialTimer = Physics is MegaManX2PhysicsProfile &&
            Engine.SelectedSpecialWeapon?.SourceGame == Content.OriginalGame.X2 &&
            (preparingJump || armorAirDashMotionPrepared && UsesX2HorizontalAirClock &&
                !AirDashing && !(RecoveringAirDash && ArmorAirDashState.Initialized));
        // $01:BEB4 checks energy ($AF60..AF68) and held Shot ($AF78).
        // The player sees the previous attachment before the late weapon
        // pass. The last paid tick still refreshes +$50 at $01:BEF5.
        bool endingDrill = UsesX3GroundPresentation &&
            Engine.SelectedSpecialWeapon?.Id == BaseEngine.TornadoFangWeaponId &&
            (!PressingShot || Engine.GetWeaponEnergy(BaseEngine.TornadoFangWeaponId) == 0);
        bool frost = UsesX3FrostArmTimer;
        if (!endingDrill && (!frost || !Shooting) && Engine.HasPlayerFiringPoseSource(this))
        {
            // $08:C43E synthesizes Shot while $1F35 holds the chain.
            // $08:B76B reloads +$50 to $10. A normal controller tail
            // ($08:B930/$B957) immediately consumes the first tick.
            shotFrameCounter = x2Chain && !holdChainTimer ? 1 : 0;
            if (!Shooting)
            {
                Shooting = true;
                RefreshAnimation();
            }
        }
        else if (Shooting && !holdChainTimer && !holdSpecialTimer && !(frost ? HoldX3FrostArmTimer : HoldX3GroundFiringTimer))
        {
            // X2 $08:9CCC -> $B9C8 prepares the jump before $B930 can
            // decrement +$50. Walking jumps that already moved still tick.
            // Wall-kick release at $9B8B and landing completion at $99B0
            // also return before $B930.
            if (Physics is MegaManX2PhysicsProfile && Engine.PlayerBuster is Players.MegaManX2BusterProfile &&
                Engine.SelectedSpecialWeapon == null)
            {
                if (shotFrameCounter == 0)
                    CaptureX2WalkResumeShot();
                bool preWalkRequest = PreWalking && initializeWalkingAfterTransition &&
                    UsesX2PreWalkBuster && x2ControllerGroundPose == 0;
                // Support loss still runs weapon input in the outgoing action.
                // $08:96D7, $9795, $9800 and $9CD8 jump to $BA25 before
                // $B957/$B930 can spend a tick of the firing pose.
                if (preparingJump || X2WallKickFallRequest || X2LandingIdleRequest ||
                    !preWalkRequest && X2GroundRequestPresentation.HasValue || HasLostGroundSupport)
                    return;
                // $08:97A6 requests WALK before $97AE. The managed
                // animation end callback changes the state after input.
                if (X2FiringPreWalk && CurrentAnimation.CurrentFrame == 4)
                    return;

                // Unlike a fast walk resume, the ordinary pre-walk request
                // reaches the idle tail. Accepted fire or expiry replaces
                // the outgoing cell that was captured before weapon input.
                if (preWalkRequest)
                {
                    if (shotFrameCounter == 0)
                        PublishX2WalkRequest(new X1AirPose(49, 4, "Shooting", 0));
                    else if (shotFrameCounter == Consts.SHOT_DURATION)
                        PublishX2WalkRequest(new X1AirPose(0, 80, "Stand", 0));
                }
            }

            if (++shotFrameCounter > Consts.SHOT_DURATION)
            {
                // $08:97AE -> $B95F and $04:A61F bind the neutral startup
                // row at all eight ticks. The atlas still advances once.
                if (X2FiringPreWalk || X3PreWalkFiringRow)
                    x2PreWalkRestartOffset = (byte)(CurrentAnimation.CurrentFrame + 1);
                bool restartIdle = X2StandingBuster && !x1RequestImage.HasValue;
                Shooting = false;
                RefreshAnimation();
                // $08:B95F selects the idle row and returns before an
                // animation advance. Never carry the shot's atlas index.
                if (restartIdle && CurrentAnimationName == "Stand")
                    HoldX2StandingCell();
            }
            else if (shotFrameCounter == 1 && X2StandingBuster && !x1RequestImage.HasValue)
            {
                // $08:B79A also restarts the firing row on a second shot.
                HoldX2StandingCell();
            }
        }
    }
}
