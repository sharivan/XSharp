using System.Linq;
using XSharp.Engine.Content;
using XSharp.Engine.Entities.Effects;
using XSharp.Gameplay.X3;

namespace XSharp.Engine.Entities;

public partial class Player
{
    [XSharp.Serialization.NotSerializable] private X3HyperChargeControl hyperCharge;
    internal X3HyperChargeControl.State HyperChargeState => hyperCharge?.Snapshot ?? default;
    internal bool HyperChargeActive => hyperCharge?.Active == true;
    internal void RestoreHyperCharge(X3HyperChargeControl.State state)
    {
        (hyperCharge ??= new()).Restore(state);
    }

    internal void ResetHyperCharge()
    {
        // Retire the previous buster's effect BEFORE the new Hyper loop starts.
        // A delayed OnDeath would otherwise stop the same X3 charge cue again.
        foreach (var effect in Engine.Entities.OfType<ChargingEffect>().Where(effect => effect.Charger == this).ToArray())
            effect.Kill();
        CancelBusterCharge();
    }
    private void CancelHyperCharge()
    {
        hyperCharge?.Cancel();
    }

    internal void ResumeHyperChargeMenu()
    {
        if (!Engine.NativeHyperChargeSelected || !HyperChargeActive)
            return;
        hyperCharge.ResumeMenu();
        // B0FB clears the common charge presentation before mode06 restores it.
        // Keep the stored shots, including while native ladder22 delays rearming.
        NativeCharge.Restore(NativeCharge.Snapshot with
        {
            Counter = 0,
            Phase = 0,
            PaletteLevel = 0,
            PaletteTimer = 0,
            PaletteIndex = 0
        });
    }

    private void UpdateHyperChargeInput()
    {
        bool available = Engine.UsesX3ArmChip && !Dying && !spawning && !teleporting && MountedVehicle == null;
        int energy = Engine.GetWeaponEnergy(BaseEngine.HyperChargeWeaponId);
        // $04:AA46 tests the whole energy byte before dispatch. In
        // $04:AB4A the restored +BE waits through the entire $22 spawn,
        // including the landing animation. No new pair can begin here.
        if (spawning && Engine.UsesX3ArmChip && energy >= 0x100 && HyperChargeState.Phase == 6)
            return;
        bool canBegin = available && !TakingDamage && !InputLocked && !CrossingBossDoor && !ScriptedWalking &&
            !NativeArmFiring.Active && !shootingCharged && !PreLadderClimbing && !TopLadderClimbing && !TopLadderDescending;
        hyperCharge ??= new();
        var stock = NativeCharge.Snapshot;
        var result = hyperCharge.Step(energy, available, PressingShot || PressedShot, canBegin, stock.FirstStored, stock.SecondStored, OnLadderOnly);
        if (result.Clear)
        {
            NativeCharge.Cancel();
            charging = false;
            Engine.StopNativeChargeSound(OriginalGame.X3);
            PaletteName = Engine.NormalPlayerPalette;
        }
        if (result.Initialize)
        {
            NativeCharge.Restore(new(0, 0, 4, 4, 4, result.ResumeStocks ? stock.FirstStored : (byte) 0, result.ResumeStocks ? stock.SecondStored : (byte) 0));
            Engine.StartNativeChargeSound(OriginalGame.X3);
        }
        // Hyper owns its own mode latch; only the common palette clock advances.
        NativeCharge.Step(false, false, true, false, true, true, unchecked((byte) Engine.FrameCounter));
        if (result.BeginPair)
        {
            NativeCharge.Restore(NativeCharge.Snapshot with
            {
                FirstStored = 2,
                SecondStored = 2
            }, NativeCharge.AppliedPaletteIndex);
            BeginNativeArmShot(false);
        }
        else if (HyperChargeActive && PressedShot && !NativeArmFiring.Active && NativeCharge.Snapshot.FirstStored == 0 &&
            NativeCharge.Snapshot.SecondStored != 0 && !TakingDamage && !InputLocked)
        {
            BeginNativeArmShot(true);
        }
        if (NativeArmFiring.Active)
            AdvanceNativeArmFiring();
        if (Shooting && ++shotFrameCounter > Consts.SHOT_DURATION)
        {
            Shooting = false;
            RefreshAnimation();
        }
    }

    private void UpdateHyperChargeEffects()
    {
        // Native common-weapon particle01:84C1 explicitly retires for weapon12.
        ChargingEffect?.KillOnNextFrame();
        chargingEffect = null;
        PaletteName = HyperChargeActive && NativeCharge.HighlightPalette ? "chargeLevel4Palette" : Engine.NormalPlayerPalette;
    }

    private void DoHurtAnimationCore(Direction direction, bool knockback, byte? hyperCue)
    {
        if (knockback && Physics is StrictMegaManXPhysicsProfile)
            CaptureX1RecoilEntry();
        CancelSaberAction();
        NativeArmFallRemainder = false;
        armorAirDashControl?.Cancel();
        armorAirDashMotionPrepared = false;
        if (direction != Direction.NONE)
            Direction = direction;
        if (hyperCue is { } cue)
            Engine.PlayNativeSound(OriginalGame.X3, cue, "Hyper Charge absorption", "Player", channelIndex: 2);
        else
            Engine.PlaySound(2, "X Hurt");
        WallJumping = false;
        jumping = false;
        if (knockback)
        {
            var up = UsesNativeRecoil && UsesBodyRecoil ? Physics.RecoilSpeedY / 2 : Physics.RecoilSpeedY;
            Velocity = (Direction == Direction.RIGHT ? Physics.RecoilSpeedX : -Physics.RecoilSpeedX, up);
            SetState(PlayerState.TAKING_DAMAGE, 0);
            // The initializer only loads the impulse. Collision and gravity
            // start on the first visit to substate $02.
            if (TakingDamage && UsesNativeRecoil && Engine.UpdatePlayerPhysicsBeforeActors)
                pendingFrozenRecoil = Velocity;
        }
    }
}
