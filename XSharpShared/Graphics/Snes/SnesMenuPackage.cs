using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Security.Cryptography;
using System.Text.Json;

namespace XSharp.Graphics.Snes;

public sealed record SnesMenuScene
{
    public int ScrollY
    {
        get; init;
    }
    public int ObjectBase
    {
        get; init;
    }
    public int ObjectNameOffset
    {
        get; init;
    }
    public bool SubtractBackground
    {
        get; init;
    }
    public bool SubtractForeground
    {
        get; init;
    }
    public bool SubtractOutsideWindow
    {
        get; init;
    }
    public int FixedRed
    {
        get; init;
    }
    public int FixedGreen
    {
        get; init;
    }
    public int FixedBlue
    {
        get; init;
    }
}

public sealed record SnesMenuManifest
{
    public int Schema { get; init; } = 1;
    public string Kind { get; init; } = "xsharp.snes-menu";
    public string Game
    {
        get; init;
    }
    public string RomSha1
    {
        get; init;
    }
    public SnesMenuScene Scene
    {
        get; init;
    }
    public Dictionary<string, string> Files { get; init; } = new(StringComparer.Ordinal);
    /// <summary>Bounded original tables, extracted with their actual data bank.</summary>
    public Dictionary<string, byte[]> Tables { get; init; } = new(StringComparer.Ordinal);
    /// <summary>Native restore workloads measured offline; no ROM access or decoding during play.</summary>
    public SnesMenuRestoreTiming[] RestoreTimings { get; init; } = [];
}

public sealed record SnesMenuRestoreTiming(int Stage, int ObjectTile, int BackgroundTile, int RestoredAt,
    int ExitLoadInputAt = 0, int ExitReadyAt = 0);

/// <summary>Pre-extracted menu graphics. Loading requires no ROM or engine devices.
/// A host loads this package during precache, then paints into its own CPU pixel buffer.</summary>
public sealed class SnesMenuPackage
{
    public const int Width = 256, Height = 224;
    private readonly Dictionary<string, byte[]> files;
    private readonly uint[] palette;
    private readonly Dictionary<int, uint[]> previewPalettes = new();
    private readonly byte[] defaultMask;
    public SnesMenuManifest Manifest
    {
        get;
    }
    public ReadOnlyMemory<byte> Vram => files["vram.bin"];
    public ReadOnlyMemory<byte> Objects => files["oam.bin"];
    public ReadOnlyMemory<byte> Window => files["window.bin"];

    private SnesMenuPackage(SnesMenuManifest manifest, Dictionary<string, byte[]> files)
    {
        Manifest = manifest;
        this.files = files;
        palette = SnesTileRenderer.Palette(files["cgram.bin"]);
        for (int index = 0; index <= 10; index++)
            if (files.TryGetValue($"preview-{index}.cgram", out var preview))
                previewPalettes[index] = SnesTileRenderer.Palette(preview);
        defaultMask = new byte[Width * Height];
        BuildColorMask(Window.Span, defaultMask);
    }

    public static SnesMenuPackage Load(Stream stream)
    {
        using var archive = new ZipArchive(stream, ZipArchiveMode.Read, true);
        if (archive.Entries.Select(e => e.FullName).Distinct(StringComparer.Ordinal).Count() != archive.Entries.Count)
            throw new InvalidDataException("Duplicate menu package entry.");
        byte[] Read(string name, int limit)
        {
            var entry = archive.GetEntry(name) ?? throw new InvalidDataException($"Missing menu entry '{name}'.");
            if (entry.Length > limit)
                throw new InvalidDataException("Oversized menu package entry.");
            using var encoded = entry.Open();
            byte[] result = new byte[checked((int) entry.Length)];
            encoded.ReadExactly(result);
            if (encoded.ReadByte() != -1)
                throw new InvalidDataException("Unexpected menu entry extent.");
            return result;
        }
        var manifest = JsonSerializer.Deserialize<SnesMenuManifest>(Read("manifest.json", 1024 * 1024))
            ?? throw new InvalidDataException("Missing menu metadata.");
        if (manifest.Schema != 1 || manifest.Kind != "xsharp.snes-menu" || manifest.Game is not ("X1" or "X2" or "X3") ||
            manifest.RomSha1?.Length != 40 || manifest.Scene == null || manifest.Files == null || manifest.Tables == null ||
            manifest.RestoreTimings == null || manifest.RestoreTimings.Length > 4096)
            throw new InvalidDataException("Unsupported menu metadata.");
        var contexts = new HashSet<(int, int, int)>();
        foreach (var timing in manifest.RestoreTimings)
            if (timing == null || timing.Stage is < 0 or > 255 || timing.ObjectTile is < 0 or > 255 ||
                timing.BackgroundTile is < 0 or > 255 || timing.RestoredAt is < 10 or > 254 ||
                (timing.ExitLoadInputAt == 0) != (timing.ExitReadyAt == 0) ||
                timing.ExitLoadInputAt != 0 && (timing.Stage is < 1 or > 8 || timing.ExitLoadInputAt is < 62 or > 1024 ||
                    timing.ExitReadyAt <= timing.ExitLoadInputAt || timing.ExitReadyAt > 1024) ||
                !contexts.Add((timing.Stage, timing.ObjectTile, timing.BackgroundTile)))
                throw new InvalidDataException("Invalid or duplicate menu restore workload.");
        var scene = manifest.Scene;
        if ((uint) scene.ScrollY > 511 || scene.ObjectBase is < 0 or > 65535 ||
            scene.ObjectNameOffset is < 0 or > 65535 || (uint) scene.FixedRed > 31 ||
            (uint) scene.FixedGreen > 31 || (uint) scene.FixedBlue > 31)
            throw new InvalidDataException("Invalid menu scene geometry.");
        var files = new Dictionary<string, byte[]>(StringComparer.Ordinal);
        foreach (var (name, hash) in manifest.Files)
        {
            int length = name switch
            {
                "vram.bin" => 65536,
                "cgram.bin" => 512,
                "window.bin" => Height * 2,
                "oam.bin" => 544,
                _ when name.StartsWith("armor-", StringComparison.Ordinal) && name.EndsWith(".oam", StringComparison.Ordinal) => 544,
                _ when name.StartsWith("zero-parts-", StringComparison.Ordinal) && name.EndsWith(".oam", StringComparison.Ordinal) => 544,
                _ when name.StartsWith("preview-", StringComparison.Ordinal) && name.EndsWith(".cgram", StringComparison.Ordinal) => 512,
                _ => throw new InvalidDataException("Unexpected menu graphics entry.")
            };
            byte[] data = Read(name, length);
            if (data.Length != length || Convert.ToHexString(SHA256.HashData(data)) != hash)
                throw new InvalidDataException($"Menu checksum or extent mismatch: {name}.");
            files.Add(name, data);
        }
        foreach (string required in new[] { "vram.bin", "cgram.bin", "oam.bin", "window.bin" })
            if (!files.ContainsKey(required))
                throw new InvalidDataException($"Missing required menu graphics: {required}.");
        return new(manifest, files);
    }

    public ReadOnlyMemory<byte> ArmorObjects(int mask)
    {
        return files.TryGetValue($"armor-{mask}.oam", out var result)
        ? result : throw new InvalidDataException($"Missing menu armor projection {mask}.");
    }

    public ReadOnlyMemory<byte> ZeroPartObjects(int mask)
    {
        return files.TryGetValue($"zero-parts-{mask}.oam", out var result)
            ? result : throw new InvalidDataException($"Missing menu Zero-part projection {mask}.");
    }

    public ReadOnlyMemory<uint> PreviewPalette(int weapon)
    {
        return previewPalettes.TryGetValue(weapon, out var result)
            ? result : throw new InvalidDataException($"Missing menu weapon-preview palette {weapon}.");
    }

    public void BuildColorMask(ReadOnlySpan<byte> bounds, Span<byte> result)
    {
        if (bounds.Length != Height * 2 || result.Length != Width * Height)
            throw new ArgumentException("Invalid menu window extent.");
        for (int y = 0; y < Height; y++)
            for (int x = 0; x < Width; x++)
            {
                bool inside = x >= bounds[y * 2] && x <= bounds[y * 2 + 1];
                result[y * Width + x] = (Manifest.Scene.SubtractOutsideWindow ? !inside : inside) ? (byte) 1 : (byte) 0;
            }
    }

    /// <summary>Paint the caller's patched tilemaps/OAM. Empty overrides use the original extracted base.</summary>
    public void Render(Span<uint> pixels, ReadOnlySpan<byte> vram = default, ReadOnlySpan<byte> objects = default,
        ReadOnlySpan<byte> colorMask = default, ReadOnlySpan<uint> paletteOverride = default)
    {
        if (vram.IsEmpty)
            vram = Vram.Span;
        if (objects.IsEmpty)
            objects = Objects.Span;
        if (colorMask.IsEmpty)
            colorMask = defaultMask;
        ReadOnlySpan<uint> colors = paletteOverride.IsEmpty ? palette : paletteOverride;
        var scene = Manifest.Scene;
        pixels.Fill(colors[0]);
        SnesTileRenderer.Background(pixels, Width, Height, vram, colors, new(0xB000, 0x2000, ScrollY: scene.ScrollY),
            colorMask: scene.SubtractBackground ? colorMask : default,
            subtractRed: scene.FixedRed, subtractGreen: scene.FixedGreen, subtractBlue: scene.FixedBlue);
        SnesTileRenderer.Objects(pixels, Width, Height, vram, colors, objects, scene.ObjectBase, scene.ObjectNameOffset);
        SnesTileRenderer.Background(pixels, Width, Height, vram, colors, new(0xA000, 0x2000, ScrollY: scene.ScrollY),
            colorMask: scene.SubtractForeground ? colorMask : default,
            subtractRed: scene.FixedRed, subtractGreen: scene.FixedGreen, subtractBlue: scene.FixedBlue);
    }
}
