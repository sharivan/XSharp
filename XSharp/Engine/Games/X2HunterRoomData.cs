using System;
using System.Buffers.Binary;
using System.IO;
using System.Security.Cryptography;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Games;

/// <summary>Stage records shared by the Hunter doors and room owner.</summary>
public readonly record struct X2HunterRoomData(Vector Camera, byte ObjectBase)
{
    private static readonly Lazy<byte[]> Tables = new(ReadTables);

    private static byte[] ReadTables()
    {
        using var stream = typeof(X2HunterRoomData).Assembly.GetManifestResourceStream("Levels/X2/HunterRooms.bin");
        if (stream == null) return [];
        byte[] bytes = new byte[8 * 11 + 10 * 12];
        stream.ReadExactly(bytes);
        if (stream.ReadByte() >= 0 || Convert.ToHexString(SHA256.HashData(bytes)) !=
            "A23A1A4B6FF3338472AD8D62589852F56BBE36AA4164EB647A3579FC3217CA2D")
            throw new InvalidDataException("Invalid X2 Hunter room tables.");
        return bytes;
    }

    private static ushort Word(int offset) => BinaryPrimitives.ReadUInt16LittleEndian(Tables.Value.AsSpan(offset));

    public static bool TryRead(int stage, out X2HunterRoomData room)
    {
        room = default;
        if (stage is < 1 or > 8 || Tables.Value.Length == 0) return false;
        int index = 11 * (stage - 1);
        room = new(new Vector(Word(index), Word(index + 2)), Tables.Value[index + 4]);
        return true;
    }

    // $01:E19D writes both columns from the same three row words.
    internal static bool TryPanels(int stage, byte parameter, out ushort[] opened, out ushort[] closed)
    {
        opened = closed = null;
        int selector = parameter & 127;
        if (selector >= 10 || !TryRead(stage, out _)) return false;
        opened = new ushort[6];
        closed = new ushort[6];
        for (int i = 0; i < 6; i++)
        {
            opened[i] = Word(8 * 11 + selector * 12 + i * 2);
            closed[i] = Word(11 * (stage - 1) + 5 + (i % 3) * 2);
        }
        return true;
    }
}
