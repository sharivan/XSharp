using XSharp.Enemies.X1;
using XSharp.Engine;
using XSharp.Tools.Enemies;
using Xunit;

namespace XSharp.Tests;

public sealed class WaterGraphicsSourceTests
{
    [WaterSourceTheory]
    [InlineData("X1")]
    [InlineData("X2")]
    [InlineData("X3")]
    public void PlayerWaterDisplayUsesTheReferenceClockBandsAndClippingRows(string game)
    {
        var rom = RomImage.Load(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_" + game)!);
        if (game == "X1")
        {
            // $82:FCA9 initializes only the first byte. $82:FCE4 skips
            // the entire table advance, including the delay decrement.
            Assert.Equal(0, rom.Number(0x86E47F));
            Assert.Equal(48, rom.Number(0x86E480));
            Assert.Equal(0x1F2D8D, rom.Number(0x82FCB6, 3));
            Assert.Equal(0x1F2DED, rom.Number(0x82FCC4, 3));
            Assert.Equal(176, rom.Number(0x82FCC9, 2));
            Assert.Equal(256, rom.Number(0x82FCD0, 2));
            Assert.Equal(0x80, rom.Number(0x82FCE4));
            Assert.Equal(0x82FD02, 0x82FCE6 + rom.Number(0x82FCE5));
            Assert.Equal(0x6B, rom.Number(0x82FD02));
            Assert.Equal(0x07C6, rom.Number(0x82FCE6, 2));
            Assert.Equal(0x1F2D8D, rom.Number(0x82FCF8, 3));
            // Preserve the table receipt separately from the active path.
            int total = 0;
            for (int i = 0; i < 30; i++)
            {
                Assert.Equal(i <= 15 ? i : 30 - i, rom.Number(0x86E47F + 2 * i));
                total += rom.Number(0x86E480 + 2 * i);
            }
            Assert.Equal(316, total);
            Assert.Equal(0x80, rom.Number(0x86E4BB));
            // Group $2B has six scripts. The last three belong to the
            // follower, beyond the twelve frames in the packaged enemy sheet.
            Assert.Equal(23, SpriteExtractor.Frames(rom, 0x2B).Frames.Count);
            int[][] records = [[12, 13, 14, 15, 14, 13], [18, 19, 20, 19], [21, 22, 16, 17, 17]];
            for (int selector = 3; selector < 6; selector++)
            {
                const int directory = 0xAFB8A5;
                int address = directory + rom.Number(directory + 2 * selector, 2);
                var images = records[selector - 3];
                for (int i = 0; i < images.Length; i++)
                {
                    bool terminal = i == images.Length - 1;
                    int delay = terminal && selector == 5 ? 255 : selector == 4 ? 6 : 4;
                    Assert.Equal(delay, rom.Number(address + 3 * i));
                    Assert.Equal(terminal ? 0x80 : 0, rom.Number(address + 3 * i + 1));
                    Assert.Equal(images[i], rom.Number(address + 3 * i + 2));
                }
            }
        }
        else if (game == "X2")
        {
            for (int i = 0; i < 3; i++)
            {
                int x = rom.Number(0x86EAD9 + 2 * i, 2);
                Assert.Equal(rom.Number(0x86EADF + 2 * i, 2), WaterWindow.X2Reference(0, x - 1, 1024, false));
                Assert.Equal(rom.Number(0x86EAE1 + 2 * i, 2), WaterWindow.X2Reference(0, x, 1024, false));
            }
            Assert.Equal(rom.Number(0x82E3CD, 2), WaterWindow.X2Reference(0, 1600, 1023, false));
            Assert.Equal(rom.Number(0x82E3D7, 2), WaterWindow.X2Reference(0, 1600, 1023, true));
        }
        else
        {
            for (int i = 0; i < 3; i++)
            {
                int offset = 0x86DFF3 + i * 8;
                var window = WaterWindow.X3(i == 0 ? 4 : 11, i == 2 ? 4096 : 0, 1024, 0)!.Value;
                Assert.Equal(rom.Number(offset, 2) + 1, window.Right);
                Assert.Equal(rom.Number(offset + 2, 2), window.Left);
                Assert.Equal(rom.Number(offset + 4, 2) + 1, window.Bottom);
                Assert.Equal(rom.Number(offset + 6, 2), window.Top);
            }
        }
    }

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
