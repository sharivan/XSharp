using System;

namespace XSharp.Engine.Parity;

/// <summary>
/// Ordinary X3 USA player dispatch from $04:8054 until $04:8059.
/// Keep the charge palette, movement and script tick in their existing
/// clocks. Unmodeled preparations and actions can be omitted independently.
/// </summary>
internal static class X3PlayerActionClock
{
    // The ordinary helper exits require unlocked X, no pending request,
    // a dry ground weapon and the standard arm charge path. The caller
    // owns both indexed JSRs. The selected action starts at callee entry.
    public static int Prepare(byte level, byte timer, out byte nextLevel, out byte nextTimer)
    {
        // $81D0..8241 and the short $AA46, $A8C8, $A994, $B104, $A9E0 paths.
        const int dispatch = 670 + 342 + 234 + 158 + 206 + 248;
        // $AB61 issues three JSRs. Exclude the body and RTS of $AF13.
        const int guards = 3 * 46 + 266 + 142;
        nextLevel = level;
        if (level == 0)
        {
            // $ABC3 with fire released.
            nextTimer = 0;
            return dispatch + guards + 696;
        }
        if (level is not (4 or 6))
            throw new NotSupportedException("Only idle and the two held-charge paths have ordinary clocks.");

        // INC $57 precedes the comparison. An overflow restarts the byte.
        nextTimer = unchecked((byte)(timer + 1));
        int work = dispatch + guards + 838;
        if (nextTimer >= (level == 4 ? 0x50 : 0x8C))
        {
            nextLevel += 2;
            work += level == 4 ? 116 : 378;
        }
        return work;
    }

    // $83E3 substate 02. Incoming +$1A, not the new speed, decides the
    // $CAFB branch. $CAD9 uses CPX #3 followed by BPL, including wrap.
    public static int Walking(bool left, byte kind, short velocity, out byte facing)
    {
        int selection = kind switch
        {
            0 => 702,
            < 3 or >= 0x83 => 770,
            < 5 => 822,
            < 9 => 874,
            < 13 => 926,
            _ => 900
        };
        if (velocity <= 0)
        {
            selection += velocity == 0 ? 16 : 10;
            if (kind is > 0 and < 13 or >= 0x83)
                selection -= 50;
        }
        // $A62A sets facing before $AF8E reads the direction bit.
        facing = (byte)(left ? 0 : 0x40);
        int direction = left ? 134 : 188;
        if (left) selection += 32;
        // Exclusive action work and the JSL/RTS at $B862 and $B866.
        return 904 + direction + selection + 104;
    }

    public static int Cleanup(byte flags, out byte cleared)
    {
        // $8244..8248 tail-jumps to $A600. Only the +$B8 zero exit ends here.
        cleared = (byte)(flags & ~0x29);
        return 84 + 88;
    }
}
