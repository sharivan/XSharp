using System;

namespace XSharp.Engine.Players;

/// <summary>X3 USA $04:A9E0..AA45. Call before the player's state dispatcher.
/// The chip has a longer initial delay, then spends each tick on HP or the first
/// owned, non-full reserve. It never routes through pickup freeze/full jingles.</summary>
public sealed class X3HelmetRecoveryControl
{
    public readonly record struct State(bool Initialized, ushort Remaining);
    public enum Recovery
    {
        None, Health, Reserve
    }
    public readonly record struct Result(Recovery Kind, int ReserveIndex = -1);
    private bool initialized;
    private ushort remaining;
    public State Snapshot => new(initialized, remaining);

    /// <param name="held">The original held-input word, even when controls are locked.</param>
    /// <param name="reserves">Four native ownership/energy bytes (80..8E).</param>
    public Result Advance(bool chip, bool zero, byte playerState, ushort held,
        byte health, byte capacity, ReadOnlySpan<byte> reserves)
    {
        if (reserves.Length != 4)
            throw new ArgumentException("Expected four reserve slots.", nameof(reserves));
        if (!chip || zero || held != 0 || playerState != 0)
        {
            Reset();
            return default;
        }
        if (!initialized)
        {
            initialized = true;
            remaining = 0x134;
        }
        if (--remaining != 0)
            return default;
        remaining = 0xB4;
        // CMP/BPL is a signed-byte branch; preserve it rather than substituting
        // a general floating-point health percentage for the native byte rule.
        if (unchecked((sbyte) ((health & 127) - capacity)) < 0)
            return new(Recovery.Health);
        for (int i = 0; i < 4; i++)
            if (reserves[i] is >= 0x80 and < 0x8E)
                return new(Recovery.Reserve, i);
        return default;
    }

    public void Reset()
    {
        initialized = false;
        remaining = 0;
    }
    public void Restore(State state)
    {
        if (!state.Initialized && state.Remaining != 0 || state.Initialized && state.Remaining is 0 or > 0x133)
            throw new ArgumentException("Invalid X3 helmet recovery clock.", nameof(state));
        initialized = state.Initialized;
        remaining = state.Remaining;
    }
}
