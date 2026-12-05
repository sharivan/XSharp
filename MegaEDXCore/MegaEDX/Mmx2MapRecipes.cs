using System;
using System.Security.Cryptography;

namespace XSharp.MegaEDX;

/// <summary>Host-independent reader for the stage-relative foreground recipes
/// executed by X2 USA routine $2A:A811. Coordinates are relative to the caller's anchor.</summary>
public static class Mmx2MapRecipes
{
    public static Mmx2SlidameMapWrite[] ReadForeground(ReadOnlySpan<byte> rom, int stage, int selector)
    {
        if (rom.Length % 0x8000 == 512) rom = rom[512..];
        if (!Convert.ToHexString(SHA1.HashData(rom)).Equals(Mmx2SlidameExitMaps.RomSha1, StringComparison.Ordinal))
            throw new ArgumentException("Map recipes require the documented X2 USA ROM revision.", nameof(rom));
        if (stage is < 0 or > 12 || selector is < 0 or > 127)
            throw new ArgumentOutOfRangeException(nameof(stage));
        return Mmx2SlidameExitMaps.DecodeGroup(rom, stage, selector, 0, 0);
    }
}
