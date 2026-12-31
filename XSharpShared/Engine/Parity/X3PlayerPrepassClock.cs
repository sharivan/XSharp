using System;

namespace XSharp.Engine.Parity;

internal readonly record struct X3PlayerPrepassEntry(
    short VelocityX, byte Flags11, byte Kind2E,
    byte Contact2B, byte Contact2C, byte Gate1F1D, byte Gate30, byte Gate88,
    ushort Water, ushort Y, byte Gravity1E,
    byte History72, byte HistoryAE, byte HistoryAF,
    ushort Held36, ushort Pressed3A, ushort Held9C, ushort Pressed9E);

internal readonly record struct X3PlayerPrepassResult(
    byte Index65, byte Contact5E, byte Gate8A, byte Gravity1E,
    byte History72, byte HistoryAE, byte HistoryAF, byte OffsetX, byte OffsetY,
    ushort Held36, ushort Pressed3A, ushort PreviousA0);

/// <summary>
/// X3 USA $04:8000 up to $804B. The ordinary path has three direct map
/// reads, no terrain effect and an inactive +$74. The terrain clock
/// handles the work from $BE53 through $BEBF for each of the reads.
/// </summary>
internal static class X3PlayerPrepassClock
{
    public static int Ordinary(in X3PlayerPrepassEntry entry, out X3PlayerPrepassResult after)
    {
        if ((entry.HistoryAF & 1) != 0)
            throw new NotSupportedException("The previous ceiling effect needs a release check.");

        int clocks = Direction(entry.VelocityX, entry.Flags11, entry.Kind2E, out byte index);
        // $800C stores the direction, contact and control flags before
        // the water comparison. A disabled line or equality retains +$1E.
        clocks += 242 + 364;
        byte gravity = entry.Gravity1E;
        if (entry.Water != 0)
        {
            // $B174 uses an unsigned CMP. The two non-equal paths
            // store the selected acceleration even if it is unchanged.
            if (entry.Water == entry.Y)
                clocks += 32;
            else if (entry.Water < entry.Y)
            {
                gravity = 0x20;
                clocks += 88;
            }
            else
            {
                gravity = 0x40;
                clocks += 78;
            }
        }

        // $8020, $8023 and $8026 shift the histories before looking up
        // the property. The third probe checks the former low bit too.
        clocks += 570 + 570 + 632 + 184;

        // $802C saves the previous press before either mask is merged.
        // Fire from either source executes all three TRBs.
        clocks += 438;
        ushort keep = ushort.MaxValue;
        if (((entry.Held9C | entry.Pressed9E) & 0x4000) != 0)
        {
            keep = 0xBFFF;
            clocks += 174;
        }
        after = new(index, (byte)(entry.Contact2B | entry.Contact2C),
            (byte)(entry.Gate1F1D | entry.Gate30 | entry.Gate88), gravity,
            unchecked((byte)(entry.History72 << 1)), unchecked((byte)(entry.HistoryAE << 1)),
            unchecked((byte)(entry.HistoryAF << 1)), 0, 0xF8,
            (ushort)((entry.Held36 & keep) | entry.Held9C),
            (ushort)((entry.Pressed3A & keep) | entry.Pressed9E), (ushort)(entry.Pressed3A & keep));
        return clocks;
    }

    private static int Direction(short vx, byte flags, byte kind, out byte index)
    {
        // $CAFB consults +$11 only when BOTH velocity bytes are zero.
        bool right = vx == 0 ? (flags & 0x40) != 0 : vx > 0;
        int work = vx == 0 ? 6 : 0;
        // $CAD9 tests the N flag of each 8-bit CPX, including wrap at
        // $83 for the first threshold. Zero skips the tests entirely.
        int group = 4;
        if (kind != 0)
        {
            group = 0;
            ReadOnlySpan<int> limits = [3, 5, 9, 13];
            foreach (int limit in limits)
            {
                if (unchecked((sbyte)(kind - limit)) < 0)
                    break;
                group++;
            }
        }
        if (group == 4)
        {
            index = right ? (byte)4 : (byte)5;
            return work + (kind == 0 ? 600 : 798) + (right ? 0 : 10);
        }

        // $B46C exchanges the two sides in each pair.
        index = (byte)(right ? group ^ 1 : group);
        return work + 628 + 52 * group + (right ? 40 : 0);
    }
}
