using System;
// X2 USA SHA-1 637079014421563283CDED6AEAA0604597B2E33C.
// Extracted animation/geometry metadata; no ROM is needed at runtime.
namespace XSharp.Gameplay.X2;

internal readonly record struct NativeAnimationEntry(byte Duration, byte Flags, byte Frame);
internal sealed record NativeAnimationScript(ushort Address, NativeAnimationEntry[] Entries, int Loop, int InitialEntry = 0);

internal static class BusterAnimationData
{
    internal static NativeAnimationScript Get(byte sheet, byte id)
    {
        return (sheet, id) switch
        {
            (8, 4) => new(0xA97A, [new(2, 0x00, 12), new(2, 0x80, 4)], 0),
            (14, 0) => new(0xB9EA, [new(2, 0x00, 0), new(2, 0x04, 1), new(2, 0x08, 2), new(2, 0x0C, 3), new(2, 0x8C, 3)], 4),
            (14, 1) => new(0xB9FB, [new(2, 0x00, 4), new(1, 0x00, 5), new(2, 0x00, 6), new(1, 0x80, 5)], 0),
            (14, 2) => new(0xBA09, [new(2, 0x00, 0), new(4, 0x00, 1), new(2, 0x00, 0), new(2, 0x80, 0)], 3),
            (14, 3) => new(0xBA17, [new(2, 0x00, 7), new(2, 0x00, 8), new(2, 0x00, 7), new(2, 0x00, 9), new(2, 0x00, 10), new(2, 0x00, 11), new(2, 0x80, 11)], 6),
            (158, 0) => new(0xD5AE, [new(2, 0x00, 0), new(2, 0x00, 1), new(2, 0x80, 1)], 2),
            (158, 1) => new(0xD5B9, [new(2, 0x01, 3), new(2, 0x01, 4), new(2, 0x81, 2)], 0),
            (158, 2) => new(0xD5C4, [new(2, 0x00, 5), new(2, 0x00, 6), new(2, 0x00, 5), new(2, 0x80, 5)], 3),
            (158, 3) => new(0xD5D2, [new(2, 0x00, 7), new(2, 0x00, 8), new(2, 0x00, 7), new(2, 0x00, 9), new(2, 0x00, 10), new(2, 0x00, 11), new(2, 0x80, 11)], 6),
            (23, 0) => new(0xC69B, [new(6, 0, 3), new(5, 0, 4), new(5, 0, 5), new(3, 0, 6), new(3, 0, 7), new(2, 0, 31), new(2, 128, 31)], 6),
            (23, 1) => new(0xC6B2, [new(5, 0, 0), new(2, 0, 1), new(2, 128, 2)], 2),
            (23, 6) => new(0xC728, [new(2, 0, 0), new(2, 128, 0)], 1),
            (96, 1) => new(0xD17F, [new(4, 0, 5), new(2, 0, 6), new(2, 0, 7), new(2, 0, 8), new(2, 0, 9), new(2, 0, 10), new(2, 128, 11)], 0),
            (84, _) => X2ArmBusterData.Get(id),
            _ => throw new ArgumentOutOfRangeException(nameof(id))
        };
    }

    internal static readonly sbyte[] GunOffsets = [16, -3, 25, -6, 25, -8, 25, -8, 25, -8, 25, -7, 25, -6, 25, -5, 25, -4, 27, -5, 27, -6, 27, -5, 27, -4, 27, -4, 27, -5, 27, -6, 27, -4, 27, -4, 27, -4, 29, -3, 29, -3, 29, -3, 36, 1, 30, -3, 18, -9, 15, -5, 19, -2, 15, -5, 18, -9, 14, -3, 14, -3, 16, -6, 16, -6, 16, -6, 16, -6, 24, -3, 24, -3, 24, -3, 24, -3, 24, -3, 24, -3, 24, -3, 24, -3, 24, -3, 24, -3, 24, -3, 24, -3, 24, -3, 24, -3, 24, -3, 24, -3, 24, -3, 24, -3, 24, -3, 24, -3, 24, -3, 24, -3, 24, -3, 24, -3, 24, -3, 24, -3, 24, -3, 24, -3, 24, -3];
    internal static readonly byte[] SemiHitboxes = [0, 5, 9, 9, 0, 0, 13, 13, 255, 0, 16, 9, 250, 0, 19, 9, 251, 0, 22, 12, 0, 0, 11, 11];
    internal static readonly byte[] ChargedHitboxes = [253, 0, 13, 9, 9, 0, 24, 18];
}
