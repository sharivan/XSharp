namespace XSharp.Bosses.X3;

/// <summary>X3 event $57. Resource $182 supplies both the body and liquid OBJ rows.</summary>
[XSharp.Serialization.Serializable]
public sealed partial class ToxicSeahorsePalette
{
    public const int Resource = 0x182;
    public const int PaletteOffset = 0x40;
    public const int NormalAddress = 0x0CEF08;
    public const int LiquidAddress = NormalAddress + 32;
    public const int NormalSlot = 4;
    public const int LiquidSlot = 5;

    // $06:86F6 loads 32 BGR555 colors to CGRAM $C0..DF. The first row is
    // saved to $7F:CDC0 on entry and also restored directly at $13:E99C.
    private static ReadOnlySpan<ushort> Normal =>
    [
        0x5210, 0x7214, 0x6190, 0x4108, 0x0004, 0x3394, 0x2288, 0x2184,
        0x1104, 0x2098, 0x008C, 0x739C, 0x6290, 0x5200, 0x229C, 0x1084
    ];
    private static ReadOnlySpan<ushort> Liquid =>
    [
        0x5210, 0x739C, 0x539C, 0x339C, 0x139C, 0x0390, 0x030C, 0x0288,
        0x0204, 0x0180, 0x700C, 0x701C, 0x301C, 0x2108, 0x4210, 0x739C
    ];

    private ushort[] colors = Normal.ToArray();
    public ushort this[int index] => colors[index];
    public void Reset() => Normal.CopyTo(colors);

    /// <summary>Pass this return value to PaletteComplete before the body Step.
    /// The body's own countdown determines which updates poll the row.</summary>
    public bool Tick(ToxicSeahorseControl body)
    {
        if (body.Mode != 2 || body.CurrentMove != ToxicSeahorseControl.Move.Liquid ||
            body.Substep is not (2 or 14) || body.Timer != 1)
            return false;

        // $13:E79E and $13:E853 select the target. $02:E016 only clears carry
        // if the entire row matched before any component stepped this poll.
        var target = body.Substep == 2 ? Liquid : Normal;
        bool matched = true;
        for (int i = 0; i < colors.Length; i++)
        {
            int word = colors[i];
            if (word == target[i]) continue;
            matched = false;
            for (int shift = 0; shift <= 10; shift += 5)
            {
                int delta = ((target[i] >> shift) & 31) - ((word >> shift) & 31);
                word += System.Math.Sign(delta) << shift;
            }
            colors[i] = (ushort)word;
        }
        return matched;
    }
}
