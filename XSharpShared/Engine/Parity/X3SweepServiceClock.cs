using System;
using System.Buffers.Binary;

namespace XSharp.Engine.Parity;

/// <summary>Ordinary X3 services called directly from the object
/// sweep. The caller owns each JSR or JSL and the terrain service.</summary>
internal static class X3SweepServiceClock
{
    // $00:DA3B can enter the ride armor controller. Do not assign
    // the short empty-slot cost to an occupied record.
    public static int EmptyVehicle(byte state) => state == 0 ? 96 :
        throw new NotSupportedException("The mounted vehicle has additional work.");

    /// <summary>$04:B58A. Supply the resolved Y from $04:C0F7, or the
    /// original Y when +64 suppresses both the contact and correction.</summary>
    public static ushort FinishPlayer(byte blocked, ushort y, ushort limit, out int work)
    {
        if (blocked != 0)
        {
            work = 244;
            return y;
        }
        bool lift = unchecked((short)(y + 16 - limit)) < 0;
        work = lift ? 500 : 468;
        return lift ? unchecked((ushort)(y + 16)) : y;
    }

    private static ushort Word(ReadOnlySpan<byte> ram, int at) =>
        BinaryPrimitives.ReadUInt16LittleEndian(ram[at..]);
    private static void Put(Span<byte> ram, int at, int value) =>
        BinaryPrimitives.WriteUInt16LittleEndian(ram[at..], unchecked((ushort)value));

    /// <summary>$00:DD27 runs between the two camera calls. When an
    /// owner is pending, place its reference point in background space
    /// and consume the pointer. Both scroll calculations wrap to words.</summary>
    public static int ApplyScrollAnchor(Span<byte> ram)
    {
        if (ram.Length != 8192) throw new ArgumentException("Expected low WRAM.", nameof(ram));
        ushort owner = Word(ram, 0x1F42);
        if (owner == 0) return 148;
        if (owner + 0x15 >= ram.Length)
            throw new NotSupportedException("Scroll anchor outside low WRAM.");

        int x = Word(ram, 0x1E5D) + Word(ram, owner + 0x12) - Word(ram, owner + 5);
        int y = Word(ram, 0x1E60) + Word(ram, owner + 0x14) - Word(ram, owner + 8);
        Put(ram, 0x1F42, 0);
        Put(ram, 0x1E9D, x);
        Put(ram, 0x1EA0, y);
        return 568;
    }
}
