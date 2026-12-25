using System;
using System.Buffers.Binary;
using System.IO;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Players;

internal sealed class X2BubbleProgram
{
    internal const int Table = 0x2FECE0;
    private readonly byte[] animation = new byte[242];
    private readonly byte[] ordinary = new byte[27];
    private readonly byte[] orbit = new byte[14];
    private readonly byte[] path = new byte[175];

    internal X2BubbleProgram(Stream stream)
    {
        stream.ReadExactly(animation);
        stream.ReadExactly(ordinary);
        stream.ReadExactly(orbit);
        stream.ReadExactly(path);
    }

    // $08:94D8 starts at four. Zero denotes an uninitialized timer, including
    // a save from before this field existed. Releasing Shot leaves it alone.
    internal static bool AdvanceRepeat(ref int remaining)
    {
        if (remaining == 0)
            remaining = 4;
        if (--remaining > 0)
            return false;
        remaining = 2; // $08:C452 synthesizes another press every two ticks.
        return true;
    }

    internal int Read(int address, bool single)
    {
        int i = address - Table;
        return single ? animation[i] : BinaryPrimitives.ReadUInt16LittleEndian(animation.AsSpan(i));
    }

    internal int Flight(int roll) => ordinary[roll & 15];
    internal int Burst(int flight) => ordinary[16 + flight];
    internal int Orbit(int slot, bool burst) => orbit[slot - 1 + (burst ? 7 : 0)];

    internal (int Duration, int Priority, Vector Speed) Motion(int index)
    {
        var row = path.AsSpan(index * 6);
        if (row[0] == 0) return default;
        int x = BinaryPrimitives.ReadInt16LittleEndian(row[2..]);
        int y = BinaryPrimitives.ReadInt16LittleEndian(row[4..]);
        return (row[0], row[1], new(FixedSingle.FromSubpixels(x), FixedSingle.FromSubpixels(-y)));
    }

    // $01:9024 uses the unsigned distance travelled in whole pixels.
    internal static FixedSingle LaunchSpeed(int dx, int roll, bool right)
    {
        int speed = 256 + (roll & 255) + System.Math.Abs(dx) * 128;
        return FixedSingle.FromSubpixels(right ? speed : -speed);
    }
}
