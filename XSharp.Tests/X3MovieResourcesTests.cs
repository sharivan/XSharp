using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Nodes;
using XSharp.Engine;
using XSharp.Engine.Demos;
using XSharp.Engine.IO;
using Xunit;

namespace XSharp.Tests;

public sealed class X3MovieResourcesTests
{
    private static LevelPackage Map(string game = "X3")
    {
        var fixture = LevelPackageTests.Fixture();
        fixture["level.json"]["game"] = game;
        fixture["level.json"]["stageId"] = 5;
        fixture["level.json"]["objectTile"] = 0;
        fixture["resources/index.json"] = JsonNode.Parse("""
            [
                {"objectTile":3,"path":null},
                {"objectTile":5,"palette":1,"path":null},
                {"objectTile":2,"backgroundTile":1,"palette":2,"path":null}
            ]
            """);
        using var stream = LevelPackageTests.Archive(fixture);
        return LevelPackage.Read(stream);
    }

    private static byte[] Playing()
    {
        var ram = new byte[8192];
        ram[0x9D9] = 2;
        ram[0xD2] = 4;
        ram[0x1FAE] = 5;
        ram[0x1F18] = 5;
        ram[0x1F1A] = 1;
        ram[0x1F1B] = 3;
        // Retired descriptors can still have nonzero counts.
        ram[0x41] = ram[0x51] = ram[0x91] = 1;
        return ram;
    }

    [Theory]
    [InlineData(0, 0, 0)]
    [InlineData(3, 0, 0)]
    [InlineData(5, 0, 1)]
    [InlineData(2, 1, 2)]
    public void BindAnAvailableIdleKeyAsOneSelection(byte objects, byte background, byte palette)
    {
        var ram = Playing();
        ram[0x1F18] = objects;
        ram[0x1F19] = background;
        ram[0x1F1A] = palette;
        var map = Map();
        Assert.Equal(new LevelResourceState(objects, background, palette), BizHawkStart.X3Resources(map, ram));
        Assert.Equal(new LevelResourceState(0, 0, 0), map.DefaultResources);
    }

    [Theory]
    [InlineData(0x9D9, 0)]
    [InlineData(0xD2, 2)]
    [InlineData(0xD3, 1)]
    [InlineData(0x1FAE, 8)]
    [InlineData(0x40, 2)]
    [InlineData(0x50, 1)]
    [InlineData(0x90, 3)]
    [InlineData(0xF4, 1)]
    [InlineData(0xF5, 1)]
    [InlineData(0x1F18, 3)] // Object 3 alone exists. Palette 1 belongs to another key.
    public void IgnoreStaleAndUnfinishedRequests(int address, byte value)
    {
        var ram = Playing();
        ram[address] = value;
        Assert.Null(BizHawkStart.X3Resources(Map(), ram));
    }

    [Fact]
    public void AnotherGameOrMissingStageCannotBindX3Resources()
    {
        var ram = Playing();
        Assert.Null(BizHawkStart.X3Resources(null, ram));
        Assert.Null(BizHawkStart.X3Resources(Map("X1"), ram));
        Assert.Null(BizHawkStart.X3Resources(Map("X2"), ram));
        Assert.Null(BizHawkStart.X3Resources(Map(), ram.AsSpan(0, ram.Length - 1)));
    }
}

[Collection("Engine singleton")]
public sealed class X3MovieResourceHostTests
{
    [BizHawkCaptureTheory("XSHARP_TEST_X3_CAPTURES")]
    [InlineData("Catfish Stage (heart tank)")]
    public void SavedSelectionPrecedesTheNextDynamicMarker(string title)
    {
        string root = Path.Combine(Environment.GetEnvironmentVariable("XSHARP_TEST_X3_CAPTURES")!, title);
        string input = Path.Combine(root, "source.bk2");
        Assert.Equal("DB12B9814498B394EE71602B56E59CED531697E8B23489EF496A8FAFF85B71DE",
            Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(input))));
        var movie = Bk2MovieFile.Read(input);
        byte[] samples = File.ReadAllBytes(Path.Combine(root, "scene-memory.bin"));
        Assert.Equal("1287DB69CA97760A820B49A9CEAA895EF07670C69D87D690E1398E6C5B8C5D62",
            Convert.ToHexString(SHA256.HashData(samples)));
        using var stage = new PackagedStage(true);
        stage.LoadMovie(MovieSceneTrace.RequireStartup(movie));
        var game = stage.Game;
        MovieSceneTrace.WaitForStand(game, 1200);
        game.Demo.StartPartialPlayback(movie);
        try
        {
            Assert.Equal(0, game.Demo.CapturedHolds);
            int idle = 0;
            for (int display = 0; display < 482; display++)
            {
                if (display != 0) game.AdvanceMovieLogic();
                var row = samples.AsSpan(display * 8192, 8192);
                Assert.Equal((int)row[0x1F18], game.ObjectTile);
                Assert.Equal((int)row[0x1F19], game.BackgroundTile);
                Assert.Equal((int)row[0x1F1A], game.Palette);
                if (BizHawkStart.X3Resources(game.CurrentLevelPackage, row).HasValue)
                    idle++;
                if (display is 0 or 305 or 325)
                {
                    var globals = JsonSerializer.SerializeToElement(game.ObserveMovieSceneGlobals());
                    Assert.Equal(new int[] { row[0x1F18], row[0x1F19], row[0x1F1A] },
                        globals.GetProperty("x3ResourceRequest").Deserialize<int[]>());
                }
            }
            Assert.Equal(462, idle);
        }
        finally { game.Demo.StopPlayback(); }
    }
}
