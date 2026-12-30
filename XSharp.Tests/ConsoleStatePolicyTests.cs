using System.Reflection;
using Moq;
using XSharp.CommandConsole;
using XSharp.Engine;
using XSharp.Engine.Demos;
using XSharp.Engine.Input;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    [Fact]
    public void PlayInputsStartsAtRequestedRowWithoutLoadingStateOrReplayingCommands()
    {
        var c = ConsoleForTest();
        string path = Path.Combine(Path.GetTempPath(), $"movie test {Guid.NewGuid()}.bk2");
        try
        {
            Bk2MovieFile.Save(path, new DemoMovie([Keys.LEFT, Keys.JUMP, Keys.RIGHT],
                initialState: [1], engineBuild: Guid.NewGuid(), consoleCommands: [new(1, "echo skipped")]));
            foreach (string invalid in new[] { "-1", "1.5", "3" })
            {
                Execute(c, $"playinputs \"{path}\" {invalid}");
                Assert.Equal(DemoMode.Idle, engine.Demo.Mode);
            }
            Execute(c, $"playinputs \"{path}\" 1");
            Assert.Equal(1, engine.Demo.Position);
            Assert.Empty(engine.Demo.TakeConsoleCommands());
            Assert.True(engine.Demo.TryResolveInput(Keys.NONE, out var keys));
            Assert.Equal(Keys.JUMP, keys);
            Execute(c, "stop");
            Execute(c, $"playinputs \"{path}\"");
            Assert.True(engine.Demo.TryResolveInput(Keys.NONE, out keys));
            Assert.Equal(Keys.LEFT, keys);
            Execute(c, "stop");
            Assert.False(c.Cheats);
            if (Environment.GetEnvironmentVariable("XSHARP_TEST_PENGUIN_BEGIN") is { Length: > 0 } movie)
            {
                Execute(c, $"playinputs \"{movie}\" 158");
                Assert.Equal(158, engine.Demo.Position);
                Assert.Equal(991, engine.Demo.FrameCount);
                Execute(c, "stop");
            }
        }
        finally
        {
            File.Delete(path);
        }
    }

    [Fact]
    public void StateLoadCommandRequiresCheatsBeforeAccessingTheStateFile()
    {
        var c = ConsoleForTest();
        Execute(c, "load");
        Assert.Equal(ConsoleLineKind.Error, c.Lines.Last().Kind);
        Assert.Equal("Can't use load without sv_cheats 1.", c.Lines.Last().Text);
        engine.LoadState();
        DrainLogs();
        Assert.Contains(c.Lines, line => line.Kind == ConsoleLineKind.Warning &&
            line.Text.EndsWith("Can't load a state without sv_cheats 1."));
    }

    [Fact]
    public void StateLoadReportsAnEmptySlotOnlyWhenTheDemoIsIdle()
    {
        var c = ConsoleForTest();
        Execute(c, "sv_cheats 1");
        int slot = Random.Shared.Next(100000, int.MaxValue);
        var messages = new List<EngineLogEntry>();
        engine.Logged += messages.Add;
        long frame = engine.FrameCounter;
        engine.Demo.StartInputPlayback(new DemoMovie([Keys.JUMP]));
        engine.LoadState(slot);
        DrainLogs();
        Assert.Equal(DemoMode.Playback, engine.Demo.Mode);
        Assert.Equal(0, engine.Demo.Position);
        Assert.Contains(messages, e => e.Severity == EngineLogSeverity.Warning &&
            e.Message == "Stop the active demo before loading a state.");
        engine.Demo.StopPlayback();
        engine.LoadState(slot);
        DrainLogs();
        Assert.Contains(messages, e => e.Severity == EngineLogSeverity.Warning &&
            e.Message == $"Save slot #{slot} is empty.");
        Assert.DoesNotContain(messages, e => e.Severity == EngineLogSeverity.Error);
        Assert.Equal(frame, engine.FrameCounter);
    }

    [Fact]
    public void StateLoadShortcutRespectsCheatsAndWarnsOnlyOncePerKeyPress()
    {
        var c = ConsoleForTest();
        var keyboard = new Mock<IKeyboard>();
        ConsoleKeyboard state = new([Key.F7]);
        keyboard.Setup(k => k.GetCurrentState()).Returns(() => state);
        Set("keyboard", keyboard.Object);
        Mock.Get(engine).Setup(e => e.IsFocused()).Returns(true);
        var handle = typeof(BaseEngine).GetMethod("HandleInput", BindingFlags.Instance | BindingFlags.NonPublic)!;
        void Poll(params Key[] keys) { state = new(keys); handle.Invoke(engine, [false]); DrainLogs(); }
        int Denials() => c.Lines.Count(line => line.Kind == ConsoleLineKind.Error &&
            line.Text == "Can't use load without sv_cheats 1.");

        Poll(Key.F7);
        Assert.Equal(1, Denials());
        Poll(Key.F7);
        Assert.Equal(1, Denials());
        Poll();
        Poll(Key.F7);
        Assert.Equal(2, Denials());

        Execute(c, "sv_cheats 1");
        engine.Demo.StartInputPlayback(new DemoMovie([Keys.NONE]));
        Poll();
        Poll(Key.F7);
        Assert.Equal(2, Denials());
        Assert.Contains(c.Lines, line => line.Text == "Stop demo playback before changing the simulation.");
    }

    [Fact]
    public void StateSavingAndDemoCommandsRemainAvailableWithoutCheats()
    {
        var c = ConsoleForTest();
        Assert.False(c.Cheats);
        Assert.True(c.Commands["load"].Flags.HasFlag(ConFlags.Cheat));
        foreach (string command in new[] { "save", "record", "playdemo", "stop" })
            Assert.False(c.Commands[command].Flags.HasFlag(ConFlags.Cheat));

        // Demo snapshot/input restoration remains separate from user state loading.
        engine.Demo.StartInputPlayback(new DemoMovie([Keys.JUMP]));
        Assert.Equal(DemoMode.Playback, engine.Demo.Mode);
        Execute(c, "stop");
        Assert.Equal(DemoMode.Idle, engine.Demo.Mode);
        Assert.False(c.Cheats);
    }
}
