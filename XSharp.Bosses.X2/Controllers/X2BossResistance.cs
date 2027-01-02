namespace XSharp.Bosses.X2;

internal static class X2BossResistance
{
    // X2 USA $06:F3A4, row 5 ($06:F430). Each overlapping $1D record
    // can deal one point during flash. A zero still ends the $08:D79A scan.
    internal static byte DuringFlash(int column) => column switch
    {
        4 => 8,
        7 => 0x80,
        0x1D => 1,
        _ => 0
    };
}
