using System.Buffers.Binary;
using System.IO.Compression;

namespace XSharp.LevelEditing;

/// <summary>Managed PNG interchange for level artwork. Pixels are straight-alpha ARGB, with the original sample colors.</summary>
internal static partial class ProjectPng
{
    internal const int MaxFileBytes = 72 * 1024 * 1024;

    private static readonly uint[] PngCrcTable = Enumerable.Range(0, 256).Select(index =>
    {
        uint value = (uint)index;
        for (int bit = 0; bit < 8; bit++)
            value = (value >> 1) ^ ((value & 1) != 0 ? 0xEDB88320u : 0);
        return value;
    }).ToArray();

    internal static uint ChunkCrc(ReadOnlySpan<byte> kind, ReadOnlySpan<byte> data)
    {
        uint crc = uint.MaxValue;
        foreach (byte value in kind)
            crc = (crc >> 8) ^ PngCrcTable[(crc ^ value) & 255];
        foreach (byte value in data)
            crc = (crc >> 8) ^ PngCrcTable[(crc ^ value) & 255];
        return ~crc;
    }

    public static (int Width, int Height, uint[] Pixels) Decode(byte[] png, int maxPixels = 16_777_216)
    {
        ReadOnlySpan<byte> signature = [137, 80, 78, 71, 13, 10, 26, 10];
        if (png == null || png.Length > MaxFileBytes || !png.AsSpan().StartsWith(signature))
            throw new InvalidDataException("Expected a PNG image up to 72 MiB.");

        int width = 0, height = 0, depth = 0, color = 0, channels = 0;
        bool interlace = false;
        int firstData = -1, afterData = -1, dataBytes = 0;
        ReadOnlySpan<byte> palette = [], transparency = [];
        ReadOnlySpan<byte> chunks = png.AsSpan(signature.Length);
        while (chunks.Length >= 12)
        {
            int offset = png.Length - chunks.Length;
            int length = BinaryPrimitives.ReadInt32BigEndian(chunks);
            if (length < 0 || length > chunks.Length - 12)
                throw new InvalidDataException("Invalid PNG chunk length.");
            var kind = chunks.Slice(4, 4);
            var data = chunks.Slice(8, length);
            if (ChunkCrc(kind, data) != BinaryPrimitives.ReadUInt32BigEndian(chunks[(8 + length)..]))
                throw new InvalidDataException("Damaged PNG chunk (CRC mismatch).");
            chunks = chunks[(12 + length)..];

            if (kind.SequenceEqual("IHDR"u8))
            {
                if (width != 0 || length != 13)
                    throw new InvalidDataException("Invalid PNG header.");
                width = BinaryPrimitives.ReadInt32BigEndian(data);
                height = BinaryPrimitives.ReadInt32BigEndian(data[4..]);
                depth = data[8];
                color = data[9];
                if (width is <= 0 or > 65_536 || height is <= 0 or > 65_536 ||
                    (long)width * height > System.Math.Min(maxPixels, 16_777_216))
                    throw new InvalidDataException("PNG dimensions exceed the import budget.");
                if (data[10] != 0 || data[11] != 0 || data[12] > 1)
                    throw new InvalidDataException("Unsupported PNG compression, filtering or interlacing.");
                interlace = data[12] == 1;
                channels = color switch
                {
                    0 when depth is 1 or 2 or 4 or 8 or 16 => 1,
                    2 when depth is 8 or 16 => 3,
                    3 when depth is 1 or 2 or 4 or 8 => 1,
                    4 when depth is 8 or 16 => 2,
                    6 when depth is 8 or 16 => 4,
                    _ => throw new InvalidDataException("Invalid PNG color type or bit depth.")
                };
                continue;
            }
            if (width == 0)
                throw new InvalidDataException("PNG header is missing.");
            if (kind.SequenceEqual("IDAT"u8))
            {
                if (afterData >= 0 && afterData != offset || color == 3 && palette.IsEmpty)
                    throw new InvalidDataException("Unexpected PNG image data or missing palette.");
                if (firstData < 0)
                    firstData = offset;
                afterData = png.Length - chunks.Length;
                dataBytes += length;
                continue;
            }
            if (kind.SequenceEqual("PLTE"u8))
            {
                if (firstData >= 0 || !palette.IsEmpty || !transparency.IsEmpty || color is 0 or 4 ||
                    length is < 3 or > 768 || length % 3 != 0 || color == 3 && length / 3 > (1 << depth))
                    throw new InvalidDataException("Invalid PNG palette.");
                palette = data;
            }
            else if (kind.SequenceEqual("tRNS"u8))
            {
                if (firstData >= 0 || !transparency.IsEmpty || color is 4 or 6 || color == 0 && length != 2 ||
                    color == 2 && length != 6 || color == 3 && (length == 0 || length > palette.Length / 3))
                    throw new InvalidDataException("Invalid PNG transparency key.");
                transparency = data;
            }
            else if (kind.SequenceEqual("IEND"u8))
            {
                if (!chunks.IsEmpty || length != 0 || dataBytes == 0)
                    throw new InvalidDataException("Invalid end of PNG data.");
                using var compressed = OpenData(png, firstData, afterData, dataBytes);
                using var decoded = new ZLibStream(compressed, CompressionMode.Decompress);
                var pixels = new uint[width * height];
                try
                {
                    foreach (var pass in interlace ? Adam7Passes : SinglePass)
                        DecodePass(decoded, pixels, width, height, pass, channels, depth, color, palette, transparency);
                    if (decoded.ReadByte() != -1)
                        throw new InvalidDataException("Unexpected extra image rows in PNG.");
                }
                catch (EndOfStreamException error)
                {
                    throw new InvalidDataException("Truncated PNG scanline.", error);
                }
                return (width, height, pixels);
            }
            else if ((kind[0] & 32) == 0)
                throw new InvalidDataException("Unsupported critical PNG chunk.");
        }
        throw new InvalidDataException("Missing end of PNG image.");
    }

    // A single IDAT can be decoded directly from the source. For split IDATs, gather
    // only the validated payloads once without repeatedly growing a large buffer.
    private static MemoryStream OpenData(byte[] png, int first, int end, int bytes)
    {
        if (end - first == bytes + 12)
            return new MemoryStream(png, first + 8, bytes, writable: false);
        byte[] payload = new byte[bytes];
        int position = 0;
        while (first < end)
        {
            int length = BinaryPrimitives.ReadInt32BigEndian(png.AsSpan(first));
            Buffer.BlockCopy(png, first + 8, payload, position, length);
            first += length + 12;
            position += length;
        }
        return new MemoryStream(payload, writable: false);
    }

    private static readonly (int X, int Y, int DX, int DY)[] SinglePass = [(0, 0, 1, 1)];
    private static readonly (int X, int Y, int DX, int DY)[] Adam7Passes =
    [
        (0, 0, 8, 8), (4, 0, 8, 8), (0, 4, 4, 8), (2, 0, 4, 4),
        (0, 2, 2, 4), (1, 0, 2, 2), (0, 1, 1, 2)
    ];

    private static void DecodePass(Stream input, uint[] pixels, int width, int height,
        (int X, int Y, int DX, int DY) pass, int channels, int depth, int color,
        ReadOnlySpan<byte> palette, ReadOnlySpan<byte> transparency)
    {
        if (pass.X >= width || pass.Y >= height)
            return;
        int samples = (width - pass.X + pass.DX - 1) / pass.DX;
        int stride = (samples * channels * depth + 7) / 8;
        int step = (channels * depth + 7) / 8;
        var previous = new byte[stride];
        var row = new byte[stride];
        for (int y = pass.Y; y < height; y += pass.DY)
        {
            int filter = input.ReadByte();
            if (filter is < 0 or > 4)
                throw new InvalidDataException("Invalid or missing PNG scanline filter.");
            input.ReadExactly(row);
            for (int i = 0; filter != 0 && i < stride; i++)
            {
                int left = i < step ? 0 : row[i - step];
                int above = previous[i];
                int predictor = filter switch
                {
                    1 => left,
                    2 => above,
                    3 => (left + above) / 2,
                    _ => Paeth(left, above, i < step ? 0 : previous[i - step])
                };
                row[i] = unchecked((byte)(row[i] + predictor));
            }

            for (int i = 0; i < samples; i++)
                pixels[y * width + pass.X + i * pass.DX] = ReadPixel(row, i * channels, depth, color, palette, transparency);
            (row, previous) = (previous, row);
        }
    }

    private static int Paeth(int a, int b, int c)
    {
        int p = a + b - c;
        int da = System.Math.Abs(p - a), db = System.Math.Abs(p - b), dc = System.Math.Abs(p - c);
        return da <= db && da <= dc ? a : db <= dc ? b : c;
    }

    private static int Sample(ReadOnlySpan<byte> row, int index, int depth)
    {
        if (depth == 8)
            return row[index];
        if (depth == 16)
            return BinaryPrimitives.ReadUInt16BigEndian(row[(index * 2)..]);
        int bit = index * depth;
        return row[bit / 8] >> (8 - depth - bit % 8) & ((1 << depth) - 1);
    }

    private static uint ReadPixel(ReadOnlySpan<byte> row, int index, int depth, int color,
        ReadOnlySpan<byte> palette, ReadOnlySpan<byte> transparency)
    {
        int r = Sample(row, index, depth);
        if (color == 3)
        {
            if (r >= palette.Length / 3)
                throw new InvalidDataException("PNG palette index out of range.");
            int alpha = r < transparency.Length ? transparency[r] : 255;
            return (uint)(alpha << 24 | palette[3 * r] << 16 | palette[3 * r + 1] << 8 | palette[3 * r + 2]);
        }

        bool gray = color is 0 or 4;
        int g = gray ? r : Sample(row, index + 1, depth);
        int b = gray ? r : Sample(row, index + 2, depth);
        int max = (1 << depth) - 1;
        int a = color is 4 or 6 ? Sample(row, index + (gray ? 1 : 3), depth) : max;
        if (!transparency.IsEmpty && r == BinaryPrimitives.ReadUInt16BigEndian(transparency) &&
            (gray || g == BinaryPrimitives.ReadUInt16BigEndian(transparency[2..]) &&
                     b == BinaryPrimitives.ReadUInt16BigEndian(transparency[4..])))
            a = 0;
        if (depth != 8)
        {
            r = (r * 255 + max / 2) / max;
            g = (g * 255 + max / 2) / max;
            b = (b * 255 + max / 2) / max;
            a = (a * 255 + max / 2) / max;
        }
        return (uint)(a << 24 | r << 16 | g << 8 | b);
    }
}
