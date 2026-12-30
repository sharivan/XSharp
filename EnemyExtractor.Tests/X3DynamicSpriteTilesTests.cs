using System.Security.Cryptography;
using System.Text.Json;
using XSharp.Tools.Enemies;
using Xunit;

namespace EnemyExtractor.Tests;

public sealed class X3DynamicSpriteTilesTests
{
    private const int Table = 0x05E000;

    private static RomImage Image(int destination = 0xF000, int bank = 4)
    {
        var data = new byte[0x80000];
        void Write(int address, params byte[] bytes) =>
            bytes.CopyTo(data, (address >> 16) * 0x8000 + (address & 0x7FFF));

        // Resource zero. One literal 4bpp tile with color 1 in the first pixel.
        Write(0x06F732, 0x00, 0x80, 0x03, 32, 0);
        Write(0x038000, 0, 0x80);
        Write(0x08D7C9, 0, 1);
        Write(0x08D8C9, 2, 0xE2); // $7200, tile 32.
        // Frame zero writes one tile. Frame one has no dynamic upload.
        Write(Table, 4, 0, 10, 0, 2, 0, 0x80, (byte)bank, (byte)destination, (byte)(destination >> 8), 0);
        Write(0x048000, 0, 0x80);
        return new RomImage(data, RomImage.Profiles.Single(p => p.Game == "x3"));
    }

    private static SpriteFrame Frame(int index, int tile) =>
        new(index, 0, [new SpritePart(0, 0, tile, 0, 8)]);

    [Theory]
    [InlineData(0x05D334, 0x27, 0x05CF0E)]
    [InlineData(0x05D334, 0x28, 0x05D082)]
    [InlineData(0x05D334, 0x29, 0x05D0A6)]
    [InlineData(0x05D334, 0x2A, 0x05D14E)]
    [InlineData(0x05D334, 0x2B, 0x05D160)]
    [InlineData(0x05DB47, 0x12, 0x05D967)]
    [InlineData(0x05DB47, 0x13, 0x05D973)]
    [InlineData(0x05DB47, 0x14, 0x05D973)]
    public void PoseCanReferenceAnEarlierUploadInItsOwnBank(int table, int pose, int target)
    {
        var rom = Image();
        var word = rom.RawBytes.AsSpan(rom.Offset(table + pose * 2, 2), 2);
        System.Buffers.Binary.BinaryPrimitives.WriteUInt16LittleEndian(word, unchecked((ushort) (target - table)));
        var pages = new X3DynamicSpriteTiles(rom, 0, table);
        Assert.Equal(1, pages.ForFrame(Frame(pose, 32))[32][0]);
        rom.RawBytes[rom.Offset(target)] = 1;
        Assert.Throws<InvalidDataException>(() => pages.ForFrame(Frame(pose, 32)));
    }

    [Fact]
    public void CombinesTransferredAndDecompressedTilesWithoutBorrowingAnEarlierPose()
    {
        var pages = new X3DynamicSpriteTiles(Image(), 0, Table);
        var first = pages.ForFrame(Frame(0, 0));
        Assert.Equal(2, first[0][0]);
        Assert.Equal(1, first[32][0]);
        Assert.Equal(1, pages.ForFrame(Frame(1, 32))[32][0]);
        Assert.Throws<InvalidDataException>(() => pages.ForFrame(Frame(1, 0)));
        Assert.Throws<InvalidDataException>(() => pages.ForFrame(
            new SpriteFrame(0, 0, [new SpritePart(0, 0, 32, 0x20, 16)])));
    }

    [Theory]
    [InlineData(0xEFFF, 4)]
    [InlineData(0xF001, 4)]
    [InlineData(0xF000, 0x7F)]
    public void RejectsUnreviewedDestinationsAndRamSources(int destination, int bank)
    {
        var pages = new X3DynamicSpriteTiles(Image(destination, bank), 0, Table);
        Assert.Throws<InvalidDataException>(() => pages.ForFrame(Frame(0, 0)));
    }

    [Fact]
    public void StaticObjectRowsKeepTheDmaDestinationsAndRejectGaps()
    {
        var pages = new X3DynamicSpriteTiles(Image(), 0, null);
        Assert.Equal(1, pages.ForFrame(Frame(0, 32))[32][0]);
        Assert.Equal(1, pages.ForFrame(Frame(1, 32))[32][0]);
        Assert.Throws<InvalidDataException>(() => pages.ForFrame(Frame(0, 0)));
        Assert.Throws<InvalidDataException>(() => pages.ForFrame(Frame(1, 31)));
        Assert.Throws<InvalidDataException>(() => pages.ForFrame(Frame(1, 33)));
    }

    [Fact]
    public void RuntimeRecipeRejectsConflictingLayoutsBeforeReadingPackets()
    {
        string recipe = Path.GetTempFileName();
        try
        {
            var request = new RuntimeArtRequest("Actor", "x3/00-test", "sprites-0182", [0], [0], [0], [],
                [-1, -1, 1, 1], X3DynamicTileTable: Table);
            foreach (var invalid in new[] { request with { X2DynamicTileTable = Table },
                request with { X1DynamicTileTable = Table }, request with { TileBias = 32 },
                request with { X3StaticTransfers = true },
                request with { X3StaticTransfers = true, X3DynamicTileTable = -1, ContextLevel = 7 } })
            {
                File.WriteAllText(recipe, JsonSerializer.Serialize(new[] { invalid }));
                Assert.Throws<InvalidDataException>(() =>
                    RuntimeArtExporter.Export(Path.GetTempPath(), recipe, Path.GetTempPath(), Image()));
            }
        }
        finally
        {
            File.Delete(recipe);
        }
    }

    private sealed class X3RomFactAttribute : FactAttribute
    {
        public X3RomFactAttribute()
        {
            if (!File.Exists(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X3")))
                Skip = "Set XSHARP_TEST_ROM_X3 to verify X3 object and pose transfers.";
        }
    }

    [X3RomFact]
    public void MudPourerSecondRowStartsAfterTheTwoUnusedObjectCells()
    {
        string path = Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X3")!;
        var rom = RomImage.Load(path);
        var transfers = X3StageSpriteUploads.Read(rom, 9, 0x1700);
        Assert.Equal(new X3StageSpriteUpload(0x88D9B0, 0, 448, 0x7700), transfers[0]);
        Assert.Equal(new X3StageSpriteUpload(0x88D9B2, 448, 384, 0x7800), transfers[1]);
        Assert.Equal(2, transfers.Count);

        // Color indices composed directly from OAM and live VRAM on first
        // display of each body pose at (1904, 1624). The last pose is a marker.
        var page = new X3DynamicSpriteTiles(rom, 9, null);
        var colors = Enumerable.Range(0, 16).Select(i => new Rgba((byte)i, 0, 0, 255)).ToArray();
        var poses = SpriteExtractor.Frames(rom, 1).Frames;
        using var hash = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        foreach (var pose in poses.Take(35))
        {
            var frame = SpriteExtractor.Compose(pose, page.ForFrame(pose), colors);
            hash.AppendData(frame.Pixels.Where((_, i) => i % 4 == 0).ToArray());
        }
        Assert.Equal("9C7E605E9784215ABDB79F13F10372B8D0E1CA89FABE10D1AF9BA38ABD3D0E74",
            Convert.ToHexString(hash.GetHashAndReset()));
        var mask = SpriteExtractor.Compose(poses[36], page.ForFrame(poses[36]), colors);
        Assert.Equal((32, 16), (mask.Width, mask.Height));
        Assert.All(mask.Pixels.Where((_, i) => i % 4 == 0), value => Assert.Equal(7, value));

        string fixtures = Path.Combine(AppContext.BaseDirectory, "Fixtures", "MudPourer");
        var temp = Directory.CreateTempSubdirectory();
        try
        {
            string packets = Path.Combine(temp.FullName, "packets");
            new EnemyExtractorService().Extract(new ExtractionOptions([path], packets, [0x3F], AllPalettes: true));
            using var recipes = JsonDocument.Parse(File.ReadAllText(Path.Combine(fixtures, "x3-art-recipes.json")));
            var request = recipes.RootElement.EnumerateArray().Single(r => r.GetProperty("Name").GetString() == "MudPourer");
            string recipe = Path.Combine(temp.FullName, "recipe.json");
            File.WriteAllText(recipe, "[" + request.GetRawText() + "]");
            Assert.Equal(1, RuntimeArtExporter.Export(packets, recipe, temp.FullName, rom));
            Assert.Equal(File.ReadAllBytes(Path.Combine(fixtures, "MudPourer.png")),
                File.ReadAllBytes(Path.Combine(temp.FullName, "MudPourer.png")));
            Assert.Equal(File.ReadAllText(Path.Combine(fixtures, "MudPourer.json")).ReplaceLineEndings(),
                File.ReadAllText(Path.Combine(temp.FullName, "MudPourer.json")).ReplaceLineEndings());
        }
        finally { temp.Delete(true); }
    }

    [X3RomFact]
    public void ToxicSeahorseUsesAll240IndicesAndNoUnresolvedFrame()
    {
        var rom = RomImage.Load(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X3")!);
        Assert.Equal("B226F7EC59283B05C1E276E2F433893F45027CAC", rom.Sha1);
        Assert.Equal(0x05F34E, 0x050000 | rom.Number(0x13E56C, 2));
        Assert.Equal(0x08DCA6, 0x08D7C9 + rom.Number(0x08D8FB, 2));
        Assert.Equal(0x8CEF08, SpriteExtractor.ReadPalette(rom, 0x182).Address);
        var pages = new X3DynamicSpriteTiles(rom, 0x99, 0x05F34E);
        var frames = SpriteExtractor.Frames(rom, 0x92).Frames;
        Assert.Equal(42, frames.Count);
        var used = new HashSet<int>();
        using var hash = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        foreach (var pose in frames)
        {
            var page = pages.ForFrame(pose);
            foreach (int index in Indices(pose))
            {
                used.Add(index);
                hash.AppendData(page[index]);
            }
        }
        Assert.Equal(214, used.Count);
        Assert.Equal("295DEAAC7B0B5C71F355F881C0A59DEA61A02CE87E7649CD3FB45DE90A7979F1",
            Convert.ToHexString(hash.GetHashAndReset()));
        var shots = SpriteExtractor.Frames(rom, 0x93).Frames;
        Assert.Equal(10, shots.Count);
        foreach (int index in shots.SelectMany(Indices).Distinct())
        {
            Assert.InRange(index, 32, 239);
            Assert.True(used.Add(index));
        }
        Assert.Equal(Enumerable.Range(0, 240), used.Order());
    }

    [X3RomFact]
    public void VoltCatfishBodyAndElectricityOccupyComplementaryTiles()
    {
        var rom = RomImage.Load(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X3")!);
        Assert.Equal(0x8CF1E8, SpriteExtractor.ReadPalette(rom, 0x1FE).Address);
        var pages = new X3DynamicSpriteTiles(rom, 0xCD, 0x05F5B0);
        var used = new HashSet<int>();
        // $AF only uses the static $CD resource, uploaded to slots 64..239.
        var raw = GraphicsDecoder.Decompress(rom.RawBytes, rom.Offset(0x2A8E88), 0x1600, "x3").Bytes;
        var staticTiles = GraphicsDecoder.Tiles4Bpp(raw);
        Check(0xAE, 43, 152, "B1B1495E864E25CA581880E97923134EC11053AADB21CDF1A3D96AF9DD42D450");
        Check(0xAF, 52, 88, "C888255DF89900FE692B49DDE1760DA3F76C6FD3F2D627096668FFE0233136E1");
        Assert.Equal(Enumerable.Range(0, 240), used.Order());

        void Check(int group, int count, int distinct, string digest)
        {
            var frames = SpriteExtractor.Frames(rom, group).Frames;
            Assert.Equal(count, frames.Count);
            using var hash = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
            var tiles = new HashSet<int>();
            foreach (var pose in frames)
            {
                var page = group == 0xAE ? pages.ForFrame(pose) : staticTiles;
                foreach (int index in Indices(pose))
                {
                    tiles.Add(index);
                    hash.AppendData(page[group == 0xAE ? index : index - 64]);
                }
            }
            Assert.Equal(distinct, tiles.Count);
            Assert.False(used.Overlaps(tiles));
            used.UnionWith(tiles);
            Assert.Equal(digest, Convert.ToHexString(hash.GetHashAndReset()));
        }
    }

    [X3RomFact]
    public void CrushCrawfishRecipeRegeneratesTheEmbeddedAtlas() => CheckAtlas(0x54, "CrushCrawfish");

    [X3RomFact]
    public void TunnelRhinoRecipeRegeneratesTheEmbeddedAtlas() => CheckAtlas(0x55, "TunnelRhino");

    [X3RomFact]
    public void RoomDoorArtMatchesSourceAndEmbeddedStrip()
    {
        var rom = RomImage.Load(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X3")!);
        var sheet = X3RoomDoorArtExporter.Compose(rom);
        Assert.Equal((160, 48), (sheet.Width, sheet.Height));
        Assert.Equal("F7E3225D2082E742CEF75BB76EE651424BC7D4ADDD736C2867E0E304B324EA6F",
            Convert.ToHexString(SHA256.HashData(sheet.Pixels)));
        var temp = Directory.CreateTempSubdirectory();
        try
        {
            X3RoomDoorArtExporter.Export(rom, temp.FullName);
            Assert.Equal(File.ReadAllBytes(Path.Combine(AppContext.BaseDirectory, "Fixtures", "RoomDoor.png")),
                File.ReadAllBytes(Path.Combine(temp.FullName, "RoomDoor.png")));
        }
        finally
        {
            temp.Delete(true);
        }
    }

    [X3RomFact]
    public void RoomDoorScriptsReachTheirTerminalMarkersAfter92And93Ticks()
    {
        var rom = RomImage.Load(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X3")!);
        int table = rom.Number(0x3F8000 + 0x4C * 3, 3);
        Assert.Equal(0x3FDB5D, table);
        (int Pose, int Duration)[] open = [
            (0, 6), (1, 6), (2, 16), (4, 4), (5, 4), (6, 4), (2, 4), (4, 4), (5, 4),
            (6, 4), (2, 4), (3, 4), (2, 4), (3, 4), (2, 5), (7, 5), (8, 5), (9, 5)
        ];
        var close = open.Reverse().ToArray();
        close[0] = (9, 6);
        for (int script = 0; script < 2; script++)
        {
            var sequence = script == 0 ? open : close;
            Assert.Equal(92 + script, sequence.Sum(pair => pair.Duration));
            int cursor = table + rom.Number(table + script * 2, 2);
            foreach (var (pose, duration) in sequence)
            {
                Assert.Equal((pose, duration, 0), (rom.Number(cursor + 2), rom.Number(cursor), rom.Number(cursor + 1)));
                cursor += 3;
            }
            Assert.Equal((sequence[^1].Pose, 80, 0x80), (rom.Number(cursor + 2), rom.Number(cursor), rom.Number(cursor + 1)));
        }
    }

    [X3RomFact]
    public void NeonTigerRecipeRegeneratesTheBodyAndRayAtlases() => CheckAtlas(0x56, "NeonTiger", "NeonTigerProjectile");

    private static void CheckAtlas(int eventId, string name, params string[] children)
    {
        string path = Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X3")!;
        string fixtures = Path.Combine(AppContext.BaseDirectory, "Fixtures", name);
        var temp = Directory.CreateTempSubdirectory();
        try
        {
            string packets = Path.Combine(temp.FullName, "packets");
            new EnemyExtractorService().Extract(new ExtractionOptions([path], packets, [eventId], AllPalettes: true));
            Assert.Equal(1 + children.Length, RuntimeArtExporter.Export(packets, Path.Combine(fixtures, "runtime-art.json"),
                temp.FullName, RomImage.Load(path)));
            foreach (string atlas in children.Prepend(name))
            {
                Assert.Equal(File.ReadAllBytes(Path.Combine(fixtures, atlas + ".png")),
                    File.ReadAllBytes(Path.Combine(temp.FullName, atlas + ".png")));
                Assert.Equal(File.ReadAllText(Path.Combine(fixtures, atlas + ".json")).ReplaceLineEndings(),
                    File.ReadAllText(Path.Combine(temp.FullName, atlas + ".json")).ReplaceLineEndings());
            }
        }
        finally
        {
            temp.Delete(true);
        }
    }

    [X3RomFact]
    public void NeonTigerBodyUsesDynamicTilesWhileRaysStayInStaticTiles()
    {
        var rom = RomImage.Load(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X3")!);
        Assert.Equal(0xF23C, rom.Number(0x13DD7B, 2));
        Assert.Equal(0x8CEC08, SpriteExtractor.ReadPalette(rom, 0x122).Address);
        var uploads = X3StageSpriteUploads.Read(rom, 0x26, 0x1000);
        Assert.Equal(6, uploads.Count);
        for (int i = 0; i < uploads.Count; i++)
            Assert.Equal(new X3StageSpriteUpload(0x88DA63 + 3 * i, 0x400 * i, i == 5 ? 0x200 : 0x400, 0x7400 + 0x200 * i), uploads[i]);

        var pages = new X3DynamicSpriteTiles(rom, 0x26, 0x05F23C);
        var (bodyTable, body) = SpriteExtractor.Frames(rom, 0x79);
        Assert.Equal(0x0DAA87, bodyTable);
        Assert.Equal(46, body.Count);
        var indices = new HashSet<int>();
        using var hash = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        foreach (var pose in body)
        {
            var page = pages.ForFrame(pose);
            foreach (int tile in Indices(pose))
            {
                indices.Add(tile);
                hash.AppendData(page[tile]);
            }
        }
        Assert.Equal(223, indices.Count);
        Assert.Equal("ADD16F3958E10A27B2710269176F000E27EAC35FEF87BE28CC8243767245704A",
            Convert.ToHexString(hash.GetHashAndReset()));

        var data = GraphicsDecoder.Decompress(rom.RawBytes, rom.Offset(0x1FAA4E), 0x1600, "x3");
        Assert.Equal(0x1075, data.ConsumedBytes);
        var tiles = GraphicsDecoder.Tiles4Bpp(data.Bytes);
        var (rayTable, shots) = SpriteExtractor.Frames(rom, 0x7A);
        Assert.Equal(0x0DAB11, rayTable);
        Assert.Equal(6, shots.Count);
        foreach (var pose in shots)
            foreach (int tile in Indices(pose))
            {
                Assert.InRange(tile, 0x40, 0xEF);
                hash.AppendData(tiles[tile - 0x40]);
            }
        Assert.Equal("92F24EEB58103367BC5393A305BB8D11A8D5584FABE3CE0D6B7CBAFE953771BA",
            Convert.ToHexString(hash.GetHashAndReset()));
    }

    [X3RomFact]
    public void TunnelRhinoAndDrillsShareAllSixStaticUploads()
    {
        var rom = RomImage.Load(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X3")!);
        Assert.Equal(0x8CE628, SpriteExtractor.ReadPalette(rom, 0x3E).Address);
        var uploads = X3StageSpriteUploads.Read(rom, 0x1D, 0x1000);
        Assert.Equal(6, uploads.Count);
        for (int i = 0; i < uploads.Count; i++)
            Assert.Equal(new X3StageSpriteUpload(0x88DA00 + 3 * i, 0x400 * i, 0x400, 0x7000 + 0x200 * i), uploads[i]);

        var data = GraphicsDecoder.Decompress(rom.RawBytes, rom.Offset(0x1EC284), 0x1800, "x3");
        Assert.Equal(0x146F, data.ConsumedBytes);
        var tiles = GraphicsDecoder.Tiles4Bpp(data.Bytes);
        var (table, frames) = SpriteExtractor.Frames(rom, 0x25);
        Assert.Equal(0x0D9035, table);
        Assert.Equal(39, frames.Count);
        var body = new HashSet<int>();
        var drills = new HashSet<int>();
        using var hash = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        foreach (var pose in frames)
        {
            Assert.All(pose.Parts, part => Assert.Equal(0, part.Flags & 0x0E));
            var used = pose.Index is >= 26 and <= 36 ? drills : body;
            foreach (int index in Indices(pose))
            {
                used.Add(index);
                hash.AppendData(tiles[index]);
            }
        }
        Assert.Equal(165, body.Count);
        Assert.Equal(32, drills.Count);
        Assert.Equal(new[] { 96, 97, 112, 113, 159 }, body.Intersect(drills).Order());
        Assert.Equal(Enumerable.Range(0, 192), body.Union(drills).Order());
        Assert.Equal("03E8E115370314F4545CBB952573DB93A7B00E62A7FB39C02531B0B7CD29DBA7",
            Convert.ToHexString(hash.GetHashAndReset()));
    }

    [X3RomFact]
    public void CrushCrawfishSharesOneAssemblyAcrossBodyClawAndVolley()
    {
        var rom = RomImage.Load(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X3")!);
        Assert.Equal(0xF128, rom.Number(0x03D122, 2));
        Assert.Equal(0x8CEB48, SpriteExtractor.ReadPalette(rom, 0xFE).Address);
        var frames = SpriteExtractor.Frames(rom, 0x68).Frames;
        Assert.Equal(39, frames.Count);
        Assert.Empty(frames[17].Parts.Except(frames[37].Parts));
        var pages = new X3DynamicSpriteTiles(rom, 0x5F, 0x05F128);
        using var hash = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        var used = new HashSet<int>();
        foreach (var pose in frames)
        {
            var page = pages.ForFrame(pose);
            foreach (int index in Indices(pose))
            {
                used.Add(index);
                hash.AppendData(page[index]);
            }
        }
        Assert.Equal(160, used.Count);
        Assert.Equal(0xE6, used.Max());
        Assert.Equal("122039C04A09AD9FEBEB481A5BF76CFAFBB8466F96B724C8CDC0465728E3D6AA",
            Convert.ToHexString(hash.GetHashAndReset()));
        foreach (int index in new[] { 0xE7, 0xE8 })
            Assert.Throws<InvalidDataException>(() => pages.ForFrame(Frame(25, index)));
        Assert.Throws<InvalidDataException>(() => pages.ForFrame(Frame(37, 34)));
        Assert.Throws<InvalidDataException>(() => new X3DynamicSpriteTiles(rom, 0x5F, Table));
    }

    private static IEnumerable<int> Indices(SpriteFrame frame) => frame.Parts.SelectMany(part => part.Size == 8
        ? new[] { part.Tile } : new[] { part.Tile, part.Tile + 1, part.Tile + 16, part.Tile + 17 }).Distinct().Order();
}
