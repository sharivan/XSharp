using XSharp.Engine;
using XSharp.Tools.Enemies;
using Xunit;

namespace XSharp.Tests;

public sealed class X3RideArmorArtTests
{
    private static byte[] Packet()
    {
        using var stream = typeof(X3RideArmorArtTests).Assembly.GetManifestResourceStream("Objects/X3/RideArmor.bin");
        Assert.NotNull(stream);
        using var buffer = new MemoryStream();
        stream.CopyTo(buffer);
        return buffer.ToArray();
    }

    [Fact]
    public void SelectorsRespectNativeDurationsAndBackwardLoops()
    {
        var art = new RideArmorArt(new MemoryStream(Packet()));
        Assert.Equal(["Chimera", "Kangaroo", "Hawk", "Frog"], art.Vehicles.Select(v => v.Name));
        Assert.Equal(20, art.Selector.Frames.Length);
        for (int row = 0; row < 4; row++)
        {
            var entry = art.Rows[row];
            Assert.Equal(row * 24 - 72, entry.Y);
            Assert.Equal(row * 4, entry.Icon);
            int second = row == 0 ? 19 : row == 3 ? 18 : 17;
            Assert.Equal(16, entry.Cursor.Length);
            for (int tick = 0; tick < 16; tick++)
                Assert.Equal(tick < 8 ? 16 : second, entry.Cursor[tick]);
        }
        Check(RidePose.Fall, (0, 18), (300, 18));
        Check(RidePose.Walk, (4, 0), (5, 4), (20, 7), (21, 8), (41, 12), (42, 0), (425, 4));
        Check(RidePose.Jump, (3, 0), (4, 16), (7, 16), (8, 18), (60, 18));
        Check(RidePose.Open, (7, 0), (8, 3), (16, 2), (24, 1));
        Check(RidePose.Board, (7, 1), (8, 2), (14, 3), (18, 0));
        Check(RidePose.Swim, (1, 32), (2, 33), (6, 35), (8, 32));
        Check(RidePose.Drill, (2, 28), (3, 29), (4, 17));
        Check(RidePose.DrillDash, (2, 26), (3, 27), (4, 17));
        Check(RidePose.Punch, (2, 13), (3, 14), (6, 15), (12, 14), (15, 13), (18, 0));
        Check(RidePose.AirPunch, (6, 21), (18, 18));
        Check(RidePose.DashPunch, (6, 24), (9, 23), (15, 17));
        Check(RidePose.Shoot, (1, 36), (2, 37), (5, 38), (15, 37), (17, 36));
        Check(RidePose.AirShot, (5, 41), (15, 40), (17, 39));
        Check(RidePose.DashShot, (5, 44), (15, 43), (17, 42));

        void Check(RidePose pose, params (int Age, int Image)[] samples)
        {
            foreach (var sample in samples)
                Assert.Equal(sample.Image, RideArmorArt.Image(art.Scripts, pose, sample.Age));
        }
    }

    private sealed class SourceFactAttribute : FactAttribute
    {
        public SourceFactAttribute()
        {
            if (!File.Exists(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X3")))
                Skip = "Set XSHARP_TEST_ROM_X3 to the supplied X3 image.";
        }
    }

    [SourceFact]
    public void EveryAssemblyMatchesSourceBoundsPivotAndPixels()
    {
        var rom = RomImage.Load(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X3")!);
        byte[] source = rom.Data.ToArray();
        byte[] packet = Packet();
        Assert.Equal(X3RideArmorResources.Read(rom), packet);
        var art = new RideArmorArt(new MemoryStream(packet));
        // $08:DAC9 sends 12 tiles to the first row and six to the next row.
        byte[][] deck = Tiles(0x3C);
        Compare(art.Deck, 0x3F, 0x96, [.. deck[..12], .. new byte[4][], .. deck[12..]]);
        // $08:DABF splits the 16 selector tiles over two OBJ rows.
        byte[][] icons = Tiles(0x3B);
        Compare(art.Selector, 0x3E, 0x1C, [.. icons[..8], .. new byte[8][], .. icons[8..]]);
        byte[][] common = Tiles(0x25);
        Compare(art.Vehicles[0], 0x1E, 0xE6, [.. common, .. Tiles(0x32)]);
        Compare(art.Vehicles[1], 0x22, 0x194, [.. common, .. Tiles(0x33)]);
        Compare(art.Vehicles[2], 0x3B, 0x196, [.. common, .. Tiles(0x34)]);
        Compare(art.Vehicles[3], 0x3C, 0x198, [.. common, .. Tiles(0x3A)]);

        byte[][] Tiles(int id)
        {
            int descriptor = rom.Profile.Graphics + id * 5;
            return GraphicsDecoder.Tiles4Bpp(GraphicsDecoder.Decompress(source,
                rom.Offset(rom.Number(descriptor + 2, 3)), rom.Number(descriptor + 5, 2), "x3").Bytes);
        }

        void Compare(RideArmorArt.Group actual, int group, int palette, byte[][] tiles)
        {
            var colors = GraphicsDecoder.Palette(SpriteExtractor.ReadPalette(rom, palette).Raw);
            var (_, frames) = SpriteExtractor.Frames(rom, group);
            Assert.Equal(frames.Count, actual.Frames.Length);
            foreach (var frame in frames)
            {
                var expected = SpriteExtractor.Compose(frame, tiles, colors);
                Assert.Empty(expected.MissingTiles);
                var rendered = actual.Frames[frame.Index];
                Assert.Equal((expected.Width, expected.Height, expected.Origin[0], expected.Origin[1]),
                    (rendered.Width, rendered.Height, rendered.X, rendered.Y));
                var rgba = expected.Pixels;
                for (int i = 0; i < rendered.Pixels.Length; i++)
                {
                    int p = 4 * i;
                    int argb = rgba[p + 3] << 24 | rgba[p] << 16 | rgba[p + 1] << 8 | rgba[p + 2];
                    if (argb != rendered.Pixels[i])
                        Assert.Fail($"{group:X2}/{frame.Index:X2} pixel {i} differs from the source assembly.");
                }
            }
        }
    }
}
