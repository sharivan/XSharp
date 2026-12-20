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
    public void RuntimeRecipeRejectsConflictingLayoutsBeforeReadingPackets()
    {
        string recipe = Path.GetTempFileName();
        try
        {
            var request = new RuntimeArtRequest("Actor", "x3/00-test", "sprites-0182", [0], [0], [0], [],
                [-1, -1, 1, 1], X3DynamicTileTable: Table);
            foreach (var invalid in new[] { request with { X2DynamicTileTable = Table },
                request with { X1DynamicTileTable = Table }, request with { TileBias = 32 } })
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

        static IEnumerable<int> Indices(SpriteFrame frame) => frame.Parts.SelectMany(part => part.Size == 8
            ? new[] { part.Tile } : new[] { part.Tile, part.Tile + 1, part.Tile + 16, part.Tile + 17 }).Distinct().Order();
    }
}
