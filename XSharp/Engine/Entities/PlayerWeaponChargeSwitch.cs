using System;
using XSharp.Engine.Content;
using XSharp.Engine.Players;

namespace XSharp.Engine.Entities;

public partial class Player
{
    internal bool FrostGraphicsResident { get; set; }

    /// <summary>Transfer a live charge, never a released arm stock, Saber or Hyper
    /// Charge entitlement. Selection does not advance gameplay or emit a shot.</summary>
    internal void ChangeWeaponSelection(Action select, bool preserve, bool targetCanCharge)
    {
        FrostGraphicsResident = false;
        bool native = UsesNativeCharge;
        bool x1 = UsesX1Charge;
        var previous = NativeBusterChargeState;
        var previousX1 = X1BusterChargeState;
        bool active = charging && (!native || previous.Phase is 2 or 4 or 6 or 8 or 10);
        if (!preserve || !targetCanCharge || !active || Engine.NativeHyperChargeSelected ||
            Dying || NoClip || teleporting || MountedVehicle != null)
        {
            // X2 $08:BF09..BF80 leaves the idle +57 byte alone. Only
            // carry that byte across compatible slots, never an arm stock.
            bool retainCounter = preserve && targetCanCharge && native && NativeChargeGame == OriginalGame.X2 &&
                previous is { Phase: 0, Counter: > 0, FirstStored: 0, SecondStored: 0, SaberStored: 0 } &&
                !Engine.NativeHyperChargeSelected && !Dying && !NoClip && !teleporting && MountedVehicle == null;
            CancelBusterCharge();
            select();
            if (retainCounter && UsesNativeCharge && NativeChargeGame == OriginalGame.X2)
                RestoreNativeBusterCharge(new(previous.Counter, 0, 0, 0, 0));
            return;
        }

        var oldSound = NativeChargeSoundGame;
        bool wasSpecial = Engine.UsesSpecialChargeClock;
        var oldGame = native ? NativeChargeGame : (OriginalGame?)null;
        // X1 consumes an extra countdown tick when entering the visible phase.
        // Mixed-game transfers retain accumulated clock time, not a percentage
        // of differently timed charge tiers. Same-game transfers retain raw state.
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
                RestoreX1BusterCharge(previousX1);
            else
            {
                X1Charge.Step(true, X1ChargeArms, false, originalTiming: OriginalX1ChargeRules);
                for (int tick = 0; tick < System.Math.Clamp(elapsed, 0, 200); tick++)
                    X1Charge.Step(true, X1ChargeArms, false, originalTiming: OriginalX1ChargeRules);
                RestoreX1BusterCharge(X1Charge.Snapshot);
            }
        }
        else if (UsesNativeCharge)
        {
            bool special = Engine.UsesSpecialChargeClock;
            bool canStoreSaber = NativeChargeGame == OriginalGame.X3 && Engine.PlayerHasZSaber &&
                Engine.SaberPrepared && Engine.SelectedSpecialWeapon == null;
            if (wasSpecial && special && oldGame == NativeChargeGame)
                RestoreNativeBusterCharge(NativeCharge.TransferHeldSpecial(previous));
            else if (native && oldGame == NativeChargeGame)
            {
                byte stock = !special && HasNativeArmUpgrade && previous.Phase >= 8
                    ? previous.Phase == 10 ? (byte)2 : (byte)1 : (byte)0;
                bool saber = canStoreSaber && previous.Phase == 10;
                // At full charge the program depends on the new selection.
                // Bit 1 is the current half of the blink and stays in phase.
                byte palette = previous.Phase == 10 && NativeChargeGame == OriginalGame.X3
                    ? (byte)((saber ? 8 : 4) | (previous.PaletteIndex & 2)) : previous.PaletteIndex;
                RestoreNativeBusterCharge(previous with
                {
                    FirstStored = stock,
                    SecondStored = stock,
                    SaberStored = saber ? (byte)128 : (byte)0,
                    PaletteIndex = palette
                });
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
                RestoreNativeBusterCharge(NativeCharge.Snapshot);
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
