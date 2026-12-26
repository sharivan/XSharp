using System;
using System.Linq;
using XSharp.Engine.Content;
using XSharp.Engine.Entities.HUD;
using XSharp.Engine.Input;
using XSharp.Engine.Menus;
using XSharp.Engine.Stages;
using XSharp.Graphics;

namespace XSharp.Engine;

public abstract partial class BaseEngine
{
    private static readonly (string Command, string Label)[] KeyboardActions =
    [("attack", "Shoot"), ("jump", "Jump"), ("dash", "Dash"), ("prevweapon", "Previous weapon"),
     ("nextweapon", "Next weapon"), ("start", "Pause"), ("left", "Left"), ("right", "Right"), ("up", "Up"), ("down", "Down")];
    private static readonly Key[] SettingsKeyboardKeys = Enum.GetValues<Key>().Distinct().Where(k => k != Key.Unknown).ToArray();
    private readonly System.Collections.Generic.HashSet<Key> previousSettingsKeys = [];
    private bool settingsSuppressUntilRelease;
    private bool SettingsCaptureBlocksInput => settingsSuppressUntilRelease || SettingsHUD is { Open: true, CaptureAction: >= 0 };
    private sealed class BlockedSettingsKeyboard : IKeyboardState { public bool IsPressed(Key key) => false; }
    private PauseSettingsHUD SettingsHUD => liveStage?.Layouts.OfType<MenuLayout>().FirstOrDefault(l => l.Name == "pause.settings")?
        .Elements.OfType<PauseSettingsHUD>().FirstOrDefault();
    public bool PauseSettingsOpen => SettingsHUD is { Open: true };
    public bool PauseSettingsTransitioning => SettingsHUD is { } hud && hud.Slide != (hud.Open ? 115 : 0);
    private void ResetPauseSettings()
    {
        if (SettingsHUD is not { } hud) return;
        hud.Open = false; hud.Slide = 0; hud.Section = hud.Selection = 0;
        hud.CaptureAction = -1; hud.CaptureDelay = 0; hud.Notice = "";
    }
    private void PrecachePauseSettings()
    {
        if (PauseMenu?.SettingsEnabled != true) return;
        PrecacheNativeSoundContext(PauseSettingsSoundGame);
        PrecacheNativeSettingsPresentation();
        var layout = Stage.GetMenuLayout("pause.settings");
        layout.Order = 100;
        layout.Active = false;
        if (layout.Elements.Count != 0) return;
        layout.Add<PauseSettingsHUD>(new { TargetName = "settings_controller", Order = -1 });
        layout.Add<ProfileSettingsPanelHUD>(new { TargetName = "settings_panel", Order = 0 });
        layout.Add<ProfileSettingsPanelHUD>(new { TargetName = "settings_selection", Selection = true, Order = 1 });
        for (int i = 0; i < 16; i++) layout.Add<ProfileSettingsTextHUD>(new { TargetName = "settings_text_" + i, Order = i + 2 });
    }
    private bool UpdatePauseSettings(Keys pressed)
    {
        var hud = SettingsHUD;
        if (hud == null) return false;
        if (!hud.Open && hud.Slide == 0)
        {
            if ((pressed & Keys.RWS) == 0 || PauseMenu.ExtensionPages.Length > 0 || pauseMenuPages?.CurrentPageId is not (null or "equipment")) return false;
            hud.Open = true; hud.Selection = hud.Section = 0;
        }
        int target = hud.Open ? 115 : 0;
        if (hud.Slide != target)
        {
            hud.Slide += System.Math.Clamp(target - hud.Slide, -3, 3);
            return true;
        }
        if (hud.CaptureAction >= 0)
        {
            if ((pressed & Keys.SELECT) != 0) { hud.CaptureAction = -1; hud.Notice = "Binding cancelled."; }
            return true;
        }
        if ((pressed & Keys.START) != 0)
        {
            hud.Open = false; hud.Slide = 0; return false;
        }
        if ((pressed & (Keys.LWS | Keys.SELECT)) != 0)
        {
            if (hud.Section == 0) hud.Open = false;
            else
            {
                int previous = hud.Section;
                hud.Section = previous is 6 or 7 ? 2 : 0;
                hud.Selection = previous == 8 ? 3 : previous == 7 ? 3 : previous == 6 ? 4 : 0;
            }
            return true;
        }
        var rows = SettingsRows(hud);
        int move = (pressed & Keys.UP) != 0 ? -1 : (pressed & Keys.DOWN) != 0 ? 1 : 0;
        int previousSelection = hud.Selection;
        hud.Selection = (hud.Selection + move + rows.Length) % rows.Length;
        if (hud.Selection != previousSelection) PlayPauseSettingsSound(false);
        bool accept = (pressed & (Keys.SHOT | Keys.JUMP)) != 0;
        int change = (pressed & Keys.LEFT) != 0 ? -1 : (pressed & Keys.RIGHT) != 0 || accept ? 1 : 0;
        if (change == 0) return true;
        if (accept) PlayPauseSettingsSound(true);
        int selection = hud.Selection;
        switch (hud.Section)
        {
            case 0:
                if (!accept) break;
                if (selection == rows.Length - 1) hud.Open = false;
                else if (selection == 3)
                {
                    hud.Section = 8;
                    hud.Notice = "";
                    hud.Selection = Array.FindIndex(SettingsWeapons(), w => w.Id == SelectedSpecialWeapon?.Id) + 1;
                }
                else { hud.Section = selection + 1; hud.Selection = 0; }
                return true;
            case 8:
                if (!accept) return true;
                if (selection == rows.Length - 1)
                {
                    hud.Section = 0;
                    hud.Selection = 3;
                    return true;
                }
                string weaponId = selection == 0 ? null : SettingsWeapons()[selection - 1].Id;
                if (weaponId != null && GameManager?.Context?.WeaponEnergy.ContainsKey(weaponId) != true)
                {
                    if (!Console.Cheats || !TryUnlockWeapon(weaponId)) return true;
                }
                if (TrySelectWeapon(weaponId))
                {
                    ResetPauseSettings();
                    ContinueGame();
                }
                return true;
            case 1:
                if (accept) { hud.Section = selection == 0 ? 4 : selection == 1 ? 5 : 0; hud.Selection = 0; }
                break;
            case 2:
                if (selection == 0) ToggleSettingsVariable("r_filter_linear");
                else if (selection == 1) ToggleSettingsVariable("r_pause_original");
                else if (selection == 2) ToggleSettingsVariable("r_vsync");
                else if (selection == 3 && accept) { hud.Section = 7; hud.Selection = 0; }
                else if (selection == 4 && accept) { hud.Section = 6; hud.Selection = 0; }
                else if (accept) { hud.Section = 0; hud.Selection = 0; }
                break;
            case 3:
                if (selection == 0) Console.Variables["volume"].Set((System.Math.Clamp(Console.Variables["volume"].Float + change * .05, 0, 1)).ToString(System.Globalization.CultureInfo.InvariantCulture));
                else if (selection == 1) ToggleSettingsVariable("snd_mute");
                else if (selection == 2) AdjustSoundSetting("snd_buster_charge_volume", change * .05, 1);
                else if (selection == 3)
                    Console.Variables["snd_buster_charge_full_mode"].Set(((Console.Variables["snd_buster_charge_full_mode"].Int + change + 3) % 3).ToString(System.Globalization.CultureInfo.InvariantCulture));
                else if (selection == 4) AdjustSoundSetting("snd_buster_charge_full_volume", change * .05, 1);
                else if (selection == 5) AdjustSoundSetting("snd_buster_charge_fade_time", change * .1, 10);
                else if (accept) { hud.Section = 0; hud.Selection = 0; }
                break;
            case 4: // Keyboard
                if (selection < KeyboardActions.Length && accept) BeginSettingsCapture(hud, selection, false);
                else if (selection == KeyboardActions.Length && accept) { hud.Section = 1; hud.Selection = 0; }
                break;
            case 5: // Controller
                if (selection < GamepadActions.Length && accept) BeginSettingsCapture(hud, selection, true);
                else if (selection == GamepadActions.Length)
                    ToggleSettingsVariable("joy_autoconfig");
                else if (selection == GamepadActions.Length + 1)
                {
                    string[] modes = ["auto", "xbox", "playstation", "ds3", "legacy14"];
                    int at = Array.IndexOf(modes, RequestedGamepadLayout);
                    Console.Variables["joy_layout"].Set(modes[(at + change + modes.Length) % modes.Length]);
                }
                else if (selection == GamepadActions.Length + 2 && accept)
                {
                    ReleaseGamepadBindings();
                    foreach (string key in Console.Bindings.Keys.Where(IsGamepadKey).ToArray()) Console.RemoveBinding(key);
                    Console.Variables["joy_autoconfig"].Set("0");
                    Console.Variables["joy_layout"].Set("auto"); SaveConsolePreferences();
                }
                else if (accept) { hud.Section = 1; hud.Selection = 0; }
                break;
            case 7: // Choose from the complete driver list before confirmation.
                if (accept)
                {
                    var drivers = SettingsDriverChoices;
                    if (selection < drivers.Length)
                    {
                        try { Console.Variables["r_driver"].Set(drivers[selection]); }
                        catch (XSharp.CommandConsole.ConsoleCommandException error) { hud.Notice = error.Message; }
                    }
                    hud.Section = 2; hud.Selection = 3;
                }
                break;
            case 6: // Physical graphics device
                if (accept)
                {
                    var devices = GraphicsDevices.Where(d => d.Driver == GraphicsDriver).GroupBy(d => d.Id).Select(g => g.First()).ToArray();
                    if (selection <= devices.Length)
                    {
                        try { Console.Variables["r_device"].Set(selection == 0 ? "auto" : devices[selection - 1].Id); }
                        catch (XSharp.CommandConsole.ConsoleCommandException error) { hud.Notice = error.Message; }
                    }
                    hud.Section = 2; hud.Selection = 4;
                }
                break;
        }
        SaveConsolePreferences();
        return true;
    }
    private OriginalGame PauseSettingsSoundGame => PauseMenu?.SourceGame ?? CurrentGame;
    private void PlayPauseSettingsSound(bool selection)
    {
        var game = PauseSettingsSoundGame;
        // Same cursor cue as the equipment menu; confirmation is also the
        // reviewed capsule arm-raise cue. Paused gameplay has a stationary
        // FrameCounter, so independent menu presses must not be deduplicated.
        byte command = game == OriginalGame.X1
            ? (selection ? (byte)0x2D : (byte)0x2C)
            : (selection ? (byte)0x1D : (byte)0x1C);
        PlayNativeSound(game, command, selection ? "Pause settings selection" : "Pause settings cursor",
            nameof(PauseSettingsHUD), deduplicate: false);
    }
    private void ToggleSettingsVariable(string name) => Console.Variables[name].Set(Console.Variables[name].Bool ? "0" : "1");
    private void AdjustSoundSetting(string name, double change, double maximum)
        => Console.Variables[name].Set(System.Math.Clamp(Console.Variables[name].Float + change, 0, maximum)
            .ToString(System.Globalization.CultureInfo.InvariantCulture));
    private static void BeginSettingsCapture(PauseSettingsHUD hud, int action, bool gamepad)
    {
        hud.CaptureAction = action; hud.CaptureGamepad = gamepad;
        hud.CaptureDelay = 2; hud.Notice = "";
    }
    private bool CaptureSettingsKeyboard(IKeyboardState state)
    {
        var hud = SettingsHUD;
        bool capturing = Paused && hud is { Open: true, CaptureAction: >= 0 };
        foreach (var key in SettingsKeyboardKeys)
        {
            bool down = state.IsPressed(key);
            bool fresh = down && !previousSettingsKeys.Contains(key);
            if (down) previousSettingsKeys.Add(key); else previousSettingsKeys.Remove(key);
            if (!capturing || hud.CaptureDelay > 0 || !fresh) continue;
            if (key == Key.Escape) { hud.CaptureAction = -1; hud.Notice = "Binding cancelled."; break; }
            if (hud.CaptureGamepad || key == Key.Grave) continue;
            string command = "+" + KeyboardActions[hud.CaptureAction].Command;
            foreach (var bind in Console.Bindings.Where(b => !IsGamepadKey(b.Key) && b.Value == command).ToArray()) Console.SetBinding(bind.Key, "");
            Console.ReleaseKeys(); Console.SetBinding(key.ToString(), command);
            settingsSuppressUntilRelease = true;
            hud.CaptureAction = -1; hud.Notice = "Binding saved."; SaveConsolePreferences(); break;
        }
        bool blocked = capturing || settingsSuppressUntilRelease;
        if (!capturing && previousSettingsKeys.Count == 0 && !lastGamepadButtons.Any(b => b)) settingsSuppressUntilRelease = false;
        return blocked;
    }
    private void TryCaptureSettingsGamepadButton(int button)
    {
        var hud = SettingsHUD;
        if (!Paused || hud is not { Open: true, CaptureGamepad: true, CaptureAction: >= 0, CaptureDelay: 0 }) return;
        BindGamepadAction(GamepadActions[hud.CaptureAction].Action, button);
        settingsSuppressUntilRelease = true;
        hud.CaptureAction = -1; hud.Notice = "Binding saved."; SaveConsolePreferences();
    }
    private string[] SettingsDriverChoices => new[] { "auto" }.Concat(AvailableGraphicsDrivers).Distinct().ToArray();
    private static string SettingsDriverLabel(string driver) => driver switch
    {
        "auto" => "Auto (recommended)", "dx9" => "Direct3D 9 (dx9)",
        "dx11" => "Direct3D 11 (dx11)", "gl" => "OpenGL (gl)",
        "webgl" => "WebGL (webgl)", _ => driver
    };
    // Keep the original equipment slots intact. The side panel covers mixed
    // inventories, custom registrations and test grants across all packages.
    private Players.SpecialWeaponDefinition[] SettingsWeapons() =>
        OrderWeaponsForMenu(specialWeapons.Values.Select(w => w.Definition)
            .Where(w => w.ArmorAbility == null && Console.Cheats ||
                GameManager?.Context?.WeaponEnergy.ContainsKey(w.Id) == true && IsEquipmentActionAvailable(w))).ToArray();

    private string[] WeaponSettingsRows()
    {
        var selected = SelectedSpecialWeapon?.Id;
        return SettingsWeapons().Select(w =>
        {
            bool owned = GameManager.Context.WeaponEnergy.ContainsKey(w.Id);
            string prefix = !owned ? "+" : selected == w.Id ? "*" : " ";
            string game = w.SourceGame.HasValue ? w.SourceGame + " " : "";
            return prefix + game + w.Name + (owned ? " " + GetWeaponEnergy(w.Id) / w.EnergyUnitsPerPoint : "");
        }).Prepend(selected == null ? "*Buster" : " Buster").Append("Back").ToArray();
    }

    private string[] SettingsRows(PauseSettingsHUD hud) => hud.Section switch
    {
        0 => GameManager?.Context != null && SettingsWeapons().Length != 0
            ? ["Controls", "Graphics", "Sound", "Weapons", "Back to equipment"]
            : ["Controls", "Graphics", "Sound", "Back to equipment"],
        8 => WeaponSettingsRows(),
        1 => ["Keyboard", "Controller", "Back"],
        2 => [$"Filtering: {(Console.Variables["r_filter_linear"].Bool ? "Linear" : "Nearest")}",
            $"Pause layout: {(Console.Variables["r_pause_original"].Bool ? "Original" : "Responsive")}",
            $"VSync: {(Console.Variables["r_vsync"].Bool ? "On" : "Off")}",
            $"Driver: {SettingsDriverLabel(RequestedGraphicsDriver)}", "Graphics device...", "Back"],
        7 => SettingsDriverChoices.Select(d => (d == GraphicsDriver ? "* " : "") + SettingsDriverLabel(d)).Append("Back").ToArray(),
        6 => new[] { "Auto (recommended)" }.Concat(GraphicsDevices.Where(d => d.Driver == GraphicsDriver)
            .GroupBy(d => d.Id).Select(g => g.First()).Select(d => (d.Id == ActiveGraphicsDevice?.Id ? "* " : "") + d.Name)).Append("Back").ToArray(),
        3 => [$"Master volume: {Console.Variables["volume"].Float:P0}", $"Mute: {(Console.Variables["snd_mute"].Bool ? "On" : "Off")}",
            $"Charge volume: {Console.Variables["snd_buster_charge_volume"].Float:P0}",
            "Full charge: " + new[] { "Keep volume", "Fade quieter", "Fade silent" }[Console.Variables["snd_buster_charge_full_mode"].Int],
            $"Full charge gain: {Console.Variables["snd_buster_charge_full_volume"].Float:P0}",
            $"Charge fade: {Console.Variables["snd_buster_charge_fade_time"].Float:F2}s", "Back"],
        4 => KeyboardActions.Select(a => a.Label + ": " + (string.Join(",", Console.Bindings.Where(b => !IsGamepadKey(b.Key) && b.Value == "+" + a.Command).Select(b => b.Key)) is { Length: > 0 } text ? text : "Unbound")).Append("Back").ToArray(),
        5 => GamepadSettingsLabels(),
        _ => ["Back"]
    };
    private string[] GamepadSettingsLabels()
    {
        string mode = RequestedGamepadLayout;
        bool autoSetup = Console.Variables["joy_autoconfig"].Bool;
        var layout = ResolveGamepadLayout(mode, autoSetup);
        var labels = new string[GamepadActions.Length + 4];
        for (int i = 0; i < GamepadActions.Length; i++)
        {
            var action = GamepadActions[i];
            int button = GamepadButton(action.Action, layout.Button(action.Action));
            labels[i] = action.Label + ": " + layout.ButtonLabel(button);
        }
        labels[^4] = "Auto setup: " + (autoSetup ? "On" : "Off");
        labels[^3] = "Layout: " + (!autoSetup && mode == "auto" ? "Legacy" : mode);
        labels[^2] = "Restore defaults";
        labels[^1] = "Back";
        return labels;
    }
    private void RenderPauseSettings()
    {
        var hud = SettingsHUD;
        if (hud == null) return;
        var layout = Stage.GetMenuLayout("pause.settings");
        layout.Active = Paused && hud.Slide > 0 && (PauseMenu.SourceGame == null || NativePausePhase == NativePauseMenuPhase.Active);
        if (!layout.Active) return;
        float width = layout.Canvas.Width, height = layout.Canvas.Height;
        float x = width * (115 - hud.Slide) / 115;
        bool native = PauseMenu.SourceGame != null;
        var panel = layout.Elements.OfType<MenuPanelHUD>().First(e => e.TargetName == "settings_panel");
        panel.X = x + (native ? 8 : 0); panel.Y = native ? 8 : 0; panel.Width = width - (native ? 16 : 0); panel.Height = height - (native ? 16 : 0); panel.Color = new Color(19,26,38,255).ToAbgr();
        var rows = SettingsRows(hud);
        int visible = System.Math.Clamp((int)((height - 65) / 13), 1, 14);
        int first = System.Math.Clamp(hud.Selection - visible / 2, 0, System.Math.Max(0, rows.Length - visible));
        int cursor = hud.Selection - first;
        if (rows.Length > visible) rows = rows.Skip(first).Take(visible).ToArray();
        var selection = layout.Elements.OfType<MenuPanelHUD>().First(e => e.TargetName == "settings_selection");
        selection.X = x + (native ? 16 : 10); selection.Y = 38 + cursor * 13; selection.Width = width - (native ? 32 : 20); selection.Height = 13;
        selection.Color = new Color(49,78,111,255).ToAbgr();
        string heading = hud.Section switch { 1 => "Controls", 2 => "Graphics", 3 => "Sound", 4 => "Keyboard", 5 => "Controller", 6 => "Graphics device", 7 => "Graphics driver", 8 => "Weapons", _ => "Settings" };
        string footer = hud.CaptureAction >= 0 ? (hud.CaptureGamepad ? "Press button. Esc: cancel" : "Press key. Esc: cancel") :
            hud.Section == 8 && Console.Cheats ? "+ Grant   * Equipped" : hud.Notice.Length > 0 ? hud.Notice : native ? "Shot/Jump: OK   L: back" : "Up/Down: select   Shot/Jump: choose   L: back";
        var labels = layout.Elements.OfType<MenuTextHUD>().ToArray();
        for (int i = 0; i < labels.Length; i++)
        {
            labels[i].Visible = i <= rows.Length + 1;
            labels[i].X = x + (native ? 24 : 14); labels[i].Width = width - (native ? 48 : 28); labels[i].Height = 14;
            labels[i].Y = i == 0 ? (native ? 20 : 12) : i <= rows.Length ? 40 + (i - 1) * 13 : height - 23;
            labels[i].Text = i == 0 ? heading : i <= rows.Length ? rows[i - 1] : footer;
            bool recommended = i > 0 && i <= rows.Length && rows[i - 1].Contains("(recommended)", StringComparison.Ordinal);
            labels[i].Color = recommended ? new Color(255,224,96,255).ToAbgr() : Color.White.ToAbgr();
            if (labels[i] is ProfileSettingsTextHUD styled) styled.Selected = i == 0 || i == cursor + 1 || recommended;
        }
    }
    private float SettingsSlideFraction => SettingsHUD?.Slide / 115f ?? 0;
}
