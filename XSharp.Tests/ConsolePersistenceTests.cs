using System.Reflection;
using XSharp.CommandConsole;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Games;
using XSharp.Engine.Levels;
using XSharp.Engine.Players;
using Xunit;

namespace XSharp.Tests;

public partial class LadderGapPhysicsTests
{
    private void InitializeConsoleForHistory() => typeof(BaseEngine).GetMethod("AdvanceConsole", BindingFlags.Instance | BindingFlags.NonPublic)!.Invoke(engine, null);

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
    public void ExplicitConsoleRemovalClearsOnlyThatSlotsProgressWhileSnapshotAndOrdinaryUnequipPreserveIt(ArmorParts slot)
    {
        var game = new LevelTestGameManager(new LevelDefinition("stage", () => new MemoryStream()));
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.GameManager))!.SetValue(engine, game);
        var console = ConsoleForTest();
        Assert.True(engine.TryAcquireX3ArmorCapsule(slot)); Assert.True(engine.TryAcquireX3ArmorCapsule(slot, true));
        game.Context.CollectedItems.Add("unrelated-heart");
        string state = console.CaptureState();
        engine.EquipArmor(slot, null); console.RestoreState(state);
        Assert.True(game.OwnsArmorUpgrade(OriginalGame.X3, slot, true));
        Execute(console, "sv_cheats 1; set player_armor_" + slot.ToString().ToLowerInvariant() + " none");
        Assert.False(game.OwnsArmorUpgrade(OriginalGame.X3, slot)); Assert.False(game.OwnsArmorUpgrade(OriginalGame.X3, slot, true));
        Assert.Contains("unrelated-heart", game.Context.CollectedItems);
        game.RestoreState(game.CaptureState());
        Assert.Equal(ArmorCapsuleAdmission.Available, engine.InspectX3ArmorCapsule(slot));
    }
}
