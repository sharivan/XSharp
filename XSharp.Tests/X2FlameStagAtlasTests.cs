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

public sealed class X2FlameStagAtlasTests
{
    [Fact]
    public void EmbeddedCropsAndPivotsMatchAllEncounterAssemblies()
    {
        using var stream = typeof(FlameStagAtlas).Assembly.GetManifestResourceStream("XSharp.Bosses.X2.Assets.FlameStag.png");
        Assert.NotNull(stream);
        var pixels = ReadSheet(stream);
        var texture = new Mock<ITexture>();
        texture.SetupGet(t => t.Width).Returns(960);
        texture.SetupGet(t => t.Height).Returns(915);
        var pinned = GCHandle.Alloc(pixels, GCHandleType.Pinned);
        try
        {
            texture.Setup(t => t.LockRectangle(false)).Returns(new DataRectangle(pinned.AddrOfPinnedObject(), 960 * 4));
            typeof(FlameStagAtlas).GetMethod("PrepareCrops", BindingFlags.Static | BindingFlags.NonPublic)!
                .Invoke(null, [texture.Object]);
            texture.Verify(t => t.UnlockRectangle(), Times.Once());
        }
        finally { pinned.Free(); }

        using var actual = new MemoryStream();
        using var writer = new BinaryWriter(actual);
        foreach (var cut in Enumerable.Range(0, 58).Select(FlameStagAtlas.Body)
                     .Concat(Enumerable.Range(0, 43).Select(FlameStagAtlas.Effect)))
        {
            Assert.InRange(cut.X, 0, 960 - cut.Width);
            Assert.InRange(cut.Y, 0, 915 - cut.Height);
            writer.Write(cut.Width);
            writer.Write(cut.Height);
            writer.Write(cut.HotspotX);
            writer.Write(cut.HotspotY);
            for (int y = cut.Y; y < cut.Y + cut.Height; y++)
                for (int x = cut.X; x < cut.X + cut.Width; x++)
                {
                    int index = 4 * (960 * y + x);
                    int color = pixels[index] << 16 | pixels[index + 1] << 8 | pixels[index + 2];
                    writer.Write(color == 0x5C8BB1 ? 0 : color);
                }
        }

        // Native $0D:9C98 and $0D:9D76 assemblies. See docs/bosses/review/flame-stag/Art.md.
        Assert.Equal("A8FB2D2DA699BC6F69D991E02570E826000675C3DD14C95D9890577673C556E7",
            Convert.ToHexString(SHA256.HashData(actual.ToArray())));
    }

    // This linked project sheet uses PNG Sub and Up filters, unlike the unfiltered extractor fixtures.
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
                Assert.Equal(960, BinaryPrimitives.ReadInt32BigEndian(chunk));
                Assert.Equal(915, BinaryPrimitives.ReadInt32BigEndian(chunk.AsSpan(4)));
                Assert.Equal(6, chunk[9]);
            }
            if (header[4..].SequenceEqual("IDAT"u8)) data.Write(chunk);
            if (header[4..].SequenceEqual("IEND"u8)) break;
        }

        const int stride = 960 * 4;
        byte[] result = new byte[915 * stride];
        data.Position = 0;
        using var decoded = new ZLibStream(data, CompressionMode.Decompress);
        for (int row = 0; row < result.Length; row += stride)
        {
            int filter = decoded.ReadByte();
            Assert.InRange(filter, 1, 2);
            decoded.ReadExactly(result.AsSpan(row, stride));
            int step = filter == 1 ? 4 : stride;
            int start = filter == 1 ? row + 4 : System.Math.Max(stride, row);
            for (int i = start; i < row + stride; i++)
                result[i] = unchecked((byte)(result[i] + result[i - step]));
        }
        return result;
    }
}
