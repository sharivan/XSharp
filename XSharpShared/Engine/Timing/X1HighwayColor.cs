using System;
using System.Globalization;

namespace XSharp.Engine.Timing;

/// <summary>X1 USA Rev 1 highway event $11 at $82:FD0A. One update per
/// stage dispatch, using the current foreground scroll. Video holds leave
/// the entire record untouched, including the two scratch words.</summary>
[XSharp.Serialization.Serializable]
public sealed class X1HighwayColor
{
    // $86:E4BC. The start of the highway acts as an implicit left edge.
    private static ReadOnlySpan<ushort> DefaultAnchors =>
    [
        367, 623, 879, 1135, 1391, 1647, 1903, 2159,
        2927, 3439, 3823, 4079, 4975, 5487, 5743, 5999
    ];
    private ushort[] customAnchors = [];

    public int Phase { get; private set; }
    public int Level { get; private set; }
    public int Left { get; private set; }
    public int Gap { get; private set; }
    public int Wait { get; private set; }
    public int Parameter { get; private set; } = 4;

    /// <summary>Set the ordered horizontal scroll positions for this map.
    /// Empty text restores the X1 highway table. Changes apply on the next scan.</summary>
    public void SetAnchors(string anchors)
    {
        if (string.IsNullOrWhiteSpace(anchors))
        {
            customAnchors = [];
            return;
        }

        string[] entries = anchors.Split((char[])null, StringSplitOptions.RemoveEmptyEntries);
        var parsed = new ushort[entries.Length];
        for (int i = 0; i < entries.Length; i++)
        {
            if (!ushort.TryParse(entries[i], NumberStyles.None, CultureInfo.InvariantCulture, out parsed[i]) ||
                (i > 0 && parsed[i] <= parsed[i - 1]))
                throw new FormatException("Highway light anchors must be strictly increasing integers from 0 to 65535.");
        }
        customAnchors = parsed;
    }

    /// <summary>Reset the event at stage entry, preserving the configured map anchors.</summary>
    public void Reset()
    {
        Phase = Level = Left = Gap = Wait = 0;
        Parameter = 4;
    }

    /// <summary>Find the live event in the X1 logical object bank, as in $84:A20A.
    /// Import its scratch state without consuming an update.</summary>
    public bool RestoreFromSlots(ReadOnlySpan<byte> slots)
    {
        const int stride = 16;
        if (slots.Length % stride != 0)
            throw new ArgumentException("Incomplete X1 logical object record.", nameof(slots));
        for (int i = 0; i < slots.Length; i += stride)
        {
            var record = slots.Slice(i, stride);
            if (record[0] != 1 || record[10] != 0x11)
                continue;
            if (record[1] > 1 || record[4] > 7 || record[11] > 7 || record[9] > 60)
                throw new ArgumentException("Invalid X1 highway light record.", nameof(slots));
            Phase = record[1];
            Level = record[4];
            Left = record[5] | record[6] << 8;
            Gap = record[7] | record[8] << 8;
            Wait = record[9];
            Parameter = record[11];
            return true;
        }
        return false;
    }

    /// <summary>Living-player path, before the death sequence starts.</summary>
    public void Advance(int scroll) => Advance(scroll, false, 0);

    /// <summary>Player death means zero HP in the low seven bits of $0BCF.
    /// The fade uses the low two bits of the stage clock at $0B9C.</summary>
    public void Advance(int scroll, bool playerDead, int stageClock)
    {
        if (Phase == 0)
        {
            if (playerDead)
            {
                Phase = 1;
                Wait = 60;
            }
            // The first zero-HP update still performs the full scan.
            Parameter = Scan(unchecked((ushort)scroll));
        }
        else if (Wait != 0)
        {
            Wait--;
        }
        else if ((stageClock & 3) == 0 && Parameter != 0)
        {
            Parameter--;
        }

        // $82:FD36 clears the left word only when writing new color values.
        if (Parameter != Level)
        {
            Left = 0;
            Level = Parameter;
        }
    }

    private int Scan(int scroll)
    {
        Left = 0;
        ReadOnlySpan<ushort> anchors = customAnchors.Length == 0 ? DefaultAnchors : customAnchors;
        foreach (int right in anchors)
        {
            if (scroll > right)
            {
                Left = right;
                continue;
            }

            // Equality and falling off the end both preserve the previous gap.
            if (scroll == right)
                return 0;

            Gap = right - scroll;
            int distance = System.Math.Min(scroll - Left, Gap);
            return System.Math.Clamp((distance - 64) / 12, 0, 7);
        }
        return 0;
    }
}
