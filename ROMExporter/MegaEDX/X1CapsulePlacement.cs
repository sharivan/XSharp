using System;
using System.IO;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Exporter.MegaEDX;

/// <summary>Source-bound placement for the four ordinary X1 capsules.
/// No gameplay, renderer or packed runtime entity properties are required.</summary>
internal sealed record X1CapsulePlacement(string Sequence, Vector Origin, Vector? CameraTarget)
{
    internal static X1CapsulePlacement Read(int stage, Func<int, int> readByte, Func<int, int> readWord)
    {
        if (stage is not (2 or 4 or 5 or 8)) throw new ArgumentOutOfRangeException(nameof(stage));
        int upgrade = readByte(0x86D362 + stage);
        if (upgrade is < 0 or > 3) throw new InvalidDataException("Unexpected X1 capsule reward index.");
        int mask = readByte(0x86D3D5 + upgrade);
        int expected = stage switch { 2 => 4, 4 => 2, 5 => 1, _ => 8 };
        if (mask != expected) throw new InvalidDataException("Unexpected X1 capsule reward mask.");
        int cameraX = readWord(0x86D3A1 + stage * 4);
        return new(stage switch { 2 => "Body", 4 => "Arms", 5 => "Helmet", _ => "Legs" },
            new(readWord(0x86D33E + stage * 4), readWord(0x86D340 + stage * 4)),
            cameraX == 0 ? null : new Vector(cameraX, readWord(0x86D3A3 + stage * 4)));
    }
}
