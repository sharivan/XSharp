using System.Text.Json.Nodes;
using XSharp.Engine.IO;
using XSharp.Graphics;
using Xunit;

namespace XSharp.Tests;

public sealed class X1StageBackdropTests
{
    [Theory]
    [InlineData(0, 80, 56, 72)]
    [InlineData(1, 0, 0, 80)]
    [InlineData(2, 16, 56, 32)]
    [InlineData(3, 32, 0, 0)]
    [InlineData(4, 0, 0, 0)]
    [InlineData(5, 88, 176, 248)]
    [InlineData(6, 0, 16, 24)]
    [InlineData(7, 0, 0, 0)]
    [InlineData(8, 136, 208, 240)]
    [InlineData(9, 0, 0, 0)]
    [InlineData(10, 0, 0, 200)]
    [InlineData(11, 0, 0, 0)]
    [InlineData(12, 0, 0, 0)]
    public void ImportedStageUsesCgramZeroSeparatelyFromTransparentTileColors(int stage, int r, int g, int b)
    {
        string file = LevelReaderTests.ImportedResourceLevels().Select(a => (string)a[0])
            .Single(path => path.EndsWith(Path.Combine("X1", $"{stage:00}.xlevel")));
        var package = LevelPackage.Read(file);
        var expected = new Color(r, g, b);
        Assert.Equal(expected, JsonLevelLoader.ReadNativeBackdrop(package));
        var last = package.AvailableResourceStates.MaxBy(state => state.Palette);
        var snapshot = package.ForResources(last);
        Assert.Equal(expected, new JsonLevelLoader(snapshot, package).NativeBackdrop);
        Assert.Equal("#00000000", snapshot.Entries["palettes/BackgroundPalette.json"].GetProperty("colors")[0].GetString());
    }

    [Theory]
    [InlineData("X1", 5, "X1/05", false, true, 0)]
    [InlineData("X1", 5, "MyAirport", true, true, 0)]
    [InlineData("X1", 5, "X1/05", true, false, 0)]
    [InlineData("X1", 13, "X1/13", true, true, 0)]
    [InlineData("X2", 5, "X1/05", true, true, 0)]
    [InlineData("X3", 5, "X1/05", true, true, 0)]
    [InlineData("X1", 8, "X1/08", true, true, 13)]
    public void StageNumberAloneCannotAssignTheOriginalBackdrop(string game, int stage, string id, bool pinned,
        bool native, int palette)
    {
        var entries = LevelPackageTests.Fixture();
        var level = entries["level.json"];
        level["game"] = game;
        level["stageId"] = stage;
        level["id"] = id;
        level["palette"] = palette;
        level["nativeControllers"] = native;
        if (pinned) level["sourceSha1"] = "449A00631208FBCC8D58209E66D0D488674B7FB1";
        entries["events/native.json"] = new JsonArray();
        using var stream = LevelPackageTests.Archive(entries);
        Assert.Null(JsonLevelLoader.ReadNativeBackdrop(LevelPackage.Read(stream)));
    }
}
