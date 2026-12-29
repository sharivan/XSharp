using System;
using XSharp.Engine.Content;
using XSharp.Gameplay;

namespace XSharp.Engine.Players;

/// <summary>X2/X3 native charge dispatch, independent of devices and
/// player motion. Equipped arms extend the ordinary charge into two stored shots.</summary>
public abstract class SnesBusterChargeControl
{
    protected SnesBusterChargeControl(OriginalGame game) => Game = game;
    public OriginalGame Game
    {
        get;
    }
    public readonly record struct State(byte Counter, byte Phase, byte PaletteLevel, byte PaletteTimer, byte PaletteIndex,
        byte FirstStored = 0, byte SecondStored = 0, byte SaberStored = 0);
    public readonly record struct Result(PlayerWeaponKind? Shot, bool StartSound, bool StopSound, byte ArmRequest = 0, bool StoredSound = false, bool SaberRequest = false);

    public State Snapshot
    {
        get; private set;
    }
    public bool Charging => Snapshot.Phase != 0;
    public bool VisibleCharge => Snapshot.PaletteLevel != 0;
    public int EffectLevel => Snapshot.Phase >= 6 || Snapshot.FirstStored != 0 || Snapshot.SecondStored != 0 ? 2 : 1;
    public byte AppliedPaletteIndex { get; private set; } = SnesChargePalette.Normal;
    public bool HighlightPalette => VisibleCharge && SnesChargePalette.Highlight(AppliedPaletteIndex);
    public int PlayerPaletteLevel => ((HighlightPalette ? AppliedPaletteIndex : Snapshot.PaletteIndex) & ~2) switch
    {
        4 => Game == OriginalGame.X3 ? 4 : 2,
        12 => 2,
        8 => 3,
        _ => 1
    };

    public void Restore(State value, byte? appliedPaletteIndex = null)
    {
        if (value.Phase is not (0 or 2 or 4 or 6 or 8 or 10 or 12) || value.PaletteLevel is not (0 or 1 or 2 or 4) ||
            value.PaletteTimer > 4 || value.PaletteIndex is not (0 or 2 or 4 or 6 or 8 or 10 or 12 or 14) ||
            value.SaberStored is not (0 or 1 or 2 or 128) ||
            Game != OriginalGame.X3 && (value.SaberStored != 0 || value.Phase == 12 || value.PaletteIndex is 8 or 10) ||
            value.Phase == 12 && value.SaberStored == 0 ||
            value.FirstStored > 2 || value.SecondStored > 2 ||
            value.Phase == 8 && value.Counter is < 140 or >= 200 || value.Phase == 10 && value.Counter < 200 ||
            value.Phase == 2 && value.Counter >= 20 || value.Phase == 4 && value.Counter is < 20 or >= 80)
            throw new ArgumentException("Invalid SNES charge state.", nameof(value));
        // Older X2 saves used 12/14 for the level-two pair shared with X3.
        AppliedPaletteIndex = SnesChargePalette.Restore(appliedPaletteIndex, value.PaletteLevel,
            value.PaletteIndex, x3: Game == OriginalGame.X3, legacyPair: Game == OriginalGame.X2);
        Snapshot = value;
    }

    public void Cancel()
    {
        Snapshot = default;
        AppliedPaletteIndex = SnesChargePalette.Normal;
    }

    internal State TransferHeldSpecial(State previous)
    {
        // X2 $08:BF56 runs before the charge tick. A zero +$8E clears
        // +$5B, +$5A and +$8F without toggling the next selector (+$82).
        if (Game == OriginalGame.X2)
            return previous.FirstStored == 0
                ? previous with { PaletteLevel = 0, PaletteTimer = 0, SecondStored = 0 }
                : previous;

        // X3 $04:B06E -> $B0C5 restarts the bright half on a new special.
        // The next blink still runs on the existing +$5A countdown.
        return previous with
        {
            SaberStored = 0,
            PaletteIndex = previous.Phase is 8 or 10 ? (byte)12 : previous.PaletteIndex
        };
    }

    internal State TransferHeldCharge(State previous, bool wasSpecial, bool special, bool arms, bool canStoreSaber)
    {
        // X2 returns to the buster through $08:BF7D, bypassing the
        // special reset. Neither path reconstructs markers from the phase.
        if (Game == OriginalGame.X2)
            return special ? TransferHeldSpecial(previous) : previous;
        if (wasSpecial && special)
            return TransferHeldSpecial(previous);
        byte stock = !special && arms && previous.Phase >= 8
            ? previous.Phase == 10 ? (byte) 2 : (byte) 1 : (byte) 0;
        bool saber = canStoreSaber && previous.Phase == 10;
        // Bit 1 selects the next request. The new weapon's ordinary colors
        // are visible until the timer expires.
        byte palette = previous.Phase == 10
            ? (byte) ((saber ? 8 : 4) | (previous.PaletteIndex & 2)) : previous.PaletteIndex;
        return previous with
        {
            FirstStored = stock,
            SecondStored = stock,
            SaberStored = saber ? (byte) 128 : (byte) 0,
            PaletteIndex = palette
        };
    }

    /// <summary>Specials share the arm charge markers while held. On release,
    /// X2 $08:BD5D and X3 $04:ADAC consume both and route request $04.</summary>
    public Result StepSpecial(bool held, bool pressed, bool frozen, bool canFire, bool arms, byte nativeCounter = 0)
    {
        if (!arms)
        {
            bool stop = Charging;
            Cancel();
            return new(pressed && canFire ? PlayerWeaponKind.Lemon : null, false, stop);
        }
        // X2 already tested +$8E during selection, even with an idle clock.
        if (Game == OriginalGame.X3 && Snapshot.Phase is not (8 or 10) &&
            (Snapshot.FirstStored != 0 || Snapshot.SecondStored != 0))
            Snapshot = Snapshot with { FirstStored = 0, SecondStored = 0 };
        return Advance(held, pressed, frozen, canFire, arms, false, nativeCounter, false, special: true);
    }

    public byte ConsumeStored(bool second)
    {
        byte result = second ? Snapshot.SecondStored : Snapshot.FirstStored;
        Snapshot = second ? Snapshot with
        {
            SecondStored = 0,
            PaletteLevel = Snapshot.SaberStored != 0 ? Snapshot.PaletteLevel : (byte)0,
            PaletteTimer = Snapshot.SaberStored != 0 ? Snapshot.PaletteTimer : (byte)0
        } : Snapshot with
        {
            FirstStored = 0
        };
        if (!VisibleCharge)
            AppliedPaletteIndex = SnesChargePalette.Normal;
        return result;
    }

    // X3 $04:AF17 precedes the control lock tested at $04:ABAC.
    // During a pickup only this palette clock runs, never the fire request.
    internal void AdvancePalette()
    {
        if (!VisibleCharge) return;
        byte timer = Snapshot.PaletteTimer, palette = Snapshot.PaletteIndex;
        AppliedPaletteIndex = SnesChargePalette.Advance(ref timer, ref palette, AppliedPaletteIndex);
        Snapshot = Snapshot with { PaletteTimer = timer, PaletteIndex = palette };
    }

    /// <param name="frozen">Native charged-shot count (+7D), control lock (+6E), or death gate.
    /// Palette runs first; charge dispatch then returns without changing its counter.</param>
    /// <param name="canFire">Host admission/capacity gate for the actual shot.</param>
    public Result Step(bool held, bool pressed, bool frozen, bool canFire, bool arms = false, bool firing = false, byte nativeCounter = 0, bool saberOwned = false) =>
        Advance(held, pressed, frozen, canFire, arms, firing, nativeCounter, saberOwned, special: false);

    // $04:AC96 bypasses the equipment bit when +B6 selects Zero.
    // The normal buster input and palette clocks still run in full.
    internal Result StepZero(bool held, bool pressed, bool frozen, bool canFire, bool firing, byte nativeCounter)
    {
        if (Game != OriginalGame.X3) throw new InvalidOperationException("Zero requires the X3 charge controller.");
        return Advance(held, pressed, frozen, canFire, true, firing, nativeCounter,
            saberOwned: true, special: false, zero: true);
    }

    private Result Advance(bool held, bool pressed, bool frozen, bool canFire, bool arms, bool firing,
        byte nativeCounter, bool saberOwned, bool special, bool zero = false)
    {
        saberOwned &= Game == OriginalGame.X3;
        if (!arms && (Snapshot.FirstStored != 0 || Snapshot.SecondStored != 0 || Snapshot.Phase > 6 && Snapshot.Phase != 12))
            Cancel();
        if (!saberOwned && Snapshot.SaberStored != 0)
            Snapshot = Snapshot with { SaberStored = 0, Phase = Snapshot.Phase == 12 ? (byte)0 : Snapshot.Phase };
        AdvancePalette();
        byte counter = Snapshot.Counter, phase = Snapshot.Phase, level = Snapshot.PaletteLevel,
            timer = Snapshot.PaletteTimer, palette = Snapshot.PaletteIndex;
        byte first = Snapshot.FirstStored, second = Snapshot.SecondStored, armRequest = 0;
        byte saber = Snapshot.SaberStored;
        bool storedSound = !special && level == 1 && first == 0 && (second != 0 || saber != 0) && (nativeCounter & 15) == 0;
        if (!special && arms && pressed && !firing && first == 0 && second != 0 && canFire)
            armRequest = 2;
        PlayerWeaponKind? shot = pressed && canFire && !firing && armRequest == 0 ? PlayerWeaponKind.Lemon : null;
        if (saber != 0 && first == 0 && second == 0 && pressed)
        {
            shot = null;
            if (!frozen && canFire && !firing)
            {
                AppliedPaletteIndex = SnesChargePalette.Normal;
                Snapshot = new(counter, 0, 0, 0, palette, 0, 0, 0);
                return new(null, false, true, StoredSound: storedSound, SaberRequest: true);
            }
        }
        bool startSound = false, stopSound = false;
        if (!frozen)
        {
            switch (phase)
            {
                case 0:
                    // X2 $08:BC19 tests held fire even with stock in +8F.
                    // The +7D projectile gate freezes the counter after emission.
                    if (held && (Game == OriginalGame.X2 || second == 0))
                    {
                        phase = 2;
                        counter = 0;
                    }
                    else if (Game != OriginalGame.X2)
                        counter = 0;
                    break;
                case 2:
                    if (!held)
                    {
                        phase = 0;
                        break;
                    }
                    counter = unchecked((byte)(counter + 1));
                    if (counter >= 20)
                    {
                        phase = 4;
                        level = timer = 4;
                        palette = 0;
                        startSound = true;
                    }
                    break;
                case 4:
                case 6:
                    if (!held)
                    {
                        stopSound = true;
                        level = timer = 0;
                        if (canFire)
                            shot = special ? PlayerWeaponKind.Lemon :
                                phase == 4 ? PlayerWeaponKind.SemiCharged : PlayerWeaponKind.Charged;
                        if (phase == 6 && canFire && saberOwned && !arms)
                        {
                            saber = 1; level = timer = 1; palette = 8; phase = 12;
                            break;
                        }
                        phase = 0;
                        break;
                    }
                    counter = unchecked((byte)(counter + 1));
                    if (phase == 4 && counter >= 80)
                    {
                        phase = 6;
                        level = timer = 2;
                    }
                    else if (phase == 6 && arms && counter >= 140)
                    {
                        phase = 8;
                        first = second = 1;
                        level = timer = 1;
                        palette = Game == OriginalGame.X2 ? (byte)4 : (byte)12;
                        saber = 0;
                    }
                    break;
                case 8:
                case 10:
                    if (phase == 10 && Game == OriginalGame.X3)
                        counter = 201;
                    if (!held)
                    {
                        stopSound = true;
                        // $08:BD44 and $04:AD76 request ordinary colors even when
                        // the second shot stays stored and its blink keeps ticking.
                        AppliedPaletteIndex = SnesChargePalette.Normal;
                        if (special)
                        {
                            // The firing gate can deny the shot but still consumes the charge.
                            phase = level = timer = first = second = 0;
                            shot = canFire ? PlayerWeaponKind.Charged : null;
                            break;
                        }
                        phase = saber != 0 ? (byte)12 : (byte)0;
                        if (canFire)
                            armRequest = 1;
                        shot = null;
                        break;
                    }
                    if (phase == 8 && ++counter >= 200)
                    {
                        phase = 10;
                        first = second = 2;
                        // X2 $08:BD08 leaves the blink untouched. X3 $04:AD12
                        // skips the program change if +33 selects a special.
                        if (Game == OriginalGame.X3 && !special)
                        {
                            palette = 4;
                            if (saberOwned)
                            {
                                // $04:AD0E..AD21 stores +B6 or the inventory
                                // byte before selecting the same green pair.
                                saber = zero ? (byte)2 : (byte)128;
                                palette = 8;
                            }
                        }
                    }
                    break;
                case 12:
                    if (saber == 0) phase = 0;
                    break;
            }
        }
        if (level == 0)
            AppliedPaletteIndex = SnesChargePalette.Normal;
        Snapshot = new(counter, phase, level, timer, palette, first, second, saber);
        return new(shot, startSound, stopSound, armRequest, storedSound);
    }
}
