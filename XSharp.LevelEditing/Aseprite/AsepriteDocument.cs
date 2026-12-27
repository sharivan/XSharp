using XSharp.Engine.Graphics;

namespace XSharp.LevelEditing;

/// <summary>One untrimmed canvas, in row-major straight-alpha RGBA order.</summary>
public sealed record AsepriteFrame(byte[] Rgba, int DurationMs, int? PivotX = null, int? PivotY = null);

/// <summary>Inclusive frame indices. Repeat zero denotes continuous playback.</summary>
public sealed record AsepriteTag(string Name, int From, int To, string Direction = "forward", int Repeat = 0);

/// <summary>Bounds are in canvas coordinates. Pivot and nine-patch center are relative to the bounds.</summary>
public sealed record AsepriteSliceKey(int Frame, int X, int Y, int Width, int Height, int? PivotX = null,
    int? PivotY = null, (int X, int Y, int Width, int Height)? Center = null);

public sealed record AsepriteSlice(string Name, IReadOnlyList<AsepriteSliceKey> Keys);

/// <summary>Shared source representation for native files and JSON sprite-sheet exports.</summary>
public sealed record AsepriteDocument(int Width, int Height, IReadOnlyList<AsepriteFrame> Frames,
    IReadOnlyList<AsepriteTag> Tags, IReadOnlyList<string>? Warnings = null, string? ImagePath = null,
    IReadOnlyList<AsepriteSlice>? Slices = null)
{
    // An explicit PNG replaces the pixels we decode. The JSON's original companion still
    // belongs to the source export and must survive an overwrite.
    internal string? OverriddenImagePath { get; init; }

    internal const int MaxDimension = 8192;
    internal const int MaxPixels = 16_777_216;

    /// <summary>Bound the total decoded image storage before allocating any full canvases.</summary>
    public static void ValidateSize(int width, int height, int frameCount)
    {
        if (width is < 1 or > MaxDimension || height is < 1 or > MaxDimension ||
            frameCount is < 1 or > 65_535 || (long) width * height * frameCount > MaxPixels)
            throw new InvalidDataException("Aseprite animations require 1–65535 frames, dimensions of 1–8192 pixels and at most 16,777,216 pixels across all frames.");
    }

    public static void ValidateTags(IReadOnlyList<AsepriteTag> tags, int frameCount) =>
        SpriteAnimationManifest.ValidateTags(RuntimeTags(tags), frameCount);

    internal static SpriteAnimationTag[] RuntimeTags(IReadOnlyList<AsepriteTag> tags)
    {
        if (tags is null || tags.Count > 65_535)
            throw new InvalidDataException("Invalid Aseprite tag list.");
        return tags.Select(t => t is null
            ? throw new InvalidDataException("Missing Aseprite tag.")
            : new SpriteAnimationTag(t.Name, t.From, t.To, t.Direction, t.Repeat)).ToArray();
    }

    /// <summary>
    /// Use one pivot track throughout the animation. Keys persist until the next key, including
    /// empty bounds which turn a slice off. Raw slices remain available for other authoring tools.
    /// </summary>
    public AsepriteDocument WithSlicePivots()
    {
        if (Slices is not { Count: > 0 })
            return this;

        static int Priority(AsepriteSlice slice) =>
            string.Equals(slice.Name, "pivot", StringComparison.OrdinalIgnoreCase) ? 0 :
            string.Equals(slice.Name, "origin", StringComparison.OrdinalIgnoreCase) ? 1 : 2;

        AsepriteSlice? selected = null;
        int candidates = 0;
        foreach (var slice in Slices)
        {
            if (slice?.Keys is null || slice.Keys.Any(k => k is null || k.Frame < 0 || k.Frame >= Frames.Count ||
                k.Width < 0 || k.Height < 0 || k.PivotX.HasValue != k.PivotY.HasValue))
                throw new InvalidDataException("Invalid Aseprite slice key.");
            if (!slice.Keys.Any(k => k.PivotX.HasValue && k.Width > 0 && k.Height > 0))
                continue;
            candidates++;
            if (selected is null || Priority(slice) < Priority(selected))
                selected = slice;
        }

        if (selected is null)
            return this;
        var keys = selected.Keys.OrderBy(k => k.Frame).ToArray();
        var frames = Frames.ToArray();
        for (int i = 0; i < keys.Length; i++)
        {
            var key = keys[i];
            int until = i + 1 < keys.Length ? keys[i + 1].Frame : frames.Length;
            if (key.Frame >= until)
                throw new InvalidDataException($"Invalid or duplicate key frame in Aseprite slice '{selected.Name}'.");
            if (key.Width == 0 || key.Height == 0 || key.PivotX is not int px || key.PivotY is not int py)
                continue;

            long x = (long) key.X + px, y = (long) key.Y + py;
            if (x is < int.MinValue or > int.MaxValue || y is < int.MinValue or > int.MaxValue)
                throw new InvalidDataException($"Pivot coordinates overflow in Aseprite slice '{selected.Name}'.");
            for (int f = key.Frame; f < until; f++)
                if (frames[f].PivotX != x || frames[f].PivotY != y)
                    frames[f] = frames[f] with { PivotX = (int) x, PivotY = (int) y };
        }

        var warnings = Warnings;
        if (candidates > 1)
        {
            string warning = $"Several slices define pivots. Using the '{selected.Name}' slice for this animation.";
            if (warnings?.Contains(warning) != true)
                warnings = [.. (warnings ?? []), warning];
        }
        return this with { Frames = frames, Warnings = warnings };
    }
}
