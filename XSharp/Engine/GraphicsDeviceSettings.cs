using System;
using System.Collections.Generic;
using System.Linq;
using XSharp.CommandConsole;

namespace XSharp.Engine;

public abstract partial class BaseEngine
{
    public IReadOnlyList<GraphicsDeviceInfo> GraphicsDevices { get; private set; } = Array.Empty<GraphicsDeviceInfo>();
    public GraphicsDeviceInfo ActiveGraphicsDevice { get; protected set; }
    private string graphicsDevicePreference = "auto", pendingGraphicsDevice;
    private string graphicsDriverPreference, appliedGraphicsDriverPreference;
    private string startupArchivedDriver, startupArchivedDevice;
    private bool graphicsStartupArchiveApplied;
    public string GraphicsDevicePreference => graphicsDevicePreference;
    public string RequestedGraphicsDevice => pendingGraphicsDevice ?? graphicsDevicePreference;
    public string GraphicsDriverPreferenceBeforeRestart => appliedGraphicsDriverPreference ?? GraphicsDriver;
    public string GraphicsDevicePreferenceBeforeRestart { get; private set; }

    /// <summary>Supply freshly discovered routes before initialization. Physical
    /// preferences persist, while backend indices/LUIDs are resolved each launch.</summary>
    public void ConfigureGraphicsPreferences(string driver, string device, IReadOnlyList<GraphicsDeviceInfo> devices,
        string archivedDriver = null, string archivedDevice = null)
    {
        GraphicsDevices = devices ?? throw new ArgumentNullException(nameof(devices));
        graphicsDriverPreference = appliedGraphicsDriverPreference = driver;
        graphicsDevicePreference = device;
        startupArchivedDriver = archivedDriver;
        startupArchivedDevice = archivedDevice;
    }

    protected GraphicsDeviceInfo ResolveGraphicsDevice(string driver) => GraphicsDevices.Count == 0 ? null :
        GraphicsSelectionPolicy.Select(driver, graphicsDevicePreference, GraphicsDevices).Device;

    protected void RollBackGraphicsDevicePreference() => graphicsDevicePreference = GraphicsDevicePreferenceBeforeRestart ?? graphicsDevicePreference;

    private string ResolveRequestedDriver(string preference) => string.Equals(preference, "auto", StringComparison.OrdinalIgnoreCase)
        ? GraphicsDevices.Count == 0 ? GraphicsDriver : GraphicsSelectionPolicy.Select("auto", graphicsDevicePreference, GraphicsDevices).Driver
        : GraphicsDriverNames.Normalize(preference);

    private void ConfirmGraphicsChange(string description)
    {
        if (Demo.Active) throw new ConsoleCommandException("Stop demo recording/playback before changing graphics settings.");
        if (ConfirmGraphicsRestart == null) throw new ConsoleCommandException("This host does not provide graphics restart confirmation.");
        if (!ConfirmGraphicsRestart(description)) throw new ConsoleCommandException("Graphics restart cancelled; the current device is unchanged.");
    }

    private void RequestGraphicsDevice(string preference)
    {
        if (restoringConsolePreferences || GraphicsPreferencesResolvedAtStartup && !consoleHistoryInitialized) return;
        if (preference == RequestedGraphicsDevice) return;
        GraphicsDeviceInfo selected;
        try { selected = GraphicsSelectionPolicy.Select(GraphicsRestartTarget ?? GraphicsDriver, preference, GraphicsDevices).Device; }
        catch (Exception error) when (error is ArgumentException or NotSupportedException) { throw new ConsoleCommandException(error.Message); }
        if (selected.Id == ActiveGraphicsDevice?.Id)
        {
            graphicsDevicePreference = preference;
            pendingGraphicsDevice = null;
            return;
        }
        ConfirmGraphicsChange($"{GraphicsDriver} on {selected.Name}");
        pendingGraphicsDevice = preference;
        GraphicsRestartTarget ??= GraphicsDriver;
        Console.Print($"Graphics device '{selected.Name}' confirmed. Restarting at the next complete-frame boundary.");
    }

    private void SynchronizeGraphicsPreferenceVariables()
    {
        if (Console.Variables["r_driver"].StoredValue != RequestedGraphicsDriver)
            Console.Variables["r_driver"].Set(RequestedGraphicsDriver, force: true);
        if (Console.Variables["r_device"].StoredValue != graphicsDevicePreference)
            Console.Variables["r_device"].Set(graphicsDevicePreference, force: true);
    }

    private void PreserveStartupGraphicsPreferences()
    {
        if (graphicsStartupArchiveApplied || !GraphicsPreferencesResolvedAtStartup || !consoleHistoryInitialized) return;
        graphicsStartupArchiveApplied = true;
        if (startupArchivedDriver != null && startupArchivedDriver != RequestedGraphicsDriver)
            Console.Variables["r_driver"].PreserveArchivedValue(startupArchivedDriver);
        if (startupArchivedDevice != null && startupArchivedDevice != RequestedGraphicsDevice)
            Console.Variables["r_device"].PreserveArchivedValue(startupArchivedDevice);
    }
}
