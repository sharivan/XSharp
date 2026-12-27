using System;
using XSharp.Engine.Content;
using XSharp.Engine.Players;
using XSharp.Gameplay;

namespace XSharp.Engine.Entities;

public partial class Player
{
    internal bool FrostGraphicsResident { get; set; }

    /// <summary>Transfer a compatible charge without advancing gameplay, firing
    /// a shot or carrying a pending arm animation, Saber or Hyper Charge action.</summary>
    internal void ChangeWeaponSelection(Action select, bool preserve, bool targetCanCharge)
    {
        FrostGraphicsResident = false;
        bool native = UsesNativeCharge;
        bool x1 = UsesX1Charge;
        var previous = NativeBusterChargeState;
        var previousX1 = X1BusterChargeState;
        bool active = charging && (!native || previous.Phase is 2 or 4 or 6 or 8 or 10);
        bool compatible = preserve && targetCanCharge && !Engine.NativeHyperChargeSelected &&
            !Dying && !NoClip && !teleporting && MountedVehicle == null;
        if (!compatible || !active)
        {
            // X2 selection tests +$8E even when +$58 is idle. A lone second
            // shot is discarded on a special, but +$57 and +$82 survive.
            bool idleX2 = compatible && native && NativeChargeGame == OriginalGame.X2 &&
                previous.Phase == 0 && !NativeArmFiringState.Active;
            bool idleX3 = compatible && native && NativeChargeGame == OriginalGame.X3 &&
                previous.Phase == 0 && previous.FirstStored == 0 && !NativeArmFiringState.Active;
            CancelBusterCharge();
            select();
            if (idleX2 && UsesNativeCharge && NativeChargeGame == OriginalGame.X2)
                RestoreNativeBusterCharge(Engine.UsesSpecialChargeClock
                    ? NativeCharge.TransferHeldSpecial(previous) : previous, SnesChargePalette.Normal);
            else if (idleX3 && UsesNativeCharge && NativeChargeGame == OriginalGame.X3)
            {
                // X3 $04:B049 clears a lone second marker on a special.
                // $B0CD primes +$82 without displaying a charge palette.
                // Returning to buster below $C9 leaves +$82 alone ($B0D5).
                bool special = Engine.UsesSpecialChargeClock;
                if (special || previous.Counter < 0xC9)
                    RestoreNativeBusterCharge(new(previous.Counter, 0, 0, 0,
                        special ? (byte)12 : previous.PaletteIndex), SnesChargePalette.Normal);
            }
            return;
        }

        var oldSound = NativeChargeSoundGame;
        bool wasSpecial = Engine.UsesSpecialChargeClock;
        var oldGame = native ? NativeChargeGame : (OriginalGame?)null;
        // X1 consumes an extra countdown tick when entering the visible phase.
        // Mixed-game transfers retain accumulated clock time, not a percentage
        // of differently timed charge tiers. Same-game transfers apply the
        // selection rules to the original state before the next charge tick.
        int elapsed = x1 ? 180 - previousX1.Countdown - (previousX1.Phase == 4 ? 1 : 0) :
            native ? System.Math.Max((int)previous.Counter, previous.Phase switch { 10 => 200, 8 => 140, 6 => 80, _ => 0 }) :
            chargingFrameCounter;
        int previousBlinkAge = chargingFrameCounter2;
        nativeArmFiring?.Cancel();
        nativeArmMotionPrepared = false;
        NativeArmFallRemainder = false;
        select();

        var newSound = NativeChargeSoundGame;
        if (oldSound != newSound)
        {
            // Kill synchronously: delayed OnDeath must not stop the replacement
            // cue after it starts. The effect captures its original sound family.
            if (ChargingEffect is { } effect)
            {
                effect.Visible = false;
                effect.Kill();
                chargingEffect = null;
            }
            if (oldSound is { } soundGame)
                Engine.StopNativeChargeSound(soundGame);
            else if (Engine.WaveStreamUtil != null)
                Engine.StopSound(2, "X Charge");
        }

        nativeX1Charge?.Cancel();
        nativeChargeControl?.Cancel();
        if (UsesX1Charge)
        {
            if (x1)
                RestoreX1BusterCharge(previousX1, SnesChargePalette.Normal);
            else
            {
                X1Charge.Step(true, X1ChargeArms, false, originalTiming: OriginalX1ChargeRules);
                for (int tick = 0; tick < System.Math.Clamp(elapsed, 0, 200); tick++)
                    X1Charge.Step(true, X1ChargeArms, false, originalTiming: OriginalX1ChargeRules);
                RestoreX1BusterCharge(X1Charge.Snapshot, SnesChargePalette.Normal);
            }
        }
        else if (UsesNativeCharge)
        {
            bool special = Engine.UsesSpecialChargeClock;
            bool canStoreSaber = NativeChargeGame == OriginalGame.X3 && Engine.PlayerHasZSaber &&
                Engine.SaberPrepared && Engine.SelectedSpecialWeapon == null;
            if (native && oldGame == NativeChargeGame)
            {
                RestoreNativeBusterCharge(NativeCharge.TransferHeldCharge(previous, wasSpecial,
                    special, HasNativeArmUpgrade, canStoreSaber), SnesChargePalette.Normal);
            }
            else
            {
                for (int tick = 0; tick <= System.Math.Clamp(elapsed, 0, 200); tick++)
                {
                    if (special)
                        NativeCharge.StepSpecial(true, false, false, false, Engine.PlayerArmorEquipment.Arms != null);
                    else
                        NativeCharge.Step(true, false, false, false, HasNativeArmUpgrade, saberOwned: canStoreSaber);
                }
                RestoreNativeBusterCharge(NativeCharge.Snapshot, SnesChargePalette.Normal);
            }
        }
        else
        {
            charging = true;
            chargingFrameCounter = System.Math.Max(0, elapsed);
            chargingFrameCounter2 = native || x1 ? chargingFrameCounter : previousBlinkAge;
        }
        if (oldSound != newSound && newSound is { } nextGame &&
            (UsesX1Charge ? X1BusterChargeState.SoundActive : NativeBusterChargeState.PaletteLevel != 0))
            Engine.StartNativeChargeSound(nextGame);
    }
}
