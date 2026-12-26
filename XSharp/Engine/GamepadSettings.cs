using System;
using System.Globalization;
using System.Linq;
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
    // Interpret the same accepted spellings in input and the menu without rewriting the archived preference.
    private string RequestedGamepadLayout => GamepadLayout.NormalizeMode(Console.Variables["joy_layout"].String);
    internal GamepadLayout CurrentGamepadLayout => ResolveGamepadLayout(RequestedGamepadLayout, Console.Variables["joy_autoconfig"].Bool);
    private GamepadLayout ResolveGamepadLayout(string mode, bool autoSetup)
    {
        if (!autoSetup && mode == "auto") return GamepadLayout.Legacy;
        return GamepadLayout.ResolveMode(mode, joystickConnections?.ActiveDevice,
            joystick?.Capabilities.ButtonCount ?? 0, joystick?.Capabilities.PointOfViewCount > 0);
    }
    internal static string GamepadKey(int index) => "joy" + (index + 1).ToString(CultureInfo.InvariantCulture);
    internal static bool IsGamepadKey(string key) => key.StartsWith("joy", StringComparison.OrdinalIgnoreCase) &&
        int.TryParse(key.AsSpan(3), NumberStyles.None, CultureInfo.InvariantCulture, out int index) && index is >= 1 and <= 128;
    internal static string GamepadCommand(Keys action) => action switch
    {
        Keys.SHOT => "+attack", Keys.JUMP => "+jump", Keys.DASH => "+dash", Keys.START => "+start",
        Keys.LWS => "+prevweapon", Keys.RWS => "+nextweapon", _ => throw new ArgumentException("Unknown action.")
    };
    private void RegisterGamepadSettings(DeveloperConsole console)
    {
        console.Register(new ConVar("joy_autoconfig", "0", "Use device-specific controller defaults when no explicit layout is selected.",
            ConVarType.Boolean, ConFlags.Archive)
        { AffectsSimulation = false, EnvironmentVariable = "XSHARP_CVAR_JOY_AUTOCONFIG" });
        console.Register(new ConVar("joy_layout", "auto", "Controller layout: auto, xbox, playstation, ds3 or legacy14.", flags: ConFlags.Archive)
        {
            AffectsSimulation = false, EnvironmentVariable = "XSHARP_CVAR_JOY_LAYOUT",
            Setter = text => GamepadLayout.Resolve(text, null, 0)
        });
        // Migrate old numeric settings into the canonical shared bind registry.
        foreach (var action in GamepadActions)
            console.Register(new ConVar("joy_" + action.Name, "-1", "Legacy alias; use bind joyN " + GamepadCommand(action.Action) + ".",
                ConVarType.Integer, ConFlags.None, -2, 127)
            {
                AffectsSimulation = false,
                Setter = text =>
                {
                    int button = int.Parse(text, CultureInfo.InvariantCulture);
                    if (button >= 0) BindGamepadAction(action.Action, button);
                    else ClearGamepadAction(action.Action, restoreDefault: button == -1);
                }
            });
    }
    internal int GamepadButton(Keys action, int fallback)
    {
        string command = GamepadCommand(action);
        var bound = Console.Bindings.FirstOrDefault(b => IsGamepadKey(b.Key) && b.Value == command);
        if (bound.Key != null) return int.Parse(bound.Key.AsSpan(3), CultureInfo.InvariantCulture) - 1;
        return fallback >= 0 && Console.Bindings.ContainsKey(GamepadKey(fallback)) ? -2 : fallback;
    }
    private void ClearGamepadAction(Keys action, bool restoreDefault)
    {
        string command = GamepadCommand(action);
        foreach (var bind in Console.Bindings.Where(b => IsGamepadKey(b.Key) && b.Value == command).ToArray())
        { if (restoreDefault) Console.RemoveBinding(bind.Key); else { Console.KeyState(bind.Key, false); Console.SetBinding(bind.Key, ""); } }
        string defaultKey = GamepadKey(CurrentGamepadLayout.Button(action));
        if (restoreDefault) Console.RemoveBinding(defaultKey);
        else if (!Console.Bindings.ContainsKey(defaultKey)) Console.SetBinding(defaultKey, "");
    }
    internal void BindGamepadAction(Keys action, int button)
    {
        if (button is < 0 or > 127) throw new ArgumentOutOfRangeException(nameof(button));
        ClearGamepadAction(action, restoreDefault: false);
        string key = GamepadKey(button);
        Console.KeyState(key, false); Console.SetBinding(key, GamepadCommand(action));
    }
    private void ReleaseGamepadBindings()
    {
        if (developerConsole == null) return;
        foreach (string key in Console.Bindings.Keys.Where(IsGamepadKey).ToArray()) Console.KeyState(key, false);
    }
    internal Keys ReadConfiguredGamepad()
    {
        Keys defaults = JoystickInputMapper.Read(joystick, CurrentGamepadLayout,
            (_, index) => index >= 0 && Console.Bindings.ContainsKey(GamepadKey(index)) ? -2 : index, buttons =>
        {
            var current = buttons ?? [];
            for (int i = 0; i < current.Length; i++)
                if (current[i] && (i >= lastGamepadButtons.Length || !lastGamepadButtons[i])) TryCaptureSettingsGamepadButton(i);
            if (SettingsCaptureBlocksInput) ReleaseGamepadBindings();
            else
                foreach (string key in Console.Bindings.Keys.Where(IsGamepadKey).ToArray())
                {
                    int button = int.Parse(key.AsSpan(3), CultureInfo.InvariantCulture) - 1;
                    Console.KeyState(key, button < current.Length && current[button]);
                }
            lastGamepadButtons = (bool[])current.Clone();
        });
        Console.Flush();
        return defaults | ConsoleButtonState;
    }
}
