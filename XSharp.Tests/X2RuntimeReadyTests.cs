using XSharp.Engine;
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
                Assert.Null(game.Demo.X2StageAdmission);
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
            Assert.Equal(playerReturn.Value, clock.PlayerReturn);
            Assert.Equal(weapon, game.SelectedSpecialWeapon?.Id);
            callbacks.Add((189, 0xCEA8, clock.PlayerReturn, 0));
            Assert.Equal(994, callbacks.Count);
            X2ReadyAdmissionTests.CheckCallbacks(name, callbacks, includeReturn: true);
            CheckDescent(game, start, clock, name);
            Assert.Equal(0, game.Demo.CapturedHolds);
        }
        finally
        {
            game.Demo.StopPlayback();
            Assert.Null(game.Demo.X2ReadyAdmission);
            Assert.Null(game.Demo.X2StageAdmission);
        }
    }

    private static void CheckDescent(BaseEngine game, BizHawkStart start, X2ReadyAdmission ready, string name)
    {
        var stage = Assert.IsType<X2TeleportAdmission>(game.Demo.X2StageAdmission);
        var clock = stage.Clock;
        Assert.Same(ready.Clock, clock.Clock);
        var arrivals = new List<(int Display, int Address, long Ticks)>();
        for (int display = 189; display <= 224; ++display)
        {
            if (display != 189) game.AdvanceMovieLogic();
            if (display == 190) Assert.Equal(-2, game.Demo.ReadyRemaining);
            Assert.Equal(display, game.Demo.Position);
            Assert.Same(stage, game.Demo.X2StageAdmission);
            Assert.False(game.Demo.TaskHeld);
            Assert.Equal(X2NormalGameplayPhase.Waiting, clock.Phase);
            Assert.Equal(unchecked((byte)(start.LowRam.Span[0x9CC] + display - 188)), clock.LogicCounter);
            Assert.Equal(clock.Player.Motion.XRaw << 8, game.Player.Origin.X.RawValue);
            Assert.Equal(clock.Player.Motion.YRaw << 8, game.Player.Origin.Y.RawValue);
            Assert.Equal(clock.CameraX, game.Camera.Left.Floor());
            Assert.Equal(clock.CameraY, game.Camera.Top.Floor());
            Assert.Equal(display > 210, clock.CameraY != start.CameraY);
            if (display < 221)
                Assert.Empty(stage.Locks.ToArray());
            else
            {
                Assert.Equal(new X2EntryCameraLock(96, 864, 160, 960, 512, 760), stage.EntryLock);
                var actor = Assert.Single(stage.Locks.ToArray());
                Assert.Equal((0, 0xFA02), ((int)actor.Slot, (int)actor.PlacementAddress));
                Assert.Equal(display == 221 ? 0 : 2, actor.Routine);
                if (display == 221)
                {
                    Assert.Empty(stage.Display.Triggers);
                    Assert.Equal((96, 864), ((int)actor.X, (int)actor.Y));
                }
                else
                {
                    var visit = Assert.Single(stage.Display.Triggers);
                    Assert.False(visit.Retired);
                    Assert.Equal(0, visit.BoundWrites);
                    Assert.Equal(0xEF38, visit.CameraScratch!.Value.Pointer);
                }
            }
            arrivals.Add((display, 0xCF49, stage.Display.ArmorEntry));
            arrivals.Add((display, 0xD25A, stage.Display.HudEntry));
            arrivals.Add((display, 0x812B, stage.Display.SlotAcknowledgement));
        }
        game.AdvanceMovieLogic();
        Assert.Null(game.Demo.X2StageAdmission);
        Assert.False(game.Demo.TaskHeld);
        Assert.NotEqual(start.CameraY, game.Camera.Top.Floor());
        Assert.Equal(108, arrivals.Count);
        if (Environment.GetEnvironmentVariable("XSHARP_TEST_X2_TASKS") is not { Length: > 0 } root) return;
        var observed = File.ReadLines(Path.Combine(root, name, "tasks.csv")).Skip(1)
            .Select(line => line.Split(','))
            .Select(f => (Display: int.Parse(f[0]), Address: int.Parse(f[1]), Ticks: long.Parse(f[2])))
            .TakeWhile(row => row.Display <= 224)
            .Where(row => row.Display >= 189 && row.Address is 0xCF49 or 0xD25A or 0x812B);
        Assert.Equal(arrivals, observed);
    }
}
