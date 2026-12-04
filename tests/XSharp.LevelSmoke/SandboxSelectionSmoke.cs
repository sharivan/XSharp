using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.LevelSandbox;

internal static class SandboxSelectionSmoke
{
    internal static int Run(Form owner, BaseEngine engine, string assetDirectory)
    {
        var catalog = new SandboxLevelCatalog(assetDirectory);
        Require(catalog.Levels.Count == 41, "The selector did not list all 41 installed packages.");
        TestExternalPackage(catalog);
        using var selector = new SandboxLevelSelector(owner, assetDirectory);
        var systemMenu = GetSystemMenu(owner.Handle, false);
        Require(systemMenu != 0 && GetMenuState(systemMenu, 0x1D10, 0) != uint.MaxValue,
            "The owner system menu has no level selector.");

        var previous = engine.CurrentLevelDefinition;
        var previousCheckpoint = engine.CurrentCheckpoint;
        long frame = engine.FrameCounter;
        var originalPlayer = engine.Player;
        var originalSession = engine.GameManager.Context;
        UseDialog(owner, byShortcut: true, dialog =>
        {
            var levels = Control<ComboBox>(dialog, "levelBox");
            Require(levels.SelectedItem is SandboxLevel stage && previous.Id == $"file:{stage.Path}",
                "The selector did not reflect the running level.");
            TestInvalidPackage(dialog);
            dialog.DialogResult = DialogResult.Cancel;
        });
        Require(engine.CurrentLevelDefinition == previous && engine.CurrentCheckpoint == previousCheckpoint &&
            engine.FrameCounter == frame && engine.Player == originalPlayer,
            "Cancelling the selector modified the active level.");
        engine.Console.Enqueue("unbind f8; bind f6 sandbox_level_select"); engine.Console.Flush();
        Require(PostMessage(owner.Handle, 0x100, (int)System.Windows.Forms.Keys.F8, 0), "Failed to send disabled F8.");
        Application.DoEvents();
        Require(!Application.OpenForms.OfType<LevelSelectionDialog>().Any(), "Unbound F8 still opened the selector.");
        UseDialog(owner, false, dialog => dialog.DialogResult = DialogResult.Cancel, () =>
        {
            engine.Console.KeyState("f6", true); engine.Console.KeyState("f6", false); engine.Console.Flush();
        });
        engine.Console.RemoveBinding("f6"); engine.Console.RemoveBinding("f8");

        SelectStage(owner, OriginalGame.X2, 2, 1);
        Require(engine.CurrentGame == OriginalGame.X2 && engine.CurrentStage == 2 && engine.CurrentCheckpoint?.Point == 1,
            "The X2 stage and checkpoint did not load.");
        SelectStage(owner, OriginalGame.X2, 2, 0);
        Require(engine.CurrentGame == OriginalGame.X2 && engine.CurrentStage == 2 && engine.CurrentCheckpoint?.Point == 0,
            "The selected checkpoint did not reload its stage.");
        SelectStage(owner, OriginalGame.X3, 0, 0);
        Require(engine.CurrentGame == OriginalGame.X3 && engine.CurrentStage == 0 && engine.CurrentCheckpoint?.Point == 0,
            "The X3 stage did not load.");
        for (int i = 0; i < 8; i++)
            BaseEngine.RunSingleFrame();
        Require(ReferenceEquals(originalSession, engine.GameManager.Context), "Stage selection replaced the sandbox session.");

        previous = engine.CurrentLevelDefinition;
        originalPlayer = engine.Player;
        UseDialog(owner, byShortcut: false, dialog =>
        {
            var checkpoints = Control<ComboBox>(dialog, "checkpointBox");
            checkpoints.Items.Add(ushort.MaxValue);
            checkpoints.SelectedItem = ushort.MaxValue;
            Control<Button>(dialog, "loadButton").PerformClick();
            Require(dialog.DialogResult == DialogResult.None && Control<Label>(dialog, "statusLabel").Text.Length > 0,
                "The selector did not report a rejected checkpoint.");
            dialog.DialogResult = DialogResult.Cancel;
        });
        Require(engine.CurrentLevelDefinition == previous && engine.Player == originalPlayer,
            "A rejected checkpoint changed the running level.");
        Console.WriteLine(JsonSerializer.Serialize(new
        {
            levelSelector = true,
            installedLevels = 41,
            externalPackage = true,
            cancelledWithoutAdvancing = true,
            switchedGames = true,
            switchedCheckpoints = true,
            sessionPreserved = true,
            invalidSelectionKeptLevel = true,
            invalidPackageReported = true
        }));
        return 0;
    }

    private static void TestInvalidPackage(LevelSelectionDialog dialog)
    {
        var levels = Control<ComboBox>(dialog, "levelBox");
        var selected = levels.SelectedItem;
        string path = Path.Combine(Path.GetTempPath(), $"xsharp-invalid-level-{Guid.NewGuid():N}.xlevel");
        try
        {
            File.WriteAllText(path, "Invalid level archive");
            dialog.OpenPackage(path);
            Require(dialog.DialogResult == DialogResult.None && levels.SelectedItem == selected &&
                Control<Label>(dialog, "statusLabel").Text.Length > 0,
                "Opening an invalid package must report an error and preserve the current selection.");
        }
        finally
        {
            File.Delete(path);
        }
    }

    private static void TestExternalPackage(SandboxLevelCatalog catalog)
    {
        var source = catalog.Levels.Single(level => level.Game == OriginalGame.X2 && level.Stage == 2);
        string path = Path.Combine(Path.GetTempPath(), $"xsharp-selector-{Guid.NewGuid():N}.xlevel");
        File.Copy(source.Path, path);
        try
        {
            var external = catalog.AddFile(path);
            Require(external.Game == source.Game && external.Stage == source.Stage &&
                external.CheckpointCount == source.CheckpointCount && catalog.AddFile(path) == external,
                "The external package did not supply the actual game, stage and checkpoint count.");
        }
        finally
        {
            File.Delete(path);
        }
    }

    private static void SelectStage(Form owner, OriginalGame game, ushort stageId, ushort checkpoint)
    {
        UseDialog(owner, byShortcut: false, dialog =>
        {
            Control<ComboBox>(dialog, "gameBox").SelectedItem = game;
            var levels = Control<ComboBox>(dialog, "levelBox");
            levels.SelectedItem = levels.Items.OfType<SandboxLevel>().Single(level => level.Stage == stageId);
            Control<ComboBox>(dialog, "checkpointBox").SelectedItem = checkpoint;
            Control<Button>(dialog, "loadButton").PerformClick();
            Require(dialog.DialogResult == DialogResult.OK, Control<Label>(dialog, "statusLabel").Text);
        });
    }

    private static void UseDialog(Form owner, bool byShortcut, Action<LevelSelectionDialog> exercise, Action? trigger = null)
    {
        Exception? failure = null;
        bool handled = false;
        using var timer = new System.Windows.Forms.Timer { Interval = 20 };
        timer.Tick += (_, _) =>
        {
            var dialog = Application.OpenForms.OfType<LevelSelectionDialog>().FirstOrDefault();
            if (dialog == null)
                return;
            timer.Stop();
            try
            {
                exercise(dialog);
            }
            catch (Exception exception)
            {
                failure = exception;
                dialog.DialogResult = DialogResult.Cancel;
            }
            handled = true;
        };
        timer.Start();
        if (trigger != null) trigger();
        else Require(PostMessage(owner.Handle, byShortcut ? 0x100u : 0x112u,
            byShortcut ? (int) System.Windows.Forms.Keys.F8 : 0x1D10, 0), "Failed to dispatch the selector action.");
        var elapsed = Stopwatch.StartNew();
        while (!handled && elapsed.Elapsed < TimeSpan.FromSeconds(5))
        {
            Application.DoEvents();
            Thread.Sleep(1);
        }
        if (failure != null)
            throw failure;
        Require(handled, "The Windows message did not open the level selector.");
    }

    private static T Control<T>(Form dialog, string name) where T : Control
    {
        return (T) dialog.Controls.Find(name, searchAllChildren: true).Single();
    }

    private static void Require(bool condition, string message)
    {
        if (!condition)
            throw new InvalidOperationException(message);
    }

    [DllImport("user32.dll")]
    private static extern nint GetSystemMenu(nint window, [MarshalAs(UnmanagedType.Bool)] bool revert);

    [DllImport("user32.dll")]
    private static extern uint GetMenuState(nint menu, uint item, uint flags);

    [DllImport("user32.dll", EntryPoint = "PostMessageW")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool PostMessage(nint window, uint message, nint wParam, nint lParam);
}
