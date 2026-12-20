using System.Buffers.Binary;
using System.IO.Compression;
using System.Security.Cryptography;
using XSharp.Bosses.X2;
using Xunit;

namespace XSharp.Tests;

public sealed class X2WheelGatorAtlasTests
{
    [Fact]
    public void AllCutsAndHotspotsMatchTheFiftyFourSourceAssemblies()
    {
        using var source = typeof(WheelGatorAtlas).Assembly.GetManifestResourceStream("XSharp.Bosses.X2.Assets.WheelGator.png");
        Assert.NotNull(source);
        var pixels = ReadSheet(source);

        using var actual = new MemoryStream();
        using var writer = new BinaryWriter(actual);
        for (int pose = 0; pose < 54; pose++)
        {
            var cut = WheelGatorAtlas.Body(pose);
            Assert.InRange(cut.X, 0, 1051 - cut.Width);
            Assert.InRange(cut.Y, 0, 402 - cut.Height);
            writer.Write(cut.Width);
            writer.Write(cut.Height);
            writer.Write(cut.HotspotX);
            writer.Write(cut.HotspotY);
            for (int y = cut.Y; y < cut.Y + cut.Height; y++)
                for (int x = cut.X; x < cut.X + cut.Width; x++)
                {
                    int rgb = pixels[1051 * y + x];
                    writer.Write(rgb is 0x3260A6 or 0x93BBEC ? 0 : rgb);
                }
        }
        Assert.Equal("8452EBBDEF380EA36A6755F1DFC6609FECD47E94A2E5C042FF5FBC7DDAC2B88E",
            Convert.ToHexString(SHA256.HashData(actual.ToArray())));
    }

    // The supplied sheet is an indexed PNG with unfiltered rows.
    private static int[] ReadSheet(Stream source)
    {
        using var data = new MemoryStream();
        Span<byte> header = stackalloc byte[8];
        source.ReadExactly(header);
        int[] palette = new int[256];
        while (true)
        {
            source.ReadExactly(header);
            int length = BinaryPrimitives.ReadInt32BigEndian(header);
            byte[] chunk = new byte[length];
            source.ReadExactly(chunk);
            source.ReadExactly(header[..4]);
            if (header[4..].SequenceEqual("IHDR"u8))
            {
                Assert.Equal(1051, BinaryPrimitives.ReadInt32BigEndian(chunk));
                Assert.Equal(402, BinaryPrimitives.ReadInt32BigEndian(chunk.AsSpan(4)));
                Assert.Equal(8, chunk[8]);
                Assert.Equal(3, chunk[9]);
            }
            if (header[4..].SequenceEqual("PLTE"u8))
                for (int i = 0; i < length; i += 3)
                    palette[i / 3] = chunk[i] << 16 | chunk[i + 1] << 8 | chunk[i + 2];
            if (header[4..].SequenceEqual("IDAT"u8)) data.Write(chunk);
            if (header[4..].SequenceEqual("IEND"u8)) break;
        }

        int[] rgb = new int[402 * 1051];
        byte[] row = new byte[1051];
        data.Position = 0;
        using var decoded = new ZLibStream(data, CompressionMode.Decompress);
        for (int start = 0; start < rgb.Length; start += row.Length)
        {
            Assert.Equal(0, decoded.ReadByte());
            decoded.ReadExactly(row);
            for (int x = 0; x < row.Length; x++)
                rgb[start + x] = palette[row[x]];
        }
        return rgb;
    }

    [Fact]
    public void AllSelectorsMatchSourceDurationsFlagsAndSignedLoopLinks()
    {
        using var actual = new MemoryStream();
        foreach (int group in new[] { 0x61, 0x62 })
        {
            int count = group == 0x61 ? 19 : 3;
            for (int script = 0; script < count; script++)
                for (int age = 0; age < 512; age++)
                {
                    actual.WriteByte((byte)WheelGatorAnimation.Pose(group, script, age));
                    actual.WriteByte(WheelGatorAnimation.Flags(group, script, age));
                }
        }
        Assert.Equal("B03AB343FE0C3E116324917E725A187454018BF0DA2BCE5AF9E715BFA79DEBCA",
            Convert.ToHexString(SHA256.HashData(actual.ToArray())));
    }
}
