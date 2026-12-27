using System.Buffers.Binary;
using Xunit;
using static XSharp.LevelEditing.Tests.AsepriteTestFile;

namespace XSharp.LevelEditing.Tests;

public sealed class AsepriteBinaryReaderTests
{
    private static AsepriteDocument Read(byte[] data)
    {
        using var source = new MemoryStream(data);
        var result = AsepriteBinaryReader.Read(source);
        Assert.True(source.CanRead);
        return result;
    }

    [Fact]
    public void IndexedLinksReuseIndicesWithTheCurrentPaletteAndTheirOwnPosition()
    {
        var sprite = Sprite(3, 1, 8,
            Frame(30, Layer("Background", flags: 9), Layer(),
                Palette(0, [10, 20, 30, 255], [40, 50, 60, 255], [70, 80, 90, 128]),
                Chunk(0x0004, w => w.Write(new byte[] { 1, 0, 0, 1, 255, 0, 0 })),
                Cel(0, 1, 1, [1]), Cel(1, 3, 1, [1, 2, 0], compressed: true)),
            Frame(60, Linked(1, 0, x: -1), Palette(2, [100, 110, 120, 255])),
            Frame(90, Linked(1, 1, x: 1)));
        sprite[28] = 1;
        var frames = Read(sprite).Frames;

        Assert.Equal(new byte[] { 40, 50, 60, 255, 70, 80, 90, 128, 10, 20, 30, 255 }, frames[0].Rgba);
        Assert.Equal(new byte[] { 100, 110, 120, 255, 10, 20, 30, 255, 0, 0, 0, 0 }, frames[1].Rgba);
        Assert.Equal(new byte[] { 0, 0, 0, 0, 0, 0, 0, 0, 100, 110, 120, 255 }, frames[2].Rgba);
    }

    [Fact]
    public void OldPalettesApplyPacketSkipsAndExpandSixBitChannels()
    {
        var sprite = Sprite(2, 1, 8,
            Frame(0, Layer(),
                Chunk(0x0011, w => w.Write(new byte[] { 2, 0, 1, 1, 0, 63, 0, 2, 1, 63, 0, 63 })),
                Cel(0, 2, 1, [1, 4])),
            Frame(55, Chunk(0x0004, w => w.Write(new byte[] { 1, 0, 1, 1, 45, 150, 250 })), Linked(0, 0)));
        BinaryPrimitives.WriteUInt32LittleEndian(sprite.AsSpan(140), 0); // Original chunk count only.
        var frames = Read(sprite).Frames;
        Assert.Equal(100, frames[0].DurationMs);
        Assert.Equal(55, frames[1].DurationMs);
        Assert.Equal(new byte[] { 0, 255, 0, 255, 255, 0, 255, 255 }, frames[0].Rgba);
        Assert.Equal(new byte[] { 45, 150, 250, 255, 255, 0, 255, 255 }, frames[1].Rgba);
    }

    [Fact]
    public void GrayAlphaAndCelOpacityRespectTheHeaderOpacityFlag()
    {
        var sprite = Sprite(1, 1, 16, Frame(25, Layer(opacity: 0),
            Cel(0, 1, 1, [83, 128], compressed: true, opacity: 128)));
        Assert.Equal(new byte[4], Read(sprite).Frames[0].Rgba);
        sprite[14] = 0;
        Assert.Equal(new byte[] { 83, 83, 83, 64 }, Read(sprite).Frames[0].Rgba);
    }

    [Fact]
    public void HiddenGroupsReferenceLayersAndSignedZOrderAreObserved()
    {
        var sprite = Sprite(1, 1, 32, Frame(35,
            Layer(), Layer(), Layer("Hidden", flags: 0, type: 1), Layer(depth: 1), Layer(flags: 65),
            Cel(0, 1, 1, [1, 2, 3, 255]), Cel(1, 1, 1, [4, 5, 6, 255], z: -1),
            Cel(3, 1, 1, [7, 8, 9, 255]), Cel(4, 1, 1, [10, 11, 12, 255])));
        var result = Read(sprite);
        Assert.Equal(new byte[] { 1, 2, 3, 255 }, result.Frames[0].Rgba);
        Assert.Contains(result.Warnings!, w => w.Contains("reference", StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public void TagNamesAreUtf8AndDirectionsAndRepeatsSurvive()
    {
        var sprite = Sprite(1, 1, 32,
            Frame(16, Layer(), Tags(("é", 0, 1, 0, 0), ("B", 0, 1, 1, 2), ("C", 1, 1, 2, 3), ("D", 0, 1, 3, 4))),
            Frame(17));
        BinaryPrimitives.WriteUInt16LittleEndian(sprite.AsSpan(134), ushort.MaxValue);
        var tags = Read(sprite).Tags;
        Assert.Equal(new[] { "forward", "reverse", "pingpong", "pingpong_reverse" }, tags.Select(t => t.Direction));
        Assert.Equal("é", tags[0].Name);
        Assert.Equal(4, tags[3].Repeat);
        Assert.Equal(1, tags[2].From);
    }

    [Theory]
    [InlineData(0, 1)]         // File size.
    [InlineData(4, 1234)]      // Magic number.
    [InlineData(8, 0)]         // Width/height.
    [InlineData(12, 24)]       // Unsupported color depth.
    [InlineData(128, 15)]      // Frame shorter than its header.
    [InlineData(132, 1)]       // Frame magic number.
    [InlineData(140, -1)]      // Impossible chunk count.
    [InlineData(144, 5)]       // Chunk shorter than its header.
    [InlineData(144, 10000)]   // Chunk extends beyond frame.
    public void RejectsBrokenContainerLengthsAndHeaders(int offset, int value)
    {
        var sprite = Sprite(1, 1, 32, Frame(50, Layer(), Cel(0, 1, 1, [1, 2, 3, 4])));
        BinaryPrimitives.WriteInt32LittleEndian(sprite.AsSpan(offset), value);
        Assert.Throws<InvalidDataException>(() => Read(sprite));
    }

    [Theory]
    [InlineData(false, 3)]
    [InlineData(false, 5)]
    [InlineData(true, 3)]
    [InlineData(true, 5)]
    public void PixelPayloadMustMatchDimensions(bool compressed, int bytes)
    {
        var sprite = Sprite(1, 1, 32, Frame(50, Layer(), Cel(0, 1, 1, new byte[bytes], compressed)));
        Assert.Throws<InvalidDataException>(() => Read(sprite));
    }

    [Fact]
    public void RejectsDamagedCompressedDataAndOversizedCelBeforeAllocatingPixels()
    {
        var sprite = Sprite(1, 1, 32, Frame(50, Layer(), Cel(0, 1, 1, [1, 2, 3, 4], true)));
        sprite[^1] ^= 1;
        Assert.Throws<InvalidDataException>(() => Read(sprite));
        Assert.Throws<InvalidDataException>(() => Read(Sprite(1, 1, 32,
            Frame(50, Layer(), Cel(0, 65535, 65535, [], true)))));
    }

    [Fact]
    public void RejectsCyclicLinksMissingLayerAndUnsupportedTilemaps()
    {
        Assert.Throws<InvalidDataException>(() => Read(Sprite(1, 1, 32,
            Frame(50, Layer(), Linked(0, 1)), Frame(50, Linked(0, 0)))));
        Assert.Throws<InvalidDataException>(() => Read(Sprite(1, 1, 32,
            Frame(50, Layer(), Cel(1, 1, 1, [1, 2, 3, 4])))));
        var exception = Assert.Throws<InvalidDataException>(() => Read(Sprite(1, 1, 32, Frame(50, Layer(type: 2)))));
        Assert.Contains("tilemap", exception.Message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void RejectsTruncatedZlibTrailerEvenIfAllPixelsWereDecoded()
    {
        var cel = Cel(0, 1, 1, [10, 20, 30, 40], true)[..^1];
        BinaryPrimitives.WriteInt32LittleEndian(cel, cel.Length);
        Assert.Throws<InvalidDataException>(() => Read(Sprite(1, 1, 32, Frame(50, Layer(), cel))));
    }

    [Fact]
    public void ForwardLinksReuseOnlyTheImageAndSlicesKeepRelativeNinePatchCenters()
    {
        var slice = Chunk(0x2022, w =>
        {
            w.Write(1);
            w.Write(3);
            w.Write(0);
            w.Write((ushort) 1);
            w.Write((byte) 'S');
            foreach (var value in new[] { 0, -1, 2, 8, 8, 3, 2, 4, 4, 2, -2 })
                w.Write(value);
        });
        var result = Read(Sprite(2, 1, 32,
            Frame(50, Layer(), Linked(0, 1, x: 1, opacity: 50), slice),
            Frame(50, Cel(0, 1, 1, [10, 20, 30, 255]))));
        Assert.Equal(new byte[] { 0, 0, 0, 0, 10, 20, 30, 50 }, result.Frames[0].Rgba);
        Assert.Equal(new byte[] { 10, 20, 30, 255, 0, 0, 0, 0 }, result.Frames[1].Rgba);
        Assert.Equal(1, result.Frames[1].PivotX);
        Assert.Equal(0, result.Frames[1].PivotY);
        var key = Assert.Single(Assert.Single(result.Slices!).Keys);
        Assert.Equal((3, 2, 4, 4), key.Center!.Value);
    }

    [Fact]
    public void RejectsUndefinedPaletteColorsAndMalformedRanges()
    {
        Assert.Throws<InvalidDataException>(() => Read(Sprite(1, 1, 8,
            Frame(50, Layer(), Cel(0, 1, 1, [7])))));
        Assert.Throws<InvalidDataException>(() => Read(Sprite(1, 1, 8,
            Frame(50, Layer(), Palette(3, [0, 0, 0, 255])))));
    }

    [Fact]
    public void UnknownChunksDoNotChangePixelsAndWarningsAreDeduplicated()
    {
        var extra = Chunk(0xFFFF, w => w.Write(42));
        var result = Read(Sprite(1, 1, 32,
            Frame(1, extra, Layer(), extra, Cel(0, 1, 1, [10, 20, 30, 255]))));
        Assert.Equal(new byte[] { 10, 20, 30, 255 }, result.Frames[0].Rgba);
        Assert.Single(result.Warnings!);
    }

    private static byte[] Palette(int first, params byte[][] colors) => Chunk(0x2019, w =>
    {
        w.Write(3);
        w.Write(first);
        w.Write(first + colors.Length - 1);
        w.Write(new byte[8]);
        foreach (byte[] color in colors)
        {
            w.Write((ushort) 1);
            w.Write(color);
            w.Write((ushort) 1);
            w.Write((byte) 'c');
        }
    });
}
