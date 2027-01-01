using System;
using XSharp.Engine.Content;
using XSharp.Engine.Players;

namespace XSharp.Engine.Entities;

public partial class Player
{
    [XSharp.Serialization.NotSerializable] private CommandDashControl commandDashControl;
    [XSharp.Serialization.NotSerializable] private bool commandDashActive;
    [XSharp.Serialization.NotSerializable] private bool commandDashUpward;
    [XSharp.Serialization.NotSerializable] private bool commandDashStarted;
    [XSharp.Serialization.NotSerializable] private bool commandDashWasHeld;
    [XSharp.Serialization.NotSerializable] private byte commandWallDashRemaining;
    internal readonly record struct CommandDashState(CommandDashControl.State Parser, bool Active,
        bool Upward, bool Started, bool WasHeld, byte WallRemaining);
    internal CommandDashState CommandDashSnapshot => new(commandDashControl?.Snapshot ?? default,
        commandDashActive, commandDashUpward, commandDashStarted, commandDashWasHeld, commandWallDashRemaining);

    private bool HoldingCommandDash => HoldsCommandDash(Keys);
    private bool HoldsCommandDash(Keys keys)
    {
        return commandDashActive && (commandDashUpward
        ? keys.HasFlag(Keys.UP) : keys.HasFlag(Direction == Direction.RIGHT ? Keys.RIGHT : Keys.LEFT));
    }

    private const byte X2HeldWallDashWindow = 16;

    internal void ValidateCommandDashFlags(CommandDashState value)
    {
        int wallLimit = UsesX2WallKickDispatch ? X2HeldWallDashWindow : 10;
        if (value.WallRemaining > wallLimit || value.Upward && !value.Active || value.Started && !value.Active)
            throw new ArgumentException("Invalid player command dash state.");
    }

    internal void RestoreCommandDash(CommandDashState value)
    {
        var control = new CommandDashControl();
        control.Restore(value.Parser);
        ValidateCommandDashFlags(value);
        commandDashControl = control;
        commandDashActive = value.Active;
        commandDashUpward = value.Upward;
        commandDashStarted = value.Started;
        commandDashWasHeld = value.WasHeld;
        commandWallDashRemaining = value.WallRemaining;
    }

    // $04:A8C8 still reads direction edges in action $18, including
    // the release visit. A second match reaches $A93F but cannot start
    // a dash. Keep the saved movement and wall reservation untouched.
    internal void AdvanceX3PickupCommand()
    {
        if (Engine.PlayerProfile.SourceGame != OriginalGame.X3 || Engine.Paused || InputLocked ||
            NoClip || X3VictoryActive || !Engine.CanPlayerDash ||
            !Engine.DispatchingX3HealthRecovery && !Engine.DispatchingX3HeartTank)
            return;

        (commandDashControl ??= new()).Advance(Keys & ~LastKeys, true, true, static _ => false);
    }

    private void AdvanceCommandDash()
    {
        if (Engine.Paused)
            return;
        commandDashWasHeld = HoldsCommandDash(LastKeys);
        commandDashStarted = false;
        if (NoClip)
        {
            commandDashActive = false;
            commandDashUpward = false;
            return;
        }
        if (!Dashing && !AirDashing)
        {
            commandDashActive = false;
            commandDashUpward = false;
        }
        // Input locks suspend the buffer. Losing the dash ability invalidates
        // it, even during the stationary preparation for a wall kick.
        bool canDash = Engine.CanPlayerDash;
        bool enabled = !InputLocked && canDash;
        if (!canDash)
            commandWallDashRemaining = 0;
        else if (enabled && commandWallDashRemaining != 0)
            commandWallDashRemaining--;

        // X2 $08:BB8D..BBB6 also accepts a fresh button edge in $10/$12.
        // This side probe has no headroom test. It reserves the kick without
        // consuming the input or preventing normal air dash admission.
        if (enabled && UsesX2WallKickDispatch && PressedDash &&
            (PreWalking || Falling || WallJumping || WallSliding) &&
            !AirDashing && !RecoveringAirDash && nativeArmFiring?.Active != true &&
            GetWallJumpDir() != Direction.NONE)
            commandWallDashRemaining = 10;
        bool allowUp = Engine.PlayerProfile.SourceGame == OriginalGame.X3 || Engine.PlayerArmorEquipment.Legs?.Game == OriginalGame.X3;
        (commandDashControl ??= new()).Advance(Keys & ~LastKeys, enabled, allowUp, TryStartCommandDash);
    }

    private bool TryStartCommandDash(Keys request)
    {
        if (!Engine.CanPlayerDash || spawning || teleporting || TakingDamage || Dying ||
            OnLadder || WallJumping || WallSliding || CrossingBossDoor || ScriptedWalking ||
            ForcedState != PlayerState.NONE || MountedVehicle != null || IsCaptured || GigaCrushing || nativeArmFiring?.Active == true ||
            hadoukenAction?.Active == true || Shoryukening || SaberSlashing)
            return false;
        // The air dash projects FALL while its native action is $54/$56 or
        // $68/$6A. Those actions can't make another command or reserve a kick.
        bool x23 = Engine.PlayerProfile.SourceGame is OriginalGame.X2 or OriginalGame.X3;
        if (x23 && (AirDashing || RecoveringAirDash))
            return false;
        if (((x23 ? PreWalking : Walking) || Falling) && CanWallJump)
        {
            commandWallDashRemaining = 10;
            // X2 $08:BB20 and X3 $04:A907 fall through to dash admission.
            // Only an accepted dash preserves the parser's remaining time.
            if (!x23)
                return true;
        }
        Direction facing = Keys.HasLeft() ? Direction.LEFT : Keys.HasRight() ? Direction.RIGHT : Direction;
        bool blocked = Direction == Direction.RIGHT ? BlockedRight : BlockedLeft;
        bool upward = request == Keys.UP;
        // $08:BB49 and $04:A93F admit the outgoing ground action before
        // its support test, including the last step off a platform.
        if ((Landed || x23 && Physics.UseOriginalGroundSupportLossTiming) && (Standing || Walking || Landing))
        {
            if (upward || blocked)
                return false;
            Direction = facing;
            dashFrameCounter = 0;
            dashReleased = false;
            bool release = NativeDashJumpRelease;
            if (!release)
            {
                baseHSpeed = Physics.DashSpeed;
                // X1 clears the stored landing speed before deferred contact.
                Velocity = new(facing == Direction.LEFT ? -baseHSpeed : baseHSpeed,
                    Physics is StrictMegaManXPhysicsProfile ? 0 : Velocity.Y);
            }
            // A release selects the arm action before dash initialization.
            // Keep its incoming velocity and suppress the unused dash cue.
            SetState(PlayerState.PRE_DASH, 0);
            if (!release)
                PlayGroundDashSound();
        }
        else
        {
            if (Landed || !(Jumping || GoingUp || Falling) ||
                upward && Engine.PlayerArmorEquipment.Legs?.Game != OriginalGame.X3 ||
                !ArmorAirDash.TryBegin(Engine.PlayerArmorEquipment.Legs, baseHSpeed, facing == Direction.RIGHT, Velocity, upward, blocked))
                return false;
            Direction = facing;
            jumping = false;
            WallJumping = false;
            baseHSpeed = ArmorAirDashControl.Speed;
        }
        commandDashActive = true;
        commandDashUpward = upward;
        commandDashStarted = true;
        return true;
    }
}
