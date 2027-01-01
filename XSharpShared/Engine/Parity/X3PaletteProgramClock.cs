using System;
using System.Buffers.Binary;

namespace XSharp.Engine.Parity;

/// <summary>X3 $02:FE6C, effect $33 after initialization. The caller
/// supplies the player position and program rectangle at dispatch.
/// The clock uses only script timing and the number of color words.</summary>
internal readonly record struct X3PaletteProgramClock(ushort Page, ushort X, ushort Y, byte Health,
    ushort Left, ushort Right, ushort Top, ushort Bottom, byte Count)
{
    // The delay and rectangle alone determine whether there is a copy.
    // The program displacement, if present, adds work after this gate.
    internal int MinimumCycles(byte timer, out bool active)
    {
        active = false;
        int clocks;
        int extra = (Page & 255) == 0 ? 0 : 6;
        // $02:FEEF checks both half-open axes. An early exit preserves
        // the pending tick even at a record or loop boundary.
        if ((Health & 127) == 0) clocks = 360 + extra;
        else if (X < Left) clocks = 644 + 2 * extra;
        else if (X >= Right) clocks = 706 + 2 * extra;
        else if (Y < Top) clocks = 808 + 2 * extra;
        else if (Y >= Bottom) clocks = 870 + 2 * extra;
        else
        {
            active = true;
            clocks = timer == 1 ? 1958 + 11 * extra + 242 * Count : 1048 + 3 * extra;
        }
        return clocks;
    }

    public (byte Timer, ushort Cursor) Advance(byte timer, ushort cursor,
        ReadOnlySpan<byte> programBank, out int clocks)
    {
        int extra = (Page & 255) == 0 ? 0 : 6;
        clocks = MinimumCycles(timer, out bool active);
        if (active && unchecked(--timer) == 0)
        {
            int next = cursor - 0x8000 + 3;
            if (cursor < 0x8000 || next >= programBank.Length || Count == 0)
                throw new NotSupportedException("Invalid palette step.");
            if (programBank[next] == 0)
            {
                // The displacement is relative to its first byte.
                if (next + 2 >= programBank.Length)
                    throw new NotSupportedException("Truncated palette loop.");
                next += 1 + BinaryPrimitives.ReadInt16LittleEndian(programBank[(next + 1)..]);
                if ((uint)next >= programBank.Length || programBank[next] == 0)
                    throw new NotSupportedException("Invalid palette loop target.");
                clocks += 196 + 4 * extra;
            }
            timer = programBank[next];
            cursor = checked((ushort)(next + 0x8000));
        }
        return (timer, cursor);
    }
}
