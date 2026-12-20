using XSharp.Engine.Graphics;
using Phase = XSharp.Bosses.X3.TunnelRhinoControl.Phase;

namespace XSharp.Bosses.X3;

[XSharp.Serialization.Serializable]
public sealed class TunnelRhinoPalette
{
    // $8C:E628. Slot 5 retains the original while slot 4 rotates during the rush.
    private static ReadOnlySpan<ushort> Original =>
    [
        0x35AF, 0x1018, 0x51CC, 0x199E, 0x377F, 0x7F54, 0x768F, 0x4127,
        0x3F0C, 0x1DE6, 0x00CE, 0x367A, 0x1D73, 0x7BDE, 0x6AB4, 0x14A5
    ];

    private ushort[] colors = Original.ToArray();
    public ushort this[int index] => colors[index];
    public void Apply(Palette? target) => X3RushPalette.Apply(target, colors);

    public bool Advance(Phase phase)
    {
        if (phase is Phase.RushStart or Phase.RushWindup or Phase.Rush or Phase.RushImpact)
            X3RushPalette.Rotate(colors);
        return phase is Phase.RushEnd or Phase.RushStagger && !X3RushPalette.Restore(colors, Original);
    }
}
