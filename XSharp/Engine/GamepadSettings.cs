using System;
using XSharp.CommandConsole;
using XSharp.Engine.Input;

namespace XSharp.Engine;

public abstract partial class BaseEngine
{
    internal static readonly (Keys Action, string Name, string Label)[] GamepadActions =
    [
        (Keys.SHOT, "shot", "Shoot"), (Keys.JUMP, "jump", "Jump"), (Keys.DASH, "dash", "Dash"),
        (Keys.LWS, "previous_weapon", "Previous weapon"), (Keys.RWS, "next_weapon", "Next weapon"), (Keys.START, "pause", "Pause")
    ];
    private bool[] lastGamepadButtons = [];
    internal GamepadLayout CurrentGamepadLayout => GamepadLayout.Resolve(Console.Variables["joy_layout"].String,
        joystickConnections?.ActiveDevice, joystick?.Capabilities.ButtonCount ?? 0, joystick?.Capabilities.PointOfViewCount > 0);
    private void RegisterGamepadSettings(DeveloperConsole console)
    {
        console.Register(new ConVar("joy_layout", "auto", "Controller layout: auto, xbox, playstation, ds3 or legacy14.",
            flags: ConFlags.Archive)
        {
            AffectsSimulation = false,
            Setter = text => GamepadLayout.Resolve(text, null, 0)
        });
        foreach (var action in GamepadActions)
            console.Register(new ConVar("joy_" + action.Name, "-1", "Button index for " + action.Label + "; -1 uses the detected layout; -2 disables it.",
                ConVarType.Integer, ConFlags.Archive, -2, 127) { AffectsSimulation = false });
    }
    internal int GamepadButton(Keys action, int fallback)
    {
        foreach (var item in GamepadActions)
            if (item.Action == action)
            {
                int value = Console.Variables["joy_" + item.Name].Int;
                return value == -1 ? fallback : value;
            }
        return fallback;
    }
    private Keys ReadConfiguredGamepad()
    {
        return JoystickInputMapper.Read(joystick, CurrentGamepadLayout, GamepadButton, buttons =>
        {
            var current = buttons ?? [];
            for (int i = 0; i < current.Length; i++)
                if (current[i] && (i >= lastGamepadButtons.Length || !lastGamepadButtons[i]))
                    TryCaptureSettingsGamepadButton(i);
            lastGamepadButtons = (bool[])current.Clone();
        });
    }
}
