using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using XSharp.Assets;
using XSharp.Engine.Graphics;
using XSharp.Engine.IO;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine;

public abstract partial class BaseEngine
{
    private readonly Dictionary<string, (string Path, LevelPackage Level)> spriteAnimationSources = new(StringComparer.Ordinal);

    /// <summary>Precache a .xanim and its sibling PNG from the mounted asset assemblies.</summary>
    public SpriteSheet PrecacheSpriteAnimation(string name, string manifestPath) =>
        PrecacheSpriteAnimationAsset(name, manifestPath, level: null);

    /// <summary>Load an attached sheet in [Precache(PerLevel = true)] or a level loading callback.
    /// The sheet belongs to the current level and is released when it unloads.</summary>
    public SpriteSheet PrecacheLevelSpriteAnimation(string name, string manifestPath) =>
        PrecacheLevelSpriteAnimation(name, manifestPath, CurrentLevelPackage);

    // Checkpoint graphics can come from a merged package. Retain the same validated
    // view for device recreation, even when CurrentLevelPackage is the root archive.
    internal SpriteSheet PrecacheLevelSpriteAnimation(string name, string manifestPath, LevelPackage package) =>
        PrecacheSpriteAnimationAsset(name, manifestPath, package ?? throw new InvalidOperationException("No level package is loaded."));

    private SpriteSheet PrecacheSpriteAnimationAsset(string name, string manifestPath, LevelPackage level)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        RequireAssetPrecache(name);
        string path = AssemblyAssetPackage.Normalize(manifestPath);
        if (GetSpriteSheetByName(name) is { } existing)
        {
            if (spriteAnimationSources.TryGetValue(name, out var source) && source.Level == level &&
                string.Equals(source.Path, path, StringComparison.OrdinalIgnoreCase))
                return existing;
            throw new DuplicateSpriteSheetNameException(name);
        }

        SpriteSheet sheet;
        if (level != null)
        {
            if (!level.SpriteAnimations.TryGetValue(path, out var data))
                throw new FileNotFoundException("Missing level sprite animation.", path);
            using var png = level.OpenSpriteAnimationImage(path);
            sheet = PrecacheSpriteAnimation(name, data, png);
        }
        else
        {
            using var file = OpenAssetForPrecache(path);
            using var bytes = BufferSpriteAsset(file, SpriteAnimationManifest.MaxManifestBytes);
            var data = SpriteAnimationManifest.Parse(bytes.GetBuffer().AsSpan(0, (int) bytes.Length));
            using var png = OpenAssetForPrecache(data.ImagePath(path));
            sheet = PrecacheSpriteAnimation(name, data, png);
        }
        spriteAnimationSources[name] = (path, level);
        return sheet;
    }

    /// <summary>Build a conventional sprite sheet from already converted data. The caller owns the
    /// PNG stream. Use [Precache] to supply it again on device reset. No stream or image bytes are retained.</summary>
    public SpriteSheet PrecacheSpriteAnimation(string name, SpriteAnimationManifest manifest, Stream png)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentNullException.ThrowIfNull(manifest);
        ArgumentNullException.ThrowIfNull(png);
        RequireAssetPrecache(name);
        if (GetSpriteSheetByName(name) != null)
            throw new DuplicateSpriteSheetNameException(name);

        // Some renderers seek back to the start while decoding the source image.
        using var buffered = png.CanSeek && png.Position == 0 ? null : BufferSpriteAsset(png, SpriteAnimationManifest.MaxImageBytes);
        Stream image = buffered ?? png;
        if (image.Length is < 33 or > SpriteAnimationManifest.MaxImageBytes)
            throw new InvalidDataException("Invalid sprite animation PNG size.");
        Span<byte> header = stackalloc byte[33];
        image.ReadExactly(header);
        image.Position = 0;
        manifest.ValidatePngHeader(header);
        var sequences = manifest.BuildSequences();

        // The texture constructor on older backends may not forward the precache flag.
        // Use the empty sheet factory, then publish only after every crop and sequence succeeds.
        var sheet = CreateSpriteSheet(disposeTexture: true, precache: true);
        try
        {
            sheet.CurrentTexture = CreateImageTextureFromStream(image, systemMemory: true);
            if (sheet.CurrentTexture == null || sheet.CurrentTexture.Width != BinaryPrimitives.ReadInt32BigEndian(header[16..]) ||
                sheet.CurrentTexture.Height != BinaryPrimitives.ReadInt32BigEndian(header[20..]))
                throw new InvalidDataException($"The renderer changed the dimensions of '{manifest.Image}'.");

            bool releaseAtlas = true;
            foreach (var frame in manifest.Frames)
            {
                var box = new Box(frame.X + frame.PivotX, frame.Y + frame.PivotY,
                    frame.X, frame.Y, manifest.Width, manifest.Height);
                var crop = sheet.AddFrame(box, box - box.Origin);
                crop.SourceBox = box;
                releaseAtlas &= crop.Precached;
            }
            foreach (var sequence in sequences)
            {
                var frames = sheet.AddFrameSquence(sequence.Name, sequence.LoopFromFrame);
                foreach (int index in sequence.FrameIndices)
                    frames.Add(sheet.GetFrame(index));
            }
            if (releaseAtlas)
                sheet.ReleaseCurrentTexture();
            return AddSpriteSheet(name, sheet);
        }
        catch
        {
            sheet.Dispose();
            throw;
        }
    }

    private static MemoryStream BufferSpriteAsset(Stream source, int maximum)
    {
        var result = new MemoryStream();
        try
        {
            byte[] block = new byte[81920];
            int count;
            while ((count = source.Read(block)) > 0)
            {
                if (result.Length + count > maximum)
                    throw new InvalidDataException("Sprite animation asset is too large.");
                result.Write(block, 0, count);
            }
            result.Position = 0;
            return result;
        }
        catch
        {
            result.Dispose();
            throw;
        }
    }

    private void ResetLevelSpriteAnimations()
    {
        if (spriteAnimationSources.Count == 0)
            return;
        foreach (var (name, source) in spriteAnimationSources.ToArray())
        {
            if (source.Level == null)
                continue;
            spriteAnimationSources.Remove(name);
            if (spriteSheetsByName.Remove(name, out int index))
            {
                var sheet = spriteSheets[index];
                spriteSheets[index] = null;
                DisposeResource(sheet);
            }
        }
        // Never change the indices of surviving shared sheets.
        while (spriteSheets.Count != 0 && spriteSheets[^1] == null)
            spriteSheets.RemoveAt(spriteSheets.Count - 1);
    }

    private void RecreateSpriteAnimationAssets()
    {
        // [Precache] already replayed. Also rebuild assets registered directly in OnLoaded.
        foreach (var (name, source) in spriteAnimationSources.ToArray())
            if (GetSpriteSheetByName(name) == null)
                PrecacheSpriteAnimationAsset(name, source.Path, source.Level);
    }
}
