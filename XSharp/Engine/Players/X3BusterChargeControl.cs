using System;
using XSharp.Engine.Content;

namespace XSharp.Engine.Players;

/// <summary>X3 USA $04:AB61..ACB7 basic charge dispatch, independent of devices and
/// player motion. Upgraded-arm phases use a separate continuation of this protocol.</summary>
public sealed class X3BusterChargeControl
{
    public readonly record struct State(byte Counter, byte Phase, byte PaletteLevel, byte PaletteTimer, byte PaletteIndex);
    public readonly record struct Result(PlayerWeaponKind? Shot, bool StartSound, bool StopSound);
    private State state;
    public State Snapshot => state;
    public bool Charging => state.Phase != 0;
    public bool VisibleCharge => state.PaletteLevel != 0;
    public int EffectLevel => state.Phase == 6 ? 2 : 1;

    public void Restore(State value)
    {
        if (value.Phase is not (0 or 2 or 4 or 6) || value.PaletteLevel is not (0 or 2 or 4) ||
            value.PaletteTimer > 4 || value.PaletteIndex is not (0 or 2) ||
            value.Phase == 2 && value.Counter >= 20 || value.Phase == 4 && value.Counter is < 20 or >= 80)
            throw new ArgumentException("Invalid basic X3 charge state.", nameof(value));
        state = value;
    }

    public void Cancel() => state = default;

    /// <param name="frozen">Native charged-shot count (+7D), control lock (+6E), or death gate.
    /// Palette runs first; charge dispatch then returns without changing its counter.</param>
    /// <param name="canFire">Host admission/capacity gate for the actual shot.</param>
    public Result Step(bool held, bool pressed, bool frozen, bool canFire)
    {
        byte counter = state.Counter, phase = state.Phase, level = state.PaletteLevel,
            timer = state.PaletteTimer, palette = state.PaletteIndex;
        if (level != 0)
        {
            timer = unchecked((byte)(timer - 1));
            if (timer == 0) { timer = 2; palette ^= 2; }
        }
        PlayerWeaponKind? shot = pressed && canFire ? PlayerWeaponKind.Lemon : null;
        bool startSound = false, stopSound = false;
        if (!frozen)
        {
            switch (phase)
            {
                case 0:
                    if (held) phase = 2;
                    counter = 0;
                    break;
                case 2:
                    if (!held) { phase = 0; break; }
                    counter = unchecked((byte)(counter + 1));
                    if (counter >= 20) { phase = 4; level = timer = 4; palette = 0; startSound = true; }
                    break;
                case 4:
                case 6:
                    if (!held)
                    {
                        stopSound = true; level = timer = 0;
                        if (canFire) shot = phase == 4 ? PlayerWeaponKind.SemiCharged : PlayerWeaponKind.Charged;
                        phase = 0;
                        break;
                    }
                    counter = unchecked((byte)(counter + 1));
                    if (phase == 4 && counter >= 80) { phase = 6; level = timer = 2; }
                    break;
            }
        }
        state = new(counter, phase, level, timer, palette);
        return new(shot, startSound, stopSound);
    }
}
