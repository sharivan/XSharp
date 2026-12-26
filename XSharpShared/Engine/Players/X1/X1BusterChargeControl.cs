using System;
using SerializableAttribute = XSharp.Serialization.SerializableAttribute;

namespace XSharp.Gameplay.X1;

/// <summary>
/// X1 $81:97C8..98D4 charge dispatcher. Countdown, palette levels and requests
/// deliberately retain the X1 representation instead of the X2/X3 stored-shot ABI.
/// Motion, animation admission and weapon allocation belong to the caller.
/// </summary>
[Serializable]
public sealed class X1BusterChargeControl
{
    [Serializable]
    public readonly record struct State(byte Countdown, byte Phase, byte PaletteLevel,
        byte PaletteTimer, byte PaletteIndex, bool SoundActive);
    public readonly record struct Result(byte WeaponRequest, bool StartSound, bool StopSound, bool RestorePalette);

    public State Snapshot
    {
        get; private set;
    }
    public bool Charging => Snapshot.Phase != 0;

    public byte AppliedPaletteIndex { get; private set; } = SnesChargePalette.Normal;

    public void Restore(State value, byte? appliedPaletteIndex = null)
    {
        if (value.Phase is not (0 or 2 or 4) || value.Countdown > 180 || value.PaletteLevel > 4 ||
            value.PaletteTimer > 3 || value.PaletteLevel != 0 && value.PaletteTimer == 0 ||
            value.PaletteIndex is not (0 or 2 or 4 or 6))
            throw new ArgumentException("Invalid X1 buster charge state.", nameof(value));
        AppliedPaletteIndex = SnesChargePalette.Restore(appliedPaletteIndex, value.PaletteLevel, value.PaletteIndex);
        Snapshot = value;
    }

    // $81:97C8 cancels the special charge clock without arms. The initial
    // press still fires. $81:94F4 adds nine to the actor only for request 04.
    public Result StepSpecial(bool held, bool pressed, bool arms, bool canFire, bool cancelled, bool visible)
    {
        var result = Step(held, arms, canEmit: canFire, cancelled: cancelled || !arms, visible: visible);
        return pressed && canFire && !cancelled ? result with { WeaponRequest = 1 } : result;
    }

    public void Cancel()
    {
        Snapshot = default;
        AppliedPaletteIndex = SnesChargePalette.Normal;
    }

    /// <param name="held">Current Shot input ($37 bit40), not an edge.</param>
    /// <param name="canEmit">The host's pose/allocation admission for a released charge.</param>
    /// <param name="frozen">Native charged-shot/dead gate. Unlike X2/X3, this returns before palette advancement.</param>
    /// <param name="cancelled">Native +7C / boss gate, or special-weapon charge without arms.</param>
    /// <param name="controlLocked">Native +6E gate returns after palette advancement.</param>
    /// <param name="visible">Native +0E permits the palette clock.</param>
    /// <param name="originalTiming">False selects the engine's relaxed X1 policy:
    /// visible/full/upgraded charge after20/80/140 counter updates. Native is30/100/178.</param>
    public Result Step(bool held, bool arms, bool canEmit = true, bool frozen = false,
        bool cancelled = false, bool controlLocked = false, bool visible = true, bool originalTiming = true)
    {
        if (frozen)
            return default;
        byte countdown = Snapshot.Countdown, phase = Snapshot.Phase, level = Snapshot.PaletteLevel,
            timer = Snapshot.PaletteTimer, palette = Snapshot.PaletteIndex;
        bool sound = Snapshot.SoundActive, startSound = false, stopSound = false, restore = false;
        byte request = 0;
        if (cancelled)
        {
            stopSound = sound;
            AppliedPaletteIndex = SnesChargePalette.Normal;
            Snapshot = new(countdown, 0, 0, 0, palette, false);
            return new(0, false, stopSound, false);
        }
        if (level != 0 && visible)
            AppliedPaletteIndex = SnesChargePalette.Advance(ref timer, ref palette, AppliedPaletteIndex);
        if (!controlLocked)
        {
            switch (phase)
            {
                case 0:
                    if (held)
                    {
                        phase = 2;
                        countdown = 0xB4;
                    }
                    break;
                case 2:
                    if (!held)
                    {
                        phase = level = timer = 0;
                        restore = true;
                        break;
                    }
                    countdown = unchecked((byte) (countdown - 1));
                    if (countdown != (originalTiming ? 0x96 : 0xA0))
                        break;
                    phase = 4;
                    sound = startSound = true;
                    level = timer = 3;
                    palette = 0;
                    // $81:987D falls through into the held branch, decrementing
                    // the countdown a second time on this one transition update.
                    goto case 4;
                case 4:
                    if (!held)
                    {
                        stopSound = true;
                        sound = false;
                        restore = true;
                        // DB06:BA71, indexed by +5B. The weapon index is not an
                        // X2 weapon kind: semi=02, ordinary full=08, arm full=04.
                        if (canEmit)
                            request = level switch
                            {
                                1 => 4,
                                2 => 8,
                                3 => 2,
                                4 => 1,
                                _ => 0
                            };
                        phase = level = timer = 0;
                        break;
                    }
                    if (countdown == 0)
                        break;
                    byte before = countdown--;
                    if (before == (originalTiming ? 0x50 : 0x64))
                    {
                        level = timer = 2;
                        palette = 0;
                    }
                    else if (arms && countdown == (originalTiming ? 1 : 39))
                    {
                        level = timer = 1;
                        palette = 4;
                    }
                    break;
            }
        }
        if (level == 0)
            AppliedPaletteIndex = SnesChargePalette.Normal;
        Snapshot = new(countdown, phase, level, timer, palette, sound);
        return new(request, startSound, stopSound, restore);
    }
}
