namespace XSharp.Engine.Parity;

/// <summary>X3 USA $01:836B through its RTL for an admitted armor record.
/// The family wrapper and slot check belong to the caller.</summary>
internal readonly record struct X3ArmorFollowerClock(ushort Page, byte Initialization)
{
    public int CpuMasterCycles
    {
        get
        {
            int extra = (Page & 255) == 0 ? 0 : 6;
            // +01 controls the entry. An initialized follower copies
            // the player's pose without touching either fraction.
            return Initialization switch
            {
                0 => 644 + 12 * extra, // Bind the sheet and clear +18 before the copy.
                < 0x80 => 502 + 7 * extra,
                _ => 108 + 2 * extra // Suppress +0E and retain the previous pose.
            };
        }
    }
}
