namespace XSharp.Engine.Players;

/// <summary>X3 USA sprite 33/34, selector 20: $3F:D248..D25F. The vertical
/// controller indexes $06:B346 by the pre-animation +0F low nibble.</summary>
internal static class X3ArmorDashData
{
    // $04:948C reads only the first entry before switching to the air
    // action. Both upward sheets resolve selector $36 to $3F:D162.
    internal static readonly X3BusterAnimationScript StoredShotEntry = new(0xD162, [new(3, 3, 5)], 0);

    internal static readonly byte[] Durations = [3, 3, 3, 8, 2, 2, 2];
    internal static readonly byte[] Images = [22, 23, 24, 25, 26, 27, 28];
    internal static readonly byte[] Flags = [0, 1, 2, 3, 0x44, 5, 0x86];
    internal static readonly ushort[] UpwardSpeeds = [120, 120, 120, 120, 120, 120, 1280];
}
