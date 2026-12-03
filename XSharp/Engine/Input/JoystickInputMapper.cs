using System;

namespace XSharp.Engine.Input;

/// <summary>The existing gamepad layout, with atomic reads and safe sparse-button handling.</summary>
internal static class JoystickInputMapper
{
    internal static Keys Read(IJoystick joystick, GamepadLayout layout = null, Func<Keys, int, int> binding = null,
        Action<bool[]> observeButtons = null)
    {
        joystick.Poll();
        var state = joystick.GetCurrentState();
        var buttons = state.Buttons;
        layout ??= GamepadLayout.Resolve("auto", null, joystick.Capabilities.ButtonCount);
        bool Down(int index) => buttons != null && index >= 0 && index < buttons.Length && buttons[index];
        Keys keys = Keys.NONE;
        foreach (var action in new[] { Keys.SHOT, Keys.JUMP, Keys.DASH, Keys.LWS, Keys.RWS, Keys.START })
            if (Down(binding?.Invoke(action, layout.Button(action)) ?? layout.Button(action))) keys |= action;
        if (Down(binding?.Invoke(Keys.UP, layout.Up) ?? layout.Up)) keys |= Keys.UP;
        if (Down(binding?.Invoke(Keys.RIGHT, layout.Right) ?? layout.Right)) keys |= Keys.RIGHT;
        if (Down(binding?.Invoke(Keys.DOWN, layout.Down) ?? layout.Down)) keys |= Keys.DOWN;
        if (Down(binding?.Invoke(Keys.LEFT, layout.Left) ?? layout.Left)) keys |= Keys.LEFT;
        var pov = state.PointOfViewControllers;
        if (pov != null && pov.Length != 0)
            keys |= pov[0] switch
            {
                0 => Keys.UP,
                4500 => Keys.UP | Keys.RIGHT,
                9000 => Keys.RIGHT,
                13500 => Keys.RIGHT | Keys.DOWN,
                18000 => Keys.DOWN,
                22500 => Keys.DOWN | Keys.LEFT,
                27000 => Keys.LEFT,
                31500 => Keys.LEFT | Keys.UP,
                _ => Keys.NONE
            };
        observeButtons?.Invoke(buttons);
        return keys;
    }
}
