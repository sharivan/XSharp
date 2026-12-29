namespace XSharp.Engine;

// Type 0/$0D selects both a checkpoint and a room. Four routes use
// checkpoint 6, so the camera alone cannot identify the living boss.
internal readonly record struct DopplerRoute(byte Pad, byte Checkpoint, byte Room, byte Actor)
{
    internal byte Mask => (byte)(1 << (Pad - 1));

    internal static DopplerRoute? ForActor(ushort id)
    {
        for (int pad = 1; pad <= 8; pad++)
            if (Select(pad) is { } route && route.Actor == id)
                return route;
        return null;
    }

    internal static DopplerRoute? Select(int pad) => pad switch
    {
        1 => new(1, 3, 4, 0x53),
        2 => new(2, 4, 5, 0x52),
        3 => new(3, 6, 7, 0x57),
        4 => new(4, 6, 11, 0x56),
        5 => new(5, 5, 8, 0x58),
        6 => new(6, 6, 6, 0x59),
        7 => new(7, 8, 10, 0x55),
        8 => new(8, 6, 9, 0x54),
        _ => null
    };
}
