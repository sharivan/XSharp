using XSharp.Enemies.X1;
using XSharp.Engine;
using XSharp.Tools.Enemies;
using Xunit;

namespace XSharp.Tests;

public sealed class X1FortressArmorArtTests
{
    [Fact]
    public void FortressLoadSetOverwritesTheTailOfTheArmorPageBeforeTheCarryPoses()
    {
        var rom = RomImage.Load(Path.Combine(NativeLevelAnimationTests.Root, "XSharp", "Assets", "ROMs", "ShittyDash.mmx"));
        Assert.Equal("449A00631208FBCC8D58209E66D0D488674B7FB1", rom.Sha1);
        var contexts = SpriteExtractor.ResourceContexts(rom);

        byte[][] Tiles(int graphics, int offset, int palette)
        {
            var record = Assert.Single(contexts[graphics], c => c.Level == 9 && c.LoadSet == 4);
            Assert.Equal((offset, 0x1000, palette, 64), (record.RecordAddress, record.VramWord,
                record.PaletteIndex, rom.Number(record.RecordAddress + 5)));
            int entry = rom.Profile.Graphics + 5 * graphics;
            var raw = GraphicsDecoder.Decompress(rom.Data.ToArray(), rom.Offset(rom.Number(entry + 2, 3)),
                rom.Number(entry, 2), "x1");
            return GraphicsDecoder.Tiles4Bpp(raw.Bytes);
        }

        var body = Tiles(0x49, 0x86AED2, 0xE6);
        var rider = Tiles(0x50, 0x86AED8, 0x1FA);
        Assert.Equal(192, body.Length);
        Assert.Equal(62, rider.Length);
        // $50 starts on page $69, nine 16-tile rows after the base.
        byte[][] tiles = [.. body[..144], .. rider];
        using var stream = typeof(FortressArmorControl).Assembly.GetManifestResourceStream("X1Fortress.52.bin");
        Assert.NotNull(stream);
        var art = BaseEngine.ReadObjectGroup(stream, maxHeight: 96);
        Assert.Equal(66, art.Frames.Length);
        X1OceanArtTests.CompareFrames(rom, art, 0x52, 0x1FA, 66, tiles);
    }
}
