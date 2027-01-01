using System.Text.Json;
using System.Text.Json.Nodes;
using XSharp.Engine;
using XSharp.Engine.Demos;
using XSharp.Engine.IO;
using Xunit;

namespace XSharp.Tests;

public sealed class X2MovieResourcesTests
{
    private static LevelPackage Map(string game = "X2")
    {
        var fixture = LevelPackageTests.Fixture();
        fixture["level.json"]["game"] = game;
        fixture["level.json"]["stageId"] = 1;
        fixture["level.json"]["objectTile"] = 0;
        fixture["resources/index.json"] = JsonNode.Parse("""
            [
                {"objectTile":3,"path":null},
                {"objectTile":4,"palette":1,"path":null},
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
        ram[0xD0] = 2;
        ram[0xD1] = ram[0xD2] = 4;
        ram[0x1FAD] = 1;
        ram[0x1F18] = 3;
        ram[0x1F1B] = 4;
        ram[0x41] = ram[0x51] = ram[0x91] = 1;
        return ram;
    }

    [Theory]
    [InlineData(0, 0, 0)]
    [InlineData(3, 0, 0)]
    [InlineData(4, 0, 1)]
    [InlineData(2, 1, 2)]
    public void SelectAllThreeResourceBytesFromOneAvailableEntry(byte objects, byte background, byte palette)
    {
        var ram = Playing();
        ram[0x1F18] = objects;
        ram[0x1F19] = background;
        ram[0x1F1A] = palette;
        Assert.Equal(new LevelResourceState(objects, background, palette), BizHawkStart.X2Resources(Map(), ram));
    }

    [Theory]
    [InlineData(0x40, 2)]
    [InlineData(0x50, 1)]
    [InlineData(0x90, 2)]
    [InlineData(0xF4, 1)]
    [InlineData(0xF5, 1)]
    [InlineData(0xD0, 0)]
    [InlineData(0xD1, 2)]
    [InlineData(0xD2, 2)]
    [InlineData(0xD3, 1)]
    [InlineData(0x9D9, 0)]
    [InlineData(0x1FAD, 3)]
    [InlineData(0x1F1A, 1)]
    public void RejectUnfinishedOrUnrelatedSelections(int address, byte value)
    {
        var ram = Playing();
        ram[address] = value;
        Assert.Null(BizHawkStart.X2Resources(Map(), ram));
    }

    [Fact]
    public void RejectMissingOrMismatchedInputs()
    {
        var ram = Playing();
        Assert.Null(BizHawkStart.X2Resources(null, ram));
        Assert.Null(BizHawkStart.X2Resources(Map("X1"), ram));
        Assert.Null(BizHawkStart.X2Resources(Map("X3"), ram));
        Assert.Null(BizHawkStart.X2Resources(Map(), ram.AsSpan(0, ram.Length - 1)));
    }
}

[Collection("Engine singleton")]
public sealed class X2MovieResourceHostTests
{
    [BizHawkCaptureTheory("XSHARP_TEST_X2_CAPTURES")]
    [InlineData("Moth Stage (slope jumps)", 569, 537)]
    public void ASelectedObjectSetOutlivesTheFirstPaletteChange(string title, int states, int idleStates)
    {
        string folder = Path.Combine(Environment.GetEnvironmentVariable("XSHARP_TEST_X2_CAPTURES")!, title);
        var movie = Bk2MovieFile.Read(Path.Combine(folder, "source.bk2"));
        Assert.Equal(states, movie.FrameCount + 1);
        using var stage = new PackagedStage(true, nativeCameraBounds: true);
        stage.LoadMovie(MovieSceneTrace.RequireStartup(movie));
        var game = stage.Game;
        MovieSceneTrace.WaitForStand(game, 1200);
        game.Demo.StartPartialPlayback(movie);
        try
        {
            using var samples = File.OpenRead(Path.Combine(folder, "scene-memory.bin"));
            var ram = new byte[8192];
            int idle = 0;
            for (int display = 0; display < states; ++display)
            {
                if (display != 0) game.AdvanceMovieLogic();
                samples.ReadExactly(ram);
                Assert.Equal((int)ram[0x1F18], game.ObjectTile);
                Assert.Equal((int)ram[0x1F19], game.BackgroundTile);
                Assert.Equal((int)ram[0x1F1A], game.Palette);
                if (BizHawkStart.X2Resources(game.CurrentLevelPackage, ram).HasValue) ++idle;
                if (display is 0 or 358 or 428)
                {
                    var globals = JsonSerializer.SerializeToElement(game.ObserveMovieSceneGlobals());
                    Assert.Equal(new int[] { ram[0x1F18], ram[0x1F19], ram[0x1F1A] },
                        globals.GetProperty("x2ResourceRequest").Deserialize<int[]>());
                }
            }
            Assert.Equal(samples.Length, samples.Position);
            Assert.Equal(0, game.Demo.CapturedHolds);
            Assert.Equal(idleStates, idle);
        }
        finally { game.Demo.StopPlayback(); }
    }
}
