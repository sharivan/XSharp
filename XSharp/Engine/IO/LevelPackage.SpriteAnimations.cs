using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.IO.Compression;
using XSharp.Engine.Graphics;

namespace XSharp.Engine.IO;

public sealed partial class LevelPackage
{
    private sealed record AnimationArchive(IReadOnlyDictionary<string, SpriteAnimationManifest> Manifests,
        Dictionary<string, byte[]> Images)
    {
        public static readonly AnimationArchive Empty = new(ReadOnlyDictionary<string, SpriteAnimationManifest>.Empty, []);
    }

    private AnimationArchive AnimationAssets { get; init; } = AnimationArchive.Empty;

    /// <summary>Authored .xanim files keyed by package path. No rendering device is required.</summary>
    public IReadOnlyDictionary<string, SpriteAnimationManifest> SpriteAnimations => AnimationAssets.Manifests;

    /// <summary>Validate a map's reference without opening the image or allocating rendering resources.</summary>
    public SpriteAnimationManifest GetSpriteAnimation(string manifestPath)
    {
        if (!SpriteAnimationManifest.IsEntryName(manifestPath))
            throw new InvalidDataException($"Invalid animation asset '{manifestPath}'. Expected animations/name.xanim.");
        return SpriteAnimations.TryGetValue(manifestPath, out var manifest)
            ? manifest : throw new InvalidDataException($"Missing level animation asset '{manifestPath}'.");
    }

    public Stream OpenSpriteAnimationImage(string manifestPath)
    {
        if (!SpriteAnimations.TryGetValue(manifestPath, out var manifest))
            throw new FileNotFoundException("Missing level sprite animation.", manifestPath);
        return new MemoryStream(AnimationAssets.Images[manifest.ImagePath(manifestPath)], writable: false);
    }

    private static AnimationArchive ReadSpriteAnimations(ZipArchive archive, LevelPackage basis)
    {
        // Keep the native animations/*.json programs separate from authored sheets.
        var sources = new Dictionary<string, ZipArchiveEntry>(StringComparer.OrdinalIgnoreCase);
        foreach (var entry in archive.Entries)
        {
            string path = entry.FullName;
            if (!path.StartsWith("animations/", StringComparison.OrdinalIgnoreCase))
                continue;
            bool isManifest = path.EndsWith(".xanim", StringComparison.OrdinalIgnoreCase);
            if (!isManifest && !path.EndsWith(".png", StringComparison.OrdinalIgnoreCase))
                continue;
            string[] parts = path.Split('/');
            foreach (string part in parts)
                if (part is "" or "." or ".." || part.Contains('\\') || part.Contains(':') || part.Contains('\0'))
                    throw new InvalidDataException($"Invalid sprite animation asset path '{path}'.");
            bool valid = isManifest ? SpriteAnimationManifest.IsEntryName(path) : SpriteAnimationManifest.IsFileName(parts[^1], ".png");
            if (!valid || !sources.TryAdd(path, entry))
                throw new InvalidDataException($"Invalid or duplicate sprite animation asset '{path}'.");
        }

        if (sources.Count == 0)
            return basis?.AnimationAssets ?? AnimationArchive.Empty;

        var manifests = new Dictionary<string, SpriteAnimationManifest>(StringComparer.OrdinalIgnoreCase);
        var images = new Dictionary<string, byte[]>(StringComparer.OrdinalIgnoreCase);
        if (basis != null)
        {
            foreach (var pair in basis.SpriteAnimations) manifests.Add(pair.Key, pair.Value);
            foreach (var pair in basis.AnimationAssets.Images) images.Add(pair.Key, pair.Value);
        }
        foreach (var (path, entry) in sources)
        {
            if (path.EndsWith(".xanim", StringComparison.OrdinalIgnoreCase))
                manifests[path] = SpriteAnimationManifest.Parse(ReadAnimationEntry(entry, SpriteAnimationManifest.MaxManifestBytes));
        }
        foreach (var (path, manifest) in manifests)
        {
            string png = manifest.ImagePath(path);
            if (sources.Remove(png, out var image))
                images[png] = ReadAnimationEntry(image, SpriteAnimationManifest.MaxImageBytes);
            if (!images.TryGetValue(png, out byte[] data))
                throw new InvalidDataException($"Missing sprite animation image '{png}' for '{path}'.");
            manifest.ValidatePngHeader(data);
        }
        return new AnimationArchive(new ReadOnlyDictionary<string, SpriteAnimationManifest>(manifests), images);
    }

    private static byte[] ReadAnimationEntry(ZipArchiveEntry entry, int limit)
    {
        if (entry.Length > limit)
            throw new InvalidDataException($"Sprite animation asset '{entry.FullName}' is too large.");
        using var source = entry.Open();
        byte[] data = new byte[(int) entry.Length];
        try
        {
            source.ReadExactly(data);
        }
        catch (EndOfStreamException error)
        {
            throw new InvalidDataException($"Incomplete sprite animation asset '{entry.FullName}'.", error);
        }
        if (source.ReadByte() != -1)
            throw new InvalidDataException($"Invalid size for sprite animation asset '{entry.FullName}'.");
        return data;
    }
}
