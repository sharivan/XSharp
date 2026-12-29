using XSharp.Engine;
using XSharp.Objects.X1;
using XSharp.Tools.Enemies;
using Xunit;

namespace XSharp.Tests;

public sealed class X1OceanArtTests
{
    [Theory]
    [InlineData(0x1A, 0x18, 0x32, 16)]
    [InlineData(0x30, 0x2E, 0x8C, 21)]
    [InlineData(0x33, 0x31, 0x92, 67)]
    [InlineData(0x39, 0x38, 0x9A, 6)]
    [InlineData(0x81, 0x79, 0x158, 8)]
    public void PosesMatchTheStageDirectoryAndIndependentCompositor(int group, int graphics, int palette, int count)
    {
        using var stream = typeof(X1SinkingShip).Assembly.GetManifestResourceStream($"X1Ocean.{group:X2}.bin");
        Assert.NotNull(stream);
        CompareArt(stream, 1, group, graphics, palette, count);
    }

    internal static void CompareArt(Stream stream, int stage, int group, int graphics, int palette, int count, int maxHeight = 64, int maxWidth = 96)
    {
        var rom = RomImage.Load(Path.Combine(NativeLevelAnimationTests.Root, "XSharp", "Assets", "ROMs", "ShittyDash.mmx"));
        Assert.Equal("449A00631208FBCC8D58209E66D0D488674B7FB1", rom.Sha1);
        Assert.Contains(SpriteExtractor.ResourceContexts(rom)[graphics], c => c.Level == stage && c.PaletteIndex == palette);
        var actual = BaseEngine.ReadObjectGroup(stream, maxHeight, maxWidth);
        Assert.Equal("Original", actual.Name);
        Assert.Equal(count, actual.Frames.Length);
        int record = rom.Profile.Graphics + graphics * 5;
        var raw = GraphicsDecoder.Decompress(rom.Data.ToArray(), rom.Offset(rom.Number(record + 2, 3)), rom.Number(record, 2), "x1");
        var tiles = GraphicsDecoder.Tiles4Bpp(raw.Bytes);
        if (graphics == 0x12)
        {
            // $86:F353 loads two 11-tile strips a page apart. The
            // second run begins at tile 16 when the group is composed.
            Assert.Equal(22, tiles.Length);
            tiles = [.. tiles[..11], [], [], [], [], [], .. tiles[11..]];
        }
        else if (graphics == 0x38)
        {
            // The two writes at $86:F3DE/F3E0 are 24 units long and
            // start one 256-word page apart. Four tiles have no transfer.
            Assert.Equal(24, tiles.Length);
            tiles = [.. tiles[..12], [], [], [], [], .. tiles[12..]];
        }
        CompareFrames(rom, actual, group, palette, count, tiles);
    }

    internal static void CompareFrames(RomImage rom, NativeObjectArt.Group actual, int group, int palette, int count, byte[][] tiles)
    {
        var colors = GraphicsDecoder.Palette(SpriteExtractor.ReadPalette(rom, palette).Raw);
        var frames = SpriteExtractor.Frames(rom, group).Frames;
        Assert.Equal(count, frames.Count);
        foreach (var frame in frames)
        {
            var expected = SpriteExtractor.Compose(frame, tiles, colors);
            Assert.Empty(expected.MissingTiles);
            var pose = actual.Frames[frame.Index];
            Assert.Equal((expected.Origin[0], expected.Origin[1], expected.Width, expected.Height),
                (pose.X, pose.Y, pose.Width, pose.Height));
            Assert.Equal(expected.Pixels.Length / 4, pose.Pixels.Length);
            var rgba = expected.Pixels;
            for (int i = 0, j = 0; i < pose.Pixels.Length; i++, j += 4)
            {
                int pixel = rgba[j + 3] << 24 | rgba[j] << 16 | rgba[j + 1] << 8 | rgba[j + 2];
                Assert.Equal(pixel, pose.Pixels[i]);
            }
        }
    }
}
