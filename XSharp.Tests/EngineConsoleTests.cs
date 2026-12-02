using Moq;
using System.Reflection;
using XSharp.CommandConsole;
using XSharp.Engine;
using XSharp.Engine.Entities.Logical;
using XSharp.Engine.Input;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public partial class LadderGapPhysicsTests
{
    private DeveloperConsole ConsoleForTest()
    {
        engine.ConsoleAutoConfig = false;
        return engine.Console;
    }
    private Keys PollBindings(params Key[] pressed)
    {
        return (Keys) typeof(BaseEngine).GetMethod("PollConsoleBindings", BindingFlags.NonPublic | BindingFlags.Instance)!.Invoke(engine, [new ConsoleKeyboard(pressed)])!;
    }

    private sealed class ConsoleKeyboard(Key[] pressed) : IKeyboardState
    {
        public bool IsPressed(Key key)
        {
            return pressed.Contains(key);
        }
    }
    private static void Execute(DeveloperConsole console, string commands)
    {
        console.Enqueue(commands);
        console.AdvanceFrame();
    }

    [Fact]
    public void ConsoleKeepsTheExistingKeyboardActionsAndRebindingAffectsOnlyTheChosenKey()
    {
        var c = ConsoleForTest();
        Assert.Equal(Keys.LEFT | Keys.JUMP | Keys.SHOT, PollBindings(Key.Left, Key.C, Key.V));
        typeof(BaseEngine).GetField("consolePressedButtons", BindingFlags.NonPublic | BindingFlags.Instance)!.SetValue(engine, Keys.NONE);
        PollBindings();
        Execute(c, "bind c +dash");
        Assert.Equal(Keys.DASH, PollBindings(Key.C));
        c.IsOpen = true;
        Assert.Equal(Keys.NONE, PollBindings(Key.C, Key.V));
        c.IsOpen = false;
        Assert.Equal(Keys.SHOT, PollBindings(Key.V));
    }

    [Fact]
    public void FastBindingPulsesAndTwoKeysForOneActionDoNotLoseJumpOrReleaseEarly()
    {
        var c = ConsoleForTest();
        Execute(c, "bind mouse1 +jump; bind space +jump");
        c.KeyState("mouse1", true);
        c.KeyState("mouse1", false);
        c.Flush();
        Assert.True(PollBindings().HasJump());
        typeof(BaseEngine).GetField("consolePressedButtons", BindingFlags.NonPublic | BindingFlags.Instance)!.SetValue(engine, Keys.NONE);
        Assert.Equal(Keys.NONE, PollBindings());
        c.KeyState("mouse1", true);
        c.Flush();
        PollBindings(Key.Space);
        c.KeyState("mouse1", false);
        c.Flush();
        Assert.True(PollBindings(Key.Space).HasJump());
    }

    [Fact]
    public void RebindingALegacyDebugKeyDoesNotAlsoInvokeItsOldShortcut()
    {
        var player = CapturePlayer();
        Set("player", engine.Entities.GetReferenceTo<XSharp.Engine.Entities.Player>(player));
        var c = ConsoleForTest();
        Execute(c, "bind n +jump");
        var keyboard = new Mock<IKeyboard>();
        keyboard.Setup(k => k.GetCurrentState()).Returns(new ConsoleKeyboard([Key.N]));
        Set("keyboard", keyboard.Object);
        Mock.Get(engine).Setup(e => e.IsFocused()).Returns(true);
        var result = (Keys) typeof(BaseEngine).GetMethod("HandleInput", BindingFlags.Instance | BindingFlags.NonPublic)!.Invoke(engine, [false])!;
        Assert.True(result.HasJump());
        Assert.False(player.NoClip);
    }

    [Fact]
    public void LosingGameFocusReleasesBindingsInsteadOfLeavingThePlayerMoving()
    {
        ConsoleForTest();
        Assert.Equal(Keys.RIGHT, PollBindings(Key.Right));
        Mock.Get(engine).Setup(e => e.IsFocused()).Returns(false);
        var result = (Keys) typeof(BaseEngine).GetMethod("HandleInput", BindingFlags.Instance | BindingFlags.NonPublic)!.Invoke(engine, [false])!;
        Assert.Equal(Keys.NONE, result);
        Assert.Equal(Keys.NONE, typeof(BaseEngine).GetProperty("ConsoleButtonState", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(engine));
    }

    [Fact]
    public void ConsoleControlsTheCurrentPlayerAndPhysicsOnlyAfterCheatsAreEnabled()
    {
        var player = CapturePlayer();
        Set("player", engine.Entities.GetReferenceTo<XSharp.Engine.Entities.Player>(player));
        var c = ConsoleForTest();
        var original = player.Origin;
        Execute(c, "setpos 100 80");
        Assert.Equal(original, player.Origin);
        Execute(c, "sv_cheats 1; setpos 100 80; setvel 2 -3; god; noclip; sv_gravity 0.5");
        Assert.Equal(new Vector(100, 80), player.Origin);
        Assert.Equal(new Vector(2, -3), player.Velocity);
        Assert.True(player.Invincible);
        Assert.True(player.NoClip);
        Assert.Equal(0.5, (double) player.Physics.Gravity);
        Execute(c, "sv_cheats 0");
        Assert.False(player.NoClip);
        Assert.False(player.Invincible);
    }

    [Fact]
    public void ConsoleEntityIoUsesOnlyDeclaredInputsAndSupportsTargetGroupsAndScalarArguments()
    {
        ConsoleForTest();
        Set("entityInputs", new Dictionary<(Type, string), MethodInfo>());
        engine.RegisterEntityInput(typeof(LogicalTimer), "Increment", typeof(LogicalTimer).GetMethod("Increment")!);
        engine.RegisterEntityInput(typeof(LogicalTimer), "Reset", typeof(LogicalTimer).GetMethod("Reset")!);
        LogicalTimer timer = engine.Entities.Create<LogicalTimer>();
        timer.TargetName = "counter_one";
        timer.Spawn();
        timer.NotifySpawn();
        timer.PostSpawn();
        Execute(engine.Console, "sv_cheats 1; ent_fire counter_* increment 7");
        Assert.Equal(7, timer.TickCounter);
        Execute(engine.Console, $"ent_fire #{timer.Index} reset");
        Assert.Equal(0, timer.TickCounter);
        Execute(engine.Console, "ent_fire counter_one Disable");
        Assert.False(timer.Enabled);
        Execute(engine.Console, "ent_fire counter_one Toggle");
        Assert.True(timer.Enabled);
        Execute(engine.Console, "ent_fire counter_one GetType");
        DrainLogs();
        Assert.Contains(engine.Console.Lines, line => line.Kind == ConsoleLineKind.Warning && line.Text.Contains("not exposed"));
    }

    [Fact]
    public void ConsoleScriptCodePreservesLuaStringQuotesAndGlobalsUseTheExplicitApi()
    {
        ConsoleForTest();
        Execute(engine.Console, "set map_counter 1");
        var scope = ScriptEntity("function Value() return engine.call('convar_get', 'map_counter') end");
        scope.TargetName = "controller";
        Execute(engine.Console, "sv_cheats 1; script_scope controller; script engine.call(\"convar_set\", \"map_counter\", \"7\")");
        Assert.Equal("7", scope.CallFunction("Value").AsString());
        Assert.Null(scope.LastError);
    }

    [Fact]
    public void ConsoleConfigsPersistBindingsAndPreferencesAndRejectInvalidPathsAndOversizedFiles()
    {
        var c = ConsoleForTest();
        string root = Path.Combine(Path.GetTempPath(), "xsharp-console-cfg-" + Guid.NewGuid().ToString("N"));
        engine.ConsoleConfigDirectory = root;
        try
        {
            Execute(c, "volume 0.4;con_docked 0;bind space +jump;writecfg TEST.CFG");
            Assert.Contains("con_docked \"0\"", File.ReadAllText(Path.Combine(root, "TEST.CFG")));
            Execute(c, "volume 1;exec TEST.CFG");
            Assert.Equal(0.4, c.Variables["volume"].Float);
            foreach (string name in new[] { "../outside.cfg", "file.cfg:stream", "file.cfg ", "folder./file.cfg", "file.txt" })
                Assert.Throws<ConsoleCommandException>(() => c.WriteConfig!(name, "echo bad"));
            File.WriteAllText(Path.Combine(root, "large.cfg"), new string(' ', 262145));
            Assert.Throws<ConsoleCommandException>(() => c.ReadConfig!("large.cfg"));
        }
        finally { if (Directory.Exists(root)) Directory.Delete(root, recursive: true); }
    }

    [Fact]
    public void ConsoleStartupLoadsArchivedPopupPreferenceBeforeAutoexecAndArchivesOnShutdown()
    {
        string root = Path.Combine(Path.GetTempPath(), "xsharp-console-startup-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(root);
        engine.ConsoleConfigDirectory = root;
        engine.ConsoleAutoConfig = true;
        try
        {
            File.WriteAllText(Path.Combine(root, "config.cfg"), "con_docked 0;volume 0.2\n");
            File.WriteAllText(Path.Combine(root, "autoexec.cfg"), "volume 0.6;set boot_count 7\n");
            typeof(BaseEngine).GetMethod("AdvanceConsole", BindingFlags.Instance | BindingFlags.NonPublic)!.Invoke(engine, null);
            Assert.False(engine.Console.Variables["con_docked"].Bool);
            Assert.Equal(0.6, engine.Console.Variables["volume"].Float);
            Assert.Equal(7, engine.Console.Variables["boot_count"].Int);
            typeof(BaseEngine).GetMethod("ShutdownDeveloperConsole", BindingFlags.Instance | BindingFlags.NonPublic)!.Invoke(engine, null);
            string config = File.ReadAllText(Path.Combine(root, "config.cfg"));
            Assert.Contains("con_docked \"0\"", config);
            Assert.Contains("volume \"0.6\"", config);
        }
        finally { if (Directory.Exists(root)) Directory.Delete(root, recursive: true); }
    }
}
