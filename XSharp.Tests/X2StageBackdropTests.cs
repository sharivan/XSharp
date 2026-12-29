using System.Text.Json.Nodes;
using XSharp.Engine.Entities.Triggers;
using XSharp.Engine.IO;
using XSharp.Graphics;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData(0, 0x1042)]
    [InlineData(1, 0x0C01)]
    [InlineData(2, 0)]
    [InlineData(3, 0)]
    [InlineData(4, 0x1C88)]
    [InlineData(5, 0x1400)]
    [InlineData(6, 0)]
    [InlineData(7, 0)]
    [InlineData(8, 0)]
    [InlineData(9, 0x1C86)]
    [InlineData(10, 0x1000)]
    [InlineData(11, 0x0443)]
    [InlineData(12, 1)]
    public void X2StageBackdropReadsTheBaseTransferSeparatelyFromTransparentTiles(int stage, int word)
    {
        var root = PalettePackage("X2", (ushort)stage);
        var expected = new Color((word & 31) << 3, (word >> 5 & 31) << 3, (word >> 10 & 31) << 3);
        Assert.Equal(expected, JsonLevelLoader.ReadNativeBackdrop(root));
        Assert.Equal("#00000000", root.Entries["palettes/BackgroundPalette.json"].GetProperty("colors")[0].GetString());
    }

    [Fact]
    public void X2StageBackdropTracksPaletteZeroWritesAndRestoresTheSelectedSnapshot()
    {
        using var graphics = new StageGraphics(engine);
        var root = PalettePackage("X2", 4);
        var loader = LoadStageGraphics(root, root.DefaultResources);
        var sky = new Color(64, 32, 56);
        var dark = new Color(0, 0, 0);
        Assert.Equal(sky, loader.NativeBackdrop);
        var cave = root.AvailableResourceStates.First(s => s.Palette == 1);
        loader.SelectGraphics(engine, cave, DynamicProperty.BACKGROUND_TILE);
        Assert.Equal(sky, loader.NativeBackdrop);
        foreach (int selector in new[] { 1, 2, 3, 4, 2, 1, 0 })
        {
            var state = root.AvailableResourceStates.First(s => s.Palette == selector);
            loader.SelectGraphics(engine, state, DynamicProperty.PALETTE);
            Assert.Equal(selector is 1 or 2 ? dark : sky, loader.NativeBackdrop);
            Assert.Equal("#00000000", root.ForResources(state).Entries["palettes/BackgroundPalette.json"]
                .GetProperty("colors")[0].GetString());
        }
        loader.SelectGraphics(engine, cave);
        Assert.Equal(dark, loader.NativeBackdrop);
        loader.SelectGraphics(engine, root.DefaultResources);
        Assert.Equal(sky, loader.NativeBackdrop);
    }

    [Theory]
    [InlineData(4, "X2/04", false, true, true, 0)]
    [InlineData(4, "X2/04", true, false, true, 0)]
    [InlineData(4, "X2/04", true, true, false, 0)]
    [InlineData(4, "X1/04", true, true, true, 0)]
    [InlineData(3, "X2/03", true, true, true, 6)]
    [InlineData(4, "X2/04", true, true, true, 5)]
    [InlineData(5, "X2/05", true, true, true, 32)]
    [InlineData(5, "X2/05", true, true, true, 6)]
    [InlineData(12, "X2/12", true, true, true, 2)]
    [InlineData(13, "X2/13", true, true, true, 0)]
    public void X2StageBackdropRequiresTheReviewedPackageAndSelector(int stage, string id, bool pinned,
        bool native, bool events, int selector)
    {
        var entries = LevelPackageTests.Fixture();
        var level = entries["level.json"];
        level["game"] = "X2";
        level["stageId"] = stage;
        level["id"] = id;
        level["palette"] = selector;
        level["nativeControllers"] = native;
        if (pinned) level["sourceSha1"] = "637079014421563283CDED6AEAA0604597B2E33C";
        if (events) entries["events/native.json"] = new JsonArray();
        using var stream = LevelPackageTests.Archive(entries);
        Assert.Null(JsonLevelLoader.ReadNativeBackdrop(LevelPackage.Read(stream)));
    }
}
