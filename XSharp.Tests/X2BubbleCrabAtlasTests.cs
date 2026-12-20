using System.Buffers.Binary;
using System.IO.Compression;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using Moq;
using XSharp.Bosses.X2;
using XSharp.Graphics;
using Xunit;

namespace XSharp.Tests;

public sealed class X2BubbleCrabAtlasTests
{
    [Fact]
    public void AllSixtyThreePosesMatchX2AssembliesAndBarrierRetainsItsSourceRows()
    {
        using var stream = typeof(BubbleCrabAtlas).Assembly.GetManifestResourceStream("XSharp.Bosses.X2.Assets.BubbleCrab.png");
        Assert.NotNull(stream);
        var pixels = ReadSheet(stream);
        var texture = new Mock<ITexture>();
        texture.SetupGet(t => t.Width).Returns(1065);
        texture.SetupGet(t => t.Height).Returns(360);
        var pinned = GCHandle.Alloc(pixels, GCHandleType.Pinned);
        try
        {
            texture.Setup(t => t.LockRectangle(false)).Returns(new DataRectangle(pinned.AddrOfPinnedObject(), 1065 * 4));
            typeof(BubbleCrabAtlas).GetMethod("PrepareCrops", BindingFlags.Static | BindingFlags.NonPublic)!
                .Invoke(null, [texture.Object]);
            texture.Verify(t => t.UnlockRectangle(), Times.Once());
        }
        finally { pinned.Free(); }

        using var actual = new MemoryStream();
        using var writer = new BinaryWriter(actual);
        foreach (var cut in Enumerable.Range(0, 63).Select(BubbleCrabAtlas.Body))
        {
            Assert.InRange(cut.X, 0, 1065 - cut.Width);
            Assert.InRange(cut.Y, 0, 360 - cut.Height);
            writer.Write(cut.Width);
            writer.Write(cut.Height);
            writer.Write(cut.HotspotX);
            writer.Write(cut.HotspotY);
            WritePixels(cut);
        }

        // $0D:9167 and graphics $31. See docs/bosses/review/bubble-crab/Art.md.
        Assert.Equal("7862D6E8D116C4A16B2F50CCAE4760A21CA75B6DC3116F7CCD74559AFF000E1C",
            Convert.ToHexString(SHA256.HashData(actual.ToArray())));
        actual.SetLength(0);
        var shield = BubbleCrabAtlas.Barrier;
        Assert.Equal((56, 56, 28, 28), (shield.Width, shield.Height, shield.HotspotX, shield.HotspotY));
        Assert.NotEqual(BubbleCrabAtlas.BarrierPalette(false), BubbleCrabAtlas.BarrierPalette(true));
        WritePixels(shield);
        Assert.Equal("6682037A36B3C562B41A7F6AB830287298E32AE22D425872D5A4664733F08B3B",
            Convert.ToHexString(SHA256.HashData(actual.ToArray())));

        void WritePixels(BubbleCrabAtlas.Cut cut)
        {
            for (int y = cut.Y; y < cut.Y + cut.Height; y++)
                for (int x = cut.X; x < cut.X + cut.Width; x++)
                {
                    int i = 4 * (1065 * y + x);
                    writer.Write(pixels[i] << 16 | pixels[i + 1] << 8 | pixels[i + 2]);
                }
        }
    }

    private static byte[] ReadSheet(Stream source)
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
                Assert.Equal(1065, BinaryPrimitives.ReadInt32BigEndian(chunk));
                Assert.Equal(360, BinaryPrimitives.ReadInt32BigEndian(chunk.AsSpan(4)));
                Assert.Equal(6, chunk[9]);
            }
            if (header[4..].SequenceEqual("IDAT"u8)) data.Write(chunk);
            if (header[4..].SequenceEqual("IEND"u8)) break;
        }

        const int stride = 1065 * 4;
        byte[] rgba = new byte[360 * stride];
        data.Position = 0;
        using var decoded = new ZLibStream(data, CompressionMode.Decompress);
        for (int row = 0; row < rgba.Length; row += stride)
        {
            Assert.Equal(1, decoded.ReadByte()); // PNG Sub
            decoded.ReadExactly(rgba.AsSpan(row, stride));
            for (int i = row + 4; i < row + stride; i++)
                rgba[i] = unchecked((byte)(rgba[i] + rgba[i - 4]));
        }
        return rgba;
    }
}
