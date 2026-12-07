using System;
using System.Collections.Generic;
using System.Linq;
using XSharp.CommandConsole;

namespace XSharp.Engine;

public abstract partial class BaseEngine
{
    public virtual string GraphicsDriver => "unknown";
    public virtual IReadOnlyList<string> AvailableGraphicsDrivers => GraphicsDriverNames.Desktop;
    public string GraphicsRestartTarget { get; private set; }
    public bool HostFrameAdvanceEnabled => frameAdvance;
    public string RequestedGraphicsDriver => graphicsDriverPreference ?? GraphicsRestartTarget ??
        (string.IsNullOrEmpty(GraphicsDriver) || GraphicsDriver == "unknown" ? "auto" : GraphicsDriver);

    /// <summary>The desktop host asks the user before queuing a restart. The
    /// callback must only confirm; resources are replaced at a complete-frame boundary.</summary>
    public Func<string, bool> ConfirmGraphicsRestart { get; set; }
    /// <summary>The host resolved command-line/environment/archive choices before
    /// constructing the adapter. Initial config execution must not request another restart.</summary>
    public bool GraphicsPreferencesResolvedAtStartup { get; set; }

    private void RequestGraphicsDriver(string name)
    {
        name = name.Equals("auto", StringComparison.OrdinalIgnoreCase) ? "auto" : name;
        if (restoringConsolePreferences) return; // Save states do not select a host's backend.
        if (GraphicsPreferencesResolvedAtStartup && !consoleHistoryInitialized) return;
        if (string.Equals(name, GraphicsDriver, StringComparison.OrdinalIgnoreCase))
        { graphicsDriverPreference = appliedGraphicsDriverPreference = GraphicsDriver; GraphicsRestartTarget = pendingGraphicsDevice == null ? null : GraphicsDriver; return; }
        string next;
        try { next = ResolveRequestedDriver(name); if (GraphicsDevices.Count != 0) _ = GraphicsSelectionPolicy.Select(next, RequestedGraphicsDevice, GraphicsDevices); }
        catch (Exception error) when (error is ArgumentException or NotSupportedException) { throw new ConsoleCommandException(error.Message); }
        if (AvailableGraphicsDrivers?.Contains(next) != true)
            throw new ConsoleCommandException($"Graphics driver '{next}' is unavailable in this host.");
        if (next == GraphicsDriver) { graphicsDriverPreference = appliedGraphicsDriverPreference = name == "auto" ? name : next; GraphicsRestartTarget = pendingGraphicsDevice == null ? null : GraphicsDriver; return; }
        if (next == GraphicsRestartTarget) return;
        ConfirmGraphicsChange(next);
        graphicsDriverPreference = name == "auto" ? name : next;
        GraphicsRestartTarget = next;
        Console.Print($"Graphics driver '{next}' confirmed. Restarting at the next complete-frame boundary.");
    }

    /// <summary>Override when compatible backends can replace only their device.
    /// Returning false asks the host to rebuild its concrete engine adapter.</summary>
    protected virtual bool TryRestartGraphicsDevice(string driver) => false;

    private bool ApplyGraphicsRestart()
    {
        if (GraphicsRestartTarget is not { } next) return false;
        GraphicsDevicePreferenceBeforeRestart = graphicsDevicePreference;
        if (pendingGraphicsDevice != null) { graphicsDevicePreference = pendingGraphicsDevice; pendingGraphicsDevice = null; }
        try
        {
            if (TryRestartGraphicsDevice(next))
            {
                GraphicsRestartTarget = null;
                appliedGraphicsDriverPreference = graphicsDriverPreference;
                SynchronizeGraphicsPreferenceVariables();
                SaveConsolePreferences();
                simulationClock.Reset();
                Console.Print($"Graphics driver active: {GraphicsDriver}.");
                return false;
            }
            Running = false;
            return true;
        }
        catch (Exception error)
        {
            GraphicsRestartTarget = null;
            RollBackGraphicsDevicePreference();
            graphicsDriverPreference = appliedGraphicsDriverPreference;
            SynchronizeGraphicsPreferenceVariables();
            Console.Print($"Graphics restart failed: {error.Message}", ConsoleLineKind.Warning);
            return false;
        }
    }

    /// <summary>Called by the host after restoring a same-build snapshot into a
    /// replacement adapter. No gameplay frame, input or random value is advanced.</summary>
    public void CompleteGraphicsHostRestart(bool frameAdvanceMode = false)
    {
        GraphicsRestartTarget = null;
        appliedGraphicsDriverPreference = graphicsDriverPreference;
        SynchronizeGraphicsPreferenceVariables();
        Running = true;
        frameAdvance = frameAdvanceMode;
        simulationClock.Reset();
    }
}
