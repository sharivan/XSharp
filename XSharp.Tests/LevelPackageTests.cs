using System.IO.Compression;
using System.Text;
using System.Text.Json.Nodes;
using XSharp.Engine.IO;
using XSharp.Engine.Levels;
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

    private static Dictionary<string, JsonNode> AlternateRouteFixture()
    {
        var fixture = Fixture();
        fixture["level.json"]["game"] = "X3";
        fixture["level.json"]["stageId"] = 11;
        fixture["layouts/variants.json"] = JsonNode.Parse("""
            [{"condition":"VileAlive","directory":16,"tilemap":"test","changes":[]}]
            """)!;
        fixture["events/vile-alive.json"] = JsonNode.Parse("""
            {"stageId":14,"events":[],"entities":[],"checkpoints":[],"animations":{},"resources":[]}
            """)!;
        return fixture;
    }

    [Theory]
    [InlineData("entities", """[{"ClassName":"logic_script","Properties":{"script":"missing"}}]""")]
    [InlineData("checkpoints", """[{"id":1}]""")]
    [InlineData("resources", """[{"palette":1,"path":"resources/snapshots/missing.xlevel"}]""")]
    [InlineData("animations", """{"outside.json":{}}""")]
    [InlineData("stageId", "13")]
    public void RuntimePreflightChecksThePlayableAlternateRoute(string member, string invalid)
    {
        var fixture = AlternateRouteFixture();
        using var valid = Archive(fixture);
        LevelPackage.Read(valid).ValidateForRuntime();

        fixture["events/vile-alive.json"][member] = JsonNode.Parse(invalid);
        using var stream = Archive(fixture);
        var package = LevelPackage.Read(stream);
        // Explicit selection already observes the failure. The same package
        // must fail preflight before an editor can publish either route.
        Assert.Throws<InvalidDataException>(() => package.ForStageVariant(StageVariant.VileAlive, null).ValidateForRuntime());
        Assert.Throws<InvalidDataException>(package.ValidateForRuntime);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void RuntimePreflightChecksEveryCheckpointAgainstItsOwnResourceIndex(bool alternate)
    {
        var fixture = AlternateRouteFixture();
        var first = JsonNode.Parse("""
            {"id":0,"spawn":{"x":16,"y":32},"camera":{"x":0,"y":0},
             "boundingBox":{"origin":{"x":0,"y":0},"mins":{"x":0,"y":0},"maxs":{"x":256,"y":256}}}
            """)!;
        var second = first.DeepClone();
        second["id"] = 1;
        second["palette"] = 2;
        var checkpoints = new JsonArray(first, second);
        // A state declared by the other route cannot serve this checkpoint.
        var otherIndex = JsonNode.Parse("""[{"palette":2,"path":null}]""")!;
        if (alternate)
        {
            fixture["events/vile-alive.json"]["checkpoints"] = checkpoints;
            fixture["resources/index.json"] = otherIndex;
        }
        else
        {
            fixture["checkpoints/checkpoints.json"] = checkpoints;
            fixture["events/vile-alive.json"]["resources"] = otherIndex;
        }

        using var stream = Archive(fixture);
        var package = LevelPackage.Read(stream);
        var selected = alternate ? package.ForStageVariant(StageVariant.VileAlive, null) : package;
        var loader = new JsonLevelLoader(selected);
        Assert.Same(selected, selected.ForResources(loader.ResourcesFor(0)));
        Assert.Throws<InvalidDataException>(() => selected.ForResources(loader.ResourcesFor(1)));
        Assert.Throws<InvalidDataException>(package.ValidateForRuntime);
    }

    [Theory]
    [InlineData("MinimumX", "invalid")]
    [InlineData("MaximumY", "invalid")]
    [InlineData("ReapplyWhileTouching", "perhaps")]
    public void CameraLockPreflightValidatesEditablePropertiesBeforeSpawning(string property, string badValue)
    {
        var fixture = Fixture();
        var entities = JsonNode.Parse("""
            [{"ClassName":"trigger_camera_lock","Properties":{
              "boundingBox":{"origin":{"x":40,"y":64},"mins":{"x":0,"y":0},"maxs":{"x":63,"y":144}},
              "extensions":[], "MinimumX":0,"MaximumY":512,"ReapplyWhileTouching":false
            }}]
            """)!;
        fixture["entities/entities.json"] = entities;
        using var valid = Archive(fixture);
        var usable = LevelPackage.Read(valid);
        Assert.Empty(usable.InspectEntities());
        usable.ValidateForRuntime();

        entities[0]!["Properties"]![property] = badValue;
        using var stream = Archive(fixture);
        var package = LevelPackage.Read(stream);
        var error = Assert.Single(package.InspectEntities());
        Assert.Equal("trigger_camera_lock", error.ClassName);
        Assert.Contains(property, error.Message);
        Assert.Contains(property, Assert.Throws<InvalidDataException>(package.ValidateForRuntime).Message);
    }

    [Theory]
    [InlineData("palette", 4, 0)]
    [InlineData(" Palette ", 0, 4)]
    public void RuntimePreflightChecksBothDynamicSelectorDirectionsInSparseIndexes(string property, int forward, int backward)
    {
        var fixture = Fixture();
        fixture["level.json"]["game"] = "X1";
        fixture["level.json"]["stageId"] = 6;
        fixture["entities/entities.json"] = new JsonArray(new JsonObject
        {
            ["ClassName"] = "trigger_change_dynamic_property",
            ["Properties"] = new JsonObject
            {
                ["origin"] = new JsonObject { ["x"] = 416, ["y"] = 800 },
                ["prop"] = property, ["orientation"] = "vertical", ["forward"] = forward, ["backward"] = backward
            }
        });
        // A custom map may never visit (4,0,4). The reachable palette state
        // (0,0,4) can reuse default graphics through a null path.
        var index = JsonNode.Parse("""[{"objectTile":4,"path":null},{"palette":4,"path":null}]""")!.AsArray();
        fixture["resources/index.json"] = index;
        using var valid = Archive(fixture);
        LevelPackage.Read(valid).ValidateForRuntime();

        index.RemoveAt(1);
        using var stream = Archive(fixture);
        var package = LevelPackage.Read(stream);
        Assert.Throws<InvalidDataException>(() => package.ForResources(new(0, 0, 4)));
        Assert.Throws<InvalidDataException>(package.ValidateForRuntime);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void RuntimePreflightChecksDynamicSelectorsInTheirOwnRoute(bool alternate)
    {
        var fixture = AlternateRouteFixture();
        var route = fixture["events/vile-alive.json"];
        var splitters = JsonNode.Parse("""
            [{"ClassName":"trigger_change_dynamic_property","Properties":{"origin":{"x":1536,"y":1120},
              "prop":"objectTile","orientation":"vertical","forward":1,"backward":0}}]
            """)!;
        fixture["entities/entities.json"] = splitters;
        route["entities"] = splitters.DeepClone();
        var index = JsonNode.Parse("""[{"objectTile":1,"path":null}]""")!;
        fixture["resources/index.json"] = index;
        route["resources"] = index.DeepClone();
        using var valid = Archive(fixture);
        LevelPackage.Read(valid).ValidateForRuntime();

        (alternate ? route["resources"]! : index).AsArray().Clear();
        using var stream = Archive(fixture);
        var package = LevelPackage.Read(stream);
        var other = package.ForStageVariant(StageVariant.VileAlive, null);
        var damaged = alternate ? other : package;
        var intact = alternate ? package : other;
        Assert.Same(intact, intact.ForResources(new(1, 0, 0)));
        Assert.Throws<InvalidDataException>(() => damaged.ForResources(new(1, 0, 0)));
        Assert.Throws<InvalidDataException>(package.ValidateForRuntime);
    }

    [Theory]
    [InlineData("foreground", false)]
    [InlineData("background", true)]
    public void RuntimePreflightChecksInventoryPalettesInEverySnapshot(string layer, bool snapshot)
    {
        var fixture = Fixture();
        fixture["layouts/palette-variant.json"] = JsonNode.Parse("""
            {"weapon":"example","foreground":"test","background":"test"}
            """)!;
        fixture["layouts/palette-variant.json"][layer] = "alternate";
        const string path = "resources/snapshots/next.xlevel";
        const string palette = "palettes/alternate.json";
        if (snapshot)
        {
            fixture[palette] = fixture["palettes/test.json"].DeepClone();
            fixture[palette]["name"] = "alternate";
            fixture["resources/index.json"] = new JsonArray(new JsonObject { ["palette"] = 1, ["path"] = path });
        }

        using var stream = Archive(fixture);
        if (snapshot)
        {
            // Only the nested state replaces the required palette.
            var replacement = fixture[palette].DeepClone();
            replacement["name"] = "other";
            using var nested = Archive(new() { [palette] = replacement });
            using var archive = new ZipArchive(stream, ZipArchiveMode.Update, leaveOpen: true);
            using var target = archive.CreateEntry(path).Open();
            nested.CopyTo(target);
        }
        stream.Position = 0;
        Assert.Throws<InvalidDataException>(() => LevelPackage.Read(stream).ValidateForRuntime());
    }

    [Theory]
    [InlineData(1, 31)]
    [InlineData(268435456, 32)]
    public void ChecksEveryReferencedColorBeforeBuildingPrimaryGraphics(int bank, int count)
    {
        var fixture = Fixture();
        fixture["tilemaps/test.json"]["maps"]![0]!["cells"]![1]![1]!["palette"] = bank;
        var colors = fixture["palettes/test.json"]["colors"]!.AsArray();
        while (colors.Count > count) colors.RemoveAt(colors.Count - 1);
        using var stream = Archive(fixture);
        Assert.Throws<InvalidDataException>(() => LevelPackage.Read(stream));

        // Keeping indices 0 through 14 makes the final partial bank valid.
        fixture["tilemaps/test.json"]["maps"]![0]!["cells"]![1]![1]!["palette"] = 1;
        foreach (var row in fixture["tilesets/test.json"]["tiles"]![0]!["data"]!.AsArray())
            for (int i = 0; i < row!.AsArray().Count; i++)
                if (row[i]!.GetValue<int>() == 15) row[i] = 14;
        using var valid = Archive(fixture);
        LevelPackage.Read(valid).ValidateForRuntime();
    }

    [Theory]
    [InlineData("foreground", false, 16)]
    [InlineData("background", true, 31)]
    public void RuntimePreflightChecksInventoryPaletteIndicesInEverySnapshot(string layer, bool snapshot, int shortSize)
    {
        var fixture = Fixture();
        var layouts = fixture["layouts/layouts.json"].AsArray();
        var background = layouts[0]!.DeepClone();
        background["name"] = "BackgroundLayout";
        layouts.Add(background);
        fixture["layouts/palette-variant.json"] = JsonNode.Parse("""
            {"weapon":"example","foreground":"test","background":"test"}
            """)!;
        fixture["layouts/palette-variant.json"][layer] = "alternate";
        const string path = "resources/snapshots/next.xlevel";
        const string palette = "palettes/alternate.json";
        fixture[palette] = fixture["palettes/test.json"].DeepClone();
        fixture[palette]["name"] = "alternate";
        if (snapshot)
            fixture["resources/index.json"] = new JsonArray(new JsonObject { ["palette"] = 1, ["path"] = path });
        var alternate = snapshot ? fixture[palette].DeepClone() : fixture[palette];

        LevelPackage ReadVariant()
        {
            using var stream = Archive(fixture);
            if (snapshot)
            {
                using var nested = Archive(new() { [palette] = alternate });
                using var archive = new ZipArchive(stream, ZipArchiveMode.Update, leaveOpen: true);
                using var target = archive.CreateEntry(path).Open();
                nested.CopyTo(target);
            }
            stream.Position = 0;
            return LevelPackage.Read(stream);
        }

        // Bank 1 uses indices 16 through 31, including the very last color.
        ReadVariant().ValidateForRuntime();
        var colors = alternate["colors"]!.AsArray();
        while (colors.Count > shortSize)
            colors.RemoveAt(colors.Count - 1);
        var invalid = ReadVariant();
        Assert.Throws<InvalidDataException>(invalid.ValidateForRuntime);

        // A shorter palette is sufficient when the atlas only uses bank 0.
        foreach (var row in fixture["tilemaps/test.json"]["maps"]![0]!["cells"]!.AsArray())
            foreach (var cell in row!.AsArray())
                cell!["palette"] = 0;
        ReadVariant().ValidateForRuntime();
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
