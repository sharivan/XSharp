using Moq;
using Moq.Protected;
using System.Reflection;
using XSharp.CommandConsole;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Games;
using XSharp.Engine.Levels;
using XSharp.Engine.Players;
using XSharp.Engine.Sound;
using Xunit;

namespace XSharp.Tests;

public partial class LadderGapPhysicsTests
{
    private void InitializeConsoleForHistory() => typeof(BaseEngine).GetMethod("AdvanceConsole", BindingFlags.Instance | BindingFlags.NonPublic)!.Invoke(engine, null);

    [Fact]
    public void StartupEnvironmentSurvivesArchivedConfigAndOnlyExplicitCommandsReplaceIt()
    {
        string root = Path.Combine(Path.GetTempPath(), "xsharp-startup-preferences-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(root);
        engine.ConsoleConfigDirectory = root;
        engine.ConsoleAutoConfig = true;
        try
        {
            File.WriteAllText(Path.Combine(root, "config.cfg"),
                "r_vsync 1; set volume 0.3; con_docked 0; joy_layout xbox; con_enable 0; wait 1; con_pause 1");
            File.WriteAllText(Path.Combine(root, "autoexec.cfg"), "con_pause 0; set boot_count 7");
            var console = engine.Console;
            console.ApplyEnvironment(name => name switch
            {
                "XSHARP_CVAR_R_VSYNC" => "0",
                "XSHARP_CVAR_VOLUME" => "0.75",
                "XSHARP_CVAR_CON_DOCKED" => "1",
                "XSHARP_CVAR_JOY_LAYOUT" => "playstation",
                "XSHARP_CVAR_CON_PAUSE" => "1",
                _ => null
            });
            InitializeConsoleForHistory();
            Assert.False(engine.VerticalSync);
            Assert.Equal(0.75, console.Variables["volume"].Float);
            Assert.True(console.Variables["con_docked"].Bool);
            Assert.Equal("playstation", console.Variables["joy_layout"].String);
            Assert.False(console.Variables["con_enable"].Bool);
            Assert.True(console.HasPendingCommands);
            InitializeConsoleForHistory();
            Assert.Equal(7, console.Variables["boot_count"].Int);
            Assert.False(console.Variables["con_pause"].Bool);
            string exported = console.ExportConfig();
            Assert.Contains("r_vsync \"1\"", exported);
            Assert.Contains("volume \"0.3\"", exported);
            Assert.Contains("con_docked \"0\"", exported);
            Assert.Contains("joy_layout \"xbox\"", exported);
            Execute(console, "r_vsync 0; set volume 0.75");
            Assert.Contains("r_vsync \"0\"", console.ExportConfig());
            Assert.Contains("volume \"0.75\"", console.ExportConfig());
            Execute(console, "exec config.cfg");
            Assert.True(engine.VerticalSync);
        }
        finally
        {
            engine.ConsoleAutoConfig = false;
            Directory.Delete(root, true);
        }
    }

    [Theory]
    [InlineData(null, false)]
    [InlineData("1", true)]
    public void EngineInitializationKeepsTheCameraUnlockEnvironmentSetting(string? value, bool expected)
    {
        engine.NoCameraConstraints = false; // The physics fixture normally unlocks the camera.
        Set("profileEnvironmentConfigured", true);
        var console = ConsoleForTest();
        console.ApplyEnvironment(key => key == "XSHARP_CVAR_CAMERA_UNLOCKED" ? value : null);
        Assert.Equal(expected, engine.NoCameraConstraints);

        // Run the real initializer up to the first device factory.
        var mock = Mock.Get(engine);
        mock.Protected().Setup("Initialize", ItExpr.IsAny<object>()).CallBase();
        var stop = new OperationCanceledException();
        mock.Protected().Setup<WaveStreamFactory>("CreateWaveStreamUtil").Throws(stop);
        var initialize = typeof(BaseEngine).GetMethod("Initialize", BindingFlags.Instance | BindingFlags.NonPublic)!
            .CreateDelegate<Action<object>>(engine);
        Assert.Same(stop, Assert.Throws<OperationCanceledException>(() => initialize(new object())));
        Assert.Equal(expected, engine.NoCameraConstraints);
        Assert.Equal(expected, console.Variables["camera_unlocked"].Bool);
    }

    [Fact]
    public void EngineStartupBindsHistoryCheatsAndDiagnosticsWithoutMakingReadOnlyVariablesWritable()
    {
        var console = engine.Console;
        console.ApplyEnvironment(key => key switch
        {
            "XSHARP_CVAR_CON_HISTORY_PERSIST" => "0",
            "XSHARP_CVAR_CON_HISTORY_SIZE" => "25",
            "XSHARP_CVAR_SV_CHEATS" => "1",
            "XSHARP_CVAR_R_DRAWTRIGGERS" => "1",
            _ => null
        });
        Assert.False(console.Variables["con_history_persist"].Bool);
        Assert.Equal(25, console.Variables["con_history_size"].Int);
        Assert.True(console.Cheats);
        Assert.True(console.Variables["r_drawtriggers"].Bool);
        Assert.Contains("con_history_size \"100\"", console.ExportConfig());
        Assert.All(console.Variables.Values.Where(v => v.Flags.HasFlag(ConFlags.ReadOnly)), v => Assert.Null(v.EnvironmentVariable));
        Assert.All(console.Variables.Values.Where(v => v.Help == "Debug rendering switch."),
            v => Assert.Equal("XSHARP_CVAR_" + v.Name.ToUpperInvariant(), v.EnvironmentVariable));
    }

    [Fact]
    public void HistoryAndDockingPreferencesSaveImmediatelyAndReloadWithoutRunningHistory()
    {
        string root = Path.Combine(Path.GetTempPath(), "xsharp-history-" + Guid.NewGuid().ToString("N"));
        engine.ConsoleConfigDirectory = root; engine.ConsoleAutoConfig = true;
        try
        {
            InitializeConsoleForHistory();
            engine.Console.Variables["con_docked"].Set("0"); // UI uses this same direct Set path.
            engine.Console.Submit("echo \"history only\"");
            Assert.Contains("con_docked \"0\"", File.ReadAllText(Path.Combine(root, "config.cfg")));
            string history = File.ReadAllText(Path.Combine(root, "history.json"));
            // Simulate another process/console without invoking shutdown.
            typeof(BaseEngine).GetField("developerConsole", BindingFlags.Instance | BindingFlags.NonPublic)!.SetValue(engine, null);
            foreach (string name in new[] { "consoleInitialized", "consoleHistoryInitialized" })
                typeof(BaseEngine).GetField(name, BindingFlags.Instance | BindingFlags.NonPublic)!.SetValue(engine, false);
            InitializeConsoleForHistory();
            Assert.False(engine.Console.Variables["con_docked"].Bool);
            Assert.Equal("echo \"history only\"", Assert.Single(engine.Console.History));
            Assert.DoesNotContain(engine.Console.Lines, line => line.Text == "history only");
            Execute(engine.Console, "con_history_persist 0"); engine.Console.Submit("echo temporary");
            Assert.Equal(history, File.ReadAllText(Path.Combine(root, "history.json")));
        }
        finally
        {
            engine.ConsoleAutoConfig = false;
            if (Directory.Exists(root)) Directory.Delete(root, true);
        }
    }

    [Fact]
    public void DisabledStartupHistoryAndFailedStartupDoNotOverwriteStoredPreferences()
    {
        string root = Path.Combine(Path.GetTempPath(), "xsharp-history-off-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(root); engine.ConsoleConfigDirectory = root; engine.ConsoleAutoConfig = true;
        try
        {
            string config = "con_docked 0; con_history_persist 0\n";
            File.WriteAllText(Path.Combine(root, "config.cfg"), config);
            var saved = new DeveloperConsole(); saved.Submit("echo do not restore");
            File.WriteAllText(Path.Combine(root, "history.json"), saved.ExportHistory());
            _ = engine.Console;
            typeof(BaseEngine).GetMethod("ShutdownDeveloperConsole", BindingFlags.Instance | BindingFlags.NonPublic)!.Invoke(engine, null);
            Assert.Equal(config, File.ReadAllText(Path.Combine(root, "config.cfg")));
            InitializeConsoleForHistory(); Assert.Empty(engine.Console.History); Assert.False(engine.Console.Variables["con_docked"].Bool);
        }
        finally { engine.ConsoleAutoConfig = false; if (Directory.Exists(root)) Directory.Delete(root, true); }
    }

    [Theory]
    [InlineData(ArmorParts.Legs)] [InlineData(ArmorParts.Arms)] [InlineData(ArmorParts.Body)] [InlineData(ArmorParts.Helmet)]
    [InlineData(ArmorParts.Legs, "toggle player_armor_legs x3:enhanced none")]
    public void ExplicitConsoleRemovalClearsOnlyThatSlotsProgressWhileSnapshotAndOrdinaryUnequipPreserveIt(ArmorParts slot, string? removal = null)
    {
        var game = new LevelTestGameManager(new LevelDefinition("stage", () => new MemoryStream()));
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.GameManager))!.SetValue(engine, game);
        var console = ConsoleForTest();
        Assert.True(engine.TryAcquireX3ArmorCapsule(slot)); Assert.True(engine.TryAcquireX3ArmorCapsule(slot, true));
        game.Context.CollectedItems.Add("unrelated-heart");
        string state = console.CaptureState();
        engine.EquipArmor(slot, null); console.RestoreState(state);
        Assert.True(game.OwnsArmorUpgrade(OriginalGame.X3, slot, true));
        Execute(console, "sv_cheats 1; " + (removal ?? "set player_armor_" + slot.ToString().ToLowerInvariant() + " none"));
        Assert.False(game.OwnsArmorUpgrade(OriginalGame.X3, slot)); Assert.False(game.OwnsArmorUpgrade(OriginalGame.X3, slot, true));
        Assert.Contains("unrelated-heart", game.Context.CollectedItems);
        game.RestoreState(game.CaptureState());
        Assert.Equal(ArmorCapsuleAdmission.Available, engine.InspectX3ArmorCapsule(slot));
    }
}
