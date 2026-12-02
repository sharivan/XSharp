namespace XSharp.Tools.Enemies;

public sealed record DecompressedGraphics(byte[] Bytes, int ConsumedBytes);
public readonly record struct Rgba(byte R, byte G, byte B, byte A);

public static class GraphicsDecoder
{
    /// <summary>Bounded RLE/LZ decoding, preserving partial final tiles present in some original streams.</summary>
    public static DecompressedGraphics Decompress(byte[] data, int offset, int size, string game)
    {
        if (game is not ("x1" or "x2" or "x3"))
            throw new ArgumentOutOfRangeException(nameof(game));
        if (size is <= 0 or > 0x20000 || (game == "x1" && size % 8 != 0))
            throw new InvalidDataException($"Invalid graphics size {size}.");
        int start = offset;
        var output = new List<byte>(size);
        byte Next()
        {
            if ((uint) offset >= data.Length)
                throw new InvalidDataException("Truncated graphics stream.");
            return data[offset++];
        }
        if (game == "x1")
        {
            for (int block = 0; block < size / 8; block++)
            {
                byte control = Next(), repeated = Next();
                for (int bit = 7; bit >= 0; bit--)
                    output.Add((control & (1 << bit)) != 0 ? Next() : repeated);
            }
        }
        else
        {
            while (output.Count < size)
            {
                int control = Next();
                for (int bit = 7; bit >= 0 && output.Count < size; bit--)
                {
                    if ((control & (1 << bit)) == 0)
                        output.Add(Next());
                    else
                    {
                        int first = Next(), length = first >> 2, distance = ((first & 3) << 8) | Next();
                        if (length == 0 || distance == 0 || distance > output.Count || output.Count + length > size)
                            throw new InvalidDataException("Invalid graphics back-reference.");
                        for (int index = 0; index < length; index++)
                            output.Add(output[output.Count - distance]);
                    }
                }
            }
        }
        return new(output.ToArray(), offset - start);
    }

    public static byte[][] Tiles4Bpp(byte[] raw)
    {
        if (raw.Length % 32 != 0)
            throw new InvalidDataException("Partial SNES tile.");
        var tiles = new byte[raw.Length / 32][];
        for (int index = 0; index < tiles.Length; index++)
        {
            var tile = new byte[64];
            int offset = index * 32;
            for (int y = 0; y < 8; y++)
                for (int x = 0; x < 8; x++)
                    for (int plane = 0; plane < 4; plane++)
                        tile[y * 8 + x] |= (byte) (((raw[offset + (plane / 2) * 16 + y * 2 + plane % 2] >> (7 - x)) & 1) << plane);
            tiles[index] = tile;
        }
        return tiles;
    }

    public static Rgba[] Palette(byte[] raw)
    {
        if (raw.Length != 32)
            throw new InvalidDataException("A sprite palette requires sixteen BGR555 colors.");
        return Enumerable.Range(0, 16).Select(index =>
        {
            int value = raw[index * 2] | (raw[index * 2 + 1] << 8);
            return new Rgba((byte) ((value & 31) * 8), (byte) (((value >> 5) & 31) * 8),
                (byte) (((value >> 10) & 31) * 8), index == 0 ? (byte) 0 : (byte) 255);
        }).ToArray();
    }
}
