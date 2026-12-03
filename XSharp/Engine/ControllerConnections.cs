using System;
using XSharp.Engine.Input;

namespace XSharp.Engine;

public abstract partial class BaseEngine
{
    // Hardware lifetimes and wall-clock discovery never enter save-state/movie data.
    private JoystickConnectionMonitor joystickConnections;
    protected virtual IJoystickProvider CreateJoystickProvider()
    {
        return null;
    }

    public string ActiveControllerName => joystickConnections?.ActiveDevice?.Name;

    internal void UpdateControllerConnections(long now)
    {
        joystickConnections ??= new(CreateJoystickProvider(), CreateJoystick,
            (device, connected) => ShowInfoMessage($"Controller {(connected ? "connected" : "disconnected")}: {device.Name}."),
            message => LogWarning(message, "Input"));
        joystickConnections.Update(now);
        if (!ReferenceEquals(joystick, joystickConnections.Current)) { ReleaseGamepadBindings(); lastGamepadButtons = []; }
        joystick = joystickConnections.Current;
    }

    private void ControllerPollFailed(Exception error)
    {
        lastGamepadButtons = [];
        ReleaseGamepadBindings();
        joystickConnections?.PollFailed(error, Environment.TickCount64);
        joystick = joystickConnections?.Current;
    }

    private void ShutdownControllerConnections()
    {
        ReleaseGamepadBindings();
        joystickConnections?.Dispose();
        joystickConnections = null;
        joystick = null;
        keyboard?.Dispose();
        keyboard = null;
    }
}
