using System;

namespace XSharp.MegaEDX;

public partial class MMXCore
{
    /// <summary>Decode two strips of three 16x16 foreground maps in native write order.
    /// Vertical doors use columns. The horizontal X2 hatch uses rows.</summary>
    protected (ushort[] Opening, ushort[] Closing, bool SecondDoor, bool FinalSound, int MaximumScroll, int PostCloseHoldFrames)
        ReadBossDoorMaps(byte eventId, byte parameter)
    {
        var (openingTable, closingTable) = (Type, eventId) switch
        {
            (0, 0x07) => (0x86D913u, 0x86D8CBu),
            (1, 0x07) => (0x86E405u, 0x86E375u),
            (2, 0x07) => (0x86D653u, 0x86D59Fu),
            (1, 0x06) => (0x86E365u, 0x86E375u), // X2 $01:DE92 / $01:DDF3
            (2, 0x11) => (0x86D737u, 0x86D5F9u), // X3 $01:E317 / $01:E269
            _ => throw new NotSupportedException("Unknown native door event.")
        };
        int pattern = parameter & (Type == 2 ? 0x3F : 0x7F);
        ushort[] opening = new ushort[6], closing = new ushort[6];
        for (int i = 0; i < 6; i++)
        {
            opening[i] = SReadWord(openingTable + (uint)(pattern * 12 + i * 2));
            closing[i] = SReadWord(closingTable + (uint)(Level * 6 + (i % 3) * 2));
        }
        bool highBit = (parameter & 0x80) != 0;
        // The hatch's high bit selects its closing sound. The boss is a separate event.
        bool hatch = eventId == 0x06;
        int maximumScroll = hatch ? SReadWord(0x81DD75u) : 0; // LDA #$0510, STA $1E7E
        // X3 $01:E222 compares the entire parameter. The water controller releases X.
        int hold = Type == 2 && Level == 4 && eventId == 0x11 && parameter == 0x0A ? 255 : 0;
        return (opening, closing, eventId == 0x07 && highBit, hatch && highBit, maximumScroll, hold);
    }
}
