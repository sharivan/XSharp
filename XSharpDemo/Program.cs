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
        if (diagnostics == null) { MainCore(args); return; }
        try { MainCore(args); }
        catch (Exception error)
        {
            try { File.WriteAllText(diagnostics, error.ToString()); } catch (IOException) { }
            Environment.ExitCode = 1;
        }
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
        string levelPath = levelArg != null ? Path.GetFullPath(levelArg, callerDirectory) : Path.Combine(levelAssets, game, $"{stage:D2}.xlevel");
        var level = XSharp.Engine.Levels.LevelDefinition.FromFile(levelPath);
        XSharp.Engine.Games.GameManager manager = new XSharp.Engine.Games.LevelTestGameManager(level) { InitialCheckpoint = checkpoint };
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
            string renderer = args.FirstOrDefault(argument => argument.StartsWith("--renderer=", StringComparison.OrdinalIgnoreCase))?[11..]
                ?? Environment.GetEnvironmentVariable("XSHARP_RENDERER") ?? "dx9";
            Type engineType = renderer.ToLowerInvariant() switch
            {
                "dx9" => typeof(DX9Engine),
                "dx11" => typeof(DX11Engine),
                "opengl" => typeof(OpenGLEngine),
                _ => throw new ArgumentException($"Unknown renderer '{renderer}'. Expected dx9, dx11 or opengl.")
            };
            Action<BaseEngine> configure = engine =>
            {
#if LEVEL_SANDBOX
                engine.ConsoleCheatsByDefault = true;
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
            BaseEngine.Initialize(engineType, initializers, new XSharp.Engine.Content.IGameContentModule[]
            {
                new XSharp.Enemies.X1.X1EnemiesModule(),
                new XSharp.Objects.X1.X1ObjectsModule(),
#if LEVEL_SANDBOX
                new XSharp.Objects.X2.X2ObjectsModule(),
                new XSharp.Enemies.X2.X2EnemiesModule { EnableAclanda = true },
                new XSharp.Enemies.X3.X3EnemiesModule(),
                new XSharp.Gameplay.X2.X2GameplayModule(),
#endif
                new XSharp.Bosses.X1.X1BossesModule()
            }, manager, configure);
            if (args.Any(arg => arg.Equals("--mute", StringComparison.OrdinalIgnoreCase)))
                for (int channel = 0; channel < 8; channel++)
                    if (BaseEngine.Engine.GetSoundChannelByIndex(channel) is XSharp.Engine.Sound.NAudioSoundChannel audio)
                        audio.Muted = true; // Host mute must survive console/config volume updates.
#if LEVEL_SANDBOX
            // The editor launch smoke exercises the real host/device/level initialization without showing a game window.
            if (args.FirstOrDefault(a => a.StartsWith("--editor-smoke-frames=")) is { } smoke)
            {
                int count = int.Parse(smoke[22..]);
                for (int frame = 0; frame < count; frame++) BaseEngine.RunSingleFrame();
                return;
            }
            using var levelSelector = new LevelSandbox.SandboxLevelSelector(form, levelAssets);
#endif
            BaseEngine.Run();
        }
#if !DEBUG
        catch (Exception e)
        {
            if (args.Any(a => a.StartsWith("--editor-diagnostics=", StringComparison.OrdinalIgnoreCase))) throw;
            Console.WriteLine(e.ToString());
            Console.WriteLine(e.StackTrace);
        }
#endif
        finally
        {
            BaseEngine.DisposeEngine();
        }
    }
}
