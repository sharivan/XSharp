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

    private bool PollFrameAdvance(params Key[] keys)
    {
        ConsoleForTest();
        var keyboard = new Mock<IKeyboard>();
        keyboard.Setup(k => k.GetCurrentState()).Returns(new ConsoleKeyboard(keys));
        Set("keyboard", keyboard.Object);
        Mock.Get(engine).Setup(e => e.IsFocused()).Returns(true);
        object[] args = [false];
        typeof(BaseEngine).GetMethod("HandleInput", BindingFlags.Instance | BindingFlags.NonPublic)!.Invoke(engine, args);
        return (bool)args[0];
    }

    [Fact]
    public void OriginalObjectSlotPolicyReflectsStartupAndIsReadOnly()
    {
        engine.UseOriginalObjectSlots = true;
        var console = ConsoleForTest();
        var slots = console.Variables["sv_original_object_slots"];
        Assert.True(slots.Bool);
        Execute(console, "sv_original_object_slots 0");
        Assert.True(engine.UseOriginalObjectSlots);
        Assert.True(slots.Bool);
    }

    [Fact]
    public void KeyboardPauseFreezesImmediatelyAndHeldKeysDoNotToggleRepeatedly()
    {
        Assert.True(PollFrameAdvance());
        Assert.False(PollFrameAdvance(Key.Pause));
        Assert.False(PollFrameAdvance(Key.Pause));
        Assert.False(PollFrameAdvance());
        Assert.True(PollFrameAdvance(Key.Pause));
        Assert.False(engine.Paused); // The gameplay pause menu is independent.
    }

    [Fact]
    public void WindowPausePressesToggleEveryTimeWithoutReleasesOrDirectInputDoubleDelivery()
    {
        var console=ConsoleForTest();engine.UsesWindowPauseKeyEvents=true;
        for(int i=0;i<10;i++)
        {
            engine.NotifyWindowPauseKeyPress();
            Assert.Equal((i&1)!=0,PollFrameAdvance(Key.Pause));
            engine.NotifyWindowPauseKeyPress(repeated:true);
            Assert.Equal((i&1)!=0,PollFrameAdvance(Key.Pause));
        }
        Assert.False(engine.Paused);
        Execute(console,"unbind pause");engine.NotifyWindowPauseKeyPress();
        Assert.True(PollFrameAdvance(Key.Pause));
        Execute(console,"bind pause host_frameadvance");engine.NotifyWindowPauseKeyPress();
        Assert.False(PollFrameAdvance(Key.Pause));
    }

    [Theory]
    [InlineData(Key.Backslash)]
    [InlineData(Key.F6)]
    public void FrameStepRunsAtHostCadenceAfterHoldingAndPausesAgainOnRelease(Key key)
    {
        var c = ConsoleForTest();
        if (key == Key.F6) Execute(c, "unbind \"|\"; bind f6 host_framestep");
        var step = typeof(BaseEngine).GetField("consoleStep", BindingFlags.Instance | BindingFlags.NonPublic)!;
        Assert.False(PollFrameAdvance(key));
        Assert.True((bool)step.GetValue(engine)!);
        step.SetValue(engine, false);
        Assert.False(PollFrameAdvance(key));

        Set("frameAdvanceStartTime", Environment.TickCount64 - 500);
        Assert.True(PollFrameAdvance(key));
        Assert.True(PollFrameAdvance(key));
        Assert.False((bool)step.GetValue(engine)!);
        Assert.False(PollFrameAdvance());
        Assert.False(PollFrameAdvance());
        Assert.False(PollFrameAdvance(key));
        Assert.True((bool)step.GetValue(engine)!);
    }

    [Fact]
    public void PipeStepsOncePerPressBeforeTheHoldDelayAndCanBeRebound()
    {
        var c = ConsoleForTest();
        Assert.Equal("host_framestep", c.Bindings[DeveloperConsole.NormalizeKey("|")]);
        Assert.False(PollFrameAdvance(Key.Backslash));
        var step = typeof(BaseEngine).GetField("consoleStep", BindingFlags.Instance | BindingFlags.NonPublic)!;
        Assert.True((bool)step.GetValue(engine)!);
        step.SetValue(engine, false); // OnFrame consumes the accepted step.
        Set("frameAdvanceStartTime", Environment.TickCount64);
        Assert.False(PollFrameAdvance(Key.Backslash));
        Assert.False((bool)step.GetValue(engine)!);
        PollFrameAdvance();
        Execute(c, "unbind \"|\"; bind f6 host_framestep");
        PollFrameAdvance(Key.Backslash);
        Assert.False((bool)step.GetValue(engine)!);
        PollFrameAdvance(Key.F6);
        Assert.True((bool)step.GetValue(engine)!);
    }

    [Fact]
    public void DebugBindingsCanBeDisabledOrMovedWithoutInvokingLegacyFallbacks()
    {
        var c = ConsoleForTest();
        Execute(c, "unbind pause; bind f6 host_frameadvance; unbind d1; bind space \"toggle r_drawhitboxes\"");
        Assert.True(PollFrameAdvance(Key.Pause, Key.D1));
        Assert.False(c.Variables["r_drawhitboxes"].Bool);
        PollFrameAdvance();
        Assert.False(PollFrameAdvance(Key.F6, Key.Space));
        Assert.True(c.Variables["r_drawhitboxes"].Bool);
        Assert.Contains("bind \"f6\" \"host_frameadvance\"", c.ExportConfig());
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
        Assert.True(player.GodMode);
        Assert.True(player.NoClip);
        Assert.Equal(0.5, (double) player.Physics.Gravity);
        Execute(c, "sv_cheats 0");
        Assert.False(player.NoClip);
        Assert.False(player.Invincible);
    }

    [Fact]
    public void GodConvarAndToggleFollowTheLivePlayerAndAlwaysReportTheResult()
    {
        var player = CapturePlayer();
        Set("player", engine.Entities.GetReferenceTo<XSharp.Engine.Entities.Player>(player));
        var c = ConsoleForTest();
        Execute(c, "sv_cheats 1; sv_god 1");
        Assert.True(c.Variables["sv_god"].Bool);

        // Trusted host code can change god mode without a console command.
        player.GodMode = false;
        Assert.False(c.Variables["sv_god"].Bool);
        Execute(c, "sv_god");
        Assert.Contains(c.Lines, line => line.Text.Contains("\"sv_god\" = \"0\""));
        Execute(c, "god");
        Assert.True(player.GodMode);
        Assert.Equal("God mode enabled.", c.Lines.Last().Text);
        Execute(c, "god");
        Assert.False(player.GodMode);
        Assert.Equal("God mode disabled.", c.Lines.Last().Text);

        // Temporary immunity is independent. Toggling god must not discard it.
        player.MakeInvincible();
        Assert.False(c.Variables["sv_god"].Bool);
        Execute(c, "god");
        Assert.True(player.GodMode);
        Execute(c, "god");
        Assert.False(player.GodMode);
        Assert.True(player.Invincible);
        Assert.Equal("God mode disabled.", c.Lines.Last().Text);
    }

    [Fact]
    public void GodSettingSurvivesPlayerReplacementAndCheatResetStillClearsIt()
    {
        var c = ConsoleForTest();
        Execute(c, "sv_cheats 1; god");
        Assert.True(c.Variables["sv_god"].Bool);
        Assert.Equal("God mode enabled.", c.Lines.Last().Text);
        var player = CapturePlayer();
        Set("player", engine.Entities.GetReferenceTo<XSharp.Engine.Entities.Player>(player));
        typeof(BaseEngine).GetMethod("ApplyPlayerConsoleSettings", BindingFlags.NonPublic | BindingFlags.Instance)!.Invoke(engine, null);
        Assert.True(player.GodMode);
        Assert.True(c.Variables["sv_god"].Bool);
        Execute(c, "sv_cheats 0");
        Assert.False(player.Invincible);
        Assert.False(c.Variables["sv_god"].Bool);
        Execute(c, "god");
        Assert.DoesNotContain(c.Lines.Last().Text, "enabled");
        Assert.Equal(ConsoleLineKind.Error, c.Lines.Last().Kind);
    }

    [Fact]
    public void LegacyCameraShortcutRequiresCheatsWhenTheBindingIsMissing()
    {
        engine.NoCameraConstraints = false;
        var console = ConsoleForTest();
        Execute(console, "sv_cheats 0");
        // An explicit unbind leaves an empty entry and suppresses the legacy shortcut.
        console.RemoveBinding("m");
        PollFrameAdvance(Key.M);
        Assert.False(engine.NoCameraConstraints);
        Assert.False(console.Variables["camera_unlocked"].Bool);
        Assert.Equal("0", console.Variables["camera_unlocked"].StoredValue);
        DrainLogs();
        Assert.DoesNotContain(console.Lines, line => line.Text.Contains("Camera constraints activated.") ||
            line.Text.Contains("Camera constraints deactivated."));
    }

    [Fact]
    public void LegacyCameraShortcutReportsConstraintsAndUpdatesTheConVarOncePerPress()
    {
        var console = ConsoleForTest();
        Execute(console, "sv_cheats 1; camera_unlocked 0");
        console.RemoveBinding("m");
        var unlocked = console.Variables["camera_unlocked"];
        var changes = new List<string>();
        unlocked.Changed += (variable, _) => changes.Add(variable.StoredValue);
        var messages = new List<string>();
        engine.Logged += entry =>
        {
            if (entry.Message.StartsWith("Camera constraints ", StringComparison.Ordinal))
                messages.Add(entry.Message);
        };

        PollFrameAdvance(Key.M);
        Assert.True(engine.NoCameraConstraints);
        Assert.True(unlocked.Bool);
        Assert.Equal("1", unlocked.StoredValue);
        PollFrameAdvance(Key.M);
        Assert.True(engine.NoCameraConstraints);
        PollFrameAdvance();
        PollFrameAdvance(Key.M);
        Assert.False(engine.NoCameraConstraints);
        Assert.False(unlocked.Bool);
        Assert.Equal("0", unlocked.StoredValue);
        DrainLogs();
        Assert.Equal(new[] { "1", "0" }, changes);
        Assert.Equal(new[] { "Camera constraints deactivated.", "Camera constraints activated." }, messages);
    }

    [Fact]
    public void NoclipShortcutRequiresCheatsAndDisablingCheatsAlsoEndsNoclip()
    {
        var player = CapturePlayer();
        Set("player", engine.Entities.GetReferenceTo<XSharp.Engine.Entities.Player>(player));
        var c = ConsoleForTest();
        var keyboard = new Mock<IKeyboard>();
        ConsoleKeyboard state = new([Key.N]);
        keyboard.Setup(k => k.GetCurrentState()).Returns(() => state);
        Set("keyboard", keyboard.Object);
        Mock.Get(engine).Setup(e => e.IsFocused()).Returns(true);
        var handle = typeof(BaseEngine).GetMethod("HandleInput", BindingFlags.Instance | BindingFlags.NonPublic)!;
        void Poll(params Key[] keys) { state = new(keys); handle.Invoke(engine, [false]); }

        Poll(Key.N);
        Assert.False(player.NoClip);
        Poll();
        Execute(c, "sv_cheats 1");
        Poll(Key.N);
        Assert.True(player.NoClip);
        Assert.True(c.Variables["sv_noclip"].Bool);
        Poll(Key.N);
        Assert.True(player.NoClip); // Holding the shortcut does not toggle twice.
        Poll();
        Poll(Key.N);
        Assert.False(player.NoClip);
        Poll();
        Poll(Key.N);
        Assert.True(player.NoClip);
        Execute(c, "sv_cheats 0");
        Assert.False(player.NoClip);
        Poll();
        Poll(Key.N);
        Assert.False(player.NoClip);
    }

    [Theory]
    [InlineData(false, "0")]
    [InlineData(true, "1")]
    public void ConsoleCheatDefaultsBelongToTheHostAndRemainUserConfigurable(bool enabled, string initial)
    {
        engine.ConsoleCheatsByDefault = enabled;
        var c = ConsoleForTest();
        Assert.Equal(initial, c.Variables["sv_cheats"].DefaultValue);
        Assert.Equal(enabled, c.Cheats);
        Execute(c, enabled ? "sv_cheats 0" : "sv_cheats 1");
        Assert.Equal(!enabled, c.Cheats);
        Execute(c, "cvar_reset sv_cheats");
        Assert.Equal(enabled, c.Cheats);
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
