using System;
using System.Buffers.Binary;

namespace XSharp.Engine.Parity;

/// <summary>US X3 $04:82C7 for ordinary X. The action caller owns both
/// indexed calls and cleanup. The display clock owns an existing tick.</summary>
internal readonly record struct X3PlayerIdleClock(byte Phase, byte Resume, byte Fire,
    byte Offset, byte Selector, ushort Velocity, X3AnimationTick Frame)
{
    public X3PlayerIdleClock Advance(byte facing, X3AnimationTick? tick,
        ReadOnlySpan<byte> bank3F, out int clocks)
    {
        if (Frame.Page != 0x09D8 || Phase is not (0 or 2))
            throw new NotSupportedException("Expected a grounded X3 player idle action.");

        if (Phase == 0)
        {
            if (Offset != 0x50 || tick.HasValue)
                throw new NotSupportedException("Expected the neutral X selector on idle setup.");
            // $82D0..82F7 calls $B645, $AF67, $B905 and $A63C. The
            // negation at $AF7B runs for left-facing X even at zero speed.
            clocks = 286 + 246 + 546 + 216 + 632 + 242 + 84;
            if ((facing & 0x40) == 0) clocks += 32;
            return this with { Phase = 2, Velocity = 0, Selector = 0x50, Frame = StartIdle(bank3F, ref clocks) };
        }

        // $82F8..8376. No pose, direction or jump request. A nonzero
        // resume counter decrements even on the last firing update.
        byte resume = Resume == 0 ? (byte)0 : (byte)(Resume - 1);
        clocks = 326 + (Resume == 0 ? 52 : 90) + 216 + 136 + 84;
        if (Fire == 0)
        {
            if (tick.HasValue)
                throw new NotSupportedException("Firing expiry installs a new script.");
            // $A61F..A626, including the $B8F4 wrapper. The timer wraps.
            clocks += 106 + 138 + 130;
            return this with
            {
                Resume = resume, Fire = 255, Offset = 0x50, Selector = 0x50,
                Frame = StartIdle(bank3F, ref clocks)
            };
        }
        if (tick is not { Page: 0x09D8 } next)
            throw new NotSupportedException("Expected one player animation tick.");
        // $A617 branches on the sign before DEC. Include the call at
        // $B8FB and the RTS at $B8FF around the separate tick.
        clocks += (Fire >= 128 ? 52 : 112) + 24 + 62 + 42;
        return this with { Resume = resume, Fire = Fire >= 128 ? Fire : (byte)(Fire - 1), Frame = next };
    }

    private static X3AnimationTick StartIdle(ReadOnlySpan<byte> bank3F, ref int clocks)
    {
        // $04:B967 takes the group-zero table from $3F:8000. The word
        // at selector $50 is relative to that table, including the header.
        if (bank3F.Length != 0x8000 || bank3F[2] != 0x3F)
            throw new NotSupportedException("Expected the X3 script bank.");
        int group = BinaryPrimitives.ReadUInt16LittleEndian(bank3F);
        int index = group - 0x8000 + 2 * 0x50;
        if (group < 0x8000 || index > bank3F.Length - 2)
            throw new NotSupportedException("Idle selector leaves the script bank.");
        int next = group + BinaryPrimitives.ReadUInt16LittleEndian(bank3F[index..]);
        if (next > 0xFFFD)
            throw new NotSupportedException("Idle record leaves the script bank.");
        // $B9A2 and $B9A7 have separate page penalties.
        clocks += 1178 + ((next & 255) switch { 255 => 12, 254 => 6, _ => 0 });
        var entry = bank3F[(next - 0x8000)..];
        return new(0x09D8, entry[0], (ushort)next, entry[1], (byte)(entry[2] | 0x80));
    }
}
