using System;
using System.IO;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Exporter.MegaEDX;

/// <summary>Source-bound placement for the four ordinary X2 capsules.
/// No gameplay, renderer or packed runtime entity properties are required.</summary>
internal sealed record X2CapsulePlacement(string Sequence, Vector Origin, Vector? CameraTarget, int? InitialCameraMinimumX)
{
    internal static X2CapsulePlacement Read(int stage, Func<int, int> readByte, Func<int, int> readWord)
    {
        if (stage is not (1 or 6 or 7 or 8)) throw new ArgumentOutOfRangeException(nameof(stage));
        int upgrade = readByte(0x86D721 + stage);
        if (upgrade is < 0 or > 3) throw new InvalidDataException("Unexpected X2 capsule reward index.");
        int mask = readByte(0x86D7DF + upgrade);
        int expected = stage switch { 1 => 4, 8 => 2, 6 => 1, _ => 8 };
        if (mask != expected) throw new InvalidDataException("Unexpected X2 capsule reward mask.");
        int cameraX = readWord(0x86D79F + stage * 4);
        return new(stage switch { 1 => "Body", 8 => "Arms", 6 => "Helmet", _ => "Legs" },
            new(readWord(0x86D6F1 + stage * 4), readWord(0x86D6F3 + stage * 4)),
            cameraX == 0 ? null : new Vector(cameraX, readWord(0x86D7A1 + stage * 4)), stage == 7 ? 0x1640 : null);
    }
}
