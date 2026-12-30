using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Logical;
using XSharp.Math.Fixed.Geometry;
using XSharp.LevelSandbox;
using XSharp.Engine.Levels;
using XSharp.Engine.Collision;

internal static class SandboxSelectionSmoke
{
    internal static int Run(Form owner, BaseEngine engine, string assetDirectory)
    {
        var catalog = new SandboxLevelCatalog(assetDirectory);
        Require(catalog.Levels.Count == 52 && catalog.Levels.Select(l => l.Path).Distinct().Count() == 40,
            "The selector must expose twelve additional choices over the 40 installed packages.");
        foreach (var pair in catalog.Levels.GroupBy(l => l.Path).Where(p => p.Count() > 1))
            Require(pair.Count() == 2 && pair.First().Variant == StageVariant.Original &&
                pair.Last().Variant != StageVariant.Original && pair.Last().Label != pair.First().Label &&
                catalog.Find(pair.Key, pair.Last().Variant) == pair.Last(), "Variant lookup lost a route.");
        foreach (var level in catalog.Levels)
        {
            if (level.Game == OriginalGame.X2 && level.Stage == 12)
            {
                Require(level.Label == "12: X-Hunter Stage 4 - Boss Rush", "Boss Rush must omit the boss suffix.");
                continue;
            }
            Require(level.Label.StartsWith($"{level.MenuNumber:D2}: ", StringComparison.Ordinal) &&
                level.Label.Contains(" (") && level.Label.EndsWith(')'), $"Missing title or boss in {level.Label}.");
        }
        Require(catalog.Levels.Single(l => l.Game == OriginalGame.X1 && l.Stage == 8).ToString() ==
            "08: Snow Mountain Stage (Chill Penguin)", "Unexpected Penguin label.");
        Require(catalog.Levels.Single(l => l.Game == OriginalGame.X2 && l.Stage == 8).ToString() ==
            "08: Dinosaur Tank Stage (Wheel Gator)", "Wrong X2 title for stage 08.");
        Require(catalog.Levels.Single(l => l.Game == OriginalGame.X3 && l.Stage == 8).ToString() ==
            "08: Safari Park Stage (Neon Tiger)", "Wrong X3 title for stage 08.");
        int selectableRoutes = catalog.Levels.Count;
        TestExternalPackage(catalog);
        TestLoadFailureDetails(owner, engine, catalog);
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
            foreach (var game in Enum.GetValues<OriginalGame>())
            {
                Control<ComboBox>(dialog, "gameBox").SelectedItem = game;
                if (game == OriginalGame.X2)
                {
                    var choices = levels.Items.OfType<SandboxLevel>().ToArray();
                    Require(choices[^2].Stage == 12 && choices[^1] is { Stage: 5, Variant: StageVariant.X2Final },
                        "The final computer visit must follow Boss Rush.");
                }
                foreach (var level in levels.Items.OfType<SandboxLevel>())
                    Require(TextRenderer.MeasureText(level.ToString(), levels.Font).Width +
                        SystemInformation.VerticalScrollBarWidth + 8 <= levels.Width, $"Truncated label {level}.");
            }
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

        var themes = new List<(OriginalGame Game, byte Command)>();
        engine.NativeMusicRequested += (game, command) => themes.Add((game, command));
        void CheckTheme(OriginalGame game, byte command)
        {
            for (int i = 0; i < 120 && themes.Count == 0; i++)
                BaseEngine.RunSingleFrame();
            Require(themes.Count == 1 && themes[0] == (game, command),
                $"Expected {game} track {command:X2}, received [{string.Join(", ", themes)}].");
            var track = engine.GetSoundChannelByIndex(3).Stream.Source;
            Require(track?.Names.Contains($"Native/{game}/Music/{command:X2}") == true,
                $"Music channel did not receive {game} track {command:X2}.");
            themes.Clear();
        }

        int PillarCount() => engine.Entities.OfType<XSharp.Enemies.X1.FlamePillar>().Count();
        bool HasLava()
        {
            var layout = engine.World.ForegroundLayout;
            for (int id = 0; layout.GetMapByID(id) is { } map; id++)
                if (map.CollisionData == CollisionData.LAVA) return true;
            return false;
        }
        var weapons = originalSession.WeaponEnergy.ToArray();
        SelectStage(owner, OriginalGame.X1, 4, 0, StageVariant.PenguinDefeated);
        Require(engine.CurrentStageVariant == StageVariant.PenguinDefeated && !HasLava(), "Mammoth lava did not freeze.");
        Require(PillarCount() == 0, "The frozen stage still contains Flame Pillars.");
        UseDialog(owner, false, dialog =>
        {
            Require(Control<ComboBox>(dialog, "levelBox").SelectedItem is SandboxLevel { Variant: StageVariant.PenguinDefeated },
                "Reopening the selector lost the variant.");
            dialog.DialogResult = DialogResult.Cancel;
        });
        SelectStage(owner, OriginalGame.X1, 4, 0, StageVariant.Original);
        Require(PillarCount() == 8, "The normal stage did not restore all eight Flame Pillars.");
        Require(engine.CurrentStageVariant == StageVariant.Original && HasLava() &&
            originalSession.WeaponEnergy.SequenceEqual(weapons), "Switching variants mutated weapons or retained frozen lava.");
        foreach (var route in new[] { StageVariant.Original, StageVariant.EagleDefeated })
        {
            SelectStage(owner, OriginalGame.X1, 6, 0, route);
            CheckPowerPlant(engine, route);
            Require(originalSession.WeaponEnergy.SequenceEqual(weapons), "Power plant selection mutated weapons.");
        }
        foreach (var level in catalog.Levels.Where(l => l.Game == OriginalGame.X3 &&
            l.Variant != StageVariant.Automatic))
        {
            ushort checkpoint = level.Stage == 10
                ? (ushort)(level.Variant == StageVariant.BitAndByteDestroyed ? 3 : 2) : (ushort)0;
            SelectStage(owner, level.Game, level.Stage, checkpoint, level.Variant);
            if (level.Stage == 10)
            {
                Require(engine.CurrentCheckpoint?.Point == checkpoint, "Doppler I loaded the wrong boss corridor.");
                UseDialog(owner, false, dialog =>
                {
                    var points = Control<ComboBox>(dialog, "checkpointBox");
                    Require(points.Items.Cast<ushort>().SequenceEqual(new ushort[] { 0, 1, checkpoint }) &&
                        points.SelectedItem is ushort point && point == checkpoint, "Doppler I checkpoint list or restored selection.");
                    dialog.DialogResult = DialogResult.Cancel;
                });
                Require(engine.Boss?.GetType().Name == (checkpoint == 3 ? "PressDisposer" : "Godkarmachine"),
                    "Doppler I did not dispatch the selected encounter.");
            }
            Require(engine.CurrentStage == (level.Variant == StageVariant.VileAlive ? 14 : level.Stage) && engine.CurrentStageVariant == level.Variant,
                $"Failed to load {level.Label}.");
            if (level.Stage == 11 && level.Variant == StageVariant.Original)
                Require(engine.Boss?.GetType().Name == "VoltKurageil", "Doppler II should register the underwater boss.");
            if (level.Variant == StageVariant.VileAlive)
                Require(engine.Boss?.GetType().Name == "VileMkII", "Doppler II should register Vile on the live route.");
            if (level.Stage == 1)
                Require(engine.Entities.Any(e => e?.GetType().Name == "CarryArm") == (level.Variant == StageVariant.Original),
                    "The Carry Arm encounter did not follow Gravity Beetle progress.");
            if (level.Stage == 9)
                Require(engine.Entities.OfType<XSharp.Engine.Entities.Objects.VileLift>().Count() == 2,
                    "Missing fortress elevators.");
        }
        themes.Clear();
        SelectStage(owner, OriginalGame.X1, 12, 0);
        CheckTheme(OriginalGame.X1, 0x1D);
        SelectStage(owner, OriginalGame.X2, 5, 0, StageVariant.X2Final);
        Require(engine.CurrentStage == 5 && engine.X2FinalStage, "Missing final route.");
        CheckTheme(OriginalGame.X2, 0x2B);
        SelectStage(owner, OriginalGame.X2, 5, 0, StageVariant.Original);
        Require(!engine.X2FinalStage, "The final route leaked into Central Computer.");
        CheckTheme(OriginalGame.X2, 0x13);
        SelectStage(owner, OriginalGame.X2, 2, 1);
        Require(engine.CurrentGame == OriginalGame.X2 && engine.CurrentStage == 2 && engine.CurrentCheckpoint?.Point == 1,
            "The X2 stage and checkpoint did not load.");
        CheckTheme(OriginalGame.X2, 0x14);
        const string burner = BaseEngine.SpeedBurnerWeaponId;
        if (!originalSession.WeaponEnergy.ContainsKey(burner))
            Require(engine.TryUnlockWeapon(burner), "Could not unlock Speed Burner for stage selection.");
        Require(engine.TrySelectWeapon(burner) && engine.TrySetWeaponEnergy(burner, 1),
            "Could not establish a depleted equipped weapon.");
        var arsenal = engine.UnlockedSpecialWeapons.Where(weapon => weapon.ArmorAbility == null).ToArray();
        SelectStage(owner, OriginalGame.X2, 2, 0);
        Require(engine.CurrentGame == OriginalGame.X2 && engine.CurrentStage == 2 && engine.CurrentCheckpoint?.Point == 0,
            "The selected checkpoint did not reload its stage.");
        CheckTheme(OriginalGame.X2, 0x14);
        Require(engine.SelectedSpecialWeapon == null && engine.GetWeaponEnergy(burner) == 1,
            "Selecting a checkpoint must select the buster and preserve ammo.");
        Require(engine.TrySelectWeapon(burner), "Could not select the depleted weapon after a retry.");
        engine.GameManager.CompleteStage(engine.CurrentLevelDefinition.Id);
        engine.GameManager.OnPlayerTeleportCompleted(engine);
        Require(engine.CurrentCheckpoint?.Point == 0 && engine.SelectedSpecialWeapon == null &&
            arsenal.All(weapon => engine.GetWeaponEnergy(weapon.Id) == weapon.EnergyCapacity),
            "The victory return must select the buster and refill every owned weapon.");
        Require(engine.TrySetWeaponEnergy(burner, 1) && engine.TrySelectWeapon(burner),
            "Could not prepare a depleted weapon for stage selection.");
        SelectStage(owner, OriginalGame.X3, 0, 0);
        Require(engine.CurrentGame == OriginalGame.X3 && engine.CurrentStage == 0 && engine.CurrentCheckpoint?.Point == 0,
            "The X3 stage did not load.");
        CheckTheme(OriginalGame.X3, 0x12);
        Require(engine.SelectedSpecialWeapon == null && originalSession.SelectedWeaponId == null &&
            arsenal.All(weapon => engine.GetWeaponEnergy(weapon.Id) == weapon.EnergyCapacity),
            "Changing stages must select the buster and refill owned weapons.");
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
            installedLevels = 40,
            selectableRoutes,
            externalPackage = true,
            cancelledWithoutAdvancing = true,
            switchedGames = true,
            switchedThemes = true,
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

    private static void TestLoadFailureDetails(Form owner, BaseEngine engine, SandboxLevelCatalog catalog)
    {
        var seen = new List<EngineLogEntry>();
        engine.Logged += seen.Add;
        try
        {
            var stage = catalog.Levels.First(level => level.Game == OriginalGame.X3 && level.Stage == 1);
            bool fail = true;
            using var dialog = new LevelSelectionDialog(catalog, stage.Path, 0, (_, _) =>
            {
                if (fail)
                    throw new System.Reflection.TargetInvocationException(
                        new System.Reflection.TargetInvocationException(new InvalidDataException("Invalid stage resource.")));
            }, stage.Variant);
            dialog.Show(owner);
            var load = Control<Button>(dialog, "loadButton");
            load.PerformClick();
            var status = Control<Label>(dialog, "statusLabel");
            Require(status.Text.Contains("Invalid stage resource.") && load.Enabled && dialog.DialogResult == DialogResult.None,
                "The selector lost the cause or disabled the next attempt.");
            Require(Control<Button>(dialog, "detailsButton").Visible &&
                dialog.FailureDetails.Contains("TargetInvocationException") &&
                dialog.FailureDetails.Contains("X3 stage 01, checkpoint 0"),
                "The selector lost the original chain or the selected stage.");
            Require(seen.Count(e => e.Source == "LevelSandbox" && e.Severity == EngineLogSeverity.Error &&
                e.Message == dialog.FailureDetails) == 1, "The modal error did not reach the log on this frame.");
            Require(engine.Console.Lines.Any(l => l.Text.Contains("Invalid stage resource.")),
                "The modal error did not reach the console.");

            dialog.ShowFailure("Load stage", new LevelRestoreException(
                new System.Reflection.TargetInvocationException(new InvalidDataException("First cause.")),
                new IOException("Restore failed.")));
            Require(status.Text.Contains("First cause.") && dialog.FailureDetails.Contains("Restore failed."),
                "Restoring the previous stage masked the load failure.");
            fail = false;
            load.PerformClick();
            Require(dialog.DialogResult == DialogResult.OK && dialog.FailureDetails.Length == 0,
                "A successful retry retained the previous failure.");
        }
        finally
        {
            engine.Logged -= seen.Add;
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

    private static void CheckPowerPlant(BaseEngine engine, StageVariant route)
    {
        bool outage = route == StageVariant.EagleDefeated;
        var player = engine.Player;
        for (int tick = 0; tick < 300 && (!player.Alive || player.Spawning || !player.Landed); tick++)
            BaseEngine.RunSingleFrame();
        Require(player.Alive && player.Health > 0, "The power plant test requires an active player.");
        bool noClip = player.NoClip;
        player.NoClip = true;
        engine.Camera.FocusOn = null!;
        engine.Camera.NoConstraints = true;
        // X=600 is dark only on the outage route. Sweep the entering columns
        // in order so the camera observes the light marker and first emitter.
        player.Origin = (600, 816);
        for (int x = 176; x <= 560; x += 32)
        {
            engine.Camera.SetOrigin(new Vector(x, 816), false);
            foreach (var scanner in engine.Entities.OfType<CameraEventSpawner>())
                scanner.OnCameraUpdated();
        }
        var marker = engine.Entities.OfType<PowerPlantLight>().Single(e => e.ActivationLeft == 304);
        for (int tick = 0; tick < 16; tick++)
            BaseEngine.RunSingleFrame();
        Require(marker.Alive && (marker.Subtraction > 0) == outage,
            $"Power plant {route} lighting mismatch, alive={marker.Alive}, subtraction={marker.Subtraction}, X={player.Origin}.");
        var arcs = engine.Entities.OfType<ElectricArc>().Where(e => e.Alive).ToArray();
        if (outage)
            Require(arcs.Length == 0, "The outage route still has live discharges.");
        else
        {
            var arc = arcs.Single(e => e.Origin.Y.Floor() == 806);
            Require(arc.Visible && arc.Origin.X.Floor() == 498 && arc.Velocity == new Vector(-3, 0),
                $"Unexpected waiting discharge at {arc.Origin}, velocity={arc.Velocity}.");
            for (int tick = 0; tick < 64 && arc.Origin.X.Floor() == 498; tick++)
                BaseEngine.RunSingleFrame();
            Require(arc.Alive && arc.Origin.X.Floor() == 495, "The delayed discharge did not launch to the left.");
            player.NoClip = false;
            player.Invincible = false;
            player.Origin = arc.Origin;
            var health = player.Health;
            BaseEngine.RunSingleFrame();
            Require(player.Health == health - 1 && (!arc.Alive || arc.MarkedToRemove),
                $"Electric contact left HP {health} -> {player.Health}, arc alive={arc.Alive}, removed={arc.MarkedToRemove}.");
            player.NoClip = true;
        }
        // Leave the first region. The first marker can drive the second
        // region without admitting another copy of the controller.
        player.Origin = (3000, 900);
        for (int tick = 0; tick < 4; tick++)
            BaseEngine.RunSingleFrame();
        Require(marker.Subtraction == 0, "The first corridor did not release its lighting.");
        player.Origin = (3900, 900);
        for (int x = 3440; x <= 3632; x += 32)
        {
            engine.Camera.SetOrigin(new Vector(x, 900), false);
            foreach (var scanner in engine.Entities.OfType<CameraEventSpawner>())
                scanner.OnCameraUpdated();
        }
        for (int tick = 0; tick < 16; tick++)
            BaseEngine.RunSingleFrame();
        Require(engine.Entities.OfType<PowerPlantLight>().Count(m => m.Alive) == 1 &&
            marker.Alive && (marker.Subtraction > 0) == outage,
            $"Second power corridor {route} mismatch, subtraction={marker.Subtraction}, X={player.Origin}.");
        player.NoClip = noClip;
    }

    private static void SelectStage(Form owner, OriginalGame game, ushort stageId, ushort checkpoint, StageVariant variant = StageVariant.Automatic)
    {
        UseDialog(owner, byShortcut: false, dialog =>
        {
            Control<ComboBox>(dialog, "gameBox").SelectedItem = game;
            var levels = Control<ComboBox>(dialog, "levelBox");
            levels.SelectedItem = levels.Items.OfType<SandboxLevel>().Single(level => level.Stage == stageId && level.Variant == variant);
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
