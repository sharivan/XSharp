using System;

namespace XSharp.Engine.Parity;

/// <summary>
/// X3 USA $07:E3DE. A stationary deck with a live, non-overlapping
/// player and no vehicle. Both windows, the pair and the vehicle's
/// terrain callback have separate clocks. The wrapper owns the JSL.
/// </summary>
internal readonly record struct X3LiftWaitClock(ushort Page, bool Restricted, bool Returning, byte Acquired,
    bool Locked, byte Delay)
{
    internal byte Advance(out int clocks)
    {
        if (Page is < 0xD18 or >= 0x10D8 || (Page - 0xD18) % 64 != 0)
            throw new ArgumentOutOfRangeException(nameof(Page));
        if (Acquired > 8)
            throw new ArgumentOutOfRangeException(nameof(Acquired));

        // Entry through the two windows, $E47F through the player
        // miss and empty vehicle test, then the two RTSs and RTL.
        clocks = 154 + 62 + 528 + 478 + 128;
        if (Restricted)
        {
            clocks += 78;
            if (Returning)
            {
                clocks += 52 + 44; // $E49D jumps directly to DEC.
                return unchecked((byte)(Delay - 1));
            }

            // $E64E tests all eight even addresses. A set bit replaces
            // the taken BVC with an untaken BVC and INC.
            clocks += 46 + 46 + 900 + 8 * Acquired;
            if (Acquired < 2)
            {
                clocks += 38;
                return Delay;
            }
            clocks += 32;
            if (Acquired == 8)
            {
                clocks += 38;
                return Delay;
            }
            clocks += 32 + (Locked ? 70 : 64);
            if (Locked) return Delay;
        }
        else clocks += 84;

        if (Delay != 0)
        {
            clocks += 52 + 44;
            return (byte)(Delay - 1);
        }

        // Neither top bit is set. Both integer transfers still run even
        // when the deck has not moved. $04:C0DD calls the terrain service.
        clocks += 46 + 60 + 66 + 568 + 62 + 710;
        return 0;
    }
}

/// <summary>$04:F02E, uninterrupted spark flight through the timer decrement.
/// Excludes motion, the direct terrain lookup, pair, tick and window.</summary>
internal readonly record struct X3CrablasterShotClock(ushort Page, bool Submitted, byte Timer)
{
    // $04:F040 reads selector +$38 before initializing the spark.
    // Installation is a separate display charge. No movement yet.
    internal static int Setup(byte selector) => 1284 + (selector == 0 ? 6 : 0);

    // $04:F10A takes the terrain branch before the final DEC. Include
    // the two calls around movement and the direct center lookup.
    internal const int TerrainStop = 268 + 152 + 38 + 118 + 86;
    // $04:F1E3 branches to $F207, including $02:D933 and both returns.
    internal const int Release = 92 + 52 + 62 + 240 + 86;

    internal byte Advance(out int clocks)
    {
        if (Page is < 0x1318 or >= 0x1518 || (Page - 0x1318) % 64 != 0 || Timer <= 1)
            throw new NotSupportedException("Expected an active Crablaster spark before blinking.");
        // $04:CB3C reads the previous submission. The current window
        // only refreshes it at $04:F114 after the player comparison.
        clocks = 268 + 108 + (Submitted ? 488 + 166 : 408) + 62 + 188;
        return (byte)(Timer - 1);
    }
}

/// <summary>$07:C43F, idle Head Gunner through a missed player check.
/// Excludes both windows, both receiver scans, the tick and the pair.</summary>
internal readonly record struct X3HeadGunnerIdleClock(ushort Page, ushort X, ushort PlayerX, bool Right,
    bool Reinforced, byte Action, byte Timer)
{
    internal byte Advance(out int clocks)
    {
        if (Page is < 0xD18 or >= 0x10D8 || (Page - 0xD18) % 64 != 0 || Timer <= 1 ||
            Action is not (0 or 2) || Action == 2 && !Reinforced)
            throw new NotSupportedException("Expected the idle script of an active Head Gunner.");

        // $07:C717 compares the sign of the 16-bit subtraction with
        // bit 6. The untaken BNE, DEC and taken BNE cost 60 more.
        bool decrement = (unchecked((short)(X - PlayerX)) < 0) == Right;
        int marker = Action == 2 ? 162 : Reinforced ? 192 : 176;
        // $04:B967 installs group $2A selector 0/1 without a page
        // carry. The second weapon pass leaves the base box selected.
        clocks = 228 + 62 + 108 + 304 + (decrement ? 82 : 22) + marker + 1178 +
            42 + (Reinforced ? 236 : 220) + 200 + 84 + 412 + 190;
        return (byte)(Timer - (decrement ? 1 : 0));
    }
}
