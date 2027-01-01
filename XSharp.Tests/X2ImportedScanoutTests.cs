using System.Security.Cryptography;
using XSharp.Engine;
using XSharp.Engine.Demos;
using Xunit;
using Presentation = XSharp.Tests.X2AirborneSearchTests.Presentation;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class X2ImportedScanoutTests
{
    private sealed class EntranceVideoAttribute : TheoryAttribute
    {
        public EntranceVideoAttribute()
        {
            if (!Directory.Exists(Environment.GetEnvironmentVariable("XSHARP_TEST_MOVIES")) ||
                !Directory.Exists(Environment.GetEnvironmentVariable(Presentation.Neons.DirectoryVariable)) ||
                !Directory.Exists(Environment.GetEnvironmentVariable(Presentation.Burner.DirectoryVariable)))
                Skip = "Set XSHARP_TEST_MOVIES and the Neons and Burner video directories.";
        }
    }

    [EntranceVideo]
    [InlineData("neons", 1, 260, false)]
    [InlineData("burner", 1, 259, false)]
    [InlineData("neons", 483, 509, false)]
    [InlineData("burner", 380, 394, false)]
    [InlineData("neons", 1, 917, true)]
    [InlineData("burner", 1, 797, true)]
    [InlineData("neons", 528, 621, false)]
    [InlineData("neons", 640, 811, false)]
    [InlineData("burner", 447, 562, false)]
    public void X2ImportedScanoutComparesThePresentedStageAtTheSameDisplay(string route, int first, int last,
        bool playerBanks)
    {
        var reference = route == "neons" ? Presentation.Neons : Presentation.Burner;
        byte[] index = File.ReadAllBytes(Path.Combine(Environment.GetEnvironmentVariable(reference.DirectoryVariable)!,
            "rgb24.sha256"));
        Assert.Equal(32 * reference.Displays, index.Length);
        Assert.Equal(reference.Rgb24, Convert.ToHexString(SHA256.HashData(index)));
        var movie = Bk2MovieFile.Read(Path.Combine(Environment.GetEnvironmentVariable("XSHARP_TEST_MOVIES")!,
            $"Moth Stage (begin with {route}).bk2"));
        var start = MovieSceneTrace.RequireStartup(movie);
        using var stage = new PackagedStage(true, keepFrames: true, nativeCameraBounds: true)
        {
            IncludePlayerBanks = playerBanks
        };
        var game = stage.Game;
        var raster = X2StageRaster.Attach(game);
        stage.LoadMovie(start);
        game.StageSize = (256, 224);
        game.DrawScale = 1;
        using var pass = new SnesPassCapture(game, 256, 224, logicalTarget: true);
        raster.Connect(pass);
        MovieSceneTrace.WaitForStand(game, 1200);
        game.Demo.StartPartialPlayback(movie);
        try
        {
            Assert.Equal(start.HealthCapacity, (int)game.HP.Capacity);
            Assert.Equal(game.Player.Health, game.HP.Value);
            // Submit the preceding image through Render, even for a short focus.
            // The hash at each requested display always uses that display's index.
            int submit = System.Math.Max(1, first - 1);
            for (int display = 1; display < submit; display++)
                game.AdvanceMovieLogic();
            for (int display = submit; display <= last; display++)
            {
                raster.Start();
                stage.TickAndRender(Keys.NONE);
                Assert.Equal(display, game.Demo.Position);
                if (display < first)
                    continue;
                if (route == "neons" && display is 483 or 484 or 485 or 490 or 491)
                    Assert.Equal(display is 484 or 491, game.Demo.TaskHeld);
                Assert.True(SHA256.HashData(raster.Scanout()).AsSpan().SequenceEqual(index.AsSpan(32 * display, 32)),
                    $"{route} RGB24 mismatch at display {display} with player banks {playerBanks}.");
            }
        }
        finally
        {
            game.Demo.StopPlayback();
        }
    }
}
