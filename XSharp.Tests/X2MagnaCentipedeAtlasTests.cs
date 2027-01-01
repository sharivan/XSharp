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

[Collection("Engine singleton")]
public sealed class X2MagnaCentipedeTeleportTests
{
    [Fact]
    public void ArrivalDisplaysEveryOtherSampleBeforeSwitchingBackToBody()
    {
        using var stage = new PackagedStage(true, keepFrames: true);
        stage.LoadX2(5, 0, levelTest: true);
        var boss = Assert.Single(stage.Game.Entities.OfType<MagnaCentipede>());
        for (int i = 0; i < 300; i++) stage.Tick();
        boss.Origin = stage.Game.Camera.LeftTop + (180, 96);
        boss.Spawn();
        for (int i = 0; i < 10 && boss.Control.State == MagnaCentipedeState.Inactive; i++) stage.Tick();
        for (int i = 60; i >= 0; i -= 2)
        {
            Assert.Equal(MagnaCentipedeState.Arriving, boss.Control.State);
            Assert.True(boss.Visible);
            Assert.Equal(101 + i, boss.CurrentAnimation.CurrentFrame);
            Assert.Equal(1, boss.CurrentAnimation.Scale.Floor());
            Assert.Null(boss.CurrentAnimation.VerticalScale);
            stage.Tick();
        }
        Assert.Equal(MagnaCentipedeState.Waiting, boss.Control.State);
        Assert.InRange(boss.CurrentAnimation.CurrentFrame, 0, 98);
    }

    [Fact]
    public void BothPosesMatchAllCx4OutputsAfterAssembly()
    {
        using var stage = new PackagedStage(true, keepFrames: true);
        stage.LoadX2(5, 0, levelTest: true);
        var frames = stage.Game.GetSpriteSheetByName(MagnaCentipedeAtlas.Sheet).GetFrameSequence("Body");
        Assert.Equal(101 + 2 * 61, frames.Count);
        using var hash = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        for (int i = 101; i < frames.Count; i++)
        {
            var frame = frames[i];
            Assert.Equal((-7, -35), (frame.BoundingBox.Left.Floor(), frame.BoundingBox.Top.Floor()));
            var texture = Assert.IsType<LevelReaderTests.MemoryTexture>(frame.Texture);
            for (int y = 0; y < 56; y++) hash.AppendData(texture.Bytes, y * texture.Pitch, 40);
        }
        // test_x2_centipede_teleport executes $0B on both packed inputs
        // and follows the actual eleven/eight object records of group $42.
        Assert.Equal("A01620A92AEA6B466846A8B6E59D16D806D93786FCD3FF6F060EAA65A4ED7FEF",
            Convert.ToHexString(hash.GetHashAndReset()));
    }
}

public sealed class X2MagnaCentipedeAtlasTests
{
    [Fact]
    public void VerifyAllBodyTailAndShotCuts()
    {
        using var stream = typeof(MagnaCentipedeAtlas).Assembly.GetManifestResourceStream("XSharp.Bosses.X2.Assets.MagnaCentipede.png");
        Assert.NotNull(stream);
        var pixels = ReadSheet(stream);
        var texture = new Mock<ITexture>();
        texture.SetupGet(t => t.Width).Returns(850);
        texture.SetupGet(t => t.Height).Returns(1070);
        var pinned = GCHandle.Alloc(pixels, GCHandleType.Pinned);
        try
        {
            texture.Setup(t => t.LockRectangle(false)).Returns(new DataRectangle(pinned.AddrOfPinnedObject(), 850 * 4));
            typeof(MagnaCentipedeAtlas).GetMethod("PrepareCrops", BindingFlags.Static | BindingFlags.NonPublic)!
                .Invoke(null, [texture.Object]);
            texture.Verify(t => t.UnlockRectangle(), Times.Once());
        }
        finally { pinned.Free(); }

        using var actual = new MemoryStream();
        using var writer = new BinaryWriter(actual);
        foreach (var cut in Enumerable.Range(0, 101).Select(MagnaCentipedeAtlas.Body))
        {
            Assert.InRange(cut.X, 0, 850 - cut.Width);
            Assert.InRange(cut.Y, 0, 1070 - cut.Height);
            writer.Write(cut.Width);
            writer.Write(cut.Height);
            writer.Write(cut.HotspotX);
            writer.Write(cut.HotspotY);
            WritePixels(cut);
        }

        // Active $3F assemblies plus the supplied $42 source images. See Art.md.
        Assert.Equal("728BE829FB08CA967880BB8F3434665FEAB2A685AC165A49677145A1CDD3CEC8",
            Convert.ToHexString(SHA256.HashData(actual.ToArray())));

        void WritePixels(MagnaCentipedeAtlas.Cut cut)
        {
            for (int y = cut.Y; y < cut.Y + cut.Height; y++)
                for (int x = cut.X; x < cut.X + cut.Width; x++)
                {
                    int i = 4 * (850 * y + x);
                    int rgb = pixels[i] << 16 | pixels[i + 1] << 8 | pixels[i + 2];
                    writer.Write(rgb is 0x5C8BB1 or 0x687868 ? 0 : rgb);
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
                Assert.Equal(850, BinaryPrimitives.ReadInt32BigEndian(chunk));
                Assert.Equal(1070, BinaryPrimitives.ReadInt32BigEndian(chunk.AsSpan(4)));
                Assert.Equal(6, chunk[9]);
            }
            if (header[4..].SequenceEqual("IDAT"u8)) data.Write(chunk);
            if (header[4..].SequenceEqual("IEND"u8)) break;
        }

        const int stride = 850 * 4;
        byte[] rgba = new byte[1070 * stride];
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
        foreach (int group in new[] { 0x3F, 0x42 })
        {
            int count = group == 0x3F ? 51 : 2;
            for (int script = 0; script < count; script++)
                for (int age = 0; age < 256; age++)
                {
                    actual.WriteByte((byte)MagnaCentipedeAnimation.Pose(group, script, age));
                    actual.WriteByte(MagnaCentipedeAnimation.Flags(group, script, age));
                }
        }
        Assert.Equal("E169E4612A16201F64307A802C828CE99DDA19363C38BF2E0C5DEA78259C1C13",
            Convert.ToHexString(SHA256.HashData(actual.ToArray())));
    }
}
