using System;

namespace XSharp.Engine.Players;

/// <summary>Playable Zero selects the shorter $4B player action and the
/// longer $50 blade. Ground and air have matching timings. The lower
/// nibble still selects the entry to resume when support changes.</summary>
internal static class X3ZeroSaber
{
    // $06:B837 and $06:B84B. Five active rectangles for each posture.
    internal static readonly byte[] Hitboxes =
    [
        24, 248, 12, 10, 20, 253, 12, 10, 224, 237, 12, 16, 213, 7, 18, 15, 213, 16, 18, 7,
        22, 245, 12, 10, 21, 251, 12, 10, 229, 236, 12, 16, 221, 2, 18, 15, 221, 11, 18, 7
    ];

    internal static X3SaberData.Script Select(bool blade, byte selector)
    {
        int count = blade ? 7 : 11;
        int family = blade ? 7 : 14;
        bool air = selector >= family;
        int start = air ? selector - family : selector;
        if (start >= count) throw new ArgumentOutOfRangeException(nameof(selector));
        var entries = new X3SaberData.Entry[count - start];
        for (int i = start; i < count; i++)
        {
            int duration = blade ? i == 4 ? 7 : 3 : i switch { 2 => 1, 3 => 2, 6 => 6, 7 => 16, _ => 3 };
            int image = blade ? i : i switch { < 3 => i, < 8 => i - 1, 8 => 4, 9 => 1, _ => 0 };
            int flags = i;
            if (blade && i >= 5) flags |= 0x10;
            if (!blade && i == 2) flags |= 0x40;
            if (i == count - 1) flags |= 0x80;
            entries[i - start] = new((byte)duration, (byte)flags, (byte)(image + (air ? 7 : 0)));
        }
        return new(entries, entries.Length - 1);
    }
}
