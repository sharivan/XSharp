using System.Buffers.Binary;

namespace XSharp.Gameplay.X2;

/// <summary>Common operations on one X2 $1518 item record.</summary>
internal static class X2ItemSlotWork
{
    // $00:CFF1 saves the integer origin. The motion owns both low bytes.
    internal static (ushort X, ushort Y) Begin(Span<byte> item)
    {
        ushort x = Word(item, 5), y = Word(item, 8);
        Put(item, 0x22, x);
        Put(item, 0x24, y);
        item[14] &= 0x7F;
        return (x, y);
    }

    // $00:DB5C leaves the rest of the slot available for reuse.
    internal static void Release(Span<byte> item)
    {
        item[..4].Clear();
        item.Slice(14, 2).Clear();
    }

    internal static bool Submit(Span<byte> item, ushort cameraX, ushort cameraY, ref int clocks)
    {
        // $D859 tests the narrow viewport before reading the priority.
        bool outsideX = unchecked((ushort)(Word(item, 5) - cameraX + 32)) >= 320;
        bool outsideY = unchecked((ushort)(Word(item, 8) - cameraY + 16)) >= 256;
        bool visible = !outsideX && !outsideY;
        clocks += 62 + (outsideX ? 294 : outsideY ? 458 : 842);
        item[14] = visible ? (byte)0x81 : (byte)0;
        return visible;
    }

    internal static void Fall(Span<byte> item, ref int clocks)
    {
        int vy = unchecked((short)Word(item, 28)) - 55;
        if (Word(item, 26) != 0 || Word(item, 30) != 55 || vy is < -1280 or > -55)
            throw new NotSupportedException("Expected ordinary X2 item descent before the speed cap.");
        clocks += 62 + 1192; // $D919 applies gravity before integration.
        Put(item, 28, vy);
        int raw = item[7] - vy;
        item[7] = (byte)raw;
        Put(item, 8, Word(item, 8) + (raw >> 8));
    }

    internal static void Animate(Span<byte> item, X2PlayerAnimationState state)
    {
        item[19] = state.Remaining;
        item[15] = state.Flags;
        item[23] = state.FrameFlags;
        Put(item, 20, state.ScriptAddress);
    }

    internal static ushort Word(ReadOnlySpan<byte> item, int offset) =>
        BinaryPrimitives.ReadUInt16LittleEndian(item[offset..]);

    internal static void Put(Span<byte> item, int offset, int value) =>
        BinaryPrimitives.WriteUInt16LittleEndian(item[offset..], unchecked((ushort)value));
}
