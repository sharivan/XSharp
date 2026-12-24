using XSharp.CommandConsole;
using Xunit;

namespace XSharp.ConsoleTests;

public sealed class ConsoleTests
{
    [Theory]
    [InlineData("|")]
    [InlineData("\\")]
    [InlineData("Backslash")]
    public void PipeBindingUsesOneCanonicalPhysicalKeyAcrossConfigRoundTrips(string key)
    {
        var c = new DeveloperConsole();
        c.SetBinding(key, "host_framestep");
        Assert.Equal("host_framestep", c.Bindings["backslash"]);
        var restored = new DeveloperConsole();
        Run(restored, c.ExportConfig());
        Assert.Equal(c.Bindings["backslash"], restored.Bindings["backslash"]);
        Run(restored, "unbind \"|\"");
        Assert.Equal("", restored.Bindings["backslash"]);
    }
    [Fact]
    public void RemovingAJoystickOverrideReleasesItsHeldCommandAndLeavesKeyboardBindsIntact()
    {
        var c = new DeveloperConsole();
        var calls = new List<string>();
        c.Register(new ConCommand("+attack", "", _ => calls.Add("down")));
        c.Register(new ConCommand("-attack", "", _ => calls.Add("up")));
        c.SetBinding("v", "+attack"); c.SetBinding("JOY1", "+attack");
        c.KeyState("joy1", true); c.Flush();
        c.RemoveBinding("JOY1"); c.Flush();
        Assert.Equal(new[] { "down", "up" }, calls);
        Assert.False(c.Bindings.ContainsKey("joy1"));
        Assert.Equal("+attack", c.Bindings["v"]);
        Assert.DoesNotContain("joy1", c.ExportConfig());
    }
    private static void Run(DeveloperConsole c, string text)
    {
        c.Enqueue(text);
        c.AdvanceFrame();
    }
    [Fact]
    public void CommandListsPreserveQuotesCommentsAndWindowsPaths()
    {
        var commands = CommandParser.Parse("echo \"a;b // c\";echo \"C:\\Levels\\test.xlevel\" // ignored\necho \"\"; echo end");
        Assert.Equal(4, commands.Count);
        Assert.Equal("a;b // c", commands[0][1]);
        Assert.Equal(@"C:\Levels\test.xlevel", commands[1][1]);
        Assert.Equal("", commands[2][1]);
        Assert.Equal("end", commands[3][1]);
        Assert.Equal("print(\"hello world\")", CommandParser.Parse("script print(\"hello world\")")[0].ArgString);
    }
    [Theory]
    [InlineData("echo \"unfinished")]
    [InlineData("echo \0bad")]
    public void MalformedInputIsRejectedWithoutExecutingAPrefix(string text)
    {
        var c = new DeveloperConsole();
        Run(c, text);
        Assert.Contains(c.Lines, l => l.Kind == ConsoleLineKind.Error);
    }
    [Fact]
    public void ConvarsAreCaseInsensitiveClampedQueryableAndNotifiedOnce()
    {
        var c = new DeveloperConsole();
        var v = c.Register(new ConVar("speed", "2", "movement speed", ConVarType.Float, ConFlags.Notify, 0, 10));
        int changes = 0;
        v.Changed += (_, _) => changes++;
        Run(c, "SPEED 100; speed 10; speed");
        Assert.Equal(10, v.Float);
        Assert.Equal(1, changes);
        Assert.Contains(c.Lines, l => l.Text.Contains("def. \"2\"") && l.Text.Contains("max. 10"));
        Run(c, "speed NaN");
        Assert.Equal(10, v.Float);
    }
    [Fact]
    public void LiveBindingsUpdateTheHostAndRollbackOnRejectedChanges()
    {
        int hostValue = 1;
        var c = new DeveloperConsole();
        var v = c.Register(new ConVar("live", "1", type: ConVarType.Integer)
        {
            Getter = () => hostValue.ToString(),
            Setter = s => { int value = int.Parse(s); if (value == 9) throw new Exception("rejected"); hostValue = value; }
        });
        hostValue = 5;
        Run(c, "live 1");
        Assert.Equal(1, hostValue);
        Run(c, "live 9");
        Assert.Equal(1, hostValue);
        Assert.Equal("1", v.StoredValue);
    }
    [Fact]
    public void ValidationRejectsBeforeBindingAndSetterFailuresStillRollback()
    {
        var writes = new List<string>();
        var value = new ConVar("live", "1", type: ConVarType.Integer)
        {
            Getter = () => "5",
            ValidateValue = text =>
            {
                if (text == "7") throw new ConsoleCommandException("Rejected before write");
            },
            Setter = text =>
            {
                writes.Add(text);
                if (text == "8") throw new ConsoleCommandException("Rejected after write");
            }
        };
        Assert.Throws<ConsoleCommandException>(() => value.Set("007"));
        Assert.Empty(writes);
        Assert.Equal("1", value.StoredValue);
        Assert.Throws<ConsoleCommandException>(() => value.Set("8"));
        Assert.Equal(new[] { "8", "5" }, writes);
        Assert.Equal("1", value.StoredValue);
        value.Set("9");
        Assert.Equal("9", value.StoredValue);
        Assert.Equal("9", writes.Last());
    }

    [Fact]
    public void CheatReadOnlyAndNameCollisionPoliciesAreEnforced()
    {
        var c = new DeveloperConsole();
        var cheat = c.Register(new ConVar("test_cheat", "0", type: ConVarType.Boolean, flags: ConFlags.Cheat));
        var locked = c.Register(new ConVar("locked", "1", flags: ConFlags.ReadOnly));
        int commands = 0;
        c.Register(new ConCommand("cheat_command", "test", _ => commands++, ConFlags.Cheat));
        Run(c, "test_cheat 1; cheat_command; locked 0");
        Assert.False(cheat.Bool);
        Assert.Equal(0, commands);
        Assert.Equal("1", locked.String);
        Run(c, "sv_cheats 1; test_cheat 1; cheat_command; sv_cheats 0");
        Assert.False(cheat.Bool);
        Assert.Equal(1, commands);
        Assert.Throws<ArgumentException>(() => c.Register(new ConVar("LOCKED", "0")));
    }
    [Fact]
    public void AliasesExpandInOrderAndWaitUsesWholeCommandFrames()
    {
        var c = new DeveloperConsole();
        Run(c, "alias twice \"echo one; wait 2; echo two\";twice;echo three");
        Assert.Equal(new[] { "one" }, c.Lines.Select(l => l.Text));
        c.AdvanceFrame();
        Assert.Single(c.Lines);
        c.AdvanceFrame();
        Assert.Equal(new[] { "one", "two", "three" }, c.Lines.Select(l => l.Text));
        Run(c, "alias loop loop;loop");
        Assert.Contains(c.Lines, l => l.Kind == ConsoleLineKind.Error && l.Text.Contains("limit"));
    }
    [Fact]
    public void ConfigRoundTripPreservesArchivedValuesAliasesAndQuotedBindings()
    {
        var c = new DeveloperConsole();
        c.Register(new ConVar("name", "", flags: ConFlags.Archive));
        Run(c, "name \"X the Hunter\"; alias greet \"echo hello; echo world\"; bind v \"+attack\"");
        string config = c.ExportConfig();
        var other = new DeveloperConsole();
        other.Register(new ConVar("name", "", flags: ConFlags.Archive));
        Run(other, config);
        Assert.Equal("X the Hunter", other.Variables["name"].String);
        Assert.Equal("+attack", other.Bindings["v"]);
        Run(other, "greet");
        Assert.Equal(new[] { "hello", "world" }, other.Lines.Select(l => l.Text));
    }
    [Fact]
    public void BindingsReleaseTheOriginalActionEvenIfReboundWhileHeldAndCaptureSuppressesNewPresses()
    {
        var c = new DeveloperConsole();
        var actions = new List<string>();
        c.Register(new ConCommand("+jump", "", a => actions.Add("+" + a[1])));
        c.Register(new ConCommand("-jump", "", a => actions.Add("-" + a[1])));
        c.SetBinding("c", "+jump");
        c.KeyState("c", true);
        c.KeyState("c", true);
        c.Flush();
        c.SetBinding("c", "echo rebound");
        c.KeyState("c", false);
        c.Flush();
        Assert.Equal(new[] { "+c", "-c" }, actions);
        c.IsOpen = true;
        c.KeyState("c", true);
        c.Flush();
        Assert.DoesNotContain(c.Lines, l => l.Text == "rebound");
    }
    [Fact]
    public void HistoryAndCompletionAreBoundedAndIncludeCustomRegistrations()
    {
        var c = new DeveloperConsole();
        c.Register(new ConVar("map_counter", "0"));
        c.Register(new ConVar("map_hidden", "0", flags: ConFlags.Hidden));
        Assert.Contains("map_counter", c.Complete("map_"));
        Assert.DoesNotContain("map_hidden", c.Complete("map_"));
        Assert.Contains("toggle map_counter", c.Complete("toggle map_c"));
        for (int i = 0; i < 270; i++)
            c.Submit("echo " + i);
        Assert.Equal(100, c.History.Count);
    }
    [Fact]
    public void SnapshotsResumeWaitsAndAliasesWithoutReexecutingTheCompletedPrefix()
    {
        var c = new DeveloperConsole();
        Run(c, "set count 7; alias later \"echo resumed\"; echo before; wait 3; later");
        string state = c.CaptureState();
        var other = new DeveloperConsole();
        other.RestoreState(state);
        Assert.Equal("7", other.Variables["count"].String);
        Assert.Empty(other.Lines);
        other.AdvanceFrame();
        other.AdvanceFrame();
        Assert.Empty(other.Lines);
        other.AdvanceFrame();
        Assert.Equal("resumed", other.Lines.Single().Text);
    }
    [Fact]
    public void HostAuthorizationCannotBeBypassedByAliasesOrSetToggleCommands()
    {
        var c = new DeveloperConsole { Authorize = (_, mutation) => mutation ? "read only session" : null };
        Run(c, "set foo 1; alias bypass \"sv_cheats 1\";bypass;toggle sv_cheats;echo query");
        Assert.False(c.Cheats);
        Assert.False(c.Variables.ContainsKey("foo"));
        Assert.Contains(c.Lines, l => l.Text == "query");
    }

    [Fact]
    public void CompoundBindingsReleaseOnlyButtonActionsAndKeepTheOriginalPhysicalKey()
    {
        var c = new DeveloperConsole();
        var actions = new List<string>();
        foreach (string name in new[] { "+jump", "-jump", "+attack", "-attack" })
            c.Register(new ConCommand(name, "", a => actions.Add(a[0] + ":" + a[1])));
        c.SetBinding("space", "+jump;+attack;echo down");
        c.KeyState("space", true);
        c.Flush();
        c.KeyState("space", false);
        c.Flush();
        Assert.Equal(new[] { "+jump:space", "+attack:space", "-jump:space", "-attack:space" }, actions);
        Assert.Single(c.Lines, l => l.Text == "down");
    }

    [Fact]
    public void StateRestorationRemovesFutureCustomVariablesAndRetainsTheirOriginalDefaults()
    {
        var c = new DeveloperConsole();
        Run(c, "set counter 1;counter 3");
        string state = c.CaptureState();
        Run(c, "set future 5;counter 8");
        c.RestoreState(state);
        Assert.False(c.Variables.ContainsKey("future"));
        Assert.Equal("1", c.Variables["counter"].DefaultValue);
        Assert.Equal("3", c.Variables["counter"].String);
    }

    [Fact]
    public void RecordedEventsRejectConfigIoAndReportOnlyActualSimulationChanges()
    {
        var c = new DeveloperConsole();
        var events = new List<string>();
        c.Register(new ConVar("ui_volume", "1") { AffectsSimulation = false });
        c.CommandExecuted += (command, simulation) => { if (simulation) events.Add(command); };
        Run(c, "ui_volume 0.5;set counter 2;toggle sv_cheats");
        Assert.Equal(new[] { "set counter 2", "toggle sv_cheats" }, events);
        Assert.Throws<ConsoleCommandException>(() => c.ExecuteRecorded("exec external"));
    }

    [Fact]
    public void MalformedBindingDoesNotReplaceThePreviousBindingOrFailDuringKeyboardPolling()
    {
        var c = new DeveloperConsole();
        c.SetBinding("space", "echo valid");
        Assert.Throws<ConsoleCommandException>(() => c.SetBinding("space", "echo \"unterminated"));
        c.KeyState("space", true);
        c.Flush();
        c.KeyState("space", false);
        c.Flush();
        Assert.Single(c.Lines, l => l.Text == "valid");
    }
}
