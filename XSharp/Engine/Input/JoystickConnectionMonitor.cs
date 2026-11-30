using System;
using System.Collections.Generic;
using System.Linq;

namespace XSharp.Engine.Input;

/// <summary>Wall-clock device discovery, independent of simulation ticks and graphics.
/// Reports inventory edges once, preserves the active device, and owns one input handle.</summary>
internal sealed class JoystickConnectionMonitor : IDisposable
{
    internal const int DiscoveryIntervalMilliseconds = 500;
    private readonly IJoystickProvider provider;
    private readonly Func<IJoystick> legacyFactory;
    private readonly Action<JoystickDevice, bool> changed;
    private readonly Action<string> fault;
    private Dictionary<string, JoystickDevice> known = new(StringComparer.Ordinal);
    private readonly HashSet<string> reportedErrors = new(StringComparer.Ordinal);
    private long nextDiscovery;
    private bool disposed;
    internal IJoystick Current
    {
        get; private set;
    }
    internal JoystickDevice ActiveDevice
    {
        get; private set;
    }

    internal JoystickConnectionMonitor(IJoystickProvider provider, Func<IJoystick> legacyFactory,
        Action<JoystickDevice, bool> changed, Action<string> fault)
    {
        this.provider = provider;
        this.legacyFactory = legacyFactory;
        this.changed = changed;
        this.fault = fault;
    }

    internal void Update(long now, bool force = false, bool openDevice = true)
    {
        if (disposed || !force && now < nextDiscovery)
            return;
        nextDiscovery = now + DiscoveryIntervalMilliseconds;
        if (provider == null)
        {
            // Compatibility for custom hosts that only implement CreateJoystick.
            if (Current != null)
                return;
            try
            {
                Current = legacyFactory();
                if (Current != null)
                {
                    ActiveDevice = new("legacy", "Game controller");
                    changed(ActiveDevice, true);
                }
            }
            catch (Exception error) { ReportFault("Controller discovery failed: " + error.Message); }
            return;
        }

        IReadOnlyList<JoystickDevice> devices;
        Dictionary<string, JoystickDevice> attached;
        try
        {
            devices = provider.GetDevices();
            attached = devices.ToDictionary(device => device.Id, StringComparer.Ordinal);
        }
        catch (Exception error) { ReportFault("Controller discovery failed: " + error.Message); return; }

        foreach (var device in known.Values)
            if (!attached.ContainsKey(device.Id))
            {
                if (ActiveDevice?.Id == device.Id)
                    ReleaseCurrent();
                changed(device, false);
            }
        foreach (var device in devices)
            if (!known.ContainsKey(device.Id))
                changed(device, true);
        known = attached;
        if (!openDevice)
            return;
        if (Current != null)
        {
            ActiveDevice = attached[ActiveDevice.Id];
            return;
        }
        foreach (var device in devices)
            try
            {
                var opened = provider.Open(device);
                if (opened == null)
                    continue;
                Current = opened;
                ActiveDevice = device;
                return;
            }
            catch (Exception error) { ReportFault($"Cannot open controller '{device.Name}': {error.Message}"); }
    }

    internal void PollFailed(Exception error, long now)
    {
        if (disposed || Current == null)
            return;
        var previous = ActiveDevice;
        ReleaseCurrent();
        if (provider == null)
        {
            changed(previous, false);
            nextDiscovery = now + DiscoveryIntervalMilliseconds;
            return;
        }
        // Focus/acquisition loss is not a physical disconnect. Re-enumerate and
        // reacquire while inventory comparison determines real connection events.
        // Leave a failed handle released until the next discovery interval. A
        // continuously failing driver must not cause enumeration/acquisition at FPS rate.
        Update(now, force: true, openDevice: false);
        if (known.ContainsKey(previous.Id))
            ReportFault("Controller input unavailable: " + error.Message);
    }

    private void ReportFault(string message)
    {
        if (reportedErrors.Add(message))
            fault(message);
    }
    private void ReleaseCurrent()
    {
        var current = Current;
        Current = null;
        ActiveDevice = null;
        try
        {
            current?.Dispose();
        }
        catch (Exception error) { ReportFault("Controller cleanup failed: " + error.Message); }
    }
    public void Dispose()
    {
        if (disposed)
            return;
        disposed = true;
        ReleaseCurrent();
        known.Clear();
    }
}
