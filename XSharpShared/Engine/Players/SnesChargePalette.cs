using System;

namespace XSharp.Gameplay;

/// <summary>Charge dispatch copies the requested program before toggling +$82.
/// The visible program can survive a change of charge tier on the same update.</summary>
public static class SnesChargePalette
{
    public const byte Normal = 2;

    public static bool Highlight(byte applied) => (applied & 2) == 0;

    public static byte Restore(byte? applied, byte level, byte next, bool x3 = false, bool legacyPair = false)
    {
        // Older saves only recorded the next selector. Between refreshes the
        // other half of that pair is the best available estimate.
        byte program = applied ?? (byte) (next ^ 2);
        if (program is not (0 or 2 or 4 or 6) && !(x3 && program is 8 or 10) &&
            !((x3 || legacyPair) && program is 12 or 14))
            throw new ArgumentException("Invalid applied charge palette.", nameof(applied));
        return level == 0 ? Normal : program;
    }

    public static byte Advance(ref byte timer, ref byte next, byte applied)
    {
        // $81:9801 (X1), $08:BE1C (X2), $04:AF17 (X3).
        timer = unchecked((byte) (timer - 1));
        if (timer != 0)
            return applied;
        timer = 2;
        applied = next;
        next ^= 2;
        return applied;
    }
}
