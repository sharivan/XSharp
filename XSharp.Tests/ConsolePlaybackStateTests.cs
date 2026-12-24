using System.Reflection;
using System.Text;
using Moq;
using Moq.Protected;
using XSharp.Engine;
using XSharp.Engine.Demos;
using Xunit;

namespace XSharp.Tests;

public sealed class ConsolePlaybackStateTests
{
    private readonly BaseEngine engine;
    private readonly IDemoStateHost host;
    private readonly Func<bool> tick;
    private readonly Action present;

    public ConsolePlaybackStateTests()
    {
        // Exercise the real console snapshot, demo controller and input admission.
        // A paused world still consumes movie rows without a level or devices.
        const BindingFlags flags = BindingFlags.NonPublic | BindingFlags.Instance;
        var mock = new Mock<BaseEngine>();
        var state = mock.As<IDemoStateHost>();
        mock.Protected().Setup<bool>("OnFrame").CallBase();
        engine = mock.Object;
        host = state.Object;
        engine.ConsoleAutoConfig = false;
        engine.Console.CapturesInput = true;
        typeof(BaseEngine).GetField("paused", flags)!.SetValue(engine, true);
        tick = typeof(BaseEngine).GetMethod("OnFrame", flags)!.CreateDelegate<Func<bool>>(engine);
        present = typeof(BaseEngine).GetMethod("RenderConsoleTimedFrame", flags)!.CreateDelegate<Action>(engine);
        mock.Setup(e => e.Render(engine)).Callback(() => tick());
        var capture = typeof(BaseEngine).GetMethod("CaptureConsoleSnapshot", flags)!.CreateDelegate<Func<string>>(engine);
        var restore = typeof(BaseEngine).GetMethod("RestoreConsoleSnapshot", flags)!.CreateDelegate<Action<string>>(engine);
        state.SetupGet(h => h.BuildId).Returns(Guid.NewGuid());
        state.SetupGet(h => h.DemoMetadata).Returns(new Dictionary<string, string>());
        state.Setup(h => h.CaptureDemoState()).Returns(() => Encoding.UTF8.GetBytes(capture()));
        state.Setup(h => h.RestoreDemoState(It.IsAny<ReadOnlyMemory<byte>>()))
            .Callback<ReadOnlyMemory<byte>>(bytes => restore(Encoding.UTF8.GetString(bytes.Span)));
    }

    [Fact]
    public void FailedPlaybackRestoresPendingHostCommandsAtTheOriginalDeadline()
    {
        var console = engine.Console;
        var movie = new DemoMovie([Keys.NONE], initialState: host.CaptureDemoState(),
            engineBuild: host.BuildId, initialFrame: host.FrameCounter + 1);
        console.Enqueue("set rollback_probe 3; wait 3; set rollback_probe 9");
        tick();
        Assert.True(console.HasPendingCommands);

        Assert.Throws<InvalidDataException>(() => engine.Demo.StartPlayback(movie));
        Assert.Equal(DemoMode.Idle, engine.Demo.Mode);
        Assert.False(engine.Demo.RestoringState);
        Assert.True(console.HasPendingCommands);
        for (int i = 0; i < 2; i++)
        {
            tick();
            Assert.Equal(3, console.Variables["rollback_probe"].Int);
        }
        tick();
        Assert.Equal(9, console.Variables["rollback_probe"].Int);
        Assert.False(console.HasPendingCommands);
    }

    [Fact]
    public void SuccessfulPlaybackDeliversOnlyTheRecordedCommandAfterConsolePause()
    {
        var console = engine.Console;
        console.Enqueue("set replay_probe 3; wait 2; set replay_probe 9");
        tick();
        Assert.True(console.HasPendingCommands);
        var movie = new DemoMovie([Keys.NONE, Keys.NONE], initialState: host.CaptureDemoState(),
            engineBuild: host.BuildId, consoleCommands: [new(1, "set replay_probe 9")]);
        engine.Demo.StartPlayback(movie);
        Assert.False(console.HasPendingCommands);

        console.Enqueue("con_pause 1");
        tick();
        Assert.Equal(0, engine.Demo.Position);
        console.Enqueue("con_pause 0");
        tick();
        Assert.Equal(1, engine.Demo.Position);
        Assert.Equal(3, console.Variables["replay_probe"].Int);
        tick();
        Assert.Equal(DemoMode.Completed, engine.Demo.Mode);
        Assert.Equal(9, console.Variables["replay_probe"].Int);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void RecordingResumedAtInputZeroCanReplayFromFrozenSnapshot(bool timedHost)
    {
        // The timed host decides whether to skip simulation before draining
        // console commands. Give it one extra presentation to admit input 0.
        void AdvanceInputZero()
        {
            if (!timedHost) { tick(); return; }
            present();
            if (engine.Demo.Position == 0) present();
        }

        var console = engine.Console;
        console.Enqueue("sv_cheats 1; host_timescale 0");
        tick();
        Assert.Equal(0, console.Variables["host_timescale"].Float);
        string path = Path.Combine(Path.GetTempPath(), $"xsharp-resume-{Guid.NewGuid():N}.bk2");
        try
        {
            engine.Demo.StartRecording(path);
            console.Enqueue("host_timescale 1; set resume_probe 7");
            AdvanceInputZero();
            tick();
            var movie = engine.Demo.StopRecording();
            Assert.Equal(2, movie.FrameCount);
            Assert.Contains(new DemoConsoleCommand(0, "host_timescale 1"), movie.ConsoleCommands);

            engine.Demo.StartPlayback(path);
            Assert.Equal(0, engine.Demo.Position);
            AdvanceInputZero();
            Assert.Equal(1, engine.Demo.Position);
            Assert.Equal(1, console.Variables["host_timescale"].Float);
            Assert.Equal(7, console.Variables["resume_probe"].Int);
            tick();
            Assert.Equal(DemoMode.Completed, engine.Demo.Mode);
            Assert.Equal(2, engine.Demo.Position);
        }
        finally { File.Delete(path); }
    }

    [Fact]
    public void RecordedManualStepsKeepZeroScaleUntilTheFractionalClockResumes()
    {
        var console = engine.Console;
        console.Enqueue("sv_cheats 1; set clock_probe 0");
        tick();
        var movie = new DemoMovie([Keys.NONE, Keys.NONE, Keys.NONE, Keys.NONE],
            initialState: host.CaptureDemoState(), engineBuild: host.BuildId,
            consoleCommands: [new(0, "host_timescale 0"), new(2, "host_timescale 0.5"), new(3, "set clock_probe 1")]);
        engine.Demo.StartPlayback(movie);

        present();
        Assert.Equal(1, engine.Demo.Position);
        present();
        Assert.Equal(2, engine.Demo.Position);
        Assert.Equal(0, console.Variables["host_timescale"].Float);
        present();
        Assert.Equal(3, engine.Demo.Position);
        Assert.Equal(0.5, console.Variables["host_timescale"].Float);
        present();
        Assert.Equal(3, engine.Demo.Position);
        Assert.Equal(0, console.Variables["clock_probe"].Int);
        present();
        Assert.Equal(DemoMode.Completed, engine.Demo.Mode);
        Assert.Equal(1, console.Variables["clock_probe"].Int);
    }

    [Fact]
    public void LiveFrameAdvanceAndStopStillGateFrozenMoviesAndInputOnlyPlayback()
    {
        var console = engine.Console;
        console.Enqueue("sv_cheats 1; host_timescale 0; set step_probe 0");
        tick();
        var movie = new DemoMovie([Keys.NONE, Keys.NONE], initialState: host.CaptureDemoState(),
            engineBuild: host.BuildId, consoleCommands: [new(0, "set step_probe 1"), new(1, "set step_probe 2")]);
        engine.Demo.StartPlayback(movie);
        console.Enqueue("host_frameadvance");
        present();
        Assert.Equal(0, engine.Demo.Position);
        Assert.Equal(0, console.Variables["step_probe"].Int);
        console.Enqueue("host_framestep");
        present();
        present();
        Assert.Equal(1, engine.Demo.Position);
        Assert.Equal(1, console.Variables["step_probe"].Int);

        console.Enqueue("host_frameadvance; stop");
        present();
        Assert.Equal(DemoMode.Idle, engine.Demo.Mode);
        Assert.Equal(1, console.Variables["step_probe"].Int);
        engine.Demo.StartInputPlayback(movie, startFrame: 1);
        present();
        Assert.Equal(1, engine.Demo.Position);
        console.Enqueue("host_framestep");
        present();
        Assert.Equal(DemoMode.Completed, engine.Demo.Mode);
        Assert.Equal(1, console.Variables["step_probe"].Int);
    }
}
