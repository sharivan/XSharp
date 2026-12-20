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

public sealed class X2CrystalSnailAtlasTests
{
    [Fact]
    public void VerifyAllBodyShellAndCrystalCuts()
    {
        using var stream = typeof(CrystalSnailAtlas).Assembly.GetManifestResourceStream("XSharp.Bosses.X2.Assets.CrystalSnail.png");
        Assert.NotNull(stream);
        var pixels = ReadSheet(stream);
        var texture = new Mock<ITexture>();
        texture.SetupGet(t => t.Width).Returns(910);
        texture.SetupGet(t => t.Height).Returns(570);
        var pinned = GCHandle.Alloc(pixels, GCHandleType.Pinned);
        try
        {
            texture.Setup(t => t.LockRectangle(false)).Returns(new DataRectangle(pinned.AddrOfPinnedObject(), 910 * 4));
            typeof(CrystalSnailAtlas).GetMethod("PrepareCrops", BindingFlags.Static | BindingFlags.NonPublic)!
                .Invoke(null, [texture.Object]);
            texture.Verify(t => t.UnlockRectangle(), Times.Once());
        }
        finally { pinned.Free(); }

        using var actual = new MemoryStream();
        using var writer = new BinaryWriter(actual);
        foreach (var cut in Enumerable.Range(0, 52).Select(CrystalSnailAtlas.Body)
            .Concat(Enumerable.Range(0, 20).Select(CrystalSnailAtlas.Shot)))
        {
            Assert.InRange(cut.X, 0, 910 - cut.Width);
            Assert.InRange(cut.Y, 0, 570 - cut.Height);
            writer.Write(cut.Width);
            writer.Write(cut.Height);
            writer.Write(cut.HotspotX);
            writer.Write(cut.HotspotY);
            WritePixels(cut);
        }

        // Includes five poses with tiles completed from the supplied sheet. See Art.md.
        Assert.Equal("448713193BAF136FC09EEAD3AFA6076A1B6669FD6BC3DD3522370556CB2DF063",
            Convert.ToHexString(SHA256.HashData(actual.ToArray())));

        void WritePixels(CrystalSnailAtlas.Cut cut)
        {
            for (int y = cut.Y; y < cut.Y + cut.Height; y++)
                for (int x = cut.X; x < cut.X + cut.Width; x++)
                {
                    int i = 4 * (910 * y + x);
                    int rgb = pixels[i] << 16 | pixels[i + 1] << 8 | pixels[i + 2];
                    writer.Write(rgb is 0x5C8BB1 or 0x887870 ? 0 : rgb);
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
                Assert.Equal(910, BinaryPrimitives.ReadInt32BigEndian(chunk));
                Assert.Equal(570, BinaryPrimitives.ReadInt32BigEndian(chunk.AsSpan(4)));
                Assert.Equal(6, chunk[9]);
            }
            if (header[4..].SequenceEqual("IDAT"u8)) data.Write(chunk);
            if (header[4..].SequenceEqual("IEND"u8)) break;
        }

        const int stride = 910 * 4;
        byte[] rgba = new byte[570 * stride];
        data.Position = 0;
        using var decoded = new ZLibStream(data, CompressionMode.Decompress);
        for (int row = 0; row < rgba.Length; row += stride)
        {
            int filter = decoded.ReadByte();
            Assert.InRange(filter, 1, 3);
            decoded.ReadExactly(rgba.AsSpan(row, stride));
            for (int i = row; i < row + stride; i++)
            {
                int left = i < row + 4 ? 0 : rgba[i - 4];
                int up = row == 0 ? 0 : rgba[i - stride];
                int delta = filter == 1 ? left : filter == 2 ? up : (left + up) / 2;
                rgba[i] = unchecked((byte)(rgba[i] + delta));
            }
        }
        return rgba;
    }

    [Fact]
    public void CheckTwoHundredAndFiftySixAgesPerSelectorAgainstSourceScripts()
    {
        using var actual = new MemoryStream();
        for (int group = 0; group < 3; group++)
        {
            int count = group == 0 ? 25 : group == 1 ? 3 : 6;
            for (int script = 0; script < count; script++)
                for (int age = 0; age < 256; age++)
                {
                    int pose = group == 2 ? CrystalSnailAnimation.Shot(script, age)
                        : CrystalSnailAnimation.Pose(group == 1, script, age);
                    actual.WriteByte((byte)pose);
                    actual.WriteByte(group == 2 ? (byte)0 : CrystalSnailAnimation.Flags(group == 1, script, age));
                }
        }
        Assert.Equal("268077E15351BD45C7F356B96CC5E8CE72E35C4AF1A889367BC6A57B91F30CAA",
            Convert.ToHexString(SHA256.HashData(actual.ToArray())));
    }
}
