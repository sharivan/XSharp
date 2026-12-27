using System.Buffers.Binary;
using System.IO.Compression;
using Xunit;

namespace XSharp.Tests;

internal static class RgbSheetReader
{
    internal static int[] Read(Stream source, int width, int height)
    {
        byte[] rgb = Decode(source, width, height, 3);
        var pixels = new int[width * height];
        for (int i = 0; i < pixels.Length; ++i)
            pixels[i] = rgb[3 * i] << 16 | rgb[3 * i + 1] << 8 | rgb[3 * i + 2];
        return pixels;
    }

    internal static byte[] ReadRgba(Stream source, int width, int height) => Decode(source, width, height, 4);

    private static byte[] Decode(Stream source, int width, int height, int channels)
    {
        using var data = new MemoryStream();
        Span<byte> header = stackalloc byte[8];
        source.ReadExactly(header);
        while (true)
        {
            source.ReadExactly(header);
            int length = BinaryPrimitives.ReadInt32BigEndian(header);
            byte[] chunk = new byte[length];
            source.ReadExactly(chunk);
            source.ReadExactly(header[..4]);
            if (header[4..].SequenceEqual("IHDR"u8))
            {
                Assert.Equal(width, BinaryPrimitives.ReadInt32BigEndian(chunk));
                Assert.Equal(height, BinaryPrimitives.ReadInt32BigEndian(chunk.AsSpan(4)));
                Assert.Equal(8, chunk[8]);
                Assert.Equal(channels == 3 ? 2 : 6, chunk[9]);
            }
            if (header[4..].SequenceEqual("IDAT"u8)) data.Write(chunk);
            if (header[4..].SequenceEqual("IEND"u8)) break;
        }

        int stride = width * channels;
        byte[] rgb = new byte[height * stride];
        data.Position = 0;
        using var decoded = new ZLibStream(data, CompressionMode.Decompress);
        for (int row = 0; row < rgb.Length; row += stride)
        {
            int filter = decoded.ReadByte();
            decoded.ReadExactly(rgb.AsSpan(row, stride));
            for (int i = row; i < row + stride; i++)
            {
                int left = i >= row + channels ? rgb[i - channels] : 0;
                int above = row > 0 ? rgb[i - stride] : 0;
                int corner = row > 0 && i >= row + channels ? rgb[i - stride - channels] : 0;
                int predictor = filter switch
                {
                    0 => 0,
                    1 => left,
                    2 => above,
                    3 => (left + above) / 2,
                    4 => Paeth(left, above, corner),
                    _ => throw new InvalidDataException()
                };
                rgb[i] = unchecked((byte)(rgb[i] + predictor));
            }
        }
        return rgb;
    }

    private static int Paeth(int a, int b, int c)
    {
        int p = a + b - c;
        int da = System.Math.Abs(p - a), db = System.Math.Abs(p - b), dc = System.Math.Abs(p - c);
        return da <= db && da <= dc ? a : db <= dc ? b : c;
    }
}
