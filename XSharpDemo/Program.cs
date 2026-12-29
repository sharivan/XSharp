using SharpDX.Windows;
using System.Dynamic;
using XSharp.Engine;
using static XSharp.Engine.Consts;

namespace XSharp;

internal static class Program
{
    static private void Form_Load(object sender, EventArgs e)
    {
        if (BaseEngine.Engine is SdlEngine renderer)
            renderer.LoadConfig();
        else
            DX9Engine.Engine.LoadConfig();
    }

    static private void Form_Resize(object sender, EventArgs e)
    {
        //if (engine != null)
        //    engine.UpdateScale();
    }

    static private void Form_Closing(object sender, EventArgs e)
    {
        if (BaseEngine.Engine is SdlEngine renderer)
            renderer.SaveConfig();
        else
            DX9Engine.Engine.SaveConfig();
        BaseEngine.DisposeEngine();
    }

    /// <summary>
    /// Ponto de entrada principal para o aplicativo.
    /// </summary>
    [STAThread]
    static void Main(string[] args)
    {
        string diagnostics = args.FirstOrDefault(a => a.StartsWith("--editor-diagnostics=", StringComparison.OrdinalIgnoreCase))?[21..];
        Engine.Diagnostics.FatalErrorReports.Install();
        try
        {
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.ThrowException);
            MainCore(args);
        }
        catch (Exception error) when (ReportFailure(error, diagnostics))
        {
            Environment.ExitCode = 1;
            if (diagnostics != null)
            {
                try { File.WriteAllText(diagnostics, error.ToString()); } catch (IOException) { }
            }
            else Console.Error.WriteLine(error);
        }
    }

    // Exception filters run before MainCore's finally disposes the engine.
    static bool ReportFailure(Exception error, string? diagnostics)
    {
        string? report = Engine.Diagnostics.FatalErrorReports.Capture(error);
        if (report != null) System.Diagnostics.Debug.WriteLine(report);
#if DEBUG
        return diagnostics != null;
#else
        return true;
#endif
    }
    static void MainCore(string[] args)
    {
        string callerDirectory = Environment.CurrentDirectory;
        const string contentRootOption = "--content-root=";
        string contentRoot = args.FirstOrDefault(arg => arg.StartsWith(contentRootOption, StringComparison.OrdinalIgnoreCase))?[contentRootOption.Length..];
        Environment.CurrentDirectory = contentRoot == null ? AppContext.BaseDirectory : Path.GetFullPath(contentRoot, callerDirectory);
        var form = new RenderForm("X#")
        {
            StartPosition = FormStartPosition.Manual,
            ClientSize = new Size((int) DEFAULT_CLIENT_WIDTH, (int) DEFAULT_CLIENT_HEIGHT)
        };

        form.Load += new EventHandler(Form_Load);
        form.Resize += new EventHandler(Form_Resize);
        form.FormClosing += new FormClosingEventHandler(Form_Closing);

#if LEVEL_SANDBOX
        var levelArg = args.FirstOrDefault(a => a.StartsWith("--level=", StringComparison.OrdinalIgnoreCase))?[8..];
        string game = args.FirstOrDefault(a => a.StartsWith("--game=", StringComparison.OrdinalIgnoreCase))?[7..]?.ToUpperInvariant() ?? "X1";
        if (!Enum.TryParse<XSharp.Engine.Content.OriginalGame>(game, true, out var selectedGame) || !Enum.IsDefined(selectedGame))
            throw new ArgumentException("Expected --game=X1, X2 or X3.");
        ushort stage = ushort.Parse(args.FirstOrDefault(a => a.StartsWith("--stage=", StringComparison.OrdinalIgnoreCase))?[8..] ?? "0");
        ushort checkpoint = ushort.Parse(args.FirstOrDefault(a => a.StartsWith("--checkpoint=", StringComparison.OrdinalIgnoreCase))?[13..] ?? "0");
        string levelAssets = Path.Combine(AppContext.BaseDirectory, "Assets", "Levels");
        // Preserve the native event ID on the command line. Doppler II shares one package.
        bool liveVile = levelArg == null && selectedGame == XSharp.Engine.Content.OriginalGame.X3 && stage == 14;
        string levelPath = levelArg != null ? Path.GetFullPath(levelArg, callerDirectory) :
            Path.Combine(levelAssets, game, $"{(liveVile ? 11 : stage):D2}.xlevel");
        var level = XSharp.Engine.Levels.LevelDefinition.FromFile(levelPath,
            liveVile ? XSharp.Engine.Levels.StageVariant.VileAlive : XSharp.Engine.Levels.StageVariant.Automatic);
        bool originalSlots = args.Contains("--original-object-slots", StringComparer.OrdinalIgnoreCase);
        XSharp.Engine.Games.GameManager manager = new XSharp.Engine.Games.LevelTestGameManager(level)
        {
            InitialCheckpoint = checkpoint,
            ShowX1IntroPassword = originalSlots
        };
        const string armorOption = "--armor=";
        const string armorProfileOption = "--armor-profile-asset=";
        string armorPartsArgument = args.FirstOrDefault(arg => arg.StartsWith(armorOption, StringComparison.OrdinalIgnoreCase));
        string armorProfileArgument = args.FirstOrDefault(arg => arg.StartsWith(armorProfileOption, StringComparison.OrdinalIgnoreCase));
        if (armorPartsArgument != null)
            manager.Context.Armor = LevelSandbox.SandboxArmorOptions.ParseParts(armorPartsArgument[armorOption.Length..]);
        form.Text = $"XSharp Level Sandbox - {(levelArg == null ? game + "/" + stage.ToString("D2") : Path.GetFileNameWithoutExtension(levelPath))} - checkpoint {checkpoint}";
#else
        XSharp.Engine.Games.GameManager manager = new XSharp.Engine.Games.DemoGameManager("XSharp.PenguinDemo", XSharp.Engine.Levels.LevelDefinition.FromResource("X1/Penguin", typeof(Program).Assembly, "XSharp.Demo.Assets.Levels.Penguin.xlevel"));
        form.Text = "XSharp - Chill Penguin Demo";
#endif
        dynamic initializers = new ExpandoObject();
        initializers.control = form;

        try
        {
            const string assetPackageOption = "--asset-package=";
            const string profileAssetOption = "--player-profile-asset=";
            string[] assetPackages = args.Where(arg => arg.StartsWith(assetPackageOption, StringComparison.OrdinalIgnoreCase))
                .Select(arg => Path.GetFullPath(arg[assetPackageOption.Length..], callerDirectory)).ToArray();
            string profileArgument = args.FirstOrDefault(arg => arg.StartsWith(profileAssetOption, StringComparison.OrdinalIgnoreCase));
            string playerProfileAsset = profileArgument?[profileAssetOption.Length..];
            var graphicsDevices = DesktopGraphicsDevices.Discover();
            var graphicsStartup = DesktopGraphicsSession.Startup(args, graphicsDevices);
            string driverPreference = graphicsStartup.DriverPreference;
            string devicePreference = graphicsStartup.DevicePreference;
            using var warnings = new Engine.Diagnostics.LocalWarningLog();
            bool initialAdapter = true;
            Action<BaseEngine> configure = engine =>
            {
                warnings.Attach(engine);
                engine.MuteAudioOutputOnStartup = args.Any(arg => arg.Equals("--mute", StringComparison.OrdinalIgnoreCase));
                engine.GraphicsPreferencesResolvedAtStartup = true;
                engine.ConfigureGraphicsPreferences(driverPreference, devicePreference, graphicsDevices,
                    initialAdapter ? graphicsStartup.SavedDriver : driverPreference,
                    initialAdapter ? graphicsStartup.SavedDevice : devicePreference);
                engine.ConfirmGraphicsRestart = next => MessageBox.Show(form,
                    $"Switch to '{next}'? Graphics resources must be restarted. The current level state will be preserved.\n\nRestart now?",
                    "Restart graphics", MessageBoxButtons.YesNo, MessageBoxIcon.Question,
                    MessageBoxDefaultButton.Button2) == DialogResult.Yes;
#if LEVEL_SANDBOX
                engine.ConsoleCheatsByDefault = true;
                engine.AllowPlayerProfileSwitching = true;
                // Allocation policy is captured when the level creates its pools.
                engine.UseOriginalObjectSlots = originalSlots;
#endif
                foreach (string package in assetPackages)
                    engine.RegisterAssetAssembly(System.Reflection.Assembly.LoadFrom(package));
                // Built-in hosts ship original-game asset modules. Native map
                // entities need them even with the custom player profile.
#if LEVEL_SANDBOX
                string[] defaultGames = ["X1", "X2", "X3"];
#else
                string[] defaultGames = ["X1"];
#endif
                foreach (string sourceGame in defaultGames)
                {
                    string name = "XSharp.Assets." + sourceGame;
                    if (assetPackages.Any(p => Path.GetFileNameWithoutExtension(p).Equals(name, StringComparison.OrdinalIgnoreCase))) continue;
                    string file = Path.Combine(AppContext.BaseDirectory, name + ".dll");
                    if (File.Exists(file)) engine.RegisterAssetAssembly(System.Reflection.Assembly.LoadFrom(file));
                }
                if (playerProfileAsset != null)
                    engine.ApplyPlayerProfileAsset(playerProfileAsset);
#if !LEVEL_SANDBOX
                XSharp.Demo.PenguinDemoConfiguration.ConfigurePlayer(engine);
                XSharp.Demo.PenguinDemoConfiguration.ConfigurePauseMenu(engine, useDefaultMenu: playerProfileAsset == null);
#endif
#if LEVEL_SANDBOX
                if (armorProfileArgument != null)
                    engine.PlayerArmor = engine.LoadArmorProfileAsset(armorProfileArgument[armorProfileOption.Length..]);
#endif
            };
            void InitializeEngine(string driver, string selectedDriverPreference, string selectedDevicePreference)
            {
                driverPreference = selectedDriverPreference;
                devicePreference = selectedDevicePreference;
#if LEVEL_SANDBOX
                var modules = LevelSandbox.SandboxContent.CreateModules(
                    nativeCameraBounds: LevelSandbox.SandboxContent.UseNativeCameraBounds(args),
                    nativeDust: originalSlots);
#else
                XSharp.Engine.Content.IGameContentModule[] modules =
                [
                    new XSharp.Enemies.X1.X1EnemiesModule(),
                    new XSharp.Objects.X1.X1ObjectsModule(),
                    new XSharp.Bosses.X1.X1BossesModule()
                ];
#endif
                BaseEngine.Initialize(DesktopGraphicsSession.EngineType(driver), (object) initializers, modules, manager, configure);
            }
            InitializeEngine(graphicsStartup.Selection.Driver, driverPreference, devicePreference);
            initialAdapter = false;
            if (graphicsStartup.Warning != null) BaseEngine.Engine.Console.Print(graphicsStartup.Warning, XSharp.CommandConsole.ConsoleLineKind.Warning);
            BaseEngine.Engine.Console.Print($"Graphics active: {BaseEngine.Engine.GraphicsDriver} / {BaseEngine.Engine.ActiveGraphicsDevice?.Name}.");
            // The demo and sandbox launch smoke exercises the real host/device/level initialization without showing a game window.
            if (args.FirstOrDefault(a => a.StartsWith("--editor-smoke-frames=")) is { } smoke)
            {
                int count = int.Parse(smoke[22..]);
                for (int frame = 0; frame < count; frame++) BaseEngine.RunSingleFrame();
                return;
            }
            while (!form.IsDisposed)
            {
#if LEVEL_SANDBOX
                using (var levelSelector = new LevelSandbox.SandboxLevelSelector(form, levelAssets))
                    BaseEngine.Run();
#else
                BaseEngine.Run();
#endif
                if (form.IsDisposed || BaseEngine.Engine?.GraphicsRestartTarget == null) break;
                DesktopGraphicsSession.Restart(InitializeEngine, message => MessageBox.Show(form, message,
                    "Graphics restart", MessageBoxButtons.OK, MessageBoxIcon.Warning));
            }
        }
        finally
        {
            BaseEngine.DisposeEngine();
        }
    }
}
