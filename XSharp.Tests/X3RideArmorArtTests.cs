using XSharp.Engine;
using XSharp.Tools.Enemies;
using Xunit;

namespace XSharp.Tests;

public sealed class X3RideArmorArtTests
{
    private static byte[] Packet(string name = "RideArmor")
    {
        using var stream = typeof(X3RideArmorArtTests).Assembly.GetManifestResourceStream($"Objects/X3/{name}.bin");
        Assert.NotNull(stream);
        using var buffer = new MemoryStream();
        stream.CopyTo(buffer);
        return buffer.ToArray();
    }

    [Fact]
    public void PacketIncludesTheModelSpecificWeaponAssemblies()
    {
        var packet = Packet();
        Assert.Equal(3, packet[4]);
        var art = new RideArmorArt(new MemoryStream(packet));
        Assert.Equal([4, 6], art.Drill.Select(group => group.Frames.Length));
        Assert.Equal([3, 16], art.Shots.Select(group => group.Frames.Length));
        for (int age = 0; age <= 44; age++)
        {
            int frame = XSharp.Engine.Entities.Weapons.X3KangarooDrill.ShaftFrame(age);
            Assert.Equal(age is >= 1 and <= 42 ? System.Math.Min(5, System.Math.Min(age - 1, 42 - age)) : -1, frame);
        }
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
    public void LegacyRideArmorDecksMatchTheTablesUsedByTheLevelExporter()
    {
        var rom = RomImage.Load(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X3")!);
        foreach (int stage in new[] { 1, 2, 3, 4, 5, 6, 8, 10, 11, 14 })
        {
            var deck = BaseEngine.LegacyX3Deck(stage);
            Assert.True(deck.HasValue);
            int address = 0x06B0BC + (stage - 1) * 4;
            Assert.Equal(rom.Number(address, 2), deck.Value.Center.X.Floor());
            Assert.Equal(rom.Number(address + 2, 2), deck.Value.Center.Y.Floor());
            Assert.Equal(unchecked((sbyte)rom.Number(0x06B0F4 + stage - 1)), deck.Value.SelectorOffset);
        }
    }

    [SourceFact]
    public void RideArmorWeaponPassAndEnemyReceiversMatchSource()
    {
        var rom = RomImage.Load(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X3")!);
        Assert.Equal(new byte[] { 0x20, 0x9F, 0xDB }, rom.Read(0x00D9A1, 3).ToArray());
        Assert.Equal(new byte[] { 0x20, 0xC0, 0xDC }, rom.Read(0x00D9D5, 3).ToArray());
        Assert.Equal(new byte[] { 0xA0, 0x18, 0x0D, 0xE2, 0x20, 0xB9, 0, 0, 0xF0, 0x33, 0xB9, 0x0E, 0,
            0xF0, 0x2E, 0xB9, 1, 0, 0xC9, 2, 0xD0, 0x27 }, rom.Read(0x01CAF0, 22).ToArray());
        foreach (int call in new[] { 0x07B718, 0x07C4FE, 0x05BE36 })
            Assert.Equal(new byte[] { 0x22, 0x36, 0xD6, 2 }, rom.Read(call, 4).ToArray());
        foreach (int call in new[] { 0x07B72D, 0x07C51F, 0x05BE52 })
            Assert.Equal(new byte[] { 0x22, 0x74, 0xCB, 4 }, rom.Read(call, 4).ToArray());

        foreach (var (id, receiver) in new[] { (0x11, 2), (0x18, 4), (0x3D, 12) })
        {
            Assert.Equal(receiver, rom.Read(0x06E292 + 5 * (id - 1), 1)[0]);
            int offset = System.Buffers.Binary.BinaryPrimitives.ReadUInt16LittleEndian(rom.Read(0x06E4A5 + receiver * 2, 2));
            int row = 0x06E4A5 + offset;
            if (receiver == 12)
                Assert.Equal(new byte[] { 16, 16 }, rom.Read(row + 0x19, 2).ToArray());
            Assert.Equal(receiver == 12 ? new byte[] { 16, 16, 16 } : new byte[] { 30, 9, 6 },
                rom.Read(row + 0x22, 3).ToArray());
        }
    }

    [SourceFact]
    public void VerifyPlayerPoolRetirementAndFrogTargetingAgainstSource()
    {
        var rom = RomImage.Load(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X3")!);
        Assert.Equal(new byte[] { 0xC2, 0x30, 0xA2, 0xD8, 0x10, 0xBD, 0, 0, 0xF0, 0xF3, 0x8A, 0x18, 0x69,
            0x40, 0, 0xAA, 0xE0, 0x18, 0x13, 0x90, 0xF0 }, rom.Read(0x02D8C4, 21).ToArray());
        Assert.Equal(new byte[] { 0xC2, 0x20, 0x64, 0, 0x64, 2, 0x64, 0x0E, 0x64, 0x2C, 0xE2, 0x20, 0x6B },
            rom.Read(0x02D933, 13).ToArray());
        Assert.Equal(new byte[] { 0xC5, 0x3A, 0xF0, 6, 0x10, 3, 0x1A, 0x80, 1, 0x3A, 0x29, 15 },
            rom.Read(0x01CA4A, 12).ToArray());
        Assert.Equal(Enumerable.Range(0, 64).Select(XSharp.Gameplay.X1.X1SnowShooterData.Octant).ToArray(),
            rom.Read(0x06B42C, 64).ToArray());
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

        // $01:C763, $01:C8AF and $01:C97A use $3D with the current model's tiles.
        byte[][] kangaroo = [.. common, .. Tiles(0x33)];
        Compare(art.Drill[0], 0x3D, 0x194, kangaroo, [5, 6, 7, 8]);
        Compare(art.Drill[1], 0x3D, 0x194, kangaroo, [10, 11, 12, 13, 14, 15]);
        Compare(art.Shots[0], 0x3D, 0x196, [.. common, .. Tiles(0x34)], [26, 28, 29]);
        Compare(art.Shots[1], 0x3D, 0x198, [.. common, .. Tiles(0x3A)], [.. Enumerable.Range(30, 16)]);

        byte[] effects = Packet("WeaponEffects");
        Assert.Equal(X3RideArmorResources.ReadWeaponEffects(rom), effects);
        var groups = RideArmorArt.ReadWeaponEffects(new MemoryStream(effects));
        byte[][] global = [.. new byte[128][], .. Tiles(0x0A)];
        Compare(groups[0], 0x17, 0x1C, global, [0, 1, 2]);
        Compare(groups[2], 0x1A, 0x1C, Tiles(0x18), [7, 8, 9, 10, 11, 12]);
        Assert.Equal(new byte[] { 5, 0, 10, 5, 0, 11, 5, 0, 12, 5, 0, 11, 5, 0, 7, 5, 0, 8, 5, 0, 9, 5, 128, 8, 244, 255 },
            rom.Read(0x3FAB50, 26).ToArray());
        Compare(groups[1], 0x17, 0x1C, global, [3, 4, 5, 6, 7, 31]);
        Assert.Equal(new byte[] { 6, 0, 3, 5, 0, 4, 5, 0, 5, 3, 0, 6, 3, 0, 7, 2, 0, 31, 2, 128, 31 },
            rom.Read(0x3FA98E, 21).ToArray());
        Assert.Equal(new byte[] { 5, 0, 0, 2, 0, 1, 2, 128, 2 }, rom.Read(0x3FA9A5, 9).ToArray());

        int modules = rom.Number(0x3F8000 + 3 * 0x3E, 3);
        for (int row = 1; row <= 3; row++)
        {
            int animation = modules + rom.Number(modules + 2 * (4 + row), 2);
            int[] offsets = [1, 0, 2, 3, 2, 0];
            for (int i = 0; i < offsets.Length; i++)
            {
                Assert.Equal(2, rom.Number(animation + i * 3));
                Assert.Equal(row * 4 + offsets[i], rom.Number(animation + i * 3 + 2));
            }
        }
        int scripts = rom.Number(0x3F8000 + 3 * 0x3D, 3);
        Assert.Equal(0x3FD722, scripts);
        Assert.Equal(new byte[] { 1, 0, 5, 1, 0, 6, 1, 0, 7, 1, 128, 8, 0xF4 },
            rom.Read(scripts + rom.Number(scripts + 2, 2), 13).ToArray());
        Assert.Equal(new byte[] { 2, 0, 26, 2, 0, 28, 2, 128, 29, 0xF7 },
            rom.Read(scripts + rom.Number(scripts + 6, 2), 10).ToArray());

        byte[][] Tiles(int id)
        {
            int descriptor = rom.Profile.Graphics + id * 5;
            return GraphicsDecoder.Tiles4Bpp(GraphicsDecoder.Decompress(source,
                rom.Offset(rom.Number(descriptor + 2, 3)), rom.Number(descriptor + 5, 2), "x3").Bytes);
        }

        void Compare(NativeObjectArt.Group actual, int group, int palette, byte[][] tiles, int[]? indices = null)
        {
            var colors = GraphicsDecoder.Palette(SpriteExtractor.ReadPalette(rom, palette).Raw);
            var (_, frames) = SpriteExtractor.Frames(rom, group);
            Assert.Equal(indices?.Length ?? frames.Count, actual.Frames.Length);
            for (int index = 0; index < actual.Frames.Length; index++)
            {
                var frame = frames[indices?[index] ?? index];
                var expected = SpriteExtractor.Compose(frame, tiles, colors);
                Assert.Empty(expected.MissingTiles);
                var rendered = actual.Frames[index];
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
