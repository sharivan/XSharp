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

public sealed class X2WireSpongeAtlasTests
{
    [Fact]
    public void EmbeddedCropsAndPivotsMatchAllEncounterAssemblies()
    {
        using var stream = typeof(WireSpongeAtlas).Assembly.GetManifestResourceStream("XSharp.Bosses.X2.Assets.WireSponge.png");
        Assert.NotNull(stream);
        var pixels = ReadSheet(stream);
        var texture = new Mock<ITexture>();
        texture.SetupGet(t => t.Width).Returns(1105);
        texture.SetupGet(t => t.Height).Returns(950);
        var pinned = GCHandle.Alloc(pixels, GCHandleType.Pinned);
        try
        {
            texture.Setup(t => t.LockRectangle(false)).Returns(new DataRectangle(pinned.AddrOfPinnedObject(), 1105 * 4));
            typeof(WireSpongeAtlas).GetMethod("PrepareCrops", BindingFlags.Static | BindingFlags.NonPublic)!
                .Invoke(null, [texture.Object]);
            texture.Verify(t => t.UnlockRectangle(), Times.Once());
        }
        finally { pinned.Free(); }

        using var actual = new MemoryStream();
        using var writer = new BinaryWriter(actual);
        foreach (var cut in Enumerable.Range(0, 113).Select(WireSpongeAtlas.Body))
        {
            Assert.InRange(cut.X, 0, 1105 - cut.Width);
            Assert.InRange(cut.Y, 0, 950 - cut.Height);
            writer.Write(cut.Width);
            writer.Write(cut.Height);
            writer.Write(cut.HotspotX);
            writer.Write(cut.HotspotY);
            for (int y = cut.Y; y < cut.Y + cut.Height; y++)
                for (int x = cut.X; x < cut.X + cut.Width; x++)
                {
                    int index = 4 * (1105 * y + x);
                    int color = pixels[index] << 16 | pixels[index + 1] << 8 | pixels[index + 2];
                    writer.Write(color is 0x5C8BB1 or 0x607070 ? 0 : color);
                }
        }

        // Native $0D:94EE assemblies. See docs/bosses/review/wire-sponge/Art.md.
        Assert.Equal("5FCCB8D9F2A26CCE7DB753677536DDF573C4AEFF2C74EB282BE6426491911A60",
            Convert.ToHexString(SHA256.HashData(actual.ToArray())));
    }

    [Fact]
    public void ChargeTracksScreenRowsAndSaturatesOnlyRedOnBothPoses()
    {
        using var stream = typeof(WireSpongeAtlas).Assembly.GetManifestResourceStream("XSharp.Bosses.X2.Assets.WireSponge.png");
        Assert.NotNull(stream);
        var pixels = ReadSheet(stream);
        var expected = (byte[])pixels.Clone();
        var texture = new Mock<ITexture>();
        texture.SetupGet(t => t.Width).Returns(1105);
        texture.SetupGet(t => t.Height).Returns(950);
        int frame = 0;
        var pinned = GCHandle.Alloc(pixels, GCHandleType.Pinned);
        try
        {
            texture.Setup(t => t.LockRectangle(false)).Returns(new DataRectangle(pinned.AddrOfPinnedObject(), 1105 * 4));
            typeof(WireSpongeAtlas).GetMethod("BuildCharge", BindingFlags.Static | BindingFlags.NonPublic)!
                .Invoke(null, [texture.Object, (Action<WireSpongeAtlas.Cut>)VerifyFrame]);
            texture.Verify(t => t.UnlockRectangle(), Times.Exactly(104));
        }
        finally { pinned.Free(); }
        Assert.Equal(106, frame);
        Assert.Equal(0, WireSpongeAtlas.ChargeFrame(34, 150, 72));
        Assert.Equal(54, WireSpongeAtlas.ChargeFrame(34, 150, 12));
        Assert.Equal(55, WireSpongeAtlas.ChargeFrame(35, 150, 72));
        Assert.Equal(105, WireSpongeAtlas.ChargeFrame(35, 150, 12));

        void VerifyFrame(WireSpongeAtlas.Cut cut)
        {
            int pose = frame < 55 ? 34 : 35;
            Assert.Equal(WireSpongeAtlas.Body(pose), cut);
            int redRows = pose == 34 ? frame : frame - 55;
            // Screen origin 169 gives a bottom edge at 194 on both cuts.
            Assert.Equal(frame, WireSpongeAtlas.ChargeFrame(pose, 169, 68 - redRows));
            Assert.Equal(frame, WireSpongeAtlas.ChargeFrame(pose, 170, 69 - redRows));
            if (redRows > 0)
            {
                int row = cut.Y + cut.Height - redRows;
                for (int x = cut.X; x < cut.X + cut.Width; ++x)
                {
                    int i = 4 * (row * 1105 + x);
                    int rgb = expected[i] << 16 | expected[i + 1] << 8 | expected[i + 2];
                    if (rgb is not (0x5C8BB1 or 0x607070))
                        expected[i] = (byte)System.Math.Min(248, expected[i] + 96);
                }
            }

            for (int y = cut.Y; y < cut.Y + cut.Height; ++y)
            {
                int start = 4 * (y * 1105 + cut.X);
                Assert.True(expected.AsSpan(start, 4 * cut.Width).SequenceEqual(pixels.AsSpan(start, 4 * cut.Width)));
            }
            ++frame;
        }
    }

    // This linked project sheet uses PNG Sub, Up and Average filters, unlike the unfiltered extractor fixtures.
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
                Assert.Equal(1105, BinaryPrimitives.ReadInt32BigEndian(chunk));
                Assert.Equal(950, BinaryPrimitives.ReadInt32BigEndian(chunk.AsSpan(4)));
                Assert.Equal(6, chunk[9]);
            }
            if (header[4..].SequenceEqual("IDAT"u8)) data.Write(chunk);
            if (header[4..].SequenceEqual("IEND"u8)) break;
        }

        const int stride = 1105 * 4;
        byte[] result = new byte[950 * stride];
        data.Position = 0;
        using var decoded = new ZLibStream(data, CompressionMode.Decompress);
        for (int row = 0; row < result.Length; row += stride)
        {
            int filter = decoded.ReadByte();
            Assert.InRange(filter, 1, 3);
            decoded.ReadExactly(result.AsSpan(row, stride));
            for (int i = row; i < row + stride; i++)
            {
                int left = i >= row + 4 ? result[i - 4] : 0;
                int above = row > 0 ? result[i - stride] : 0;
                int predictor = filter == 1 ? left : filter == 2 ? above : (left + above) >> 1;
                result[i] = unchecked((byte)(result[i] + predictor));
            }
        }
        return result;
    }
}
