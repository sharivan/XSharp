using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;

namespace XSharp.MegaEDX;

/// <summary>Decodes the five Slidame exit programs and their ordered foreground map writes.</summary>
public static class Mmx2SlidameExitMaps
{
    public const string RomSha1 = "637079014421563283CDED6AEAA0604597B2E33C";
    private const int Programs = 0x06BB99;
    private const int StageRecipes = 0x04DE24;

    /// <summary>Uses the documented X2 USA payload, with or without a copier header.</summary>
    public static Mmx2SlidameExitProgram[] Read(ReadOnlySpan<byte> rom)
    {
        if (rom.Length % 0x8000 == 512)
            rom = rom[512..];
        if (!Convert.ToHexString(SHA1.HashData(rom)).Equals(RomSha1, StringComparison.Ordinal))
            throw new ArgumentException("Slidame exit maps require the documented X2 USA ROM revision.", nameof(rom));

        var programs = new Mmx2SlidameExitProgram[5];
        for (int variant = 0; variant < programs.Length; variant++)
        {
            int stage = variant == 0 ? 0 : 9;
            var groups = new List<Mmx2SlidameMapWrite[]>();
            int command = Programs + Word(rom, Programs + variant * 2);
            for (; Byte(rom, command) != 0xFF; command += 5)
                groups.Add(DecodeGroup(rom, stage, Byte(rom, command), Word(rom, command + 1), Word(rom, command + 3)));
            programs[variant] = new(stage, variant, groups.ToArray());
        }
        return programs;
    }

    internal static Mmx2SlidameMapWrite[] DecodeGroup(ReadOnlySpan<byte> rom, int stage, int selector, int x, int y)
    {
        int directory = StageRecipes + Word(rom, StageRecipes + stage * 2);
        int recipe = 0x040000 | Word(rom, directory + selector * 2);
        if (Byte(rom, recipe) != 1)
            throw new InvalidDataException("Expected a foreground map recipe.");

        var writes = new List<Mmx2SlidameMapWrite>();
        for (int strip = recipe + 1; (Byte(rom, strip) & 0x7F) != 0; strip += 7)
        {
            int control = Byte(rom, strip) & 0x7F;
            int px = unchecked((ushort) (x + Word(rom, strip + 1)));
            int py = unchecked((ushort) (y + Word(rom, strip + 3)));
            // The 65816 adds the relative address in 16 bits, within data bank 04.
            int maps = 0x040000 | unchecked((ushort) (recipe + Word(rom, strip + 5)));
            int dx = (control & 1) == 0 ? 16 : 0;
            for (int cell = 0; cell < (control >> 1); cell++, px += dx, py += 16 - dx)
                writes.Add(new(px, py, Word(rom, maps + cell * 2)));
        }
        return writes.ToArray();
    }

    private static int Offset(int address)
    {
        return ((address >> 16) & 0x7F) * 0x8000 + (address & 0x7FFF);
    }

    private static byte Byte(ReadOnlySpan<byte> rom, int address)
    {
        return rom[Offset(address)];
    }

    private static ushort Word(ReadOnlySpan<byte> rom, int address)
    {
        return BinaryPrimitives.ReadUInt16LittleEndian(rom[Offset(address)..]);
    }
}

public sealed record Mmx2SlidameExitProgram(int Stage, int Variant, Mmx2SlidameMapWrite[][] Groups);
public readonly record struct Mmx2SlidameMapWrite(int X, int Y, int Map);
