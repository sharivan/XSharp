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

public sealed class X2MorphMothAtlasTests
{
    [Fact]
    public void EmbeddedSheetCoversEveryScriptPoseAndRetainsVerifiedPixelsAndPivots()
    {
        using var stream = typeof(MorphMothAtlas).Assembly.GetManifestResourceStream("XSharp.Bosses.X2.Assets.MorphMoth.png");
        Assert.NotNull(stream);
        var pixels = ReadSheet(stream);
        var texture = new Mock<ITexture>();
        texture.SetupGet(t => t.Width).Returns(315);
        texture.SetupGet(t => t.Height).Returns(701);
        var pinned = GCHandle.Alloc(pixels, GCHandleType.Pinned);
        try
        {
            texture.Setup(t => t.LockRectangle(false)).Returns(new DataRectangle(pinned.AddrOfPinnedObject(), 315 * 4));
            typeof(MorphMothAtlas).GetMethod("PrepareCrops", BindingFlags.Static | BindingFlags.NonPublic)!
                .Invoke(null, [texture.Object]);
            texture.Verify(t => t.UnlockRectangle(), Times.Once());
        }
        finally { pinned.Free(); }

        using var verified = new MemoryStream();
        using var writer = new BinaryWriter(verified);
        foreach (var (group, scripts, count) in new[] { (0x4E, 7, 10), (0x4F, 16, 16), (0x50, 12, 23), (0x69, 2, 5) })
        {
            Assert.NotEmpty(MorphMothAtlas.Sequence(group));
            Assert.Equal(MorphMothAtlas.Sheet, MorphMothAtlas.Palette(group));
            for (int script = 0; script < scripts; ++script)
                for (int age = 0; age < 128; ++age)
                    Assert.InRange(MorphMothAnimation.Pose(group, script, age), 0, count - 1);

            for (int pose = 0; pose < count; ++pose)
            {
                var cut = MorphMothAtlas.Body(group, pose);
                Assert.InRange(cut.X, 0, 315 - cut.Width);
                Assert.InRange(cut.Y, 0, 701 - cut.Height);
                // Keep the native reference independent of the sheet's approximate poses.
                bool exact = group is 0x4F or 0x69 || group == 0x50 && pose is <= 4 or 6 or 9 or 10 or 11 or 12 or 15;
                if (exact)
                {
                    writer.Write(cut.Width);
                    writer.Write(cut.Height);
                    writer.Write(cut.HotspotX);
                    writer.Write(cut.HotspotY);
                }
                int visible = 0;
                for (int y = cut.Y; y < cut.Y + cut.Height; ++y)
                    for (int x = cut.X; x < cut.X + cut.Width; ++x)
                    {
                        int rgb = pixels[315 * y + x];
                        if (rgb is 0x8888D8 or 0xFF00FF)
                            rgb = 0;
                        else
                            ++visible;
                        if (exact)
                            writer.Write(rgb);
                    }
                Assert.True(visible > 0);
            }
        }

        // Independently decoded X2 $4A, $4B and $73 resources. See review/morph-moth/Art.md.
        Assert.Equal("F335E6CC82F27FB615C1D8E0FB70FBBD010B102E2AB67E01F2CE8F33110BA4D2",
            Convert.ToHexString(SHA256.HashData(verified.ToArray())));
    }

    // Project sheet is 8-bit RGB, using Sub, Up and Paeth filters.
    private static int[] ReadSheet(Stream source)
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
                Assert.Equal(315, BinaryPrimitives.ReadInt32BigEndian(chunk));
                Assert.Equal(701, BinaryPrimitives.ReadInt32BigEndian(chunk.AsSpan(4)));
                Assert.Equal(2, chunk[9]);
            }
            if (header[4..].SequenceEqual("IDAT"u8)) data.Write(chunk);
            if (header[4..].SequenceEqual("IEND"u8)) break;
        }

        const int stride = 315 * 3;
        byte[] rgb = new byte[701 * stride];
        data.Position = 0;
        using var decoded = new ZLibStream(data, CompressionMode.Decompress);
        for (int row = 0; row < rgb.Length; row += stride)
        {
            int filter = decoded.ReadByte();
            decoded.ReadExactly(rgb.AsSpan(row, stride));
            for (int i = row; i < row + stride; i++)
            {
                int left = i >= row + 3 ? rgb[i - 3] : 0;
                int above = row > 0 ? rgb[i - stride] : 0;
                int corner = row > 0 && i >= row + 3 ? rgb[i - stride - 3] : 0;
                int predictor = filter switch
                {
                    1 => left,
                    2 => above,
                    4 => Paeth(left, above, corner),
                    _ => throw new InvalidDataException()
                };
                rgb[i] = unchecked((byte)(rgb[i] + predictor));
            }
        }
        var pixels = new int[315 * 701];
        for (int i = 0; i < pixels.Length; ++i)
            pixels[i] = rgb[3 * i] << 16 | rgb[3 * i + 1] << 8 | rgb[3 * i + 2];
        return pixels;
    }

    private static int Paeth(int a, int b, int c)
    {
        int p = a + b - c;
        int da = System.Math.Abs(p - a), db = System.Math.Abs(p - b), dc = System.Math.Abs(p - c);
        return da <= db && da <= dc ? a : db <= dc ? b : c;
    }
}
