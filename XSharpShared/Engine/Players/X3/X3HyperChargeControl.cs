using System;

namespace XSharp.Gameplay.X3;

/// <summary>USA X3 $04:AA46..AB60. Energy belongs to the game session;
/// this controller owns the separate activation/pair latch (+BE).
/// A partially spent activation survives while selected, but cannot be started
/// from a partial bar after switching away ($04:B0A5).</summary>
public sealed class X3HyperChargeControl
{
    public const int Capacity = 0x1C00;
    public readonly record struct State(byte Phase);
    public readonly record struct Result(bool Initialize = false, bool BeginPair = false, bool Clear = false, bool ResumeStocks = false);
    public readonly record struct Absorption(int Energy, byte? Sound);
    private byte phase;
    public State Snapshot => new(phase);
    public bool Active => phase != 0;
    public void Restore(State state)
    {
        if (state.Phase is not (0 or 2 or 4 or 6))
            throw new ArgumentException("Invalid Hyper Charge state.");
        phase = state.Phase;
    }
    public void Cancel()
    {
        phase = 0;
    }

    /// <summary>$00:9FA4 restores saved stocks and queues phase06 after the
    /// native X3 menu. This reinitializes the palette without refilling energy.</summary>
    public void ResumeMenu()
    {
        if (Active)
            phase = 6;
    }
    private static void CheckEnergy(int energy)
    {
        if (energy < 0 || energy > Capacity)
            throw new ArgumentOutOfRangeException(nameof(energy));
    }

    public Result Step(int energy, bool available, bool held, bool canBegin, byte first, byte second, bool onLadder = false)
    {
        CheckEnergy(energy);
        // AA46 tests the whole-point HIGH byte, not the14-bit remainder.
        if (!available || energy < 0x100)
        {
            bool clear = Active;
            phase = 0;
            return new(Clear: clear);
        }
        switch (phase)
        {
            case 0:
                if (energy == Capacity)
                {
                    phase = 2;
                    return new(Initialize: true);
                }
                break;
            case 2:
                // Native +37 tests HELD Shot; a new edge is not required here.
                if (held && canBegin)
                {
                    phase = 4;
                    return new(BeginPair: true);
                }
                break;
            case 4:
                if ((first | second) == 0)
                    phase = 2;
                break;
            case 6:
                if (!onLadder)
                {
                    phase = first != 0 ? (byte) 2 : (byte) 4;
                    return new(Initialize: true, ResumeStocks: true);
                }
                break;
        }
        return default;
    }

    /// <summary>$04:A55A uses base cost0400; equipped X3 head+body halve
    /// it. Any positive remainder can fund the last shot and saturates at0.</summary>
    public static int Spend(int energy, bool headAndBody)
    {
        CheckEnergy(energy);
        return System.Math.Max(0, energy - (headAndBody ? 0x200 : 0x400));
    }

    /// <summary>$04:CD6A..CDDE, BEFORE body mitigation. A signed-positive
    /// damage byte adds damage*0040. Active mode (+AC bit80) blocks charging.
    /// Partial gain replaces the hurt cue with0E; reaching full requests18.</summary>
    public static Absorption Absorb(int energy, int damage, bool chip, bool active)
    {
        CheckEnergy(energy);
        if (!chip || active || damage is <= 0 or >= 128 || energy == Capacity)
            return new(energy, null);
        int next = System.Math.Min(Capacity, energy + (damage << 6));
        return new(next, next == Capacity ? (byte) 0x18 : (byte) 0x0E);
    }
}
