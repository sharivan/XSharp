using System;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Levels;

public enum MagneticPolarity { Off, Up, Down }
public enum MagneticDebris { Heavy, Small, Large }

/// <summary>X2 $29:CFDE. The emitter timer pauses, rather than restarting, during a neutral interval.</summary>
[XSharp.Serialization.Serializable]
public sealed class MagneticFieldControl
{
    private int phase;
    private bool started;
    public MagneticPolarity NextPolarity => phase switch { 1 => MagneticPolarity.Up, 3 => MagneticPolarity.Down, _ => MagneticPolarity.Off };
    public int Remaining { get; private set; }
    public int EmissionDelay { get; private set; }
    public MagneticPolarity Polarity { get; private set; }

    public void Reset(bool downward, int initialDelay)
    {
        started = false;
        phase = downward ? 2 : 0;
        Remaining = System.Math.Max(1, initialDelay);
        EmissionDelay = 1;
        Polarity = MagneticPolarity.Off;
    }

    // $29:D25A and $29:D298. The 192 px margin only extends the emitter lifetime.
    public static bool InRange(Box bounds, int x, int y) =>
        x + 192 >= bounds.Left && x - 192 < bounds.Right && y >= bounds.Top && y < bounds.Bottom;

    public int Gravity(Box bounds, int x) =>
        x < bounds.Left || x >= bounds.Right ? 64 :
            Polarity switch { MagneticPolarity.Up => 32, MagneticPolarity.Down => 128, _ => 64 };

    public bool Step(bool alternating, int up, int beforeDown, int down, int beforeUp)
    {
        if (alternating)
        {
            if (--Remaining == 0)
            {
                phase = (phase + 1) & 3;
                Remaining = System.Math.Max(1, phase switch { 1 => up, 2 => beforeDown, 3 => down, _ => beforeUp });
                Polarity = MagneticPolarity.Off;
                return false;
            }
        }
        else if (!started)
        {
            started = true;
            phase++;
            return false;
        }
        Polarity = NextPolarity;
        if (Polarity == MagneticPolarity.Off) return false;
        EmissionDelay = (byte)(EmissionDelay - 1);
        return EmissionDelay == 0;
    }

    public MagneticDebris Choose(Func<ushort> next)
    {
        EmissionDelay = (next() & 31) + 1;
        return (next() & 3) switch { 0 => MagneticDebris.Heavy, 1 => MagneticDebris.Small, _ => MagneticDebris.Large };
    }

    // $29:D11C. A custom width or a fixed-point RNG seed can leave no reachable
    // candidate. End the search if the generator repeats its starting state.
    public static int? ChooseX(Box bounds, int playerX, Func<ushort> next)
    {
        ushort first = next(), sample = first;
        for (int tries = 0; tries <= ushort.MaxValue; tries++)
        {
            int x = playerX + ((sample & 255) << 1) - 256;
            if (x >= bounds.Left && x < bounds.Right) return x;
            sample = next();
            if (sample == first) break;
        }
        return null;
    }
}

/// <summary>Small effects $04:D859 and heavy projectiles $02:D92B share motion at $04:D8CA.</summary>
[XSharp.Serialization.Serializable]
public sealed class MagneticDebrisMotion
{
    // Speeds are in SNES subpixels per update, positive upward.
    public int Speed { get; private set; }
    public int Target { get; private set; }

    public void Initialize(MagneticDebris kind, bool upward, ushort sample)
    {
        int magnitude = (sample & 63) + (kind switch
        {
            MagneticDebris.Small => 256, MagneticDebris.Large => 512, _ => 384
        });
        Target = upward ? magnitude : -2 * magnitude;
        Speed = upward ? 0 : Target;
    }

    public int Step(MagneticPolarity polarity)
    {
        if (polarity == MagneticPolarity.Up && Target < 0 || polarity == MagneticPolarity.Down && Target > 0)
            Target = -Target;
        // The original overshoots and oscillates by eight units, including at equality.
        Speed += Speed < Target ? 8 : -8;
        return -Speed;
    }

    public bool Outside(Box bounds, int y) => Speed < 0 ? y > bounds.Bottom : y < bounds.Top;
}
