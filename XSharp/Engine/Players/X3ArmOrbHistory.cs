using System;
using System.Buffers.Binary;
using XSharp.Math.Fixed.Geometry;
using SerializableAttribute = XSharp.Serialization.SerializableAttribute;

namespace XSharp.Engine.Players;

internal enum X3ArmOrbWrite { None, Position, Terminator, Drain }

/// <summary>One $1D orbiter's circular position page. $01:C4D0 writes
/// before the two $01:8756 readers run in the small-effect pass.</summary>
[Serializable]
internal sealed class X3ArmOrbHistory
{
    private byte[] page = new byte[256];
    private long lastVisit = -1;
    internal byte Cursor { get; private set; }

    public X3ArmOrbHistory()
    {
        // $C53F fills both position words with $7F00. No sample at setup.
        for (int i = 0; i < page.Length; i += 8)
            page[i + 1] = page[i + 3] = 0x7F;
    }

    internal static X3ArmOrbWrite Classify(byte routine, byte state, bool submitted)
    {
        if (routine == 10)
            return state == 0 ? X3ArmOrbWrite.Terminator : X3ArmOrbWrite.Drain;
        return routine is 4 or 8 || submitted ? X3ArmOrbWrite.Position : X3ArmOrbWrite.None;
    }

    internal void Advance(long tick, X3ArmOrbWrite write, Vector origin, byte selector)
    {
        // Both readers can observe this visit. Advance their page only once.
        if (lastVisit == tick || write == X3ArmOrbWrite.None)
            return;
        lastVisit = tick;
        if (write == X3ArmOrbWrite.Terminator)
        {
            BinaryPrimitives.WriteUInt16LittleEndian(page.AsSpan(Cursor), 0xFFFF);
            return;
        }
        if (write == X3ArmOrbWrite.Position)
        {
            BinaryPrimitives.WriteInt16LittleEndian(page.AsSpan(Cursor), (short)origin.X.Floor());
            BinaryPrimitives.WriteInt16LittleEndian(page.AsSpan(Cursor + 2), (short)origin.Y.Floor());
            page[Cursor + 4] = selector;
        }
        // $C3AE keeps moving the cursor without overwriting the terminator.
        Cursor = unchecked((byte)(Cursor + 8));
    }

    internal bool TryRead(int subtype, out Vector point, out byte selector)
    {
        int offset = (Cursor - 16 - 8 * subtype) & 255;
        short x = BinaryPrimitives.ReadInt16LittleEndian(page.AsSpan(offset));
        short y = BinaryPrimitives.ReadInt16LittleEndian(page.AsSpan(offset + 2));
        point = new(x, y);
        selector = page[offset + 4];
        return x != -1;
    }
}
