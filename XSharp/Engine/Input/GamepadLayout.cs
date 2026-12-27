using System;

namespace XSharp.Engine.Input;

/// <summary>Physical DirectInput indices, independent of gameplay and user bindings.
/// DS3 drivers may expose either the native SIXAXIS report or a standard gamepad.</summary>
public sealed record GamepadLayout(string Name, int Shot, int Jump, int Dash, int PreviousWeapon,
    int NextWeapon, int Pause, int Up = -1, int Right = -1, int Down = -1, int Left = -1)
{
    public static GamepadLayout Xbox { get; } = new("xbox", 2, 0, 1, 4, 5, 7);
    public static GamepadLayout PlayStation { get; } = new("playstation", 0, 1, 2, 4, 5, 9);
    public static GamepadLayout DualShock3 { get; } = new("ds3", 15, 14, 13, 10, 11, 3, 4, 5, 6, 7);
    public static GamepadLayout Legacy14 { get; } = new("legacy14", 0, 1, 2, 4, 5, 7);
    public static GamepadLayout Legacy { get; } = new("legacy", 2, 0, 1, 4, 5, 7);

    internal static string NormalizeMode(string requested) =>
        string.IsNullOrWhiteSpace(requested) ? "auto" : requested.Trim().ToLowerInvariant();

    public static GamepadLayout Resolve(string requested, JoystickDevice device, int buttons, bool hasPov = false) =>
        ResolveMode(NormalizeMode(requested), device, buttons, hasPov);

    internal static GamepadLayout ResolveMode(string mode, JoystickDevice device, int buttons, bool hasPov)
    {
        switch (mode)
        {
            case "xbox": return Xbox;
            case "playstation": return PlayStation;
            case "ds3": return DualShock3;
            case "legacy14": return Legacy14;
            case "auto": break;
            default: throw new ArgumentException("Layout must be auto, xbox, playstation, ds3 or legacy14.");
        }
        string name = device?.Name ?? "";
        if (name.Contains("xbox", StringComparison.OrdinalIgnoreCase) || device?.VendorId == 0x045E)
            return Xbox;
        bool sony = device?.VendorId == 0x054C;
        if (sony && device.ProductId == 0x0268 || name.Contains("PLAYSTATION(R)3", StringComparison.OrdinalIgnoreCase) ||
            name.Contains("DualShock 3", StringComparison.OrdinalIgnoreCase) || name.Contains("SIXAXIS", StringComparison.OrdinalIgnoreCase))
            return buttons >= 17 && !hasPov ? DualShock3 : PlayStation;
        if (sony || name.Contains("DualSense", StringComparison.OrdinalIgnoreCase) ||
            name.Contains("DualShock", StringComparison.OrdinalIgnoreCase) || name.Contains("Wireless Controller", StringComparison.OrdinalIgnoreCase))
            return PlayStation;
        return buttons == 14 ? Legacy14 : Legacy;
    }

    public int Button(Keys action) => action switch
    {
        Keys.SHOT => Shot, Keys.JUMP => Jump, Keys.DASH => Dash,
        Keys.LWS => PreviousWeapon, Keys.RWS => NextWeapon, Keys.START => Pause,
        _ => throw new ArgumentException("Not a configurable gamepad action.", nameof(action))
    };
    public string ButtonLabel(int button)
    {
        if (button < 0) return "Unbound";
        if (Name is "legacy" or "legacy14") return "Button " + (button + 1);
        if (button == Shot) return Name == "xbox" ? "X" : "Square";
        if (button == Jump) return Name == "xbox" ? "A" : "Cross";
        if (button == Dash) return Name == "xbox" ? "B" : "Circle";
        if (button == PreviousWeapon) return Name == "xbox" ? "LB" : "L1";
        if (button == NextWeapon) return Name == "xbox" ? "RB" : "R1";
        if (button == Pause) return Name == "xbox" ? "Menu / Start" : Name == "ds3" ? "Start" : "Options / Start";
        return "Button " + (button + 1);
    }
}
