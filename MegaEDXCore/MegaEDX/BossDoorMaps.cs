using System;

namespace XSharp.MegaEDX;

public partial class MMXCore
{
    /// <summary>Decode the standard vertical boss door's foreground metatiles.
    /// The result is column-major, two columns of three 16x16 maps. Native
    /// subtype bits are decoded here and are not exposed to engine entities.</summary>
    protected (ushort[] Opening, ushort[] Closing) ReadBossDoorMaps(byte parameter)
    {
        uint openingTable = Type switch { 0 => 0x86D913u, 1 => 0x86E405u, 2 => 0x86D653u,
            _ => throw new NotSupportedException("Boss door maps require an X1, X2 or X3 source.") };
        uint closingTable = Type switch { 0 => 0x86D8CBu, 1 => 0x86E375u, _ => 0x86D59Fu };
        int pattern = parameter & (Type == 2 ? 0x3F : 0x7F);
        ushort[] opening = new ushort[6], closing = new ushort[6];
        for (int i = 0; i < 6; i++)
        {
            opening[i] = SReadWord(openingTable + (uint)(pattern * 12 + i * 2));
            closing[i] = SReadWord(closingTable + (uint)(Level * 6 + (i % 3) * 2));
        }
        return (opening, closing);
    }
}
