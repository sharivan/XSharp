using System.Buffers.Binary;
using System.IO.Compression;
using System.Text;
using System.Text.Json;
using Xunit;

namespace XSharp.LevelEditing.Tests;

public sealed class AsepriteJsonReaderTests : IDisposable
{
    private readonly string root = Directory.CreateTempSubdirectory("xsharp-aseprite-json-").FullName;
    private const string Single = """
        {"frames":[{"frame":{"x":0,"y":0,"w":1,"h":1},"duration":20}],"meta":{}}
        """;

    private string Write(string json, string name = "sprite.png")
    {
        string file = Path.Combine(root, "sprite.json");
        File.WriteAllText(file, json, Encoding.UTF8);
        File.WriteAllBytes(Path.Combine(root, name), Png(1, 1, [23, 34, 45, 56]));
        return file;
    }

    [Fact]
    public void RetainsHashOrderSharedRectanglesTrimOffsetsAndSliceKeys()
    {
        string path = Write("""
            {
              "frames":{
                "z":{"frame":{"x":0,"y":0,"w":1,"h":1},"trimmed":true,
                     "spriteSourceSize":{"x":2,"y":1,"w":1,"h":1},"sourceSize":{"w":3,"h":2},"duration":41},
                "a":{"frame":{"x":0,"y":0,"w":1,"h":1},"trimmed":true,
                     "spriteSourceSize":{"x":0,"y":0,"w":1,"h":1},"sourceSize":{"w":3,"h":2},"duration":119}
              },
              "meta":{"image":"atlas.v1.PNG","size":{"w":1,"h":1},
                "frameTags":[{"name":"Turn","from":0,"to":1,"direction":"pingpong_reverse","repeat":"2"}],
                "slices":[{"name":"pivot","keys":[
                  {"frame":0,"bounds":{"x":1,"y":1,"w":2,"h":1},
                   "center":{"x":1,"y":0,"w":1,"h":1},"pivot":{"x":1,"y":-1}},
                  {"frame":1,"bounds":{"x":0,"y":1,"w":2,"h":1},"pivot":{"x":0,"y":0}}
                ]}]
              }
            }
            """, "atlas.v1.PNG");
        var document = AsepriteJsonReader.Read(path);
        Assert.Equal(Path.Combine(root, "atlas.v1.PNG"), document.ImagePath);
        Assert.Equal((3, 2), (document.Width, document.Height));
        Assert.Equal(new[] { 41, 119 }, document.Frames.Select(f => f.DurationMs));
        byte[] first = new byte[24], second = new byte[24];
        new byte[] { 23, 34, 45, 56 }.CopyTo(first, 20);
        new byte[] { 23, 34, 45, 56 }.CopyTo(second, 0);
        Assert.Equal(first, document.Frames[0].Rgba);
        Assert.Equal(second, document.Frames[1].Rgba);
        Assert.Equal(new AsepriteTag("Turn", 0, 1, "pingpong_reverse", 2), Assert.Single(document.Tags));
        var keys = Assert.Single(document.Slices!).Keys;
        Assert.Equal(new AsepriteSliceKey(0, 1, 1, 2, 1, 1, -1, (1, 0, 1, 1)), keys[0]);
        Assert.Equal(2, document.Frames[0].PivotX);
        Assert.Equal(0, document.Frames[0].PivotY);
        Assert.Equal(0, document.Frames[1].PivotX);
        Assert.Equal(1, document.Frames[1].PivotY);
    }

    [Fact]
    public void UnpacksClockwiseStorageAndCenteredInnerPaddingBeforeRestoringTrim()
    {
        string path = Write("""
            {"frames":[{"filename":"turn 0","duration":30,"rotated":true,"trimmed":true,
               "frame":{"x":1,"y":0,"w":5,"h":4},"sourceSize":{"w":4,"h":5},
               "spriteSourceSize":{"x":1,"y":1,"w":2,"h":3}}],
             "meta":{"size":{"w":7,"h":5}}}
            """);
        var atlas = Enumerable.Repeat((byte) 255, 7 * 5 * 4).ToArray();
        var expected = new byte[4 * 5 * 4];
        // Logical rows 12, 34, 56 are stored as 531, 642 in the packed texture.
        byte[] packed = [5, 3, 1, 6, 4, 2];
        for (int i = 0; i < packed.Length; i++)
        {
            new byte[] { packed[i], 7, 8, 128 }.CopyTo(atlas, ((1 + i / 3) * 7 + 2 + i % 3) * 4);
            new byte[] { (byte) (i + 1), 7, 8, 128 }.CopyTo(expected, ((1 + i / 2) * 4 + 1 + i % 2) * 4);
        }
        File.WriteAllBytes(Path.Combine(root, "sprite.png"), Png(7, 5, atlas));
        Assert.Equal(expected, Assert.Single(AsepriteJsonReader.Read(path).Frames).Rgba);
    }

    [Fact]
    public void GridAlignedTrimClipsToEachSourceCanvasAndKeepsThePackedOffsets()
    {
        // Aseprite can round the crop out to an offset grid, past any edge of sourceSize.
        // The first two frames have one pixel of inner padding on each side.
        string path = Write("""
            {"frames":[
               {"duration":30,"trimmed":true,"frame":{"x":0,"y":0,"w":6,"h":6},
                "spriteSourceSize":{"x":-1,"y":-1,"w":4,"h":4},"sourceSize":{"w":2,"h":2}},
               {"duration":40,"trimmed":true,"frame":{"x":0,"y":0,"w":6,"h":6},
                "spriteSourceSize":{"x":2,"y":1,"w":4,"h":4},"sourceSize":{"w":3,"h":2}},
               {"duration":50,"trimmed":true,"rotated":true,"frame":{"x":0,"y":0,"w":5,"h":6},
                "spriteSourceSize":{"x":-1,"y":-1,"w":4,"h":3},"sourceSize":{"w":2,"h":2}},
               {"duration":60,"trimmed":false,"frame":{"x":0,"y":0,"w":3,"h":2},
                "spriteSourceSize":{"x":-1,"y":0,"w":3,"h":2},"sourceSize":{"w":3,"h":2}}
             ],"meta":{"size":{"w":6,"h":6}}}
            """);
        static byte[] Pixels(params byte[] values) =>
            values.SelectMany(v => v == 0 ? new byte[4] : new byte[] { v, 31, 79, 128 }).ToArray();

        File.WriteAllBytes(Path.Combine(root, "sprite.png"),
            Png(6, 6, Pixels(Enumerable.Range(1, 36).Select(i => (byte) i).ToArray())));
        var document = AsepriteJsonReader.Read(path);
        Assert.Equal((3, 2), (document.Width, document.Height));
        Assert.Equal(new[] { 30, 40, 50, 60 }, document.Frames.Select(frame => frame.DurationMs));
        Assert.Equal(Pixels(15, 16, 0, 21, 22, 0), document.Frames[0].Rgba);
        Assert.Equal(Pixels(0, 0, 0, 0, 0, 8), document.Frames[1].Rgba);
        Assert.Equal(Pixels(15, 21, 0, 14, 20, 0), document.Frames[2].Rgba);
        Assert.Equal(Pixels(2, 3, 0, 8, 9, 0), document.Frames[3].Rgba);
    }

    [Theory]
    [InlineData(-2147483648, 1)]
    [InlineData(-1, 1)]
    [InlineData(1, 1)]
    [InlineData(2147483647, 1)]
    [InlineData(0, 2)] // The visible pixel is in the PNG but the full packed rectangle is not.
    public void GridTrimStillRequiresCanvasOverlapAndACompleteAtlasRectangle(int x, int width)
    {
        string path = Write(JsonSerializer.Serialize(new
        {
            frames = new[]
            {
                new
                {
                    duration = 10, trimmed = true,
                    frame = new { x = 0, y = 0, w = width, h = 1 },
                    spriteSourceSize = new { x, y = 0, w = width, h = 1 },
                    sourceSize = new { w = 1, h = 1 }
                }
            }
        }));
        Assert.Throws<InvalidDataException>(() => AsepriteJsonReader.Read(path));
    }

    [Fact]
    public void ExplicitLocalPngTakesPrecedenceOverUntrustedMetadata()
    {
        string path = Write(Single.Replace("{}", """{"image":"../other.png"}"""), "chosen.png");
        string image = Path.Combine(root, "chosen.png");
        var document = AsepriteJsonReader.Read(path, image);
        Assert.Equal(image, document.ImagePath);
        Assert.Equal(new byte[] { 23, 34, 45, 56 }, Assert.Single(document.Frames).Rgba);
    }

    [Fact]
    public void DefaultsToSiblingPngAndRestoresMixedSizesWithoutOpeningFrameLabels()
    {
        string path = Write("""
            {"frames":[
                {"filename":"../ignored.png","frame":{"x":0,"y":0,"w":1,"h":1},"duration":1},
                {"filename":"unused.png","frame":{"x":0,"y":0,"w":1,"h":1},"duration":65535,
                 "spriteSourceSize":{"x":1,"y":0,"w":1,"h":1},"sourceSize":{"w":2,"h":1},"trimmed":true}
              ],
              "meta":{"frameTags":[{"name":"Loop","from":0,"to":1,"repeat":3}],
                      "slices":[{"name":"origin","keys":[
                         {"frame":0,"bounds":{"x":0,"y":0,"w":1,"h":1},"pivot":{"x":1,"y":0}},
                         {"frame":1,"bounds":{"x":0,"y":0,"w":0,"h":0},"pivot":{"x":1,"y":0}}
                      ]}]}}
            """);
        var document = AsepriteJsonReader.Read(path);
        Assert.Equal(new byte[] { 23, 34, 45, 56, 0, 0, 0, 0 }, document.Frames[0].Rgba);
        Assert.Equal(new byte[] { 0, 0, 0, 0, 23, 34, 45, 56 }, document.Frames[1].Rgba);
        Assert.Equal(1, document.Frames[0].PivotX);
        Assert.Null(document.Frames[1].PivotX);
        Assert.Equal(new AsepriteTag("Loop", 0, 1, "forward", 3), Assert.Single(document.Tags));
        Assert.Single(document.Warnings!);
    }

    [Fact]
    public void RejectsDirectoryNamedLikeAnImage()
    {
        string path = Write(Single.Replace("{}", """{"image":"folder.png"}"""));
        Directory.CreateDirectory(Path.Combine(root, "folder.png"));
        Assert.Throws<InvalidDataException>(() => AsepriteJsonReader.Read(path));
    }

    [Theory]
    [InlineData("../outside.png")]
    [InlineData("..\\outside.png")]
    [InlineData("sub/sprite.png")]
    [InlineData("/outside.png")]
    [InlineData("C:\\outside.png")]
    [InlineData("\\\\example.invalid\\atlas.png")]
    [InlineData("https://example.invalid/image.png")]
    [InlineData("sprite.png:stream.png")]
    [InlineData("CON.png")]
    [InlineData("lpt1.backup.png")]
    [InlineData("sprite.png ")]
    [InlineData("sprite.bmp")]
    [InlineData("")]
    public void RejectsUnsafeAutomaticImageReferences(string reference)
    {
        string path = Write(Single.Replace("{}", JsonSerializer.Serialize(new { image = reference })));
        Assert.Throws<InvalidDataException>(() => AsepriteJsonReader.Read(path));
    }

    [Theory]
    [InlineData("[]")]
    [InlineData("{")]
    [InlineData("""{"frames":[]}""")]
    [InlineData("""{"frames":{"bad":false}}""")]
    [InlineData("""{"frames":[{"duration":1}]}""")]
    public void RejectsMalformedOrEmptyTimelines(string json)
    {
        string path = Write(json);
        Assert.Throws<InvalidDataException>(() => AsepriteJsonReader.Read(path));
    }

    [Theory]
    [InlineData("0")]
    [InlineData("65536")]
    [InlineData("20.5")]
    [InlineData("""20,"rotated":1""")]
    [InlineData("""20,"trimmed":true""")]
    [InlineData("""20,"sourceSize":{"w":8192,"h":8192},"spriteSourceSize":{"x":0,"y":0,"w":1,"h":1}""")]
    [InlineData("""20,"spriteSourceSize":{"x":-1,"y":0,"w":1,"h":1}""")]
    public void RejectsInvalidFrameFields(string durationAndFields)
    {
        string path = Write(Single.Replace("20", durationAndFields));
        Assert.Throws<InvalidDataException>(() => AsepriteJsonReader.Read(path));
    }

    [Theory]
    [InlineData("\"x\":0", "\"x\":2147483647")]
    [InlineData("\"h\":1", "\"h\":0")]
    [InlineData("\"w\":1", "\"w\":2")]
    [InlineData("{}", """{"size":{"w":1,"h":2}}""")]
    [InlineData("{}", """{"image":"outside.png","image":"sprite.png"}""")]
    [InlineData("{}", """{"frameTags":[{"name":"Turn","from":0,"to":1}]}""")]
    [InlineData("{}", """{"frameTags":[{"name":"Turn","from":0,"to":0,"direction":"other"}]}""")]
    [InlineData("{}", """{"frameTags":[{"name":"Turn","from":0,"to":0,"repeat":"2.5"}]}""")]
    [InlineData("{}", """{"slices":[{"name":"Hit","keys":[{"frame":1,"bounds":{"x":0,"y":0,"w":1,"h":1}}]}]}""")]
    public void RejectsInvalidFrameOrMetadata(string source, string replacement)
    {
        string path = Write(Single.Replace(source, replacement));
        Assert.Throws<InvalidDataException>(() => AsepriteJsonReader.Read(path));
    }

    [Fact]
    public void RejectsInvalidAtlasBytes()
    {
        string path = Write(Single);
        File.WriteAllBytes(Path.Combine(root, "sprite.png"), [137, 80, 78, 71]);
        Assert.Throws<InvalidDataException>(() => AsepriteJsonReader.Read(path));
    }

    // Tiny independent PNG fixture encoder. Each row uses filter type 0.
    internal static byte[] Png(int width, int height, byte[] rgba)
    {
        Assert.Equal(checked(width * height * 4), rgba.Length);
        using var png = new MemoryStream();
        png.Write([137, 80, 78, 71, 13, 10, 26, 10]);
        byte[] header = new byte[13];
        BinaryPrimitives.WriteInt32BigEndian(header, width);
        BinaryPrimitives.WriteInt32BigEndian(header.AsSpan(4), height);
        header[8] = 8;
        header[9] = 6;
        Chunk("IHDR"u8, header);
        using var data = new MemoryStream();
        using (var zlib = new ZLibStream(data, CompressionLevel.Fastest, leaveOpen: true))
            for (int y = 0; y < height; y++)
            {
                zlib.WriteByte(0);
                zlib.Write(rgba, y * width * 4, width * 4);
            }
        Chunk("IDAT"u8, data.ToArray());
        Chunk("IEND"u8, []);
        return png.ToArray();

        void Chunk(ReadOnlySpan<byte> name, ReadOnlySpan<byte> body)
        {
            Span<byte> word = stackalloc byte[4];
            BinaryPrimitives.WriteInt32BigEndian(word, body.Length);
            png.Write(word);
            int start = (int) png.Position;
            png.Write(name);
            png.Write(body);
            uint crc = uint.MaxValue;
            foreach (byte value in png.GetBuffer().AsSpan(start, name.Length + body.Length))
            {
                crc ^= value;
                for (int bit = 0; bit < 8; bit++)
                    crc = (crc >> 1) ^ ((crc & 1) == 0 ? 0u : 0xEDB88320u);
            }
            BinaryPrimitives.WriteUInt32BigEndian(word, ~crc);
            png.Write(word);
        }
    }

    public void Dispose() => Directory.Delete(root, recursive: true);
}
