using System;
using System.Buffers.Binary;
using System.IO;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Players;

// $01:A254 uses the same 32-way table for both emitters. The charged
// sequence is absolute. The arm sequence turns with each shot.
internal sealed class X3RayProgram
{
    internal const int Table = 0x3F8982;
    private readonly byte[] animations = new byte[0xB6];
    private readonly byte[] patterns = new byte[24];
    private readonly byte[] vectors = new byte[128];
    private readonly byte[] casts = new byte[79];

    internal X3RayProgram(Stream source)
    {
        source.ReadExactly(animations);
        source.ReadExactly(patterns);
        source.ReadExactly(vectors);
        source.ReadExactly(casts);
    }

    internal int Read(int address, bool single)
    {
        int offset = address - Table;
        return single ? animations[offset] : BinaryPrimitives.ReadUInt16LittleEndian(animations.AsSpan(offset));
    }

    internal Vector Speed(bool charged, bool right, int index)
    {
        int angle = patterns[charged ? 8 + index : index];
        if (!charged && !right) angle = (angle + 16) & 31;
        int Component(int offset) => BinaryPrimitives.ReadInt16LittleEndian(vectors.AsSpan(4 * angle + offset)) * 8;
        return new(FixedSingle.FromSubpixels(Component(0)), FixedSingle.FromSubpixels(-Component(2)));
    }

    // $04:A26B uses the ground or airborne throw. Bit 6 releases the
    // orb independently of the remaining player recovery animation.
    internal (byte Image, byte Flags) Cast(bool ground, int tick)
    {
        int offset = ground ? 0 : 44;
        while (tick >= casts[offset] && (casts[offset + 1] & 128) == 0)
        {
            tick -= casts[offset];
            offset += 3;
        }
        return (casts[offset + 2], casts[offset + 1]);
    }
}
