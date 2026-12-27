using System.Buffers.Binary;
using System.Collections;
using System.IO.Compression;
using System.Text.Json;

namespace XSharp.LevelEditing;

public sealed partial class TiledMapImporter
{
    private readonly record struct Chunk(int X, int Y, int Width, int Height, JsonElement Data);

    private int ReserveGrid(long width, long height)
    {
        if (width is < 1 or > MaxSourceCells || height is < 1 or > MaxSourceCells || width * height > remainingCells)
            throw new InvalidDataException("Invalid or oversized Tiled layer. Source grids including chunk gaps are limited to 4,194,304 cells combined.");
        int cells = (int)(width * height);
        remainingCells -= cells;
        return cells;
    }

    private Grid ReadGrid(JsonElement layer, LayerState state, string name)
    {
        if (state.X != System.Math.Truncate(state.X) || state.Y != System.Math.Truncate(state.Y))
            throw new InvalidDataException($"Layer '{name}' has a fractional pixel offset. Align it to whole pixels before importing.");
        int x = checked((int)state.X), y = checked((int)state.Y);
        if (!layer.TryGetProperty("chunks", out var chunks))
        {
            int width = Integer(layer, "width"), height = Integer(layer, "height");
            int cells = ReserveGrid(width, height);
            return new(name, state, x, y, width, height, Decode(layer, layer.GetProperty("data"), cells));
        }

        if (layer.TryGetProperty("data", out _) || !Flag(map, "infinite"))
            throw new InvalidDataException($"Layer '{name}' must use either finite data or infinite chunks.");
        if (chunks.GetArrayLength() == 0) return new(name, state, 0, 0, 0, 0, []);
        if (chunks.GetArrayLength() > 65536) throw new InvalidDataException($"Too many chunks in layer '{name}'.");
        var parts = new List<Chunk>();
        foreach (var value in chunks.EnumerateArray())
        {
            int width = Integer(value, "width"), height = Integer(value, "height");
            if (width <= 0 || height <= 0) throw new InvalidDataException($"Invalid chunk size in '{name}'.");
            parts.Add(new(Integer(value, "x"), Integer(value, "y"), width, height, value.GetProperty("data")));
        }

        // Chunk coordinates already include startx/starty. Translate once for
        // this layer, then apply the shared map origin to all grids and objects.
        int left = parts.Min(c => c.X), top = parts.Min(c => c.Y);
        long columns = parts.Max(c => (long)c.X + c.Width) - left;
        long rows = parts.Max(c => (long)c.Y + c.Height) - top;
        int length = ReserveGrid(columns, rows);
        x = checked((int)(x + (long)left * tileWidth));
        y = checked((int)(y + (long)top * tileHeight));
        var gids = new uint[length];
        var occupied = new BitArray(length);
        foreach (var part in parts)
        {
            int start = (part.Y - top) * (int)columns + (part.X - left);
            for (int row = 0; row < part.Height; row++)
                for (int col = 0; col < part.Width; col++)
                {
                    int index = start + row * (int)columns + col;
                    if (occupied[index]) throw new InvalidDataException($"Overlapping chunks in layer '{name}'.");
                    occupied[index] = true;
                }
            var values = Decode(layer, part.Data, part.Width * part.Height);
            for (int row = 0; row < part.Height; row++)
                Array.Copy(values, row * part.Width, gids, start + row * (int)columns, part.Width);
        }
        return new(name, state, x, y, (int)columns, (int)rows, gids);
    }

    private static uint[] Decode(JsonElement layer, JsonElement data, int count)
    {
        string name = Text(layer, "name");
        string encoding = Text(layer, "encoding", data.ValueKind == JsonValueKind.String ? "base64" : "csv");
        string compression = Text(layer, "compression");
        string sizeError = $"Expected exactly {count} tile IDs in layer '{name}' or its chunk.";
        var values = new uint[count];
        if (data.ValueKind == JsonValueKind.Array)
        {
            if (encoding is not ("" or "csv") || compression.Length != 0)
                throw new InvalidDataException($"Layer '{name}' has an array with incompatible encoding or compression.");
            if (data.GetArrayLength() != count) throw new InvalidDataException(sizeError);
            int next = 0;
            foreach (var item in data.EnumerateArray()) values[next++] = item.GetUInt32();
            return values;
        }
        if (data.ValueKind != JsonValueKind.String || encoding != "base64")
            throw new InvalidDataException($"Layer '{name}' must contain a tile ID array or base64 data.");
        if (compression is not ("" or "zlib" or "gzip"))
            throw new InvalidDataException($"Unsupported '{compression}' compression on '{name}'. Save with zlib, gzip or no compression.");
        byte[] bytes = Convert.FromBase64String(data.GetString()!);
        if (compression.Length != 0)
        {
            using var input = new MemoryStream(bytes, writable: false);
            using Stream reader = compression == "zlib"
                ? new ZLibStream(input, CompressionMode.Decompress)
                : new GZipStream(input, CompressionMode.Decompress);
            bytes = new byte[count * 4];
            if (reader.ReadAtLeast(bytes, bytes.Length, throwOnEndOfStream: false) != bytes.Length || reader.ReadByte() != -1)
                throw new InvalidDataException(sizeError);
        }
        if (bytes.Length != count * 4) throw new InvalidDataException(sizeError);
        for (int index = 0; index < count; index++)
            values[index] = BinaryPrimitives.ReadUInt32LittleEndian(bytes.AsSpan(index * 4));
        return values;
    }
}
