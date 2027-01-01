namespace XSharp.Gameplay.X2;

/// <summary>Timing cells selected by $2F:A000 during the normal X2
/// entrance. Addresses are retained for the indexed-read costs.</summary>
internal static class X2EntryActorAnimation
{
    private static readonly (byte Sheet, byte Id, NativeAnimationScript Script)[] Scripts =
    [
        (8, 5, new(0xA982, [new(1, 0, 5), new(2, 0, 6), new(3, 0, 5), new(3, 0, 7),
            new(3, 0, 8), new(3, 0, 9), new(3, 0, 10), new(2, 0, 11), new(2, 0, 13), new(2, 128, 13)], 9)),
        (0x0D, 1, new(0xAD92, [new(16, 0, 1), new(16, 2, 1), new(16, 4, 1), new(16, 4, 2),
            new(16, 2, 2), new(15, 0, 2), new(1, 128, 2)], 0)),
        (0x0D, 2, new(0xADA9, [new(6, 0, 1), new(6, 0, 3), new(6, 0, 1), new(63, 0, 3), new(1, 128, 3)], 4)),
        (0x0D, 3, new(0xADBA, [new(8, 0, 3), new(9, 0, 4), new(41, 0, 0), new(1, 128, 0)], 3)),
        (0x0D, 4, new(0xADC8, [new(8, 0, 0), new(4, 0, 4), new(3, 0, 0), new(6, 128, 5)], 3)),
        (0x0D, 5, new(0xADD6, [new(8, 0, 4), new(7, 0, 0), new(1, 128, 0)], 2)),
        (0x0D, 6, new(0xADE1, [new(8, 128, 6)], 0)),
        (0x0D, 12, new(0xAE2C, [new(8, 128, 18)], 0)),
        (0x0D, 13, new(0xAE31, [new(8, 128, 19)], 0)),
        (0x0D, 14, new(0xAE36, [new(8, 128, 20)], 0)),
        (0x0D, 16, new(0xAE40, [new(8, 128, 22)], 0)),
        (0x0D, 17, new(0xAE45, [new(8, 128, 23)], 0)),
        (0x0D, 0x12, new(0xAE4A, [new(2, 0, 24), new(2, 0, 25), new(2, 0, 26), new(2, 128, 27)], 0)),
        (0x11, 0, new(0xBB29, [new(4, 0, 0), new(4, 128, 1)], 0)),
        (0x38, 0, new(0xE433, [new(11, 0, 0), new(11, 0, 1), new(11, 0, 2), new(11, 128, 3)], 0)),
        (0x7D, 0, new(0xF2DC, [new(127, 128, 0)], 0)),
        (0x7D, 2, new(0xF2FE, [new(4, 0, 0), new(12, 0, 1), new(118, 128, 1)], 0)),
        (0x7D, 3, new(0xF309, [new(127, 128, 4)], 0)),
        (0x7D, 4, new(0xF30E, [new(1, 0, 12), new(1, 0, 13), new(1, 0, 12), new(1, 0, 13),
            new(1, 0, 12), new(1, 0, 13), new(127, 128, 2)], 0)),
        (0x7D, 5, new(0xF325, [new(127, 128, 2)], 0)),
        (0x7D, 6, new(0xF32A, [new(3, 0, 16), new(3, 0, 20), new(3, 0, 19), new(2, 0, 17), new(3, 128, 18)], 0)),
        (0x7D, 8, new(0xF346, [new(127, 128, 14)], 0)),
        (0x7D, 9, new(0xF34B, [new(127, 128, 21)], 0)),
        (0xB5, 0, new(0xD6EC, [new(2, 0, 0), new(2, 128, 1)], 0))
    ];

    internal static int Start(byte sheet, byte id)
    {
        foreach (var script in Scripts)
            if (script.Sheet == sheet && script.Id == id)
                return script.Script.Address - 0x8000;
        throw new NotSupportedException("Unknown X2 entrance animation.");
    }

    internal static X2PlayerAnimationState Read(int offset, out int loop)
    {
        foreach (var (_, _, script) in Scripts)
        {
            int index = offset + 0x8000 - script.Address;
            if (index < 0 || index >= 3 * script.Entries.Length || index % 3 != 0) continue;
            var cell = script.Entries[index / 3];
            loop = script.Address - 0x8000 + 3 * script.Loop;
            return new(cell.Duration, cell.Flags, (byte)(cell.Frame | 128), (ushort)(0x8000 + offset));
        }
        throw new NotSupportedException("Missing X2 entrance animation cell.");
    }
}
