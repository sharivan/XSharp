using XSharp.Engine;

namespace XSharp.Gameplay.X2;

/// <summary>
/// Port one at X2 USA $08:85A1..85C0 for decoded joypad inputs. A nonzero
/// $1F63 preserves all three words. Polls and task visits are independent.
/// </summary>
public readonly record struct X2OpeningPad(Keys Held, Keys Previous, Keys Pressed)
{
    public X2OpeningPad Poll(Keys sample, bool bypass = false) =>
        bypass ? this : new(sample, Held, sample & ~Held);
}

public enum X2OpeningMenuExit : byte
{
    None, Timeout, Selected
}

/// <summary>
/// Choice and confirmation after X2 USA $00:9151 with the opening latch
/// cleared. Covers the menu and its own slot-four brightness task through
/// timeout or route handoff. The caller owns the pad, RNG and scheduler.
/// </summary>
public sealed class X2OpeningMenuControl
{
    public byte Phase { get; private set; } = 2;
    public bool TransitionPosted { get; private set; }
    public byte Countdown { get; private set; } = 0xFF;
    public byte Choice { get; private set; }
    public byte Brightness { get; private set; }
    public byte TransitionDelay { get; private set; }
    public bool TransitionActive => TransitionDelay != 0;
    public X2OpeningMenuExit Exit { get; private set; }

    public X2OpeningMenuControl()
    {
        // $9149..9151 clears $B4 and posts $864D. Slot four runs later
        // in this same pass, before the first selection visit.
        StepBrightness();
    }

    /// <summary>
    /// Advance one admitted scheduler pass with rising edges from the most
    /// recent poll. Stops at $91B4 (timeout) or $91F5 (selected route).
    /// </summary>
    public void Advance(Keys pressed, RNG rng)
    {
        ArgumentNullException.ThrowIfNull(rng);
        if (Exit != X2OpeningMenuExit.None)
            throw new InvalidOperationException("The opening menu has already handed off control.");

        if (Phase == 2)
        {
            // $9154..9185 tests Up first, then Down or Select. The new
            // choice is visible to Start even on the same visit.
            if (pressed.HasUp())
            {
                Choice = (byte) (Choice == 0 ? 2 : Choice - 1);
                Countdown = 0xF0;
            }
            else if (pressed.HasDown() || pressed.HasSelect())
            {
                Choice = (byte) (Choice == 2 ? 0 : Choice + 1);
                Countdown = 0xF0;
            }

            if (pressed.HasStart())
            {
                Phase = 4;
                Countdown = 60;
            }
            else
            {
                // $91A1..91B4 draws before expiration, even on the last visit.
                rng.NextValue();
                if (--Countdown == 0)
                {
                    Phase = Choice = 0;
                    Exit = X2OpeningMenuExit.Timeout;
                    return;
                }
            }
        }
        else if (Countdown != 0)
        {
            // $91D5..91E4 always returns after this decrement. A repeated
            // Start can cancel the delay but cannot post the task yet.
            Countdown--;
            if (pressed.HasStart())
                Countdown = 0;
        }
        else if (!TransitionPosted)
        {
            // $91EB..91ED replaces slot four even if the rise is pending.
            TransitionPosted = true;
            StepBrightness();
            return;
        }
        else if (!TransitionActive)
        {
            // $91F0 reads the slot before its turn in the current pass.
            Exit = X2OpeningMenuExit.Selected;
            return;
        }

        if (TransitionActive && --TransitionDelay == 0)
            StepBrightness();
    }

    // $8641/$8653, $85F7 and $8619. Only this menu writes the shadow in
    // this interval. The task sleeps twice even after reaching zero, then
    // writes forced blank and sleeps once more before releasing the slot.
    private void StepBrightness()
    {
        if (!TransitionPosted)
        {
            if (Brightness == 15)
                return;
            Brightness++;
            TransitionDelay = 2;
        }
        else if (Brightness == 0)
        {
            Brightness = 0x80;
            TransitionDelay = 1;
        }
        else if (Brightness != 0x80)
        {
            Brightness--;
            TransitionDelay = 2;
        }
    }
}
