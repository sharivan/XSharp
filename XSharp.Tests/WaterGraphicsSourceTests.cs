using XSharp.Enemies.X1;
using XSharp.Tools.Enemies;
using Xunit;

namespace XSharp.Tests;

public sealed class WaterGraphicsSourceTests
{
    private sealed class WaterSourceTheoryAttribute : TheoryAttribute
    {
        public WaterSourceTheoryAttribute()
        {
            if (Enumerable.Range(1, 3).Any(i => !File.Exists(Environment.GetEnvironmentVariable($"XSHARP_TEST_ROM_X{i}"))))
                Skip = "Requires the three local reference ROMs.";
        }
    }

    [WaterSourceTheory]
    [InlineData("X1", 0x85B7C0, 0x2FAFCE)]
    [InlineData("X2", 0x85B220, 0x2FC829)]
    [InlineData("X3", 0x8CB0E0, 0x3FAB1C)]
    public void WaterAtlasMatchesVisiblePixelsAndAnimationScripts(string game, int paletteAddress, int script)
    {
        var rom = RomImage.Load(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_" + game)!);
        int descriptor = rom.Profile.Graphics + 0x18 * 5;
        var decoded = GraphicsDecoder.Decompress(rom.Data.ToArray(), rom.Offset(rom.Number(descriptor + 2, 3)),
            rom.Number(descriptor + (game == "X1" ? 0 : 5), 2), rom.Profile.Game);
        Assert.Equal(1024, decoded.Bytes.Length);
        var colors = Enumerable.Range(0, 16).Select(i =>
        {
            int value = rom.Number(paletteAddress + 2 * i, 2);
            return new Rgba((byte)((value & 31) * 8), (byte)(((value >> 5) & 31) * 8),
                (byte)(((value >> 10) & 31) * 8), (byte)(i == 0 ? 0 : 255));
        }).ToArray();
        var frames = SpriteExtractor.Frames(rom, 0x1A).Frames;
        Assert.Equal(16, frames.Count);
        var composed = SpriteExtractor.ComposeSheet(frames, GraphicsDecoder.Tiles4Bpp(decoded.Bytes), colors);
        Assert.All(composed.Frames, f => Assert.Empty(f.MissingTiles));
        using var stream = typeof(Amenhopper).Assembly.GetManifestResourceStream("XSharp.Enemies.X1.Assets.Enemies.AmenhopperSplash.png")!;
        var image = CommonEnemyArtTests.ReadPng(stream);
        Assert.Equal((composed.Canvas.Width, composed.Canvas.Height), (image.Width, image.Height));
        Assert.Equal(composed.Canvas.Pixels, image.Pixels);
        int[] durations = [4, 4, 6, 6, 6, 8, 8];
        foreach (int[] order in new[] { new[] { 0, 1, 2, 3, 4, 5, 6 }, new[] { 0, 1, 13, 14, 15, 5, 6 } })
        {
            for (int i = 0; i < order.Length; i++)
            {
                Assert.Equal(durations[i], rom.Number(script + 3 * i));
                Assert.Equal(order[i], rom.Number(script + 3 * i + 2));
            }
            script += 26;
        }
        foreach (int pose in new[] { 10, 11, 12, 11, 7, 8, 9, 8 })
        {
            Assert.Equal(5, rom.Number(script));
            Assert.Equal(pose, rom.Number(script + 2));
            script += 3;
        }
    }
}
