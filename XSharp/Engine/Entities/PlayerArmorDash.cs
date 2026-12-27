using XSharp.Engine.Players;

namespace XSharp.Engine.Entities;

public partial class Player
{
    [XSharp.Serialization.NotSerializable]
    private ArmorAirDashControl armorAirDashControl;
    [XSharp.Serialization.NotSerializable]
    private bool armorAirDashMotionPrepared;
    [XSharp.Serialization.NotSerializable]
    private bool nativeArmDashReleaseContext;
    [XSharp.Serialization.NotSerializable]
    private bool armorAirDashEntryUpward;
    // The inactive snapshot retains the last dash axis for presentation.
    // Only a live request can transfer that axis to a new arm or saber action.
    private bool NativeFiringFromUpwardDash => nativeArmDashReleaseContext ? armorAirDashEntryUpward :
        armorAirDashControl is { Active: true, Upward: true };
    [XSharp.Serialization.NotSerializable]
    private XSharp.Math.Fixed.Geometry.Vector armorAirDashEntryVelocity;
    private ArmorAirDashControl ArmorAirDash => armorAirDashControl ??= new();
    public bool AirDashing => armorAirDashControl?.Phase == ArmorAirDashPhase.Dash;
    public bool RecoveringAirDash => armorAirDashControl?.Phase == ArmorAirDashPhase.Recovery;
    private bool ArmorAirDashUsesDashPose => armorAirDashControl?.UsesDashPose == true;
    internal ArmorAirDashControl.State ArmorAirDashState => armorAirDashControl?.Snapshot ?? default;
    internal void RestoreArmorAirDash(ArmorAirDashControl.State state)
    {
        ArmorAirDash.Restore(state);
        armorAirDashMotionPrepared = false;
    }

    private bool UpdateArmorAirDash()
    {
        armorAirDashMotionPrepared = false;
        if (Engine.Paused)
            return false;
        if (Landed || WallJumping || WallSliding)
            armorAirDashControl?.ResetUsage();
        if (NoClip || spawning || teleporting || TakingDamage || Dying || OnLadder || WallJumping || WallSliding ||
            CrossingBossDoor || ScriptedWalking || ForcedState != PlayerState.NONE || Landed ||
            MountedVehicle != null || IsCaptured)
        {
            armorAirDashControl?.Cancel();
            return false;
        }
        bool started = commandDashStarted && armorAirDashControl?.Active == true;
        if (armorAirDashControl?.Active != true)
        {
            if (InputLocked || !PressedDash || !(Jumping || GoingUp || Falling))
                return false;
            started = ArmorAirDash.TryBegin(Engine.PlayerArmorEquipment.Legs, baseHSpeed, Direction == Direction.RIGHT, Velocity,
                Keys.HasFlag(Keys.UP), Direction == Direction.LEFT ? BlockedLeft : BlockedRight);
            if (!started)
                return false;
            commandDashActive = false;
            commandDashUpward = false;
            jumping = false;
            WallJumping = false;
            baseHSpeed = ArmorAirDashControl.Speed;
        }
        // X2 $08:BD9A and X3 $04:ADEB classify a charged release after
        // dash admission and before movement. The arm action replaces that
        // update's dash, preserving incoming VX even on entry and recovery.
        // A rejected release must still tick the charge clock only once.
        bool releaseRead = false;
        if (!InputLocked && HasNativeArmUpgrade && NativeBusterChargeState.Phase is 8 or 10 &&
            !PressingShot && !PressedShot)
        {
            ReadWeaponSwitchInput();
            if (UsesNativeCharge && Engine.SelectedSpecialWeapon == null)
            {
                UpdateNativeBusterInput();
                releaseRead = true;
            }
        }
        if (ArmorAirDash.Active)
            AdvanceArmorAirDash(started, updateWeaponInput: !releaseRead);
        UpdateBusterChargeEffects();
        if (PressedStart)
            Engine.PauseGame();
        return true;
    }

    private void AdvanceArmorAirDash(bool started, bool updateWeaponInput)
    {
        var dashPose = ReadHorizontalDashPose();
        bool right = ArmorAirDash.Snapshot.Right;
        armorAirDashEntryVelocity = Velocity;
        armorAirDashEntryUpward = ArmorAirDash.Upward;
        ArmorAirDash.Advance(!InputLocked && (commandDashActive ? HoldingCommandDash : Keys.HasFlag(Keys.DASH)),
            !commandDashActive && !InputLocked && Keys.HasFlag(right ? Keys.LEFT : Keys.RIGHT),
            !InputLocked && (Keys.HasLeft() || Keys.HasRight()), right ? BlockedRight : BlockedLeft,
            MovementGravity(),
            Underwater ? Physics.WaterMaximumFallSpeed : Physics.MaximumFallSpeed, BlockedUp);
        if (ArmorAirDash.SoundRequested && !Engine.PlayNativeSound(ArmorAirDash.Game, 0x0A, "Armor air dash", "Player", channelIndex: 0))
            PlaySound("X Dash");
        // X3 $04:8BB3 (horizontal) and $04:8BF0 (upward) clear +4F
        // when steering or timeout requests a fall, before air control resumes.
        if (!ArmorAirDash.Active && ArmorAirDash.Game == Content.OriginalGame.X3 && Physics is MegaManX3PhysicsProfile)
            WalkingResumeUpdatesRemaining = 0;
        Velocity = ArmorAirDash.Velocity;
        armorAirDashMotionPrepared = true;
        // Keep the serialized player-state layout and use the existing precached
        // dash/fall projection. Native armor/OAM poses are a separate visual concern.
        SetState(PlayerState.FALL, right ? Direction.RIGHT : Direction.LEFT, started ? 0 : -1);
        // Stored shots, Hyper Charge and Saber still need the incoming
        // dash direction and action, including on the last recovery update.
        nativeArmDashReleaseContext = true;
        x2ControllerDashPose = dashPose;
        if (!AirDashing)
            horizontalDashRequestPose = dashPose;
        bool wasShooting = Shooting;
        try
        {
            if (updateWeaponInput)
                UpdateWeaponInput();
            if (dashPose == 46 && UsesX3HorizontalAirClock)
                AdvanceDashStopClock(wasShooting, ArmorAirDashState.RecoveryRemaining == 7, RecoveringAirDash);
        }
        finally
        {
            x2ControllerDashPose = null;
            nativeArmDashReleaseContext = false;
        }
        // Recovery requests $08/00 with +$87 bit 2 set. The outgoing dash
        // still owns this frame. The following update starts at image $1B.
        if (!ArmorAirDash.Active && armorAirDashMotionPrepared && Falling && UsesOriginalAscentExit)
            x1FallGunAge = X1RiseScriptAge;
    }
}
