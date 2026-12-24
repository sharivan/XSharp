using System.Text.Json;
using System.Text.Json.Nodes;
using XSharp.Engine.IO;
using XSharp.Engine.Levels;
using Xunit;

namespace XSharp.Tests;

public sealed class LevelAnimationPreflightTests
{
    private static LevelPackage Read(Dictionary<string, JsonNode> entries)
    {
        using var archive = LevelPackageTests.Archive(entries);
        return LevelPackage.Read(archive);
    }

    private static void Reject(LevelPackage package, string className)
    {
        Assert.Throws<InvalidDataException>(() => package.ValidateForRuntime());
        var error = Assert.Single(package.InspectEntities());
        Assert.Equal(className, error.ClassName);
        Assert.False(string.IsNullOrWhiteSpace(error.Message));
    }

    private static LevelPackage Palette(int start, int delay, int primary, int alternate)
    {
        static JsonNode Program(int count) => JsonSerializer.SerializeToNode(new PaletteAnimationData
        {
            FirstColor = 1,
            Frames = Enumerable.Range(0, count).Select(i => new PaletteAnimationFrame
            {
                Duration = 3, Colors = [(ushort)(i + 1)]
            }).ToArray()
        })!;

        var entries = LevelPackageTests.Fixture();
        var properties = new JsonObject
        {
            ["Program"] = "animations/base.json", ["StartFrame"] = start, ["InitialDelay"] = delay
        };
        entries["animations/base.json"] = Program(primary);
        if (alternate > 0)
        {
            properties["AlternateProgram"] = "animations/alt.json";
            properties["AlternateWeapon"] = "shotgun_ice";
            entries["animations/alt.json"] = Program(alternate);
        }
        entries["entities/entities.json"].AsArray().Add(new JsonObject
        {
            ["ClassName"] = "env_palette_animation", ["Properties"] = properties
        });
        return Read(entries);
    }

    [Theory]
    [InlineData(-1, 0, 1, 0)]
    [InlineData(1, 0, 1, 0)]
    [InlineData(0, -1, 1, 0)]
    [InlineData(1, 0, 1, 2)]
    [InlineData(1, 0, 2, 1)]
    public void PaletteStartMustBeValidForBothInventoryStates(int start, int delay, int primary, int alternate)
    {
        Reject(Palette(start, delay, primary, alternate), "env_palette_animation");
    }

    [Theory]
    [InlineData(0, 0, 1, 0)]
    [InlineData(1, 5, 2, 3)]
    public void PaletteAcceptsTheLastAvailableStartFrame(int start, int delay, int primary, int alternate)
    {
        var package = Palette(start, delay, primary, alternate);
        package.ValidateForRuntime();
        Assert.Empty(package.InspectEntities());
    }

    private static LevelPackage Scenery(int width, int height, int lastIndex, params string[] classes) =>
        Read(SceneryEntries(width, height, lastIndex, classes));

    private static Dictionary<string, JsonNode> SceneryEntries(int width, int height, int lastIndex, params string[] classes)
    {
        var entries = LevelPackageTests.Fixture();
        const string path = "animations/scenery.json";
        entries[path] = JsonSerializer.SerializeToNode(new
        {
            width, height, indices = new byte[] { 0, 1, 2, (byte)lastIndex }
        })!;
        foreach (string name in classes)
            entries["entities/entities.json"].AsArray().Add(JsonSerializer.SerializeToNode(new
            {
                ClassName = name, Properties = new { Image = path }
            }));
        return entries;
    }

    private static LevelPackage Parallax(int? requestedBank, int defaultBank, int indexedBank)
    {
        var entries = SceneryEntries(2, 2, 127, "env_parallax_plane");
        if (requestedBank.HasValue)
            entries["entities/entities.json"][0]!["Properties"]!["BackgroundTileBank"] = requestedBank.Value;
        entries["level.json"]["backgroundTile"] = defaultBank;
        entries["resources/index.json"] = new JsonArray(new JsonObject
        {
            ["backgroundTile"] = indexedBank, ["path"] = null
        });
        return Read(entries);
    }

    [Fact]
    public void ParallaxRejectsAnUnavailableBackgroundTileBankBeforeActivation()
    {
        var package = Parallax(2, 0, 0);
        Assert.Throws<InvalidDataException>(() => package.ForResources(new(0, 2, 0)));
        Reject(package, "env_parallax_plane");
    }

    [Theory]
    [InlineData(null, 0, 0)]
    [InlineData(-1, 0, 0)]
    [InlineData(0, 0, 0)]
    [InlineData(2, 2, 0)]
    [InlineData(2, 0, 2)]
    public void ParallaxAllowsNoSwitchAndAvailableBackgroundTileBanks(int? requestedBank, int defaultBank, int indexedBank)
    {
        var package = Parallax(requestedBank, defaultBank, indexedBank);
        package.ValidateForRuntime();
        Assert.Empty(package.InspectEntities());
        if (requestedBank is >= 0)
            Assert.Same(package, package.ForResources(new(0, requestedBank.Value, 0)));
    }

    [Theory]
    [InlineData("env_scrolling_overlay", 2, 1, 3)]
    [InlineData("env_scrolling_overlay", 2, 2, 4)]
    [InlineData("env_parallax_plane", 1, 2, 127)]
    [InlineData("env_parallax_plane", 2, 2, 128)]
    public void SceneryChecksDimensionsAndIndexRangeBeforeEngineCreation(string name, int width, int height, int lastIndex)
    {
        Reject(Scenery(width, height, lastIndex, name), name);
    }

    [Theory]
    [InlineData("width", null)]
    [InlineData("height", "2")]
    [InlineData("indices", "#")]
    [InlineData("indices", null)]
    public void MalformedShapeAndPixelFieldsAreReportedPerEntity(string field, string? value)
    {
        var entries = SceneryEntries(2, 2, 3, "env_scrolling_overlay");
        entries["animations/scenery.json"][field] = value;
        Reject(Read(entries), "env_scrolling_overlay");
    }

    [Fact]
    public void APlaneSharedByBothRolesStillNeedsValidOverlayIndices()
    {
        Reject(Scenery(2, 2, 4, "env_parallax_plane", "env_scrolling_overlay"), "env_scrolling_overlay");
    }

    [Theory]
    [InlineData("env_scrolling_overlay", 3)]
    [InlineData("env_parallax_plane", 127)]
    public void SceneryAcceptsTheHighestIndexForItsRole(string name, int lastIndex)
    {
        var package = Scenery(2, 2, lastIndex, name);
        package.ValidateForRuntime();
        Assert.Empty(package.InspectEntities());
    }
}
