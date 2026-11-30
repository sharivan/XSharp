using System.IO.Compression;
using System.Text;
using System.Text.Json.Nodes;
using XSharp.Engine.IO;
using Xunit;

namespace XSharp.Tests;

public class LevelPackageTests
{
    internal static Dictionary<string, JsonNode> Fixture(bool flipped = false, bool mirrored = false)
    {
        JsonArray Matrix(int rows, int cols, Func<int, int, JsonNode> cell) => new(Enumerable.Range(0, rows)
            .Select(row => (JsonNode) new JsonArray(Enumerable.Range(0, cols).Select(col => cell(row, col)).ToArray())).ToArray());
        var cells = Matrix(2, 2, (_, _) => new JsonObject
        {
            ["tile"] = 0,
            ["palette"] = 1,
            ["flipped"] = flipped,
            ["mirrored"] = mirrored,
            ["upLayer"] = true
        });
        return new()
        {
            ["level.json"] = new JsonObject { ["version"] = 1, ["spawn"] = new JsonObject { ["x"] = 32, ["y"] = 120 } },
            ["palettes/test.json"] = new JsonObject { ["name"] = "test", ["colors"] = new JsonArray(Enumerable.Range(0, 32).Select(_ => JsonValue.Create("#FF0000FF")).ToArray()) },
            ["tilesets/test.json"] = new JsonObject { ["name"] = "test", ["palette"] = "test", ["tiles"] = new JsonArray(new JsonObject { ["id"] = 0, ["data"] = Matrix(8, 8, (row, col) => JsonValue.Create((row + col * 2) % 16)!) }) },
            ["tilemaps/test.json"] = new JsonObject { ["name"] = "test", ["tileset"] = "test", ["maps"] = new JsonArray(new JsonObject { ["id"] = 0, ["cells"] = cells, ["collision"] = 1 }) },
            ["blocks/blocks.json"] = new JsonArray(new JsonObject { ["id"] = 0, ["tilemap"] = "test", ["maps"] = Matrix(2, 2, (_, _) => JsonValue.Create(0)!) }),
            ["scenes/scenes.json"] = new JsonArray(new JsonObject { ["id"] = 0, ["blocks"] = Matrix(8, 8, (_, _) => JsonValue.Create(0)!) }),
            ["layouts/layouts.json"] = new JsonArray(new JsonObject { ["name"] = "ForegroundLayout", ["width"] = 1, ["height"] = 1, ["scenes"] = Matrix(1, 1, (_, _) => JsonValue.Create(0)!) }),
            ["entities/entities.json"] = new JsonArray()
        };
    }

    internal static MemoryStream Archive(Dictionary<string, JsonNode> entries)
    {
        var stream = new MemoryStream();
        using (var archive = new ZipArchive(stream, ZipArchiveMode.Create, true))
            foreach (var entry in entries)
            {
                using var writer = new StreamWriter(archive.CreateEntry(entry.Key).Open(), Encoding.UTF8);
                writer.Write(entry.Value.ToJsonString());
            }
        stream.Position = 0;
        return stream;
    }

    [Fact]
    public void ParsesArchiveInAnyEntryOrderAndKeepsInputOpen()
    {
        using var stream = Archive(Fixture().Reverse().ToDictionary());
        var package = LevelPackage.Read(stream);
        Assert.Equal(8, package.Entries.Count);
        Assert.True(stream.CanRead);
        Assert.Equal(32, package.Entries["level.json"].GetProperty("spawn").GetProperty("x").GetInt32());
    }

    [Theory]
    [InlineData("palettes/test.json")]
    [InlineData("tilesets/test.json")]
    [InlineData("tilemaps/test.json")]
    [InlineData("blocks/blocks.json")]
    [InlineData("scenes/scenes.json")]
    [InlineData("layouts/layouts.json")]
    public void RejectsMissingDependency(string entry)
    {
        var fixture = Fixture();
        fixture.Remove(entry);
        using var stream = Archive(fixture);
        Assert.Throws<InvalidDataException>(() => LevelPackage.Read(stream));
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(0)]
    [InlineData(2)]
    [InlineData(999)]
    public void RejectsUnknownVersion(int version)
    {
        var fixture = Fixture();
        fixture["level.json"]["version"] = version;
        using var stream = Archive(fixture);
        Assert.Throws<InvalidDataException>(() => LevelPackage.Read(stream));
    }

    [Theory]
    [InlineData(-2)]
    [InlineData(1)]
    [InlineData(int.MaxValue)]
    public void RejectsDanglingSceneReferences(int id)
    {
        var fixture = Fixture();
        fixture["layouts/layouts.json"][0]!["scenes"]![0]![0] = id;
        using var stream = Archive(fixture);
        Assert.Throws<InvalidDataException>(() => LevelPackage.Read(stream));
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(16)]
    [InlineData(256)]
    public void RejectsPixelsOutsideFourBitRange(int pixel)
    {
        var fixture = Fixture();
        fixture["tilesets/test.json"]["tiles"]![0]!["data"]![0]![0] = pixel;
        using var stream = Archive(fixture);
        Assert.Throws<InvalidDataException>(() => LevelPackage.Read(stream));
    }

    [Theory]
    [InlineData("NaN")]
    [InlineData("Infinity")]
    [InlineData("65537")]
    [InlineData("-65537")]
    public void RejectsInvalidSpawnCoordinates(string coordinate)
    {
        var fixture = Fixture();
        fixture["level.json"]["spawn"]!["x"] = coordinate;
        using var stream = Archive(fixture);
        Assert.Throws<InvalidDataException>(() => LevelPackage.Read(stream));
    }

    [Fact]
    public void RejectsRaggedMatrices()
    {
        var fixture = Fixture();
        fixture["blocks/blocks.json"][0]!["maps"]![0]!.AsArray().RemoveAt(0);
        using var stream = Archive(fixture);
        Assert.Throws<InvalidDataException>(() => LevelPackage.Read(stream));
    }

    [Fact]
    public void RejectsDuplicateZipEntries()
    {
        using var stream = Archive(Fixture());
        using (var archive = new ZipArchive(stream, ZipArchiveMode.Update, true))
        {
            using var writer = new StreamWriter(archive.CreateEntry("level.json").Open());
            writer.Write("{}");
        }
        stream.Position = 0;
        Assert.Throws<InvalidDataException>(() => LevelPackage.Read(stream));
    }

    [Theory]
    [InlineData(false, false)]
    [InlineData(false, true)]
    [InlineData(true, false)]
    [InlineData(true, true)]
    public void AtlasAppliesPaletteAndBothFlipAxes(bool flipped, bool mirrored)
    {
        using var stream = Archive(Fixture(flipped, mirrored));
        var atlas = new LevelAtlas(LevelPackage.Read(stream), ["test"]);
        Assert.Equal(1, atlas.MapOffsets["test"]);
        for (int row = 0; row < 8; row++)
            for (int col = 0; col < 8; col++)
            {
                int sourceRow = flipped ? 7 - row : row;
                int sourceCol = mirrored ? 7 - col : col;
                Assert.Equal(16 + (sourceRow + sourceCol * 2) % 16, atlas.Pixels[row * 512 + 16 + col]);
                Assert.Equal(0, atlas.Pixels[row * 512 + col]);
            }
    }

    [Fact]
    public void EmptyTileReferencesStayTransparent()
    {
        var fixture = Fixture();
        fixture["tilemaps/test.json"]["maps"]![0]!["cells"]![0]![0]!["tile"] = -1;
        using var stream = Archive(fixture);
        var atlas = new LevelAtlas(LevelPackage.Read(stream), ["test"]);
        int x = atlas.MapOffsets["test"] * 16;
        Assert.Equal(0, atlas.Pixels[x]);
        Assert.NotEqual(0, atlas.Pixels[x + 8]);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(2)]
    public void RejectsPaletteBanksOutsidePalette(int bank)
    {
        var fixture = Fixture();
        fixture["tilemaps/test.json"]["maps"]![0]!["cells"]![0]![0]!["palette"] = bank;
        using var stream = Archive(fixture);
        Assert.Throws<InvalidDataException>(() => LevelPackage.Read(stream));
    }
}
