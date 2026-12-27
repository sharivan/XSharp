using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace XSharp.Engine.Graphics;

/// <summary>Atlas coordinates in pixels, with a pivot relative to the untrimmed frame.</summary>
public sealed record SpriteAnimationFrame(int X, int Y, int DurationMs, int PivotX, int PivotY);

/// <summary>Inclusive frame range. Zero repeats loops forever. A positive repeat counts
/// directional passes, so a ping-pong tag with two passes returns to its starting pose.</summary>
public sealed record SpriteAnimationTag(string Name, int From, int To, string Direction = "forward", int Repeat = 0);

/// <summary>One source frame index per simulation tick. A negative loop point holds the last pose.</summary>
public sealed record SpriteAnimationSequence(string Name, IReadOnlyList<int> FrameIndices, int LoopFromFrame);

/// <summary>Portable .xanim data. Width and height describe each frame, not the entire PNG.</summary>
public sealed record SpriteAnimationManifest(string Image, int Width, int Height,
    IReadOnlyList<SpriteAnimationFrame> Frames, IReadOnlyList<SpriteAnimationTag> Tags)
{
    public const int TicksPerSecond = 60;
    private const string DefaultTagName = "Default";
    internal const int MaxManifestBytes = 16 * 1024 * 1024;
    internal const int MaxImageBytes = 64 * 1024 * 1024;
    private const int MaxAxis = 8192;
    private const int MaxPixels = 16_777_216;
    // FrameSequence stores a reference per update and Animation allocates one event slot per update.
    private const int MaxTicks = 1_000_000;

    private static readonly JsonSerializerOptions Json = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        RespectRequiredConstructorParameters = true,
        UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow,
        WriteIndented = true
    };

    public static SpriteAnimationManifest Parse(string json)
    {
        ArgumentNullException.ThrowIfNull(json);
        if (Encoding.UTF8.GetByteCount(json) > MaxManifestBytes)
            throw new InvalidDataException("Sprite animation manifest is too large.");
        return Parse(Encoding.UTF8.GetBytes(json));
    }

    public static SpriteAnimationManifest Parse(ReadOnlySpan<byte> utf8)
    {
        if (utf8.Length > MaxManifestBytes)
            throw new InvalidDataException("Sprite animation manifest is too large.");
        if (utf8.StartsWith(Encoding.UTF8.Preamble))
            utf8 = utf8[Encoding.UTF8.Preamble.Length..];
        try
        {
            var manifest = JsonSerializer.Deserialize<SpriteAnimationManifest>(utf8, Json)
                ?? throw new InvalidDataException("Expected a sprite animation manifest.");
            manifest.Validate();
            return manifest;
        }
        catch (JsonException error)
        {
            throw new InvalidDataException($"Invalid sprite animation JSON at {error.Path}.", error);
        }
    }

    public byte[] ToUtf8Bytes()
    {
        Validate();
        byte[] bytes = JsonSerializer.SerializeToUtf8Bytes(this, Json);
        if (bytes.Length > MaxManifestBytes)
            throw new InvalidDataException("Sprite animation manifest is too large.");
        return bytes;
    }

    public string ToJson() => Encoding.UTF8.GetString(ToUtf8Bytes());

    private static bool IsPortableName(string name)
    {
        if (string.IsNullOrWhiteSpace(name) || name.Length > 255 || name[^1] is '.' or ' ')
            return false;
        foreach (char value in name)
            if (char.IsControl(value) || value is '/' or '\\' or ':' or '"' or '*' or '?' or '<' or '>' or '|')
                return false;
        int dot = name.IndexOf('.');
        string device = (dot < 0 ? name : name[..dot]).TrimEnd().ToUpperInvariant();
        return device is not ("CON" or "PRN" or "AUX" or "NUL" or "CONIN$" or "CONOUT$") &&
            !(device.Length == 4 && device[..3] is ("COM" or "LPT") && device[3] is (>= '1' and <= '9' or '¹' or '²' or '³'));
    }

    internal static bool IsFileName(string name, string extension) =>
        IsPortableName(name) && name.EndsWith(extension, StringComparison.OrdinalIgnoreCase) &&
        !string.IsNullOrWhiteSpace(name[..^extension.Length]);

    /// <summary>Only canonical, portable paths in the level's animations directory are attachment names.</summary>
    public static bool IsEntryName(string path)
    {
        if (path == null || !path.StartsWith("animations/", StringComparison.OrdinalIgnoreCase))
            return false;
        var parts = path.Split('/');
        for (int i = 1; i < parts.Length - 1; i++)
            if (!IsPortableName(parts[i])) return false;
        return IsFileName(parts[^1], ".xanim");
    }

    public string ImagePath(string manifestPath) => manifestPath[..(manifestPath.LastIndexOf('/') + 1)] + Image;

    /// <summary>Resolve an optional placement tag on a validated manifest without expanding its timeline.</summary>
    public string ResolveTag(string tag)
    {
        if (string.IsNullOrWhiteSpace(tag))
            return Tags.Count == 0 ? DefaultTagName : Tags[0].Name;
        if (Tags.Count == 0 && tag == DefaultTagName)
            return tag;
        foreach (var candidate in Tags)
            if (candidate.Name == tag) return candidate.Name;
        throw new InvalidDataException($"Unknown animation tag '{tag}' in the sheet '{Image}'.");
    }

    public static void ValidateTags(IReadOnlyList<SpriteAnimationTag> tags, int frameCount)
    {
        if (frameCount is < 1 or > ushort.MaxValue || tags == null || tags.Count > ushort.MaxValue)
            throw new InvalidDataException("Invalid sprite animation frame or tag count.");

        var names = new HashSet<string>(StringComparer.Ordinal);
        foreach (var tag in tags)
        {
            if (tag == null || string.IsNullOrWhiteSpace(tag.Name) || tag.Name.Length > 255 || !names.Add(tag.Name))
                throw new InvalidDataException("Animation tags need unique, nonempty names up to 255 characters.");
            if (tag.From < 0 || tag.To < tag.From || tag.To >= frameCount ||
                tag.Repeat is < 0 or > ushort.MaxValue ||
                tag.Direction is not ("forward" or "reverse" or "pingpong" or "pingpong_reverse"))
                throw new InvalidDataException($"Invalid range, repeat count or direction for animation '{tag.Name}'.");
        }
    }

    public void Validate() => Compile(null);

    public IReadOnlyList<SpriteAnimationSequence> BuildSequences()
    {
        var result = new List<SpriteAnimationSequence>();
        Compile(result);
        return result;
    }

    // XSharp boxes store the absolute origin and both pivot-relative corners as signed 16.16.
    private static bool FitsAxis(int offset, int size, int pivot) =>
        offset >= 0 && offset <= MaxAxis - size && pivot >= size - short.MaxValue && pivot <= short.MaxValue - offset;

    private void ValidateFrames()
    {
        if (!IsFileName(Image, ".png"))
            throw new InvalidDataException("The animation image must be a sibling PNG file name.");
        if (Width is < 1 or > MaxAxis || Height is < 1 or > MaxAxis ||
            Frames == null || Frames.Count is < 1 or > ushort.MaxValue || (long) Width * Height * Frames.Count > MaxPixels)
            throw new InvalidDataException("Invalid sprite animation canvas size or frame count.");
        for (int i = 0; i < Frames.Count; i++)
        {
            var frame = Frames[i];
            if (frame == null || frame.DurationMs < 1 ||
                !FitsAxis(frame.X, Width, frame.PivotX) || !FitsAxis(frame.Y, Height, frame.PivotY))
                throw new InvalidDataException($"Invalid source rectangle, pivot or duration at animation frame {i}.");
        }
    }

    /// <summary>Preflight the atlas bounds before allocating textures. The renderer decodes the PNG.</summary>
    public void ValidatePngHeader(ReadOnlySpan<byte> png)
    {
        ValidateFrames();
        ReadOnlySpan<byte> header = [137, 80, 78, 71, 13, 10, 26, 10, 0, 0, 0, 13, 73, 72, 68, 82];
        if (png.Length is < 33 or > MaxImageBytes || !png.StartsWith(header))
            throw new InvalidDataException($"Missing or invalid PNG header in '{Image}'.");
        int width = BinaryPrimitives.ReadInt32BigEndian(png[16..]);
        int height = BinaryPrimitives.ReadInt32BigEndian(png[20..]);
        if (width is < 1 or > MaxAxis || height is < 1 or > MaxAxis || width * height > MaxPixels)
            throw new InvalidDataException($"Unsupported PNG dimensions in '{Image}'.");
        for (int i = 0; i < Frames.Count; i++)
            if (Frames[i].X > width - Width || Frames[i].Y > height - Height)
                throw new InvalidDataException($"Animation frame {i} is outside '{Image}'.");
    }

    private void Compile(List<SpriteAnimationSequence>? output)
    {
        ValidateFrames();
        ValidateTags(Tags, Frames.Count);
        IReadOnlyList<SpriteAnimationTag> tags = Tags.Count == 0 ? [new(DefaultTagName, 0, Frames.Count - 1)] : Tags;
        int remaining = MaxTicks;
        foreach (var tag in tags)
        {
            // Measure time in thousandths of a tick until the final rounding step.
            List<(int Frame, long Start)>? order = output == null ? null : [];
            long elapsed = 0, nextStart = 0;
            int visits = 0;
            foreach (int index in PlayOrder(tag))
            {
                long start = System.Math.Max(elapsed, nextStart);
                elapsed += (long) Frames[index].DurationMs * TicksPerSecond;
                visits++;
                if (visits > remaining || (elapsed + 500) / 1000 > remaining)
                    throw new InvalidDataException($"Animation '{tag.Name}' exceeds the sheet limit of {MaxTicks} ticks.");
                order?.Add((index, start));
                nextStart = start + 1000;
            }

            int ticks = System.Math.Max(visits, (int) ((elapsed + 500) / 1000));
            remaining -= ticks;
            if (output == null)
                continue;

            // Short poses may collide with either neighbor. Keep the rounded duration
            // of the entire tag, reserving a tick for each visit. Split any conflict
            // between the forward and backward schedules before rounding the boundary.
            var indices = new int[ticks];
            int end = ticks;
            long backward = ticks * 1000L;
            for (int i = visits - 1; i >= 0; i--)
            {
                var (index, forward) = order![i];
                elapsed -= (long) Frames[index].DurationMs * TicksPerSecond;
                backward = System.Math.Clamp(elapsed, i * 1000L, backward - 1000);
                forward = System.Math.Min(forward, (ticks - visits + i) * 1000L);
                int start = (int) ((forward + backward + 1000) / 2000);
                Array.Fill(indices, index, start, end - start);
                end = start;
            }
            output.Add(new(tag.Name, indices, tag.Repeat == 0 ? 0 : -1));
        }
    }

    private static IEnumerable<int> PlayOrder(SpriteAnimationTag tag)
    {
        bool reverse = tag.Direction is "reverse" or "pingpong_reverse";
        bool bounce = tag.From != tag.To && tag.Direction is ("pingpong" or "pingpong_reverse");
        int passes = tag.Repeat != 0 ? tag.Repeat : bounce ? 2 : 1;
        for (int pass = 0; pass < passes; pass++)
        {
            // The shared endpoint has already been drawn. An infinite return pass also
            // leaves out the starting pose, which will be displayed on the next loop.
            int first = bounce && pass != 0 ? 1 : 0;
            int last = tag.To - tag.From;
            if (bounce && tag.Repeat == 0 && pass == 1)
                last--;
            for (int step = first; step <= last; step++)
                yield return reverse ? tag.To - step : tag.From + step;
            if (bounce)
                reverse = !reverse;
        }
    }
}
