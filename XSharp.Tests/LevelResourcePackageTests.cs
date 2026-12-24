using System.IO.Compression;
using System.Text.Json.Nodes;
using XSharp.Engine.Content;
using XSharp.Engine.IO;
using Xunit;

namespace XSharp.Tests;

public class LevelResourcePackageTests
{
    internal static MemoryStream Package(string? index = null, bool withSnapshot = true, bool transparentVariant = false)
    {
        var fixture = LevelPackageTests.Fixture();
        fixture["level.json"]["game"] = "X2";
        fixture["level.json"]["stageId"] = 8;
        fixture["resources/index.json"] = JsonNode.Parse(index ?? """[{"objectTile":1,"backgroundTile":0,"palette":0,"path":"resources/snapshots/shared.xlevel"},{"objectTile":2,"backgroundTile":0,"palette":0,"path":"resources/snapshots/shared.xlevel"},{"objectTile":3,"backgroundTile":0,"palette":0,"path":null}]""")!;
        var stream = LevelPackageTests.Archive(fixture);
        if (withSnapshot)
            using (var archive = new ZipArchive(stream, ZipArchiveMode.Update, true))
            {
                using var target = archive.CreateEntry("resources/snapshots/shared.xlevel").Open();
                using var snapshot = new ZipArchive(target, ZipArchiveMode.Create, true);
                using var json = new StreamWriter(snapshot.CreateEntry("tilesets/test.json").Open());
                var replacement = LevelPackageTests.Fixture()["tilesets/test.json"];
                replacement["tiles"]![0]!["data"]![0]![0] = 15;
                json.Write(replacement.ToJsonString());
                json.Dispose();
                using var colors = new StreamWriter(snapshot.CreateEntry("palettes/test.json").Open());
                var palette = LevelPackageTests.Fixture()["palettes/test.json"];
                palette["colors"]![0] = "#00FF00FF";
                if (transparentVariant)
                    for (int i = 16; i < 32; i++)
                        palette["colors"]![i] = "#00000000";
                colors.Write(palette.ToJsonString());
            }
        stream.Position = 0;
        return stream;
    }
    [Theory]
    [InlineData(1)]
    [InlineData(3)]
    public void PreflightOfSharedSnapshotResolvesInheritedCheckpointsOnTheLevel(int objectTile)
    {
        using var stream = Package();
        using (var archive = new ZipArchive(stream, ZipArchiveMode.Update, true))
        {
            using var writer = new StreamWriter(archive.CreateEntry("checkpoints/checkpoints.json").Open());
            writer.Write($$$"""
                [{"id":0,"objectTile":{{{objectTile}}},"spawn":{"x":16,"y":32},"camera":{"x":0,"y":0},
                  "boundingBox":{"origin":{"x":0,"y":0},"mins":{"x":0,"y":0},"maxs":{"x":256,"y":256}}
                }]
                """);
        }
        stream.Position = 0;
        var root = LevelPackage.Read(stream);
        root.ValidateForRuntime();
        var merged = root.ForResources(new(1, 0, 0));
        Assert.NotSame(root, merged);
        Assert.False(merged.Entries.ContainsKey("resources/index.json"));
        merged.ValidateForRuntime();
    }

    [Fact]
    public void PreflightRejectsSnapshotsThatChangeGeometryMapRanges()
    {
        using var stream = Package();
        using (var archive = new ZipArchive(stream, ZipArchiveMode.Update, true))
        {
            var entry = archive.GetEntry("resources/snapshots/shared.xlevel")!;
            using var target = entry.Open();
            using var snapshot = new ZipArchive(target, ZipArchiveMode.Update, true);
            var tilemap = LevelPackageTests.Fixture()["tilemaps/test.json"];
            var maps = tilemap["maps"]!.AsArray();
            var extra = maps[0]!.DeepClone();
            extra["id"] = 1;
            maps.Add(extra);
            using var writer = new StreamWriter(snapshot.CreateEntry("tilemaps/test.json").Open());
            writer.Write(tilemap.ToJsonString());
        }
        stream.Position = 0;
        var package = LevelPackage.Read(stream);
        Assert.Contains("tilemap ranges", Assert.Throws<InvalidDataException>(package.ValidateForRuntime).Message);
    }

    [Fact]
    public void SharedSnapshotsAreCachedAndInheritGeometryWithoutMutatingTheirBase()
    {
        using var stream = Package();
        var level = LevelPackage.Read(stream);
        var first = level.ForResources(new(1, 0, 0));
        var second = level.ForResources(new(2, 0, 0));
        Assert.Same(first, second);
        Assert.Same(level, level.ForResources(new(3, 0, 0)));
        Assert.Equal(OriginalGame.X2, first.Game);
        Assert.Equal((ushort) 8, first.Stage);
        Assert.Equal(level.Entries["scenes/scenes.json"].GetRawText(), first.Entries["scenes/scenes.json"].GetRawText());
        Assert.Equal(15, first.Entries["tilesets/test.json"].GetProperty("tiles")[0].GetProperty("data")[0][0].GetInt32());
        Assert.NotEqual(first.Entries["tilesets/test.json"].GetRawText(), level.Entries["tilesets/test.json"].GetRawText());
        Assert.Equal(4, level.AvailableResourceStates.Count());
    }
    [Fact]
    public void MissingSnapshotIsRejectedWhileReadingBeforeTheWorldIsChanged()
    {
        using var stream = Package(withSnapshot: false);
        Assert.Throws<InvalidDataException>(() => LevelPackage.Read(stream));
    }
    [Theory]
    [InlineData(-1)]
    [InlineData(256)]
    public void InvalidResourceSelectorsAreRejected(int value)
    {
        using var stream = Package($"[{{\"objectTile\":{value},\"backgroundTile\":0,\"palette\":0,\"path\":null}}]", false);
        Assert.Throws<InvalidDataException>(() => LevelPackage.Read(stream));
    }
    [Fact]
    public void UnknownStateDoesNotSilentlyFallBackToUnrelatedGraphics()
    {
        using var stream = Package();
        var level = LevelPackage.Read(stream);
        Assert.Throws<InvalidDataException>(() => level.ForResources(new(99, 0, 0)));
    }
    [Fact]
    public void RuntimeEngineDoesNotReferenceTheRomDecoder()
    {
        Assert.DoesNotContain(typeof(Engine.BaseEngine).Assembly.GetReferencedAssemblies(), assembly => assembly.Name == "MegaEDX");
    }
    [Fact]
    public void TransparentMapZeroKeepsItsNativeIdEvenInAnotherPaletteBank()
    {
        var fixture = LevelPackageTests.Fixture();
        foreach (var row in fixture["tilesets/test.json"]["tiles"]![0]!["data"]!.AsArray())
            for (int x = 0; x < 8; x++)
                row![x] = 0;
        fixture["palettes/test.json"]["colors"]![16] = "#00000000";
        using var stream = LevelPackageTests.Archive(fixture);
        var atlas = new LevelAtlas(LevelPackage.Read(stream), new[] { "test" });
        Assert.Equal(0, atlas.MapOffsets["test"]);
    }
    [Fact]
    public void MapZeroIsVisibleWhenOnlyItsLastCellHasOpaquePixels()
    {
        var fixture = LevelPackageTests.Fixture();
        fixture["tilemaps/test.json"]["maps"]![0]!["cells"]![0]![0]!["tile"] = -1;
        using var stream = LevelPackageTests.Archive(fixture);
        var atlas = new LevelAtlas(LevelPackage.Read(stream), new[] { "test" });
        Assert.Equal(1, atlas.MapOffsets["test"]);
    }
}
