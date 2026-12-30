using System;
using System.Buffers.Binary;
using XSharp.Enemies.Common.Native;

namespace XSharp.Engine.Entities.Enemies.Bosses.Bosspider;

// X1 $AF:E52D. Twelve relative pointers, then duration, flags and image
// triples. The last cell branches by the signed word that follows it.
internal static class BosspiderAnimation
{
    private const int Table = 0xAFE52D;

    internal static ReadOnlySpan<byte> Commands =>
    [
        0x18, 0, 0x26, 0, 0x34, 0, 0x39, 0, 0x4D, 0, 0x55, 0,
        0x5D, 0, 0x62, 0, 0x73, 0, 0x84, 0, 0x8C, 0, 0x94, 0,
        4, 0, 0, 4, 0, 1, 4, 0, 2, 4, 0x80, 3, 0xF4, 0xFF,
        10, 0, 17, 10, 0, 18, 10, 0, 19, 10, 0x80, 20, 0xF4, 0xFF,
        16, 0x80, 4, 0xFD, 0xFF,
        16, 0, 5, 2, 0, 6, 2, 0, 7, 10, 0, 8, 2, 0, 7, 2, 0x80, 6, 0xEE, 0xFF,
        4, 0, 5, 4, 0x80, 6, 0xFA, 0xFF,
        4, 0, 9, 4, 0x80, 10, 0xFA, 0xFF,
        6, 0x80, 11, 0xFD, 0xFF,
        1, 0, 12, 1, 0, 13, 1, 0, 14, 1, 0, 15, 1, 0x80, 16, 0xFD, 0xFF,
        1, 0, 16, 1, 0, 15, 1, 0, 14, 1, 0, 13, 1, 0x80, 12, 0xFD, 0xFF,
        8, 0, 21, 8, 0x80, 21, 0xFD, 0xFF,
        2, 0, 5, 2, 0x80, 6, 0xFA, 0xFF,
        2, 0, 9, 2, 0x80, 10, 0xFA, 0xFF,
    ];

    private static int Read(int address, bool single)
    {
        var data = Commands[(address - Table)..];
        return single ? data[0] : BinaryPrimitives.ReadUInt16LittleEndian(data);
    }

    internal static void Select(this NativeSpriteAnimation cursor, int script) => cursor.Set(Table, script, Read);
    internal static void Tick(this NativeSpriteAnimation cursor) => cursor.Advance(Table & 0xFF0000, Read);
}
