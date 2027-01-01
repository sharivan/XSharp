using System;

namespace XSharp.Engine.Parity;

/// <summary>
/// X3 $03:DD76, active type-two region with its rectangle already
/// selected. Player inclusion is unsigned. The two lifetime comparisons
/// branch on the sign of the wrapping subtraction, including equality.
/// </summary>
internal readonly record struct X3CameraLockClock(ushort Right, ushort Left, ushort Bottom, ushort Top, int Commands)
{
    internal int Measure(ushort x, ushort y, ushort cameraX, ushort cameraY, out bool inside)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(Commands);
        inside = false;
        // PHB through the indirect JSR, then REP and LDX $04.
        int clocks = 180 + 60;
        if (x >= Right) clocks += 108;
        else if (x < Left) clocks += 102 + 68;
        else if (y >= Bottom) clocks += 102 + 62 + 108;
        else if (y < Top) clocks += 102 + 62 + 102 + 68;
        else
        {
            inside = true;
            // $DDCB posts the mode. $DDD1 starts one command at a time
            // and returns only after the zero terminator.
            clocks += 2 * (102 + 62) + 64 + checked(432 * Commands) + 82;
        }

        // $DDF0, JSR $DDF3, X and Y residency, RTS and bank restore.
        return clocks + 64 + 46 + 252 + Axis(Right, Left, cameraX) +
            192 + Axis(Bottom, Top, cameraY) + 136;
    }

    private static int Axis(int end, int start, int scroll)
    {
        if (unchecked((short)(end - (scroll - 64))) >= 0)
        {
            if (unchecked((short)(end - (scroll + 320))) < 0) return 160;
            if (unchecked((short)(start - (scroll + 320))) < 0) return 154 + 100;
        }
        throw new NotSupportedException("The camera lock is being released.");
    }
}
