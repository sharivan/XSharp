using System;
using XSharp.CommandConsole;
using static XSharp.Engine.Consts;

namespace XSharp.Engine;

public abstract partial class BaseEngine
{
    private void RegisterDebugBindings(DeveloperConsole console)
    {
        void Flag(string name, Func<bool> read, Action<bool> write) =>
            console.Register(new ConVar(name, read() ? "1" : "0", "Debug rendering switch.", ConVarType.Boolean)
            {
                Getter = () => read() ? "1" : "0", Setter = text => write(text == "1"),
                EnvironmentVariable = "XSHARP_CVAR_" + name.ToUpperInvariant(), AffectsSimulation = false
            });
        Flag("r_drawlevelbounds", () => drawLevelBounds, value => drawLevelBounds = value);
        Flag("r_drawtouchingmaps", () => drawTouchingMapBounds, value => drawTouchingMapBounds = value);
        Flag("r_highlighttiles", () => drawHighlightedPointingTiles, value => drawHighlightedPointingTiles = value);
        Flag("r_drawplayerorigin", () => drawPlayerOriginAxis, value => drawPlayerOriginAxis = value);
        Flag("r_showinfo", () => showInfoText, value => showInfoText = value);
        Flag("r_drawcheckpoints", () => showCheckpointBounds, value => showCheckpointBounds = value);
        Flag("r_drawtriggers", () => showTriggerBounds, value => showTriggerBounds = value);
        Flag("r_drawcameralocks", () => showTriggerCameraLockDirection, value => showTriggerCameraLockDirection = value);
        Flag("r_drawbackground", () => drawBackground, value => drawBackground = value);
        Flag("r_drawforeground_back", () => drawDownLayer, value => drawDownLayer = value);
        Flag("r_drawforeground_front", () => drawUpLayer, value => drawUpLayer = value);

        void Command(string name, Action execute) => console.Register(new ConCommand(name, name, args =>
        { args.Require(1, 1, name); execute(); }, MutatesWorld: false));
        void Slot(int delta)
        {
            CurrentSaveSlot = (CurrentSaveSlot + delta + SAVE_SLOT_COUNT) % SAVE_SLOT_COUNT;
            ShowInfoMessage($"Current save slot set to #{CurrentSaveSlot}.");
        }
        Command("save_slot_next", () => Slot(1));
        Command("save_slot_previous", () => Slot(-1));
        // Complete pulses retain the existing recording/playback error handling
        // and snapshot fields while bind itself owns physical key edges.
        Command("demo_record_toggle", () => { HandleDemoShortcuts(true, false); HandleDemoShortcuts(false, false); });
        Command("demo_play_toggle", () => { HandleDemoShortcuts(false, true); HandleDemoShortcuts(false, false); });

        foreach (var (key, command) in new[]
        {
            ("grave", "toggleconsole"),
            ("pause", "host_frameadvance"), ("backslash", "host_framestep"),
            ("f5", "save"), ("f7", "load"), ("f9", "demo_record_toggle"), ("f10", "demo_play_toggle"),
            ("equals", "save_slot_next"), ("minus", "save_slot_previous"),
            ("n", "noclip"), ("m", "toggle camera_unlocked"),
            ("d1", "toggle r_drawhitboxes"), ("d2", "toggle r_drawcolliders"),
            ("d3", "toggle r_drawlevelbounds"), ("d4", "toggle r_drawtouchingmaps"),
            ("d5", "toggle r_highlighttiles"), ("d6", "toggle r_drawplayerorigin"),
            ("d7", "toggle r_showinfo"), ("d8", "toggle r_drawcheckpoints"),
            ("d9", "toggle r_drawtriggers"), ("d0", "toggle r_drawcameralocks"),
            ("f1", "toggle r_drawbackground"), ("f2", "toggle r_drawforeground_back"),
            ("f3", "toggle r_drawforeground_front"), ("f4", "toggle r_drawsprites")
        }) console.SetBinding(key, command);
    }
}
