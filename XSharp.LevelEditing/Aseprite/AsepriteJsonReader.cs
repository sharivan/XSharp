using System.Globalization;
using System.Text.Json;

namespace XSharp.LevelEditing;

/// <summary>Reads an Aseprite JSON array or hash and its PNG sheet into full RGBA canvases.</summary>
public static class AsepriteJsonReader
{
    private readonly record struct Rect(int X, int Y, int Width, int Height)
    {
        public bool Fits(int width, int height) =>
            X >= 0 && Y >= 0 && Width > 0 && Height > 0 && X <= width - Width && Y <= height - Height;

        public bool Overlaps(int width, int height) =>
            X < width && Y < height && (long) X + Width > 0 && (long) Y + Height > 0;
    }

    private readonly record struct Entry(Rect Packed, Rect Crop, int Width, int Height, int Padding, bool Rotated, int Duration);

    /// <summary>
    /// Without an explicit local PNG selection, only a sibling filename is accepted from meta.image.
    /// Frame filenames are labels and are never opened.
    /// </summary>
    public static AsepriteDocument Read(string path, string? imagePath = null)
    {
        path = Path.GetFullPath(path);
        ReadOnlyMemory<byte> data = ReadFile(path, 16 * 1024 * 1024);
        if (data.Span.StartsWith("\uFEFF"u8))
            data = data[3..];
        try
        {
            using var json = JsonDocument.Parse(data, new JsonDocumentOptions { MaxDepth = 32 });
            var root = Object(json.RootElement, "document");
            var meta = Field(root, "meta");
            if (meta.ValueKind != JsonValueKind.Undefined)
                Object(meta, "meta");

            var frames = Field(root, "frames");
            // Hash exports use source order, not lexical, numeric or atlas coordinate order.
            IEnumerable<JsonElement> timeline = frames.ValueKind switch
            {
                JsonValueKind.Array => frames.EnumerateArray(),
                JsonValueKind.Object => frames.EnumerateObject().Select(property => property.Value),
                _ => throw new InvalidDataException("Expected an Aseprite frames array or hash.")
            };
            var entries = new List<Entry>();
            int width = 0, height = 0;
            foreach (var value in timeline)
            {
                var entry = ReadEntry(value, entries.Count);
                width = System.Math.Max(width, entry.Width);
                height = System.Math.Max(height, entry.Height);
                AsepriteDocument.ValidateSize(width, height, entries.Count + 1);
                entries.Add(entry);
            }
            if (entries.Count == 0)
                throw new InvalidDataException("The Aseprite export contains no frames.");

            var tags = Items(meta, "frameTags").Select(ReadTag).ToArray();
            AsepriteDocument.ValidateTags(tags, entries.Count);
            var slices = Items(meta, "slices").Select(ReadSlice).ToArray();
            string image = ResolveImage(path, meta, imagePath, out string? overriddenImage);
            var sheet = ProjectPng.Decode(ReadFile(image, ProjectPng.MaxFileBytes));
            if (Field(meta, "size") is { ValueKind: not JsonValueKind.Undefined } size &&
                Size(size, "meta.size") != (sheet.Width, sheet.Height))
                throw new InvalidDataException("The PNG dimensions do not match Aseprite meta.size.");

            var result = new AsepriteFrame[entries.Count];
            for (int i = 0; i < result.Length; i++)
            {
                var entry = entries[i];
                if (!entry.Packed.Fits(sheet.Width, sheet.Height))
                    throw new InvalidDataException($"Aseprite frame {i} is outside the PNG.");
                result[i] = Unpack(entry, width, height, sheet.Width, sheet.Pixels);
            }

            var warnings = new List<string>();
            if (entries.Any(f => f.Width != width || f.Height != height))
                warnings.Add("Source sizes differ. Frames retain their top-left origin on a common transparent canvas.");
            return new AsepriteDocument(width, height, result, tags, warnings, image, slices)
            {
                OverriddenImagePath = overriddenImage
            }.WithSlicePivots();
        }
        catch (Exception ex) when (ex is JsonException or InvalidOperationException)
        {
            throw new InvalidDataException("Invalid Aseprite JSON. " + ex.Message, ex);
        }
    }

    private static Entry ReadEntry(JsonElement value, int index)
    {
        Object(value, $"frame {index}");
        var packed = Rectangle(value, "frame");
        bool rotated = Flag(value, "rotated");
        bool trimmed = Flag(value, "trimmed");
        int duration = Number(value, "duration");
        if (duration is < 1 or > 65_535)
            throw new InvalidDataException($"Aseprite frame {index} requires a duration of 1–65535 ms.");

        bool hasCrop = Field(value, "spriteSourceSize").ValueKind != JsonValueKind.Undefined;
        var source = Field(value, "sourceSize");
        bool hasSource = source.ValueKind != JsonValueKind.Undefined;
        if (trimmed && (!hasCrop || !hasSource))
            throw new InvalidDataException($"Trimmed frame {index} needs both spriteSourceSize and sourceSize.");

        var (width, height) = hasSource ? Size(source, "sourceSize")
            : rotated ? (packed.Height, packed.Width) : (packed.Width, packed.Height);
        var crop = hasCrop ? Rectangle(value, "spriteSourceSize") : new Rect(0, 0, width, height);
        // Aseprite's Trim by Grid rounds outwards. A shifted grid can extend past sourceSize
        // even when the crop dimensions are unchanged and the export says trimmed: false.
        bool validCrop = hasSource ? crop.Overlaps(width, height) : crop.Fits(width, height);
        if (width < 1 || height < 1 || !validCrop)
            throw new InvalidDataException($"Aseprite frame {index} has a crop outside its original canvas.");

        // Aseprite includes symmetric inner padding in frame, but not in spriteSourceSize.
        int dx = packed.Width - (rotated ? crop.Height : crop.Width);
        int dy = packed.Height - (rotated ? crop.Width : crop.Height);
        if (dx < 0 || dx != dy || dx % 2 != 0)
            throw new InvalidDataException($"Aseprite frame {index} has inconsistent packed and cropped dimensions.");
        return new(packed, crop, width, height, dx / 2, rotated, duration);
    }

    private static AsepriteFrame Unpack(Entry entry, int width, int height, int stride, uint[] pixels)
    {
        var rgba = new byte[width * height * 4];
        var crop = entry.Crop;
        int left = entry.Packed.X + entry.Padding, top = entry.Packed.Y + entry.Padding;
        // Clip in the unrotated crop's coordinates, using this frame's own source canvas.
        // Padding and rotation still refer to the entire validated atlas rectangle.
        int xStart = System.Math.Max(0, -crop.X), xEnd = System.Math.Min(crop.Width, entry.Width - crop.X);
        int yStart = System.Math.Max(0, -crop.Y), yEnd = System.Math.Min(crop.Height, entry.Height - crop.Y);
        for (int y = yStart; y < yEnd; y++)
        {
            int dest = ((crop.Y + y) * width + crop.X + xStart) * 4;
            // For clockwise storage, a logical row runs down one PNG column.
            int source = entry.Rotated
                ? (top + xStart) * stride + left + crop.Height - 1 - y
                : (top + y) * stride + left + xStart;
            for (int x = xStart; x < xEnd; x++)
            {
                uint argb = pixels[source];
                rgba[dest++] = (byte) (argb >> 16);
                rgba[dest++] = (byte) (argb >> 8);
                rgba[dest++] = (byte) argb;
                rgba[dest++] = (byte) (argb >> 24);
                source += entry.Rotated ? stride : 1;
            }
        }
        return new(rgba, entry.Duration);
    }

    private static AsepriteTag ReadTag(JsonElement value)
    {
        Object(value, "frame tag");
        string direction = Field(value, "direction").ValueKind == JsonValueKind.Undefined
            ? "forward" : Text(value, "direction");
        var count = Field(value, "repeat");
        int repeat = 0;
        // Aseprite writes repeat as a decimal string. Also accept a JSON integer.
        if (count.ValueKind == JsonValueKind.Number)
            repeat = Number(value, "repeat");
        else if (count.ValueKind != JsonValueKind.Undefined &&
            !int.TryParse(Text(value, "repeat"), NumberStyles.None, CultureInfo.InvariantCulture, out repeat))
            throw new InvalidDataException("Invalid Aseprite tag repeat count.");
        return new(Text(value, "name"), Number(value, "from"), Number(value, "to"), direction, repeat);
    }

    private static AsepriteSlice ReadSlice(JsonElement value)
    {
        Object(value, "slice");
        var keys = new List<AsepriteSliceKey>();
        var seen = new HashSet<int>();
        foreach (var key in Items(value, "keys"))
        {
            Object(key, "slice key");
            int frame = Number(key, "frame");
            if (!seen.Add(frame))
                throw new InvalidDataException($"Duplicate Aseprite slice key at frame {frame}.");
            var bounds = Rectangle(key, "bounds", allowEmpty: true);
            int? px = null, py = null;
            if (Field(key, "pivot") is { ValueKind: not JsonValueKind.Undefined } pivot)
            {
                Object(pivot, "pivot");
                px = Number(pivot, "x");
                py = Number(pivot, "y");
            }
            (int, int, int, int)? center = null;
            if (Field(key, "center").ValueKind != JsonValueKind.Undefined)
            {
                var c = Rectangle(key, "center");
                center = (c.X, c.Y, c.Width, c.Height);
            }
            keys.Add(new(frame, bounds.X, bounds.Y, bounds.Width, bounds.Height, px, py, center));
        }
        return new(Text(value, "name"), keys);
    }

    private static bool IsPngName(string name) =>
        name.Length is >= 5 and <= 255 && name.EndsWith(".png", StringComparison.OrdinalIgnoreCase) &&
        !name.Any(c => char.IsControl(c) || c is '/' or '\\' or ':' or '<' or '>' or '"' or '|' or '?' or '*') &&
        !ReservedDeviceName(name);

    private static string ResolveImage(string path, JsonElement meta, string? imagePath, out string? overriddenImage)
    {
        string folder = Path.GetDirectoryName(path)!;
        var imageField = Field(meta, "image");
        string declared = imageField.ValueKind switch
        {
            JsonValueKind.Undefined => Path.GetFileNameWithoutExtension(path) + ".png",
            JsonValueKind.String => imageField.GetString()!,
            _ => string.Empty
        };
        // An override can repair missing or unsafe metadata. Only retain a valid sibling name.
        overriddenImage = imagePath is not null && IsPngName(declared) ? Path.Combine(folder, declared) : null;
        string name = imagePath ?? declared;
        if (imagePath != null && Path.IsPathFullyQualified(name))
        {
            if (name.Length >= 2 && (name[0] is '/' or '\\') && (name[1] is '/' or '\\'))
                throw new InvalidDataException("Select a local PNG image.");
            folder = Path.GetDirectoryName(name)!;
            name = Path.GetFileName(name);
        }
        if (!IsPngName(name))
            throw new InvalidDataException("Aseprite meta.image must be a sibling PNG filename. Select the PNG explicitly if it is elsewhere.");

        string image = Path.GetFullPath(name, folder);
        if ((File.GetAttributes(image) & (FileAttributes.Directory | FileAttributes.Device | FileAttributes.ReparsePoint)) != 0)
            throw new InvalidDataException("Select a regular PNG file. Directories and links cannot be imported.");
        return image;
    }

    private static bool ReservedDeviceName(string name)
    {
        string stem = name[..name.IndexOf('.')].TrimEnd(' ').ToUpperInvariant();
        return stem is "CON" or "PRN" or "AUX" or "NUL" or "CONIN$" or "CONOUT$" ||
            (stem.Length == 4 && (stem[..3] is "COM" or "LPT") && "0123456789¹²³".Contains(stem[3]));
    }

    private static byte[] ReadFile(string path, int limit)
    {
        using var stream = File.OpenRead(path);
        long length = stream.Length;
        if (length < 1 || length > limit)
            throw new InvalidDataException($"'{Path.GetFileName(path)}' is empty or exceeds {limit / (1024 * 1024)} MiB.");
        var data = new byte[(int) length];
        stream.ReadExactly(data);
        return data;
    }

    private static JsonElement Object(JsonElement value, string name)
    {
        if (value.ValueKind != JsonValueKind.Object)
            throw new InvalidDataException($"Expected an Aseprite '{name}' object.");
        var fields = new HashSet<string>(StringComparer.Ordinal);
        foreach (var property in value.EnumerateObject())
            if (!fields.Add(property.Name))
                throw new InvalidDataException($"Duplicate field in Aseprite '{name}'.");
        return value;
    }

    private static JsonElement Field(JsonElement value, string name) =>
        value.ValueKind == JsonValueKind.Object && value.TryGetProperty(name, out var item) ? item : default;

    private static IEnumerable<JsonElement> Items(JsonElement value, string name)
    {
        var items = Field(value, name);
        return items.ValueKind switch
        {
            JsonValueKind.Undefined => [],
            JsonValueKind.Array when items.GetArrayLength() <= 65_535 => items.EnumerateArray(),
            _ => throw new InvalidDataException($"Expected an Aseprite '{name}' array with up to 65535 items.")
        };
    }

    private static int Number(JsonElement value, string name) =>
        Field(value, name) is { ValueKind: JsonValueKind.Number } field && field.TryGetInt32(out int number)
            ? number : throw new InvalidDataException($"Expected an integer for Aseprite '{name}'.");

    private static string Text(JsonElement value, string name) =>
        Field(value, name) is { ValueKind: JsonValueKind.String } field ? field.GetString()!
            : throw new InvalidDataException($"Expected text for Aseprite '{name}'.");

    private static bool Flag(JsonElement value, string name) => Field(value, name).ValueKind switch
    {
        JsonValueKind.True => true,
        JsonValueKind.False or JsonValueKind.Undefined => false,
        _ => throw new InvalidDataException($"Expected a boolean for Aseprite '{name}'.")
    };

    private static (int Width, int Height) Size(JsonElement value, string name)
    {
        Object(value, name);
        return (Number(value, "w"), Number(value, "h"));
    }

    private static Rect Rectangle(JsonElement value, string name, bool allowEmpty = false)
    {
        var item = Field(value, name);
        var (w, h) = Size(item, name);
        if (w < 0 || h < 0 || (!allowEmpty && (w == 0 || h == 0)))
            throw new InvalidDataException($"Invalid dimensions for Aseprite '{name}'.");
        return new(Number(item, "x"), Number(item, "y"), w, h);
    }
}
