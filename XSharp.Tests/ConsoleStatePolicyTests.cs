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
        int Warnings() => c.Lines.Count(line => line.Kind == ConsoleLineKind.Warning &&
            line.Text.EndsWith("Can't load a state without sv_cheats 1."));

        Poll(Key.F7);
        Assert.Equal(1, Warnings());
        Poll(Key.F7);
        Assert.Equal(1, Warnings());
        Poll();
        Poll(Key.F7);
        Assert.Equal(2, Warnings());

        Execute(c, "sv_cheats 1");
        engine.Demo.StartInputPlayback(new DemoMovie([Keys.NONE]));
        Poll();
        Poll(Key.F7);
        Assert.Equal(2, Warnings());
        Assert.Contains(c.Lines, line => line.Text.EndsWith("Stop the active demo before loading a state."));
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
