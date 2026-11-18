using System;
using System.IO;
using System.Security.Cryptography;

namespace XSharp.MegaEDX;

/// <summary>Reads the paired foreground map recipes used by the Sea Canthller encounter.</summary>
public static class Mmx2SeaCanthllerGateMaps
{
    public const int Stage = 3;

    /// <summary>Decodes the six stage 03 selectors from a supported USA ROM, optionally headered.</summary>
    public static Mmx2SeaCanthllerGateMap[] Read(ReadOnlySpan<byte> rom)
    {
        if (rom.Length % 0x8000 == 512)
            rom = rom[512..];
        if (!Convert.ToHexString(SHA1.HashData(rom)).Equals(Mmx2SlidameExitMaps.RomSha1, StringComparison.Ordinal))
            throw new ArgumentException("Sea Canthller maps require the documented X2 USA ROM revision.", nameof(rom));

        var gates = new Mmx2SeaCanthllerGateMap[6];
        for (int selector = 0; selector < gates.Length; selector++)
        {
            var writes = Mmx2SlidameExitMaps.DecodeGroup(rom, Stage, selector, 0, 0);
            if (writes.Length != 1)
                throw new InvalidDataException("Expected one map in each Sea Canthller gate recipe.");
            var write = writes[0];
            gates[selector] = new(selector, write.X, write.Y, write.Map);
        }
        return gates;
    }
}

public readonly record struct Mmx2SeaCanthllerGateMap(int Selector, int X, int Y, int Map);
