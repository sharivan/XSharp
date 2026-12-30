using System.IO.Compression;
using System.Text;
using System.Text.Json.Nodes;
using XSharp.Engine.IO;
using Xunit;

namespace XSharp.Tests;

public class LevelSnapshotReuseTests
{
    private const string Tilemap = "tilemaps/test.json";
    private const string Tileset = "tilesets/test.json";
    private const string Palette = "palettes/test.json";

    private static LevelPackage Package(Action<Dictionary<string, JsonNode>>? edit = null, bool multiple = false)
    {
        var source = LevelPackageTests.Fixture();
        source["resources/index.json"] = JsonNode.Parse("""
            [{"objectTile":1,"backgroundTile":0,"palette":0,"path":"resources/snapshots/one.xlevel"}]
            """)!;
        if (multiple)
        {
            var index = source["resources/index.json"].AsArray();
            index.Add(JsonNode.Parse("""{"objectTile":2,"backgroundTile":0,"palette":0,"path":"resources/snapshots/one.xlevel"}"""));
            index.Add(JsonNode.Parse("""{"objectTile":3,"backgroundTile":0,"palette":0,"path":"resources/snapshots/three.xlevel"}"""));
        }
        using var stream = LevelPackageTests.Archive(source);
        using (var zip = new ZipArchive(stream, ZipArchiveMode.Update, true))
        {
            var overlay = LevelPackageTests.Fixture();
            overlay[Palette]["colors"]![16] = "#FFFE1200";
            edit?.Invoke(overlay);
            void Add(string path)
            {
                using var inner = zip.CreateEntry("resources/snapshots/" + path + ".xlevel").Open();
                using var snapshot = new ZipArchive(inner, ZipArchiveMode.Create);
                foreach (string name in new[] { Palette, Tilemap, Tileset })
                {
                    using var writer = new StreamWriter(snapshot.CreateEntry(name).Open(), Encoding.UTF8);
                    writer.Write(overlay[name].ToJsonString());
                }
            }
            Add("one");
            if (multiple)
            {
                overlay[Palette]["colors"]![16] = "#FF002255";
                Add("three");
                Add("unused");
            }
        }
        stream.Position = 0;
        return LevelPackage.Read(stream);
    }

    [Fact]
    public void MatchingGraphicsKeepTheirValidatedJsonInsideOnePackage()
    {
        var root = Package();
        var variant = root.ForResources(new(1, 0, 0));
        Assert.Equal(root.Entries[Tilemap], variant.Entries[Tilemap]);
        Assert.Equal(root.Entries[Tileset], variant.Entries[Tileset]);
        Assert.NotEqual(root.Entries[Palette], variant.Entries[Palette]);
        var image = new LevelAtlas(root, ["test"]);
        Assert.Same(image, image.ForSnapshot(variant, variant.SharesTileData(root)));
        Assert.NotSame(image.Pixels, new LevelAtlas(root, ["test"]).Pixels);
        Assert.NotEqual(root.Entries[Tileset], Package().Entries[Tileset]);
        Assert.Equal("#FFFE1200", variant.Entries[Palette].GetProperty("colors")[16].GetString());
        root.ValidateForRuntime();
    }

    [Fact]
    public void SharedSelectorsAndUnusedSnapshotsKeepTheCorrectPaletteAndTileSource()
    {
        var root = Package(multiple: true);
        var third = root.ForResources(new(3, 0, 0));
        var first = root.ForResources(new(2, 0, 0));
        Assert.Same(first, root.ForResources(new(1, 0, 0)));
        Assert.NotSame(first, third);
        Assert.True(first.SharesTileData(third));
        Assert.True(third.SharesTileData(root));
        Assert.Equal("#FFFE1200", first.Entries[Palette].GetProperty("colors")[16].GetString());
        Assert.Equal("#FF002255", third.Entries[Palette].GetProperty("colors")[16].GetString());
        root.ValidateForRuntime();
    }

    [Fact]
    public void SameLengthTileChangeDoesNotReuseAStaleImage()
    {
        var root = Package(edit => edit[Tileset]["tiles"]![0]!["data"]![0]![0] = 7);
        var variant = root.ForResources(new(1, 0, 0));
        Assert.NotEqual(root.Entries[Tileset], variant.Entries[Tileset]);
        var original = new LevelAtlas(root, ["test"]);
        var changed = original.ForSnapshot(variant, variant.SharesTileData(root));
        Assert.NotSame(original, changed);
        Assert.Equal(new LevelAtlas(variant, ["test"]).Pixels, changed.Pixels);
        Assert.Equal(16, original.Pixels[16]);
        Assert.Equal(23, changed.Pixels[16]);
        Assert.Equal(16, new LevelAtlas(root, ["test"]).Pixels[16]);
    }

    [Fact]
    public void IdenticalTilesWithAShorterPaletteStillRequireValidation()
    {
        var root = Package(edit => edit[Palette]["colors"]!.AsArray().RemoveAt(31));
        Assert.Contains("palette bank", Assert.Throws<InvalidDataException>(() => root.ForResources(new(1, 0, 0))).Message);
        Assert.Throws<InvalidDataException>(root.ValidateForRuntime);
        Assert.Equal(32, root.Entries[Palette].GetProperty("colors").GetArrayLength());
    }

    [Fact]
    public void SameLengthMapChangeStillChecksTileReferences()
    {
        var root = Package(edit => edit[Tilemap]["maps"]![0]!["cells"]![0]![0]!["tile"] = 1);
        Assert.Contains("tile reference", Assert.Throws<InvalidDataException>(root.ValidateForRuntime).Message);
    }

    [Fact]
    public void AlphaOnlyChangesCanMakeMapZeroTransparent()
    {
        var root = Package(edit =>
        {
            for (int i = 16; i < 32; i++) edit[Palette]["colors"]![i] = "#001144FF";
        });
        var variant = root.ForResources(new(1, 0, 0));
        Assert.Equal(1, new LevelAtlas(root, ["test"]).MapOffsets["test"]);
        var image = new LevelAtlas(variant, ["test"]);
        Assert.Equal(0, image.MapOffsets["test"]);
        Assert.Equal(1, image.ForSnapshot(root, root.SharesTileData(variant)).MapOffsets["test"]);
        root.ValidateForRuntime();
    }
}
