namespace XSharp.Tools.Enemies;

public sealed record ResourceContext(int GraphicsId, int PaletteIndex, int RecordAddress, bool PaletteBindingValid,
    int LoadSetTable, int LoadSetCount, int VramWord, int Level, int LoadSet);
public sealed record SpritePart(int X, int Y, int Tile, int Flags, int Size);
public sealed record SpriteFrame(int Index, int Address, IReadOnlyList<SpritePart> Parts);
public sealed record RgbaCanvas(int Width, int Height, byte[] Pixels);
public sealed record ComposedFrame(int Width, int Height, byte[] Pixels, int[] Origin, int[] MissingTiles);
public sealed record SheetFrame(int Index, int Left, int Top, int Width, int Height, int[] Origin, int[] MissingTiles);

public static class SpriteExtractor
{
    public static IReadOnlyList<(int Address, int Count)> ResourceTableExtents(RomImage rom)
    {
        int resource = rom.Profile.Resources;
        int[] offsets = Enumerable.Range(0, rom.Profile.Levels).Select(level => rom.Number(resource + level * 2, 2)).ToArray();
        int[] ordered = offsets.Distinct().Order().ToArray();
        int last = ordered[^1];
        var candidates = new List<int> { rom.Number(resource + last, 2) };
        for (int position = 0; position < ordered.Length - 1; position++)
        {
            int count = (ordered[position + 1] - ordered[position]) / 2;
            if (count > 128)
                throw new InvalidDataException("Unbounded resource pointer array.");
            candidates.AddRange(Enumerable.Range(0, count).Select(index => rom.Number(resource + ordered[position] + index * 2, 2)));
        }
        int boundary = candidates.Where(value => value > last).Min();
        while (true)
        {
            int count = (boundary - last) / 2;
            if (count > 128)
                throw new InvalidDataException("Unbounded final resource pointer array.");
            int updated = Enumerable.Range(0, count).Select(index => rom.Number(resource + last + index * 2, 2))
                .Where(value => value > last).Append(boundary).Min();
            if (updated == boundary)
                break;
            boundary = updated;
        }
        return offsets.Select(offset => (resource + offset, (ordered.Where(value => value > offset).DefaultIfEmpty(boundary).Min() - offset) / 2)).ToArray();
    }

    public static IReadOnlyDictionary<int, List<ResourceContext>> ResourceContexts(RomImage rom)
    {
        var result = new Dictionary<int, List<ResourceContext>>();
        var extents = ResourceTableExtents(rom);
        for (int level = 0; level < extents.Count; level++)
        {
            var (table, count) = extents[level];
            for (int load = 0; load < count; load++)
            {
                int address = rom.Profile.Resources + rom.Number(table + load * 2, 2);
                var records = new List<ResourceContext>();
                try
                {
                    int recordCount;
                    for (recordCount = 0; recordCount < 256; recordCount++, address += 6)
                    {
                        int gfx = rom.Number(address);
                        if (gfx == 255)
                            break;
                        // Zero is a valid original graphics ID; validate its source pointer like any other record.
                        int palette = rom.Number(address + 3, 2);
                        bool valid = true;
                        try
                        {
                            ReadPalette(rom, palette);
                        }
                        catch (InvalidDataException) { valid = false; }
                        rom.Offset(rom.Number(rom.Profile.Graphics + gfx * 5 + 2, 3));
                        records.Add(new(gfx, palette, address, valid, table, count, rom.Number(address + 1, 2), level, load));
                    }
                    if (recordCount == 256)
                        throw new InvalidDataException("Unterminated graphics list.");
                }
                catch (InvalidDataException) { continue; }
                foreach (var record in records)
                {
                    if (!result.TryGetValue(record.GraphicsId, out var list))
                        result.Add(record.GraphicsId, list = []);
                    list.Add(record);
                }
            }
        }
        return result;
    }

    public static (int Address, byte[] Raw) ReadPalette(RomImage rom, int index)
    {
        int descriptor = 0x860000 | (rom.Number(rom.Profile.Palettes + index, 2) + 1);
        int address = (rom.Profile.Game == "x3" ? 0x8C0000 : 0x850000) | rom.Number(descriptor, 2);
        return (address, rom.Read(address, 32));
    }

    public static (int Table, IReadOnlyList<SpriteFrame> Frames) Frames(RomImage rom, int assemblyId)
    {
        int table = rom.Number(0x8D8000 + assemblyId * 3, 3), start = rom.Offset(table);
        var candidates = new List<int>();
        for (int index = 0; index < 256; index++)
            try
            {
                int position = rom.Offset(rom.Number(0x8D8000 + index * 3, 3));
                if (position > start)
                    candidates.Add(position);
            }
            catch (InvalidDataException) { }
        if (candidates.Count == 0)
            throw new InvalidDataException("No following assembly table bounds this frame list.");
        int distance = candidates.Min() - start;
        if (distance <= 0 || distance % 3 != 0 || distance > 3 * 256)
            throw new InvalidDataException("Frame-table extent requires a contextual override.");
        var frames = new List<SpriteFrame>();
        for (int index = 0; index < distance / 3; index++)
        {
            int address = rom.Number(table + index * 3, 3), count = rom.Number(address);
            if (count is 0 or > 128)
                throw new InvalidDataException("Invalid sprite assembly count.");
            var parts = new List<SpritePart>();
            for (int part = 0; part < count; part++)
            {
                byte[] raw = rom.Read(address + 1 + part * 4, 4);
                int x = rom.Profile.Game == "x1" ? raw[0] : raw[1], y = rom.Profile.Game == "x1" ? raw[1] : raw[2];
                int tile = rom.Profile.Game == "x1" ? raw[2] : raw[3], flags = rom.Profile.Game == "x1" ? raw[3] : raw[0];
                parts.Add(new(x > 127 ? x - 256 : x, y > 127 ? y - 256 : y, tile, flags, (flags & 0x20) != 0 ? 16 : 8));
            }
            frames.Add(new(index, address, parts));
        }
        return (table, frames);
    }

    private static void SetPixel(byte[] pixels, int offset, Rgba color)
    {
        pixels[offset] = color.R;
        pixels[offset + 1] = color.G;
        pixels[offset + 2] = color.B;
        pixels[offset + 3] = color.A;
    }

    public static RgbaCanvas Atlas(byte[][] tiles, Rgba[] colors)
    {
        int width = 128, height = ((tiles.Length + 15) / 16) * 8;
        var pixels = new byte[width * height * 4];
        for (int index = 0; index < tiles.Length; index++)
            for (int y = 0; y < 8; y++)
                for (int x = 0; x < 8; x++)
                    SetPixel(pixels, (((index / 16) * 8 + y) * width + (index % 16) * 8 + x) * 4, colors[tiles[index][y * 8 + x]]);
        return new(width, height, pixels);
    }

    public static ComposedFrame Compose(SpriteFrame frame, byte[][] tiles, Rgba[] colors, int tileBias = 0)
    {
        int left = frame.Parts.Min(part => part.X), top = frame.Parts.Min(part => part.Y);
        int width = frame.Parts.Max(part => part.X + part.Size) - left, height = frame.Parts.Max(part => part.Y + part.Size) - top;
        if (width > 512 || height > 512)
            throw new InvalidDataException("Sprite bounds exceed the supported canvas.");
        var pixels = new byte[width * height * 4];
        var missing = new SortedSet<int>();
        foreach (var part in frame.Parts.Reverse())
            for (int y = 0; y < part.Size; y++)
                for (int x = 0; x < part.Size; x++)
                {
                    int sx = (part.Flags & 0x40) != 0 ? part.Size - 1 - x : x;
                    int sy = (part.Flags & 0x80) != 0 ? part.Size - 1 - y : y;
                    int tile = part.Tile - tileBias + sx / 8 + (sy / 8) * 16;
                    if (tile < 0 || tile >= tiles.Length || tiles[tile].Length != 64)
                    {
                        missing.Add(tile);
                        continue;
                    }
                    int color = tiles[tile][(sy % 8) * 8 + sx % 8];
                    if (color != 0)
                        SetPixel(pixels, ((part.Y - top + y) * width + part.X - left + x) * 4, colors[color]);
                }
        return new(width, height, pixels, [-left, -top], missing.ToArray());
    }

    public static IReadOnlyList<SheetFrame> WriteSheet(string path, IReadOnlyList<SpriteFrame> frames, byte[][] tiles, Rgba[] colors, int tileBias)
    {
        var (canvas, metadata) = ComposeSheet(frames, tiles, colors, tileBias);
        PngWriter.Write(path, canvas.Width, canvas.Height, canvas.Pixels);
        return metadata;
    }

    public static (RgbaCanvas Canvas, IReadOnlyList<SheetFrame> Frames) ComposeSheet(IReadOnlyList<SpriteFrame> frames,
        byte[][] tiles, Rgba[] colors, int tileBias = 0)
    {
        return ComposeSheet(frames, _ => tiles, colors, tileBias);
    }

    /// <summary>Composes streams whose native DMA uploads change between assembly frames.</summary>
    public static (RgbaCanvas Canvas, IReadOnlyList<SheetFrame> Frames) ComposeSheet(IReadOnlyList<SpriteFrame> frames,
        Func<int, byte[][]> tilesForFrame, Rgba[] colors, int tileBias = 0)
    {
        var rendered = frames.Select(frame => Compose(frame, tilesForFrame(frame.Index), colors, tileBias)).ToArray();
        int cw = rendered.Max(row => row.Width), ch = rendered.Max(row => row.Height), columns = System.Math.Min(8, rendered.Length);
        int width = columns * cw, height = ((rendered.Length + columns - 1) / columns) * ch;
        if ((long) width * height > 16_000_000)
            throw new InvalidDataException("Sprite sheet exceeds the supported pixel budget.");
        var pixels = new byte[width * height * 4];
        var metadata = new List<SheetFrame>();
        for (int index = 0; index < rendered.Length; index++)
        {
            var frame = rendered[index];
            int left = (index % columns) * cw, top = (index / columns) * ch;
            for (int row = 0; row < frame.Height; row++)
                Array.Copy(frame.Pixels, row * frame.Width * 4, pixels, ((top + row) * width + left) * 4, frame.Width * 4);
            metadata.Add(new(index, left, top, frame.Width, frame.Height, frame.Origin, frame.MissingTiles));
        }
        return (new(width, height, pixels), metadata);
    }
}
