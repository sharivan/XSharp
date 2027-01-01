using System;
using System.Buffers.Binary;

namespace XSharp.Engine.Parity;

/// <summary>US X3 $02:FD32..FD94 including installation, before the first motion visit.</summary>
internal readonly record struct X3FragmentStartClock(ushort Page, bool Checked, byte? Palette)
{
    private const int Entry = 402 + 62, Ice = 54 + 40, Setup = 106 + 164, Velocities = 1182;

    // Direct selectors draw both velocities. Palette substitution and
    // independent page crossings in the animation helper only add work.
    internal int DirectMinimum => Entry + (Checked ? Ice : 0) + X3AnimationStart.BaseCycles + Setup + Velocities;

    public ushort Advance(Span<byte> slot, ushort seed, ReadOnlySpan<byte> bank06,
        ReadOnlySpan<byte> bank3F, out int clocks)
    {
        if (Page is < 0x1818 or >= 0x1D18 || (Page - 0x1818) % 32 != 0 ||
            slot.Length != 32 || slot[1] != 0 || slot[10] != (Checked ? 0x37 : 0x2B) ||
            bank06.Length != 0x8000 || Palette.HasValue != ((slot[17] & 15) == 0))
            throw new ArgumentException("Expected an admitted, uninitialized X3 fragment.");

        // $FD23 checks $1F5F. Removal before setup belongs to X3FragmentClock.
        // $FD2B..FD5E includes the call to $04:B967 and excludes its body.
        clocks = Entry;
        slot[1] = 1;
        if (Checked)
        {
            clocks += Ice;
            slot[0] = 0x88;
        }
        if (Palette is byte palette)
        {
            clocks += 140;
            slot[17] = (byte)((slot[17] & 0x71) | (palette & 15));
        }
        byte selector = slot[11];
        var frame = X3AnimationStart.Install(Page, slot[22], (byte)(selector & 127), bank3F, ref clocks);
        slot[19] = frame.Timer;
        BinaryPrimitives.WriteUInt16LittleEndian(slot[20..], frame.Pointer);
        slot[15] = frame.Flags;
        slot[23] = frame.Pose;
        slot[16] = 0;
        clocks += Setup;
        if ((selector & 128) == 0)
        {
            // $FD6F and $FD7C advance the seed in X, then Y order.
            clocks += Velocities;
            BinaryPrimitives.WriteUInt16LittleEndian(slot[30..], 0x30);
            seed = SnesRandom.NextSeed(seed);
            bank06.Slice(0x5AE6 + (seed & 14), 2).CopyTo(slot[26..]);
            seed = SnesRandom.NextSeed(seed);
            bank06.Slice(0x5AF6 + (seed & 14), 2).CopyTo(slot[28..]);
        }
        else clocks += 6; // Taken branch preserves both velocities and gravity.
        slot[11] = (byte)((Page - 0x1818) & 32);
        return seed;
    }
}
