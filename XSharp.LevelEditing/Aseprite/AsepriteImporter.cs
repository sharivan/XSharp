using XSharp.Engine.Graphics;

namespace XSharp.LevelEditing;

/// <summary>ImagePath overrides a JSON export's PNG with a sibling name or a fully qualified local path.</summary>
public sealed record AsepriteImportOptions(bool Overwrite = false, string? ImagePath = null, int? PivotX = null,
    int? PivotY = null, int? Columns = null);

public sealed record AsepriteConversion(SpriteAnimationManifest Manifest, byte[] Png, IReadOnlyList<string> Warnings);

public sealed record AsepriteImportResult(string ManifestPath, string SheetPath, int Width, int Height, int FrameCount,
    IReadOnlyList<string> TagNames, IReadOnlyList<string> Warnings);

/// <summary>Headless Aseprite import. Both readers produce the same untrimmed, straight-alpha canvases.</summary>
public static class AsepriteImporter
{
    public static AsepriteDocument Read(string sourcePath, string? imagePath = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(sourcePath);
        string path = Path.GetFullPath(sourcePath);
        return Path.GetExtension(path).ToLowerInvariant() switch
        {
            ".json" => AsepriteJsonReader.Read(path, imagePath),
            ".ase" or ".aseprite" when imagePath is null => AsepriteBinaryReader.Read(path),
            ".ase" or ".aseprite" => throw new ArgumentException("Only JSON exports take a separate PNG image.", nameof(imagePath)),
            _ => throw new ArgumentException("Choose an .ase, .aseprite or .json source file.", nameof(sourcePath))
        };
    }

    /// <summary>Prepare an in-memory preview. imageFileName is the PNG name relative to the manifest.</summary>
    public static AsepriteConversion Convert(string sourcePath, string imageFileName, AsepriteImportOptions? options = null) =>
        Convert(Read(sourcePath, options?.ImagePath), imageFileName, options);

    /// <summary>
    /// Convert a decoded document without filesystem access. Explicit pivot coordinates override the
    /// active slice, then any per-frame pivot. Each unspecified axis defaults to the canvas center.
    /// </summary>
    public static AsepriteConversion Convert(AsepriteDocument source, string imageFileName, AsepriteImportOptions? options = null)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentException.ThrowIfNullOrWhiteSpace(imageFileName);
        options ??= new();
        int width = source.Width, height = source.Height;
        if (source.Frames is null)
            throw new InvalidDataException("An Aseprite animation needs a frame list.");
        AsepriteDocument.ValidateSize(width, height, source.Frames.Count);
        if (source.Frames.Any(f => f?.Rgba is null || f.Rgba.Length != width * height * 4))
            throw new InvalidDataException("An Aseprite frame does not match the canvas dimensions.");

        source = source.WithSlicePivots();
        int count = source.Frames.Count;
        var (columns, rows) = Layout(width, height, count, options.Columns);
        var frames = new SpriteAnimationFrame[count];
        for (int i = 0; i < count; i++)
        {
            var frame = source.Frames[i];
            frames[i] = new(i % columns * width, i / columns * height, frame.DurationMs,
                options.PivotX ?? frame.PivotX ?? width / 2, options.PivotY ?? frame.PivotY ?? height / 2);
        }

        var tags = AsepriteDocument.RuntimeTags(source.Tags);
        if (tags.Length == 0)
            tags = [new("Default", 0, count - 1)];
        var manifest = new SpriteAnimationManifest(imageFileName, width, height, frames, tags);
        manifest.Validate();

        // Compose scanlines directly from original canvases. Only the unused slots in the last row
        // require clearing, and a second sheet-sized allocation is unnecessary.
        int stride = width * 4;
        var png = ProjectPng.EncodeRows(width * columns, height * rows, (y, row) =>
        {
            int first = y / height * columns, offset = y % height * stride;
            int used = System.Math.Min(columns, count - first);
            for (int c = 0; c < used; c++)
                source.Frames[first + c].Rgba.AsSpan(offset, stride).CopyTo(row.Slice(c * stride, stride));
            row[(used * stride)..].Clear();
        });
        manifest.ValidatePngHeader(png);
        return new(manifest, png, source.Warnings ?? []);
    }

    /// <summary>
    /// Write an .xanim manifest and its sibling .png. The default refuses existing output files.
    /// Input files, including the PNG referenced by JSON, are always protected.
    /// </summary>
    public static AsepriteImportResult Import(string sourcePath, string manifestPath, AsepriteImportOptions? options = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(manifestPath);
        if (!Path.GetExtension(manifestPath).Equals(".xanim", StringComparison.OrdinalIgnoreCase) ||
            string.IsNullOrWhiteSpace(Path.GetFileNameWithoutExtension(manifestPath)))
            throw new ArgumentException("Choose an output file with the .xanim extension.", nameof(manifestPath));

        options ??= new();
        manifestPath = Path.GetFullPath(manifestPath);
        string sheetPath = Path.ChangeExtension(manifestPath, ".png");
        var source = Read(sourcePath, options.ImagePath);
        AsepriteOutput.CheckDestinations(sourcePath, source.ImagePath, manifestPath, sheetPath, options.Overwrite);
        var conversion = Convert(source, Path.GetFileName(sheetPath), options);
        var manifest = conversion.Manifest;
        string? warning = AsepriteOutput.Publish(manifestPath, manifest.ToUtf8Bytes(), sheetPath, conversion.Png, options.Overwrite);
        IReadOnlyList<string> warnings = warning is null ? conversion.Warnings : [.. conversion.Warnings, warning];
        return new(manifestPath, sheetPath, manifest.Width, manifest.Height, manifest.Frames.Count,
            manifest.Tags.Select(t => t.Name).ToArray(), warnings);
    }

    // Minimize the longest image edge, then unused cells. Prefer horizontal strips for ties.
    private static (int Columns, int Rows) Layout(int width, int height, int count, int? requested)
    {
        if (requested.HasValue && (requested.Value < 1 || requested.Value > count))
            throw new ArgumentOutOfRangeException(nameof(AsepriteImportOptions.Columns), "Columns must be between 1 and the frame count.");

        int maxColumns = System.Math.Min(count, AsepriteDocument.MaxDimension / width);
        int best = 0, bestRows = 0, edge = int.MaxValue, area = int.MaxValue;
        for (int c = 1; c <= maxColumns; c++)
        {
            if (requested.HasValue && c != requested.Value)
                continue;
            int rows = (count + c - 1) / c;
            int w = width * c, h = height * rows;
            if (h > AsepriteDocument.MaxDimension || (long) w * h > AsepriteDocument.MaxPixels)
                continue;
            int longest = System.Math.Max(w, h);
            if (longest < edge || (longest == edge && w * h <= area))
                (best, bestRows, edge, area) = (c, rows, longest, w * h);
        }

        if (best > 0)
            return (best, bestRows);
        if (requested.HasValue)
            throw new ArgumentException("The requested column count exceeds the image limits. Use automatic columns.", nameof(AsepriteImportOptions.Columns));
        throw new InvalidDataException("The animation cannot fit on a single 8192×8192 sheet of at most 16,777,216 pixels.");
    }
}
