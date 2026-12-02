using System;
using System.IO;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Exporter.MegaEDX;

/// <summary>Translate original stage-bound capsule data into authored properties.
/// This ROM-only tool has no dependency on the engine or its player/equipment types.</summary>
internal sealed record X3CapsulePlacement(string Sequence, Vector Origin, Vector? CameraTarget)
{
    internal static X3CapsulePlacement Read(int stage, Func<int, int> readByte, Func<int, int> readWord)
    {
        if (stage is not (>= 1 and <= 8 or 10)) throw new ArgumentOutOfRangeException(nameof(stage));
        int upgrade = readByte(0x86CCFA + stage);
        if (upgrade is < 0 or > 8 || (stage == 10) != (upgrade == 8))
            throw new InvalidDataException("Unexpected X3 capsule reward index.");
        int mask = readByte(0x06BBFD + upgrade);
        bool enhanced = mask > 15;
        string part = (enhanced ? mask >> 4 : mask) switch
        {
            1 => "Helmet", 2 => "Arms", 4 => "Body", 8 => "Legs", 15 when stage == 10 => "Hyper",
            _ => throw new InvalidDataException("Unexpected ordinary X3 capsule reward mask.")
        };
        int cameraX = readWord(0x86CD9F + stage * 4);
        return new(part + (enhanced ? "Chip" : ""),
            new(readWord(0x86CCBE + stage * 4), readWord(0x86CCC0 + stage * 4)),
            cameraX == 0 ? null : new Vector(cameraX, readWord(0x86CDA1 + stage * 4)));
    }
}
