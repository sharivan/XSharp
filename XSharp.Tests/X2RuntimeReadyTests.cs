using XSharp.Engine.Demos;
using XSharp.Gameplay.X2;
using Xunit;

namespace XSharp.Tests;

[Collection("Engine singleton")]
public sealed class X2RuntimeReadyTests
{
    [BizHawkCaptureTheory("XSHARP_TEST_X2_CAPTURES")]
    [InlineData("Moth Stage (begin with neons)")]
    public void PairedClockStaysSeparateAndCancellationDropsThePendingHardware(string name)
    {
        string folder = Path.Combine(Environment.GetEnvironmentVariable("XSHARP_TEST_X2_CAPTURES")!, name);
        var movie = Bk2MovieFile.Read(Path.Combine(folder, "source.bk2"));
        using var capture = File.OpenRead(Path.Combine(folder, "scene-memory.bin"));
        var start = MovieSceneTrace.RequireStartup(movie);
        using var stage = new PackagedStage(true, nativeCameraBounds: true);
        stage.LoadMovie(start);
        var game = stage.Game;
        MovieSceneTrace.WaitForStand(game, 1200);
        game.Demo.StartPartialPlayback(movie, capture);
        try
        {
            Assert.Null(game.Demo.X2ReadyAdmission);
            Assert.Equal(2, game.Demo.CapturedHolds);
            game.AdvanceMovieLogic();
        }
        finally
        {
            game.Demo.StopPlayback();
        }
        // Cancelling READY begins the ordinary teleport. A second
        // partial import must wait for the same standing precondition.
        MovieSceneTrace.WaitForStand(game, 1200);
        game.Demo.StartPartialPlayback(movie);
        try
        {
            Assert.NotNull(game.Demo.X2ReadyAdmission);
            Assert.Equal(0, game.Demo.CapturedHolds);
            game.AdvanceMovieLogic();
        }
        finally
        {
            game.Demo.StopPlayback();
        }
        Assert.Null(game.Demo.X2ReadyAdmission);
    }

    [BizHawkCaptureTheory("XSHARP_TEST_MOVIES")]
    [InlineData("Moth Stage (begin with neons)", null, 2295702470L)]
    [InlineData("Moth Stage (begin with burner)", "item_tracer", 2295723112L)]
    [InlineData("Moth Stage (slope jumps)", null, null)]
    public void OnlyAnUnassistedBlockedStartResumesTheTransfer(string name, string? weapon, long? playerReturn)
    {
        var movie = Bk2MovieFile.Read(Path.Combine(Environment.GetEnvironmentVariable("XSHARP_TEST_MOVIES")!, name + ".bk2"));
        var start = MovieSceneTrace.RequireStartup(movie);
        using var stage = new PackagedStage(true, nativeCameraBounds: true);
        stage.LoadMovie(start);
        var game = stage.Game;
        MovieSceneTrace.WaitForStand(game, 1200);
        game.Demo.StartPartialPlayback(movie);
        try
        {
            if (!playerReturn.HasValue)
            {
                Assert.True(start.PlayerInitialized);
                Assert.Null(game.Demo.X2ReadyAdmission);
                game.AdvanceMovieLogic();
                Assert.True(game.Demo.PlayerDispatched);
                return;
            }

            var clock = Assert.IsType<X2ReadyAdmission>(game.Demo.X2ReadyAdmission);
            var entrance = game.Demo.X2ReadyAdmission!;
            Assert.Equal(24, entrance.FirstPost);
            Assert.Equal(188, game.Demo.ReadyRemaining);
            var callbacks = new List<(int Display, int Address, long Ticks, int Return)>();
            for (int display = 1; display <= 189; display++)
            {
                game.AdvanceMovieLogic();
                Assert.Equal(display, game.Demo.Position);
                Assert.Equal(188 - display, game.Demo.ReadyRemaining);
                Assert.Equal(display == 189, game.Demo.PlayerDispatched);
                Assert.Equal(display == 189, clock.PlayerRequested);
                if (display < 24)
                {
                    Assert.Equal(0, clock.Admission);
                    continue;
                }
                callbacks.Add((display, 0x7E2000, clock.Vector, clock.ReturnAddress));
                callbacks.Add((display, 0x8105, clock.Admission, 0));
                if (clock.PlayerRequested)
                {
                    callbacks.Add((display, 0xCEA4, clock.PlayerCall, 0));
                    break;
                }
                Assert.Equal(clock.Ready, game.Demo.X2Opening);
                callbacks.Add((display, 0xD36D, clock.Lists, 0));
                callbacks.Add((display, 0x7E2680, clock.Command, 0));
                callbacks.Add((display, 0xD2AA, clock.Restored, 0));
                callbacks.Add((display, 0x812B, clock.ClearPost, 0));
            }
            Assert.Equal(2295685302L, clock.PlayerCall);
            Assert.True(clock.PlayerDispatched);
            Assert.Equal(playerReturn.Value, clock.Clock.MasterCycles);
            Assert.Equal(weapon, game.SelectedSpecialWeapon?.Id);
            callbacks.Add((189, 0xCEA8, clock.Clock.MasterCycles, 0));
            Assert.Equal(994, callbacks.Count);
            X2ReadyAdmissionTests.CheckCallbacks(name, callbacks, includeReturn: true);
            game.AdvanceMovieLogic();
            Assert.Equal(-2, game.Demo.ReadyRemaining);
            Assert.Equal(0, game.Demo.CapturedHolds);
        }
        finally
        {
            game.Demo.StopPlayback();
            Assert.Null(game.Demo.X2ReadyAdmission);
        }
    }
}
