#nullable enable
using XSharp.CommandConsole;
using XSharp.Engine;
using XSharp.Engine.Demos;

namespace XSharp;

/// <summary>Desktop adapter selection and transactional restart. SDL-to-SDL
/// switches stay inside the existing engine; crossing the DX9 adapter boundary
/// recreates that adapter in the same process and restores a same-build snapshot.</summary>
internal static class DesktopGraphicsSession
{
    internal static Type EngineType(string name) => GraphicsDriverNames.Normalize(name) switch
    {
        "dx9" => typeof(DX9Engine),
        "dx11" => typeof(DX11Engine),
        "gl" => typeof(OpenGLEngine),
        _ => throw new ArgumentException("WebGL is only available to a browser host.", nameof(name))
    };

    internal sealed record StartupOptions(string DriverPreference, string DevicePreference, GraphicsSelection Selection,
        string SavedDriver, string SavedDevice, string? Warning);

    internal static StartupOptions Startup(string[] args, IReadOnlyList<GraphicsDeviceInfo> devices,
        Func<string, string?>? environment = null, string? configDirectory = null)
    {
        environment ??= Environment.GetEnvironmentVariable;
        configDirectory ??= Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "XSharp", "cfg");
        var saved = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        foreach (string file in new[] { "config.cfg", "autoexec.cfg" })
        {
            string path = Path.Combine(configDirectory, file);
            if (!File.Exists(path)) continue;
            try
            {
                foreach (var command in CommandParser.Parse(File.ReadAllText(path)))
                {
                    int offset = command.Count == 3 && command[0].Equals("set", StringComparison.OrdinalIgnoreCase) ? 1 : 0;
                    if (command.Count == offset + 2 && command[offset].ToLowerInvariant() is "r_driver" or "r_device")
                        saved[command[offset]] = command[offset + 1];
                }
            }
            catch (Exception error) when (error is IOException or UnauthorizedAccessException or ConsoleCommandException) { }
        }
        string savedDriver = saved.GetValueOrDefault("r_driver", "auto"), savedDevice = saved.GetValueOrDefault("r_device", "auto");
        string driver = args.FirstOrDefault(a => a.StartsWith("--renderer=", StringComparison.OrdinalIgnoreCase))?[11..]
            ?? environment("XSHARP_RENDERER") ?? environment("XSHARP_CVAR_R_DRIVER") ?? savedDriver;
        string device = args.FirstOrDefault(a => a.StartsWith("--graphics-device=", StringComparison.OrdinalIgnoreCase))?[18..]
            ?? environment("XSHARP_GRAPHICS_DEVICE") ?? environment("XSHARP_CVAR_R_DEVICE") ?? savedDevice;
        driver = driver.Equals("auto", StringComparison.OrdinalIgnoreCase) ? "auto" : GraphicsDriverNames.Normalize(driver);
        string? warning = null;
        GraphicsSelection selection;
        try { selection = GraphicsSelectionPolicy.Select(driver, device, devices); }
        catch (NotSupportedException error)
        {
            warning = error.Message + " Falling back to compatible hardware for this launch; saved preferences are retained.";
            driver = device = "auto";
            selection = GraphicsSelectionPolicy.Select(driver, device, devices);
        }
        _ = EngineType(selection.Driver);
        return new(driver, device, selection, savedDriver, savedDevice, warning);
    }

    internal static void Restart(Action<string> initialize, Action<string>? warning = null)
        => Restart((driver, _, _) => initialize(driver), warning);

    internal static void Restart(Action<string, string, string> initialize, Action<string>? warning = null)
    {
        var old = BaseEngine.Engine;
        string next = old.GraphicsRestartTarget ?? throw new InvalidOperationException("No graphics restart is pending.");
        string previous = old.GraphicsDriver;
        string previousDriverPreference = old.GraphicsDriverPreferenceBeforeRestart;
        string previousDevicePreference = old.GraphicsDevicePreferenceBeforeRestart ?? old.GraphicsDevicePreference;
        string requestedDriverPreference = old.RequestedGraphicsDriver;
        string requestedDevicePreference = old.GraphicsDevicePreference;
        bool frameAdvance = old.HostFrameAdvanceEnabled;
        // Capture before disposal; failure here leaves the current adapter intact.
        byte[] state = ((IDemoStateHost)old).CaptureDemoState();
        BaseEngine.DisposeEngine();
        try { Restore(next, requestedDriverPreference, requestedDevicePreference); }
        catch (Exception error)
        {
            BaseEngine.DisposeEngine();
            Restore(previous, previousDriverPreference, previousDevicePreference);
            warning?.Invoke($"Could not initialize '{next}': {error.Message}\nRestored '{previous}' and the current level state.");
        }

        void Restore(string driver, string driverPreference, string devicePreference)
        {
            initialize(driver, driverPreference, devicePreference);
            var engine = BaseEngine.Engine;
            ((IDemoStateHost)engine).RestoreDemoState(state);
            engine.CompleteGraphicsHostRestart(frameAdvance);
            engine.Console.Print($"Graphics adapter restarted: {engine.GraphicsDriver}. Level state restored.");
        }
    }
}
