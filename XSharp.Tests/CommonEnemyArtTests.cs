using System.Buffers.Binary;
using System.IO.Compression;
using XSharp.Enemies.Common;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public class CommonEnemyArtTests
{
    public static IEnumerable<object[]> Actors => CommonEnemyIntegrationTests.Actors;
    public static IEnumerable<object[]> NativeActors => Actors.Where(a =>
        ((EnemyDefinition) ((Type) a[0]).GetProperty("Data")!.GetValue(null)!).HasNativeAnimation);

    [Theory, MemberData(nameof(NativeActors))]
    public void NativeAnimationIndicesAddressTheirExactAssemblyFrames(Type type)
    {
        var definition = (EnemyDefinition) type.GetProperty("Data")!.GetValue(null)!;
        using var sheet = new MemorySheet();
        EnemyDefinition.AddSequences(sheet, definition);
        var sequence = sheet.GetFrameSequence("Original");
        Assert.Equal(definition.Art.Frames.Length, sequence.Count);
        for (int index = 0; index < definition.Art.Frames.Length; index++)
        {
            var expected = definition.Art.Frames[index];
            var actual = sequence[index].BoundingBox;
            Assert.Equal((FixedSingle) expected.Width, actual.Width);
            Assert.Equal((FixedSingle) expected.Height, actual.Height);
            Assert.Equal((FixedSingle) expected.Left, actual.Left);
            Assert.Equal((FixedSingle) expected.Top, actual.Top);
            Assert.Equal(new Vector(expected.Left + expected.OriginX, expected.Top + expected.OriginY), actual.Origin);
        }
        // Functional animation timing remains independent from native assembly indexing.
        Assert.Equal(definition.Art.Idle.Length * 6, sheet.GetFrameSequence("Idle").Count);
    }
    [Theory, MemberData(nameof(Actors))]
    public void EverySelectedPoseHasVisiblePixelsThatMatchItsPalette(Type type)
    {
        var d = (EnemyDefinition) type.GetProperty("Data")!.GetValue(null)!;
        using var png = type.Assembly.GetManifestResourceStream($"{type.Assembly.GetName().Name}.Assets.Enemies.{type.Name}.png")!;
        var (width, height, pixels) = ReadPng(png);
        var palette = d.Art.Palette.Select(c => (c[0], c[1], c[2], c[3])).ToHashSet();
        foreach (int index in d.Art.Idle.Concat(d.Art.Move).Concat(d.Art.Attack).Concat(d.Art.Shot).Distinct())
        {
            var frame = d.Art.Frames[index];
            Assert.InRange(frame.Left, 0, width - frame.Width);
            Assert.InRange(frame.Top, 0, height - frame.Height);
            int visible = 0;
            for (int y = frame.Top; y < frame.Top + frame.Height; y++)
                for (int x = frame.Left; x < frame.Left + frame.Width; x++)
                {
                    int p = (y * width + x) * 4;
                    if (pixels[p + 3] == 0)
                        continue;
                    visible++;
                    Assert.Contains(((int) pixels[p], (int) pixels[p + 1], (int) pixels[p + 2], (int) pixels[p + 3]), palette);
                }
            int minimum = d.Art.Idle.Concat(d.Art.Move).Concat(d.Art.Attack).Contains(index) ? 8 : 1;
            Assert.True(visible >= minimum, $"{type.Name} frame {index} has only {visible} visible pixels.");
        }
    }
    [Fact]
    public void X1ChecksEachAssemblyAnchorAtTheViewportEdge()
    {
        using var sheet = new MemorySheet();
        var pose = sheet.AddFrameSquence("Original").AddFrame(60, 40, 120, 88, 120, 88);
        X1SpritePieces.Prepare(sheet, pose, [12, 0, 16, 12, 16, 16, 11, 32, 16]);
        var layout = pose.X1Pieces;
        // Native X1, second ship. Two pieces start at 255, a third at 254.
        Assert.True(layout.NeedsSplit(243, 256, false));
        Assert.False(layout.NeedsSplit(241, 256, false));
        Assert.True(layout.NeedsSplit(307, 320, false));
        Assert.True(layout.NeedsSplit(283, 256, true));
        Assert.Equal((-28, -16), X1SpritePieces.Offset(layout.Parts[0], true, true));
        Assert.Equal(new Vector(192, 128), layout.Parts[0].Frame.SourceBox.LeftTop);
        Assert.Equal(1, sheet.GetFrameSequence("Original").Count);
        Assert.False(X1SpritePieces.Submitted(255, -5, 256, 224));
        Assert.False(X1SpritePieces.Submitted(255, 11, 256, 224));
        Assert.True(X1SpritePieces.Submitted(254, 27, 256, 224));
        Assert.True(X1SpritePieces.Submitted(-16, -15, 256, 224));
        Assert.False(X1SpritePieces.Submitted(-17, 0, 256, 224));
        Assert.False(X1SpritePieces.Submitted(0, -16, 256, 224));
        Assert.True(X1SpritePieces.Submitted(0, 223, 256, 224));
        Assert.False(X1SpritePieces.Submitted(0, 224, 256, 224));
        Assert.Throws<ArgumentException>(() => X1SpritePieces.Prepare(sheet, pose, [52, 0, 16]));
        Assert.Throws<ArgumentException>(() => X1SpritePieces.Prepare(sheet, pose, [0, 0]));
    }

    [Fact]
    public void FlattenedX1LayersUseTheirOriginalAnchorEvenWhenTheAtlasCropIsNarrower()
    {
        using var sheet = new MemorySheet();
        var pose = sheet.AddFrameSquence("Original").AddFrame(8, 8, 30, 40, 16, 16);
        var strip = new Box(101, 201, 99, 199, 1, 10);
        X1SpritePieces.PrepareLayers(sheet, pose, [new(-8, -8, 16, strip)]);
        var layer = Assert.Single(pose.X1Pieces.Parts);
        Assert.Equal(strip, layer.Frame.SourceBox);
        Assert.Equal(pose.Hitbox, layer.Frame.Hitbox);
        Assert.True(pose.X1Pieces.NeedsSplit(263, 256, true));
        Assert.True(pose.X1Pieces.NeedsSplit(327, 320, false));
        Assert.False(pose.X1Pieces.NeedsSplit(257, 256, false));
        Assert.Throws<ArgumentException>(() => X1SpritePieces.PrepareLayers(sheet, pose, [new(0, -8, 16, strip)]));
        Assert.Throws<ArgumentException>(() => X1SpritePieces.PrepareLayers(sheet, pose, [new(-8, -8, 32, strip)]));
        Assert.Throws<ArgumentException>(() => X1SpritePieces.PrepareLayers(sheet, pose, []));
        Assert.Equal(layer, Assert.Single(pose.X1Pieces.Parts));
    }

    private sealed class MemorySheet : SpriteSheet
    {
        public override Frame AddFrame(Box box, Box hitbox)
        {
            var frame = CreateFrame(frames.Count, box, hitbox, null!, true);
            frames.Add(frame);
            return frame;
        }
    }

    internal static (int Width, int Height, byte[] Pixels) ReadPng(Stream stream)
    {
        Span<byte> header = stackalloc byte[8];
        stream.ReadExactly(header);
        Assert.True(header.SequenceEqual(new byte[] { 137, 80, 78, 71, 13, 10, 26, 10 }));
        using var compressed = new MemoryStream();
        int width = 0, height = 0;
        while (true)
        {
            stream.ReadExactly(header);
            int size = BinaryPrimitives.ReadInt32BigEndian(header);
            string tag = System.Text.Encoding.ASCII.GetString(header[4..]);
            byte[] data = new byte[size];
            stream.ReadExactly(data);
            stream.ReadExactly(header[..4]);
            if (tag == "IHDR")
            {
                width = BinaryPrimitives.ReadInt32BigEndian(data);
                height = BinaryPrimitives.ReadInt32BigEndian(data.AsSpan(4));
                Assert.Equal(6, data[9]);
            }
            if (tag == "IDAT")
                compressed.Write(data);
            if (tag == "IEND")
                break;
        }
        compressed.Position = 0;
        using var zlib = new ZLibStream(compressed, CompressionMode.Decompress);
        byte[] pixels = new byte[width * height * 4];
        for (int y = 0; y < height; y++)
        {
            Assert.Equal(0, zlib.ReadByte());
            zlib.ReadExactly(pixels.AsSpan(y * width * 4, width * 4));
        }
        return (width, height, pixels);
    }
}
