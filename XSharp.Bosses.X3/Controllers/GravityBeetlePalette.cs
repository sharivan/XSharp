using Phase = XSharp.Bosses.X3.GravityBeetleControl.Phase;

namespace XSharp.Bosses.X3;

/// <summary>X3 USA event $59, native BGR555 words for the shared OBJ row.</summary>
[XSharp.Serialization.Serializable]
public sealed partial class GravityBeetlePalette
{
    // Palette $FA, $0C:EA88. The controller also runs without the optional atlas.
    private static ReadOnlySpan<ushort> Original =>
    [
        0x4A0D, 0x40E3, 0x5D63, 0x65E5, 0x72A5, 0x7F47, 0x0D13, 0x119B,
        0x22FF, 0x1C9C, 0x40CC, 0x5D74, 0x41AD, 0x66D6, 0x7BDE, 0x18A5
    ];

    private ushort[] colors = Original.ToArray();
    public ushort this[int index] => colors[index];

    /// <summary>Call once with the phase before the body update. The return value
    /// supplies Input.PaletteRestored on that same update.</summary>
    public bool Tick(Phase phase)
    {
        switch (phase)
        {
            case Phase.DashWindup:
            case Phase.Dashing:
            case Phase.DashStop:
                // $13:F5D8/F608/F668 call $F7DA before checking the end marker.
                ushort last = colors[15];
                Array.Copy(colors, 1, colors, 2, 14);
                colors[1] = last;
                break;
            case Phase.RestoringPalette:
                // $13:F67A -> $F800 -> $02:E016. Carry clears only if all
                // 16 words compared equal BEFORE any component moved.
                bool matched = true;
                for (int i = 0; i < colors.Length; i++)
                {
                    int source = colors[i], goal = Original[i];
                    if (source == goal)
                        continue;
                    matched = false;
                    for (int shift = 0; shift <= 10; shift += 5)
                    {
                        int delta = ((goal >> shift) & 31) - ((source >> shift) & 31);
                        source += System.Math.Sign(delta) << shift;
                    }
                    colors[i] = (ushort)source;
                }
                return matched;
            case Phase.Interrupted:
            case Phase.Defeated:
                // $13:F75D and $13:F795 copy the entire saved row immediately.
                Original.CopyTo(colors);
                break;
        }
        return false;
    }
}
