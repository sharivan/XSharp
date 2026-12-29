using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using XSharp.CommandConsole;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Logical;
using XSharp.Engine.Games;
using XSharp.Engine.Input;
using XSharp.Engine.IO;
using XSharp.Engine.Players;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine;

public abstract partial class BaseEngine
{
    private DeveloperConsole developerConsole;
    private readonly Dictionary<Keys, HashSet<string>> consoleButtons = new();
    private Keys consolePressedButtons;
    // Retained only to read delayed inputs from old console snapshots.
    private sealed record DelayedConsoleInput(long Frame, string Target, string Input, string Value);
    private sealed record ConsoleSnapshot(string Registry, DelayedConsoleInput[] DelayedInputs, ProfileSelection Profiles = null);
    private readonly List<DelayedConsoleInput> delayedConsoleInputs = new();
    public DeveloperConsole Console => developerConsole ??= CreateDeveloperConsole();
    public string ConsoleConfigDirectory { get; set; } = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "XSharp", "cfg");
    public bool ConsoleAutoConfig { get; set; } = true;
    /// <summary>Host default for sv_cheats. Set before the console is first accessed.</summary>
    public bool ConsoleCheatsByDefault { get; set; }
    private bool consoleInitialized;
    private bool consoleHistoryInitialized, consoleHistoryWarning, restoringConsolePreferences;

    private DeveloperConsole CreateDeveloperConsole()
    {
        var c = new DeveloperConsole(ConsoleCheatsByDefault, "XSHARP_CVAR_");
        void Var(string name, string initial, string help, ConVarType type = ConVarType.Boolean, ConFlags flags = ConFlags.None,
            Func<string> get = null, Action<string> set = null, double? min = null, double? max = null, string environment = null,
            Action<string> validate = null)
            => c.Register(new ConVar(name, initial, help, type, flags, min, max)
            {
                Getter = get,
                Setter = set,
                ValidateValue = validate,
                EnvironmentVariable = environment ?? (flags.HasFlag(ConFlags.ReadOnly) ? null : "XSHARP_CVAR_" + name.ToUpperInvariant()),
                FallbackEnvironmentVariable = environment == null ? null : "XSHARP_CVAR_" + name.ToUpperInvariant(),
                AffectsSimulation = !flags.HasFlag(ConFlags.Archive) && !flags.HasFlag(ConFlags.ReadOnly) && !name.StartsWith("r_", StringComparison.Ordinal)
            });
        void Cmd(string name, string help, Action<CommandArguments> action, bool cheat = false, bool mutation = true,
            Func<string, IEnumerable<string>> completion = null)
            => c.Register(new ConCommand(name, help, action, cheat ? ConFlags.Cheat : ConFlags.None, completion, mutation));
        string F(double n) => n.ToString("R", CultureInfo.InvariantCulture);
        bool B(string s) => s == "1";
        Var("con_enable", "1", "Enable the ` console hotkey.", flags: ConFlags.Archive);
        Var("con_docked", "1", "Keep the console inside the game window; 0 opens a separate popup.", flags: ConFlags.Archive);
        Var("con_pause", "0", "Pause simulation while the console captures input.", flags: ConFlags.Archive);
        Var("developer", "1", "Developer verbosity; 2 also logs successfully executed commands.", ConVarType.Integer, ConFlags.Archive, min: 0, max: 2);
        Var("cl_language", "en-US", "Dialogue language tag; missing translations fall back to en-US.", ConVarType.String,
            ConFlags.Archive, get: () => Language, set: s => Language = s);
        Var("host_timescale", "1", "Simulation rate multiplier; 0 freezes simulation but keeps the console responsive.", ConVarType.Float,
            ConFlags.Cheat, set: _ => consoleTimeAccumulator = 0, min: 0, max: 10);
        Var("sv_x1_transfer_timing", "0", "Simulate X1 Intro transfers and stage 08 object graphics timing under x1-strict physics.",
            get: () => UseX1TransferTiming ? "1" : "0", set: s => UseX1TransferTiming = B(s));
        Var("r_drawsprites", "1", "Draw sprites.", get: () => drawSprites ? "1" : "0", set: s => drawSprites = B(s));
        Var("r_vsync", "0", "Synchronize presentation with the display; 0 uses the engine frame clock.",
            flags: ConFlags.Archive, get: () => VerticalSync ? "1" : "0", set: s => VerticalSync = B(s));
        Var("r_driver", "auto", "Graphics driver or auto; changing it asks for restart confirmation.", ConVarType.String,
            ConFlags.Archive, get: () => RequestedGraphicsDriver, set: RequestGraphicsDriver);
        Var("r_driver_active", GraphicsDriver ?? "unknown", "Currently active graphics driver.", ConVarType.String,
            ConFlags.ReadOnly, get: () => GraphicsDriver ?? "unknown");
        Var("r_device", "auto", "Physical graphics device ID or auto. Changing it asks for restart confirmation.", ConVarType.String,
            ConFlags.Archive, get: () => RequestedGraphicsDevice, set: RequestGraphicsDevice);
        Var("r_device_active", "unknown", "Currently active graphics device.", ConVarType.String,
            ConFlags.ReadOnly, get: () => ActiveGraphicsDevice?.Name ?? "System default");
        Cmd("r_device_list", "List hardware routes and stable device IDs.", _ =>
        {
            foreach (var device in GraphicsDevices)
                c.Print($"{device.Driver}: {device.Id} — {device.Name}" + (device.Id == ActiveGraphicsDevice?.Id && device.Driver == GraphicsDriver ? " [active]" : ""));
        }, mutation: false);
        Var("r_drawplayer", "1", "Draw the player.", get: () => drawX ? "1" : "0", set: s => drawX = B(s));
        Var("r_drawhitboxes", "0", "Draw collision hitboxes.", get: () => drawHitbox ? "1" : "0", set: s => drawHitbox = B(s));
        Var("r_drawcolliders", "0", "Draw collision sensors.", get: () => showColliders ? "1" : "0", set: s => showColliders = B(s));
        Var("r_drawboxes", "0", "Draw sprite bounds.", get: () => showDrawBox ? "1" : "0", set: s => showDrawBox = B(s));
        Var("camera_unlocked", "0", "Ignore level camera constraints.", flags: ConFlags.Cheat,
            get: () => NoCameraConstraints ? "1" : "0", set: s => NoCameraConstraints = B(s));
        Var("sv_noclip", "0", "Move the player through world geometry.", flags: ConFlags.Cheat,
            get: () => Player?.NoClip == true ? "1" : "0", set: s => { Player?.NoClip = B(s); });
        Var("sv_god", "0", "Make the player invincible.", flags: ConFlags.Cheat,
            get: () => PlayerGodMode ? "1" : "0", set: s => PlayerGodMode = B(s));
        Var("sv_gravity", F((double) PlayerPhysics.Gravity), "Player gravity in pixels/frame squared.", ConVarType.Float, ConFlags.Cheat,
            get: () => F((double) PlayerPhysics.Gravity), set: s => { PlayerPhysics = PlayerPhysics with { Gravity = DeveloperConsole.Number(s) }; Player?.ApplyConsolePhysics(PlayerPhysics); }, min: 0, max: 16);
        Var("volume", "1", "Master sound gain, independent of channel volume.", ConVarType.Float, ConFlags.Archive, min: 0, max: 1);
        RegisterGamepadSettings(c);
        RegisterNeonJumpSettings(c);
        RegisterHeadGunnerSetting(c);
        Var("sv_weapon_multi", "0", "Allow shoulder switches and coexistence of different player weapon families.",
            get: () => AllowSimultaneousWeaponFamilies ? "1" : "0", set: s => AllowSimultaneousWeaponFamilies = B(s));
        c.Register(new ConVar("sv_weapon_preserve_charge", "1",
            "Preserve active charge when switching chargeable weapons; 0 cancels as in native X3.",
            ConVarType.Boolean, ConFlags.Archive)
        {
            Getter = () => PreserveChargeOnWeaponSwitch ? "1" : "0",
            Setter = s => PreserveChargeOnWeaponSwitch = B(s),
            EnvironmentVariable = "XSHARP_CVAR_SV_WEAPON_PRESERVE_CHARGE",
            AffectsSimulation = true
        });
        Var("sv_weapon_max_active_families", "2", "Maximum simultaneous shot families when sv_weapon_multi is enabled; buster counts as one.",
            ConVarType.Integer, get: () => MaximumActiveWeaponFamilies.ToString(CultureInfo.InvariantCulture),
            set: s => MaximumActiveWeaponFamilies = int.Parse(s, CultureInfo.InvariantCulture), min: 1, max: 32);
        Var("r_filter_linear", Consts.SAMPLER_STATE_LINEAR ? "1" : "0", "Use linear stage texture filtering instead of nearest pixels.", ConVarType.Boolean, ConFlags.Archive);
        Var("r_pause_original", PauseMenu?.NativeLayout == XSharp.Engine.Menus.NativePauseLayoutMode.Original ? "1" : "0",
            "Use the original pause panel composition instead of responsive reflow.", ConVarType.Boolean, ConFlags.Archive,
            set: text => pauseLayoutOverride = B(text) ? XSharp.Engine.Menus.NativePauseLayoutMode.Original : XSharp.Engine.Menus.NativePauseLayoutMode.Responsive);
        Var("snd_mute", "0", "Mute physical output without stopping playback.", ConVarType.Boolean, ConFlags.Archive);
        Var("snd_buster_charge_volume", "0.5", "Buster charging cue gain;1 restores its original mix level.", ConVarType.Float, ConFlags.Archive, min: 0, max: 1);
        Var("snd_buster_charge_full_mode", "1", "Maximum-charge audio:0 keep volume,1 fade quieter,2 fade silent.", ConVarType.Integer, ConFlags.Archive, min: 0, max: 2);
        Var("snd_buster_charge_full_volume", "0.25", "Remaining fraction of charge volume after the maximum-charge fade (mode1).", ConVarType.Float, ConFlags.Archive, min: 0, max: 1);
        Var("snd_buster_charge_fade_time", "1.75", "Maximum-charge fade duration in seconds (0..10);0 is immediate.", ConVarType.Float, ConFlags.Archive, min: 0, max: 10);
        Var("sv_original_object_slots", "0", "Original object capacity and slot reuse. Start LevelSandbox with --original-object-slots to enable.",
            flags: ConFlags.ReadOnly, get: () => UseOriginalObjectSlots ? "1" : "0");
        Var("host_frame", "0", "Current simulation frame.", ConVarType.Integer, ConFlags.ReadOnly, () => FrameCounter.ToString(CultureInfo.InvariantCulture));
        Var("mapname", "", "Current level asset ID.", ConVarType.String, ConFlags.ReadOnly, () => CurrentLevelDefinition?.Id ?? "");
        foreach (var profile in ProfileVariables)
            c.Register(profile);
        Var("player_max_health", "0", "Maximum HP override (1..255); 0 restores heart-tank progression. Raising a full player's capacity also fills HP.",
            ConVarType.Integer, ConFlags.Cheat, get: () => PlayerMaxHealthOverride.ToString(CultureInfo.InvariantCulture),
            set: text => PlayerMaxHealthOverride = int.Parse(text, CultureInfo.InvariantCulture), min: 0, max: 255,
            environment: "XSHARP_PLAYER_MAX_HEALTH");
        foreach (var slot in new[] { ArmorParts.Helmet, ArmorParts.Body, ArmorParts.Arms, ArmorParts.Legs })
        {
            string name = slot.ToString().ToLowerInvariant();
            Var("player_armor_" + name, "none", "Equipped " + name + ": none, x1, x2, x3 or x3:enhanced.",
                ConVarType.String, ConFlags.Cheat, get: () => PlayerArmorEquipment.Get(slot)?.ToString() ?? "none",
                set: text =>
                {
                    // A full restore already loaded the exact pieces or legacy mask.
                    // Reapplying the display values can grant an unintended ability.
                    if (!restoringConsolePreferences)
                        EquipArmor(slot, ArmorPartEquipment.Parse(text));
                }, environment: "XSHARP_ARMOR_" + name.ToUpperInvariant(),
                validate: text => ArmorPartEquipment.Parse(text));
        }
        c.Register(new ConVar("player_weapons", "none", "Replace special weapons with none, all, x1, x2, x3 or a comma-separated list. Keeps existing ammo and armor abilities.",
            ConVarType.String, ConFlags.Cheat)
        {
            Getter = () => string.Join(",", OwnedWeaponIds().Order(StringComparer.Ordinal).DefaultIfEmpty("none")),
            // Full saves restore exact ownership and fractional ammo through GameManager.
            // Replaying the console grant would also require every optional module.
            Setter = text =>
            {
                if (!restoringConsolePreferences)
                    ReplaceWeaponInventory(ResolveWeaponInventory(text));
            },
            EnvironmentVariable = WeaponInventoryEnvironment,
            ResetOnCheatsDisabled = false
        });
        // Register after armor and inventory so console snapshots restore ownership first.
        Var("player_weapon", "buster", "Selected weapon ID or buster. Selection does not grant ownership.",
            ConVarType.String, get: () => SelectedSpecialWeapon?.Id ?? "buster", set: text =>
            {
                if (!restoringConsolePreferences)
                    SelectOwnedWeapon(text);
            });
        Var("player_hadouken", "0", "Own the X1 Hadouken command technique (requires 32 HP).", ConVarType.Boolean, ConFlags.Cheat,
            get: () => PlayerHasHadouken ? "1" : "0", set: text => PlayerHasHadouken = B(text), environment: "XSHARP_HADOUKEN");
        Var("player_shoryuken","0","Own the X2 Shoryuken command technique (requires 32 HP).",ConVarType.Boolean,ConFlags.Cheat,
            get:()=>PlayerHasShoryuken?"1":"0",set:text=>PlayerHasShoryuken=B(text),environment:"XSHARP_SHORYUKEN");
        Var("player_z_saber","0","Own the X3 Z-Saber; available through the X3 buster charge sequence.",ConVarType.Boolean,ConFlags.Cheat,
            get:()=>PlayerHasZSaber?"1":"0",set:text=>PlayerHasZSaber=B(text),environment:"XSHARP_Z_SABER");
        Cmd("version", "Print the engine build.", _ => c.Print("XSharp " + typeof(BaseEngine).Assembly.GetName().Version + " / " + typeof(BaseEngine).Module.ModuleVersionId), mutation: false);
        Cmd("status", "Print level, session, entities, checkpoint, player, camera and RNG.", _ =>
            c.Print($"map: {CurrentLevelDefinition?.Id ?? ROMPath}\nframe: {FrameCounter}  RNG: {RNG?.Value:X4}  entities: {Entities?.Count}\ncheckpoint: {CurrentCheckpoint?.Point}\nplayer: {Player?.Origin}  velocity: {Player?.Velocity}  HP: {Player?.Health}/{HealthCapacity}\ncamera: {Camera?.LeftTop}\npaused: {Paused}  demo: {Demo.Mode}"), mutation: false);
        Cmd("getpos", "Print the current player position/velocity.", _ => c.Print($"setpos {F((double) RequirePlayer().Origin.X)} {F((double) Player.Origin.Y)}\nvelocity: {Player.Velocity}"), mutation: false);
        Cmd("setpos", "setpos <x> <y>", a => { a.Require(3, 3, "setpos <x> <y>"); RequirePlayer().Origin = Position(a[1], a[2]); }, true);
        Cmd("setvel", "setvel <x> <y>", a => { a.Require(3, 3, "setvel <x> <y>"); RequirePlayer().Velocity = Position(a[1], a[2]); }, true);
        Cmd("noclip", "Toggle player noclip.", _ => c.Enqueue("toggle sv_noclip", true), true, mutation: false);
        Cmd("god", "Toggle player invulnerability.", _ =>
        {
            var god = c.Variables["sv_god"];
            god.Set(god.Bool ? "0" : "1", c.Cheats);
            c.Print(god.Bool ? "God mode enabled." : "God mode disabled.");
        }, true);
        Cmd("pause", "Toggle game pause.", _ => TogglePauseGame());
        Cmd("host_framestep", "Step once. Hold the bound key for half a second to run until release.", _ => { frameAdvance = true; consoleStep = true; }, mutation: false);
        Cmd("host_frameadvance", "Toggle frame advance mode.", _ => frameAdvance = !frameAdvance, mutation: false);
        Cmd("restart", "Reload the current level/checkpoint.", _ => LoadLevel());
        Cmd("weapon_list", "List registered weapons, ownership, selection and energy.", a =>
        {
            a.Require(1, 1, "weapon_list");
            c.Print("buster: " + (SelectedSpecialWeapon == null ? "selected" : "available"));
            foreach (var weapon in specialWeapons.Values.Where(w => w.Definition.ArmorAbility == null).OrderBy(w => w.Definition.Id, StringComparer.Ordinal))
            {
                var definition = weapon.Definition;
                bool owned = GameManager?.Context.WeaponEnergy.ContainsKey(definition.Id) == true;
                c.Print($"{definition.Id}: {definition.Name}; " + (!owned ? "unowned" :
                    $"{(SelectedSpecialWeapon?.Id == definition.Id ? "selected" : "owned")}; energy {F((double)GetWeaponEnergy(definition.Id)/definition.EnergyUnitsPerPoint)}/{F((double)definition.EnergyCapacity/definition.EnergyUnitsPerPoint)}"));
            }
        }, mutation: false);
        Cmd("weapon_give", "weapon_give <id|x1|x2|x3|all|list>: grant and refill registered weapons (does not select them).", a =>
        {
            a.Require(2, 2, "weapon_give <id|x1|x2|x3|all|list>");
            if (string.IsNullOrWhiteSpace(a[1]))
                throw new ConsoleCommandException("Expected a weapon id or all.");
            var ids = ResolveWeaponGrant(a[1]);
            GiveWeaponsForTesting(ids);
            c.Print(ids.Length == 0 ? "No special weapons are registered." : "Granted and refilled: " + string.Join(", ", ids));
        }, true);
        Cmd("weapon_select", "weapon_select <id|buster>: select an owned weapon.", a =>
        {
            a.Require(2, 2, "weapon_select <id|buster>");
            SelectOwnedWeapon(a[1]);
        });
        Cmd("armor_ability_list", "List armor-owned actions and their equipment requirements.", a =>
        {
            a.Require(1, 1, "armor_ability_list");
            foreach (var action in specialWeapons.Values.Where(w => w.Definition.ArmorAbility != null).OrderBy(w => w.Definition.Id, StringComparer.Ordinal))
            {
                var d = action.Definition; var requirement = d.ArmorAbility;
                c.Print($"{d.Id}: {d.Name}; requires {requirement.Game} {requirement.Slot}{(requirement.Enhanced ? " enhanced" : "")}; " +
                    (IsEquipmentActionAvailable(d) ? $"enabled; energy {F((double)GetWeaponEnergy(d.Id)/d.EnergyUnitsPerPoint)}/{F((double)d.EnergyCapacity/d.EnergyUnitsPerPoint)}" : "disabled"));
            }
        }, mutation: false);
        Cmd("armor_ability_select", "armor_ability_select <id>: select an action supplied by equipped armor.", a =>
        {
            a.Require(2, 2, "armor_ability_select <id>");
            if (!specialWeapons.TryGetValue(a[1], out var action) || action.Definition.ArmorAbility == null || !TrySelectWeapon(a[1]))
                throw new ConsoleCommandException("Unknown armor ability or its required part is not equipped.");
        });
        void EquipmentEnergy(CommandArguments a, string command, bool armorOnly)
        {
            a.Require(2, 3, command + " <id> [points]");
            if (!specialWeapons.TryGetValue(a[1], out var action) || GameManager?.Context.WeaponEnergy.ContainsKey(a[1]) != true ||
                !IsEquipmentActionAvailable(action.Definition) || armorOnly && action.Definition.ArmorAbility == null)
                throw new ConsoleCommandException("Unknown, unowned or unavailable equipment action.");
            var definition = action.Definition; int units = definition.EnergyUnitsPerPoint;
            if (a.Count == 3)
            {
                double raw = DeveloperConsole.Number(a[2]) * units;
                if (raw < 0 || raw > definition.EnergyCapacity)
                    throw new ConsoleCommandException("Equipment energy is outside its capacity.");
                TrySetWeaponEnergy(a[1], checked((int)System.Math.Round(raw)));
            }
            c.Print($"{a[1]}: {(double)GetWeaponEnergy(a[1])/units:0.##}/{(double)definition.EnergyCapacity/units:0.##}");
        }
        // Keep older selection/resource commands compatible with existing configs;
        // they cannot grant armor abilities or bypass an equipment requirement.
        Cmd("weapon_energy", "weapon_energy <id> [points]: query/set an owned resource.", a => EquipmentEnergy(a, "weapon_energy", false), true);
        Cmd("armor_ability_energy", "armor_ability_energy <id> [points]: query/set an equipped armor ability's resource.",
            a => EquipmentEnergy(a, "armor_ability_energy", true), true);
        Cmd("checkpoint", "checkpoint [id]: query or reload a checkpoint.", a =>
        {
            a.Require(1, 2, "checkpoint [id]");
            if (a.Count == 1)
            {
                c.Print($"checkpoint: {CurrentCheckpoint?.Point}; available: {checkpoints.Count}");
                return;
            }
            int index = checked((int) DeveloperConsole.Number(a[1]));
            if (index < 0 || index >= checkpoints.Count)
                throw new ConsoleCommandException("Unknown checkpoint.");
            LoadLevel(CurrentLevelDefinition, (ushort) index);
        });
        Cmd("map", "map <path.xlevel> [checkpoint]", a =>
        {
            a.Require(2, 3, "map <path.xlevel> [checkpoint]");
            LoadLevelPackage(a[1], a.Count == 3 ? checked((ushort) DeveloperConsole.Number(a[2])) : (ushort) 0);
        });
        Cmd("ent_list", "ent_list [name/class filter]", a =>
        {
            foreach (var e in Entities.Where(e => (e.TargetName + " " + e.GetType().Name).Contains(a.Rest(), StringComparison.OrdinalIgnoreCase)))
                c.Print($"{e.Index}: {e.GetType().Name} name={e.TargetName} pos={e.Origin} alive={e.Alive}");
        }, mutation: false);
        Cmd("ent_info", "ent_info <selector>", a =>
        {
            a.Require(2, 2, "ent_info <target>");
            foreach (var e in ConsoleTargets(a[1]))
                c.Print($"{e.Index}: {e.GetType().FullName}\nname={e.TargetName} pos={e.Origin} direction={e.Direction} alive={e.Alive}" + (e is Sprite s ? $"\nvisible={s.Visible} velocity={s.Velocity} health={s.Health}" : ""));
        }, mutation: false, completion: CompleteTarget);
        Cmd("ent_fire", "ent_fire <target> <input> [value] [delay in seconds]", a =>
        {
            a.Require(3, 5, "ent_fire <target> <input> [value] [delay]");
            if (a.Count == 5)
            {
                double delay = DeveloperConsole.Number(a[4]);
                if (!double.IsFinite(delay) || delay < 0 || delay > 86400)
                    throw new ConsoleCommandException("Invalid delayed entity input.");
                EntityOutputs.EnqueueInput(a[1], a[2], EntityIOValue.FromText(a[3]), delay, ConsoleIOContext());
            }
            else
                FireConsoleInput(a[1], a[2], a.Count == 4 ? a[3] : null);
        }, true, completion: CompleteTarget);
        Cmd("ent_remove", "ent_remove <selector>", a => { a.Require(2, 2, "ent_remove <target>"); foreach (var e in ConsoleTargets(a[1]).ToArray()) e.Kill(); }, true, completion: CompleteTarget);
        Cmd("script", "script <Lua code>: run in the selected LogicScript scope.", a =>
        {
            a.Require(2, 64, "script <code>");
            var scope = ConsoleScriptScope();
            scope.RunScriptCode(a.Count == 2 && a.ArgString.StartsWith('"') ? a[1] : a.ArgString);
            if (scope.LastError != null)
                throw new ConsoleCommandException(scope.LastError);
        }, true);
        Var("script_scope", "", "LogicScript target name used by script/script_execute/script_call.", ConVarType.String);
        Cmd("script_execute", "script_execute <precached script ID/path>", a => { a.Require(2, 2, "script_execute <id>"); var s = ConsoleScriptScope(); s.RunScriptFile(a[1]); if (s.LastError != null) throw new ConsoleCommandException(s.LastError); }, true);
        Cmd("script_call", "script_call <function>", a => { a.Require(2, 2, "script_call <function>"); var s = ConsoleScriptScope(); c.Print(s.CallFunction(a[1]).ToString()); if (s.LastError != null) throw new ConsoleCommandException(s.LastError); }, true);
        Cmd("record", "record [movie.bk2]", a => { a.Require(1, 2, "record [path]"); Demo.StartRecording(a.Count == 2 ? a[1] : DemoPath); }, mutation: false);
        Cmd("stop", "Stop recording or playing a demo.", _ => { if (Demo.Mode == Demos.DemoMode.Recording) Demo.StopRecording(); else Demo.StopPlayback(); }, mutation: false);
        Cmd("playdemo", "playdemo [movie.bk2] [partial [next.bk2 ... | --clock scene-memory.bin [--inputs count]]]", a =>
        {
            if (a.Count < 3)
                Demo.StartPlayback(a.Count == 2 ? a[1] : DemoPath);
            else
            {
                if (!a[2].Equals("partial", StringComparison.OrdinalIgnoreCase))
                    throw new ConsoleCommandException("Expected playdemo <path> partial [next.bk2 ...].");
                if (a.Count > 3 && a[3].Equals("--clock", StringComparison.OrdinalIgnoreCase))
                {
                    const string usage = "playdemo <movie.bk2> partial --clock <scene-memory.bin> [--inputs count]";
                    a.Require(5, 7, usage);
                    int? count = null;
                    if (a.Count != 5)
                    {
                        if (a.Count != 7 || !a[5].Equals("--inputs", StringComparison.OrdinalIgnoreCase) ||
                            !int.TryParse(a[6], NumberStyles.None, CultureInfo.InvariantCulture, out int limit) || limit <= 0)
                            throw new ConsoleCommandException(usage);
                        count = limit;
                    }
                    var recording = Demos.Bk2MovieFile.Read(a[1]);
                    using var capture = File.OpenRead(a[4]);
                    Demo.StartPartialPlayback(recording, capture, count);
                    c.Print($"Partial BizHawk {recording.BizHawk.Game} import. {count ?? recording.FrameCount} inputs, {Demo.CapturedHolds} captured task holds.");
                    if (Demo.CapturedScriptedInputs != 0)
                        c.Print($"{Demo.CapturedScriptedInputs} scripted samples have no physical pad readback.");
                    return;
                }
                var movie = a.Count == 3 ? Demos.Bk2MovieFile.Read(a[1]) :
                    Demos.DemoMovie.JoinBizHawkInputs(a.Values.Skip(3).Prepend(a[1]).Select(Demos.Bk2MovieFile.Read));
                Demo.StartPartialPlayback(movie);
                c.Print($"Partial BizHawk import. {a.Count - 2} recording(s), {movie.FrameCount} inputs. Only the first starting state was applied.");
                if (movie.BizHawk is { Game: XSharp.Engine.Content.OriginalGame.X1, Stage: 0 } &&
                    (!UseOriginalObjectSlots || !TimeX1Transfers))
                    c.Print("For X1 Intro timing, use x1-strict physics, --original-object-slots and sv_x1_transfer_timing 1 before playback.");
            }
        }, mutation: false);
        Cmd("demoinfo", "demoinfo <movie.bk2> shows recording source and initial state", a =>
        {
            a.Require(2, 2, "demoinfo <movie.bk2>");
            c.Print(Demos.Bk2MovieFile.Read(a[1]).Description);
        }, mutation: false);
        Cmd("playinputs", "playinputs <movie.bk2> [first input index, zero-based] from current state", a =>
        {
            a.Require(2, 3, "playinputs <movie.bk2> [startFrame]");
            int first = 0;
            if (a.Count == 3 && !int.TryParse(a[2], NumberStyles.None, CultureInfo.InvariantCulture, out first))
                throw new ConsoleCommandException("Expected a non-negative input index.");
            var movie = Demos.Bk2MovieFile.Read(a[1]);
            if (first >= movie.FrameCount)
                throw new ConsoleCommandException($"No input at index {first}. Movie length is {movie.FrameCount}.");
            Demo.StartInputPlayback(movie, first);
            c.Print($"{movie.Description}. Playing inputs {first}..{movie.FrameCount - 1} from current state. No snapshot restored. Use stop to resume live input.");
        }, mutation: false);
        Cmd("save", "save [slot]", a => { a.Require(1, 2, "save [slot]"); SaveState(a.Count == 2 ? checked((int) DeveloperConsole.Number(a[1])) : -1); }, mutation: false);
        Cmd("load", "load [slot] (requires sv_cheats 1)", a => { a.Require(1, 2, "load [slot]"); LoadState(a.Count == 2 ? checked((int) DeveloperConsole.Number(a[1])) : -1); }, true);
        foreach (var (name, button) in new[] { ("left", Keys.LEFT), ("right", Keys.RIGHT), ("up", Keys.UP), ("down", Keys.DOWN), ("moveleft", Keys.LEFT), ("moveright", Keys.RIGHT), ("forward", Keys.UP), ("back", Keys.DOWN), ("attack", Keys.SHOT), ("attack2", Keys.WEAPON), ("jump", Keys.JUMP), ("dash", Keys.DASH), ("weapon", Keys.WEAPON), ("prevweapon", Keys.LWS), ("nextweapon", Keys.RWS), ("start", Keys.START), ("select", Keys.SELECT) })
        {
            if (!consoleButtons.TryGetValue(button, out var held))
                consoleButtons[button] = held = new(StringComparer.OrdinalIgnoreCase);
            Cmd("+" + name, "Hold " + name + ".", a => { held.Add(a.Count > 1 ? a[1] : "manual"); consolePressedButtons |= button; }, mutation: false);
            Cmd("-" + name, "Release " + name + ".", a => held.Remove(a.Count > 1 ? a[1] : "manual"), mutation: false);
        }
        foreach (var (key, action) in new[] { ("left", "left"), ("right", "right"), ("up", "up"), ("down", "down"), ("v", "attack"), ("c", "jump"), ("x", "dash"), ("d", "weapon"), ("l", "prevweapon"), ("r", "nextweapon"), ("return", "start"), ("escape", "select") })
            c.SetBinding(key, "+" + action);
        RegisterDebugBindings(c);
        c.ReadConfig = file =>
        {
            string path = ConsoleConfigPath(file);
            if (new FileInfo(path).Length > 262144)
                throw new ConsoleCommandException("Configuration file is too large.");
            return File.ReadAllText(path);
        };
        c.WriteConfig = (file, text) =>
        {
            string path = ConsoleConfigPath(file);
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            string temporary = path + "." + Guid.NewGuid().ToString("N") + ".tmp";
            try
            {
                File.WriteAllText(temporary, text);
                File.Move(temporary, path, overwrite: true);
            }
            finally { if (File.Exists(temporary)) File.Delete(temporary); }
        };
        c.InputReset += ResetConsoleInput;
        c.Authorize = (_, mutation) => mutation && Demo.Mode is Demos.DemoMode.Playback or Demos.DemoMode.Completed && !replayingConsole
            ? "Stop demo playback before changing the simulation." : null;
        c.CommandExecuted += (command, mutation) =>
        {
            if (mutation) ApplyConsoleArmorRemoval(command);
            if (mutation && Demo.Mode == Demos.DemoMode.Recording)
                Demo.RecordConsoleCommand(command);
            if (c.Variables["developer"].Int >= 2)
                c.Print("Executed: " + command);
        };
        c.HistoryChanged += SaveConsoleHistory;
        foreach (string preference in new[] { "con_docked", "con_history_persist", "con_history_size" })
            c.Variables[preference].Changed += (_, _) =>
            {
                if (!consoleHistoryInitialized || restoringConsolePreferences) return;
                SaveConsolePreferences(); SaveConsoleHistory();
            };
        c.Print("XSharp developer console. Type help <name>, find <text>, or cmdlist.");
        return c;

        IEnumerable<string> CompleteTarget(string prefix) => (Entities?.Where(e => !string.IsNullOrEmpty(e.TargetName)).Select(e => e.TargetName) ?? Enumerable.Empty<string>())
            .Concat(EntitySelector.ProceduralNames).Concat(Entities?.Select(e => EntitySelector.ClassName(e.GetType())) ?? Enumerable.Empty<string>())
            .Distinct(StringComparer.OrdinalIgnoreCase).Where(n => n.StartsWith(prefix, StringComparison.OrdinalIgnoreCase)).Order();
    }

    private string ConsoleConfigPath(string file)
    {
        if (Path.IsPathRooted(file) || file.Split(['/', '\\']).Any(p => p.EndsWith(' ') || p.EndsWith('.') || p.Contains(':')))
            throw new ConsoleCommandException("Invalid configuration file name.");
        if (Path.GetExtension(file).Length == 0)
            file += ".cfg";
        string root = Path.GetFullPath(ConsoleConfigDirectory), path = Path.GetFullPath(Path.Combine(root, file));
        if (!path.StartsWith(root.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar) + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase)
            || !Path.GetExtension(path).Equals(".cfg", StringComparison.OrdinalIgnoreCase))
            throw new ConsoleCommandException("Configuration files must remain inside the cfg directory.");
        return path;
    }
    private void InitializeDeveloperConsole()
    {
        if (consoleInitialized)
            return;
        consoleInitialized = true;
        if (ConsoleAutoConfig)
            foreach (string file in new[] { "config.cfg", "autoexec.cfg" })
                try
                {
                    if (!File.Exists(ConsoleConfigPath(file))) continue;
                    string text = Console.ReadConfig(file);
                    if (file == "config.cfg") Console.EnqueueStartupConfig(text);
                    else Console.Enqueue(text);
                }
                catch (Exception e) { Console.Print(e.Message, ConsoleLineKind.Error); }
    }
    private void ShutdownDeveloperConsole()
    {
        DrainEngineLogs();
        SaveConsoleHistory();
        SaveConsolePreferences();
    }
    private void SaveConsolePreferences()
    {
        // Failed initialization must not overwrite preferences before they were
        // read. Save-state playback also must not archive historical UI values.
        if (!consoleInitialized || !consoleHistoryInitialized || restoringConsolePreferences) return;
        if (developerConsole != null && ConsoleAutoConfig)
            try
            {
                Console.WriteConfig("config.cfg", Console.ExportConfig());
            }
            catch (Exception e) { Console.Print(e.Message, ConsoleLineKind.Error); }
    }
    private void InitializeConsoleHistory()
    {
        // Respect archived/autoexec preferences, including a startup wait.
        if (consoleHistoryInitialized || Console.HasPendingCommands) return;
        try
        {
            string path = Path.Combine(ConsoleConfigDirectory, "history.json");
            if (ConsoleAutoConfig && Console.Variables["con_history_persist"].Bool && File.Exists(path))
            {
                if (new FileInfo(path).Length > 2 * 1024 * 1024) throw new InvalidDataException("Console history is too large.");
                Console.RestoreHistory(File.ReadAllText(path));
            }
        }
        catch (Exception e) { Console.Print("Console history: " + e.Message, ConsoleLineKind.Warning); }
        finally { consoleHistoryInitialized = true; }
    }
    private void SaveConsoleHistory()
    {
        if (!ConsoleAutoConfig || !consoleHistoryInitialized || developerConsole == null || restoringConsolePreferences ||
            !Console.Variables["con_history_persist"].Bool) return;
        string temporary = null;
        try
        {
            string path = Path.Combine(ConsoleConfigDirectory, "history.json");
            temporary = path + "." + Guid.NewGuid().ToString("N") + ".tmp";
            Directory.CreateDirectory(ConsoleConfigDirectory);
            File.WriteAllText(temporary, Console.ExportHistory());
            File.Move(temporary, path, overwrite: true);
        }
        catch (Exception e)
        {
            if (!consoleHistoryWarning) Console.Print("Cannot save console history: " + e.Message, ConsoleLineKind.Warning);
            consoleHistoryWarning = true;
        }
        finally
        {
            try { if (File.Exists(temporary)) File.Delete(temporary); }
            catch (IOException) { } catch (UnauthorizedAccessException) { }
        }
    }

    private void ApplyConsoleArmorRemoval(string command)
    {
        var args = CommandParser.Parse(command).Single();
        string name = args[0].Equals("set", StringComparison.OrdinalIgnoreCase) && args.Count >= 3 ||
            args[0].Equals("toggle", StringComparison.OrdinalIgnoreCase) && args.Count >= 2 ||
            args[0].Equals("cvar_reset", StringComparison.OrdinalIgnoreCase) && args.Count == 2 ? args[1] :
            args.Count >= 2 ? args[0] : "";
        const string prefix = "player_armor_";
        if (!name.StartsWith(prefix, StringComparison.OrdinalIgnoreCase) ||
            !Enum.TryParse<ArmorParts>(name[prefix.Length..], true, out var slot) ||
            slot is not (ArmorParts.Helmet or ArmorParts.Arms or ArmorParts.Body or ArmorParts.Legs) ||
            PlayerArmorEquipment.Get(slot) != null) return;
        // Explicit console removal is a test/progression edit. Ordinary C#
        // equipment changes and snapshot restoration keep acquired ownership.
        foreach (var game in Enum.GetValues<Content.OriginalGame>()) GameManager?.ForgetArmorUpgrade(game, slot);
    }
    private Player RequirePlayer()
    {
        return Player ?? throw new ConsoleCommandException("No player is loaded.");
    }

    private static Vector Position(string x, string y)
    {
        double px = DeveloperConsole.Number(x), py = DeveloperConsole.Number(y);
        if (System.Math.Abs(px) > 1000000 || System.Math.Abs(py) > 1000000)
            throw new ConsoleCommandException("Coordinate out of range.");
        return new(px, py);
    }
    // Like a local player's ent_fire, console commands use the local player as their origin.
    // Without a local player, procedural event references have no entity context.
    private EntityIOContext ConsoleIOContext()
    {
        return new(Player, Player, Player);
    }

    private IEnumerable<Entity> ConsoleTargets(string target)
    {
        return EntityOutputs.Selector.FindAll(target, ConsoleIOContext(), classFallback: true);
    }

    private LogicScript ConsoleScriptScope()
    {
        string name = Console.Variables["script_scope"].String;
        var scopes = Entities.OfType<LogicScript>().Where(s => name.Length == 0 || s.TargetName == name).ToArray();
        if (scopes.Length != 1)
            throw new ConsoleCommandException("Set script_scope to exactly one LogicScript target name.");
        return scopes[0];
    }
    private void FireConsoleInput(string target, string input, string value)
    {
        EntityOutputs.FireTextInput(ConsoleIOContext(), target, input, value);
    }
    private void AdvanceConsole()
    {
        InitializeDeveloperConsole();
        Console.AdvanceFrame();
        InitializeConsoleHistory();
        PreserveStartupGraphicsPreferences();
        DrainEngineLogs();
        if (soundChannels != null)
            foreach (var channel in soundChannels)
            {
                channel.MasterVolume = (float) Console.Variables["volume"].Float;
                channel.ConsoleMuted = Console.Variables["snd_mute"].Bool;
            }
        RefreshBusterChargeSoundGain();
        // Deliver old-format delayed console events loaded from a previous snapshot.
        foreach (var call in delayedConsoleInputs.Where(c => c.Frame <= FrameCounter).ToArray())
        {
            delayedConsoleInputs.Remove(call);
            try
            {
                FireConsoleInput(call.Target, call.Input, call.Value);
            }
            catch (Exception e) { Console.Print(e.Message, ConsoleLineKind.Error); }
        }
    }
    private bool consoleStep;
    private double consoleTimeAccumulator;
    private bool consoleSkipSimulation;
    private double EffectiveConsoleTimeScale
    {
        get
        {
            double scale = developerConsole?.Variables["host_timescale"].Float ?? 1;
            // At zero scale a recorded row represents an accepted manual step
            // or carries the command that resumes the clock. Keep the saved
            // variable intact and let live pause controls gate the row.
            return scale == 0 && Demo.PlayingSnapshot ? 1 : scale;
        }
    }
    private void RenderConsoleTimedFrame()
    {
        consoleTimeAccumulator += EffectiveConsoleTimeScale;
        int ticks = (int) consoleTimeAccumulator;
        consoleTimeAccumulator -= ticks;
        consoleSkipSimulation = ticks == 0;
        try
        {
            for (int i = 0; i < System.Math.Max(1, ticks); i++)
            {
                RenderSingleFrame();
            }
        }
        finally { consoleSkipSimulation = false; }
    }
    private bool replayingConsole;
    private string CaptureConsoleSnapshot()
    {
        return System.Text.Json.JsonSerializer.Serialize(new ConsoleSnapshot(Console.CaptureState(),
            delayedConsoleInputs.ToArray(), ProfileSelection.Capture(pendingProfiles)));
    }

    private void RestoreConsoleSnapshot(string json)
    {
        var state = System.Text.Json.JsonSerializer.Deserialize<ConsoleSnapshot>(json) ?? throw new InvalidDataException("Invalid console snapshot.");
        restoringConsolePreferences = true;
        try
        {
            Console.RestoreState(state.Registry);
            pendingProfiles = AllowPlayerProfileSwitching ? state.Profiles?.Resolve() : null;
            ClearUnavailableSavedWeapon();
        }
        finally { restoringConsolePreferences = false; }
        if (!string.IsNullOrEmpty(GraphicsDriver) && GraphicsDriver != "unknown") SynchronizeGraphicsPreferenceVariables();
        delayedConsoleInputs.Clear();
        delayedConsoleInputs.AddRange(state.DelayedInputs ?? []);
    }
    internal void ClearPendingDemoCommands() => developerConsole?.ClearCommandBuffer();

    private void ReplayConsoleCommands()
    {
        replayingConsole = true;
        try
        {
            foreach (string command in Demo.TakeConsoleCommands())
                Console.ExecuteRecorded(command);
        }
        finally { replayingConsole = false; }
    }
    private Keys ConsoleButtonState => consoleButtons.Where(p => p.Value.Count != 0).Aggregate(consolePressedButtons, (result, p) => result | p.Key);
    private void ResetConsoleInput()
    {
        foreach (var held in consoleButtons.Values)
            held.Clear();
        consolePressedButtons = Keys.NONE;
    }
    private void ApplyPlayerConsoleSettings()
    {
        if (developerConsole == null || !Console.Cheats || Player == null)
            return;
        // God mode belongs to the session; do not overwrite the new player's
        // independent spawn/hurt invincibility timer when applying settings.
        if (Console.Variables["sv_noclip"].StoredValue == "1")
            Player.NoClip = true;
        var gravity = Console.Variables["sv_gravity"];
        if (gravity.StoredValue != gravity.DefaultValue)
        {
            PlayerPhysics = PlayerPhysics with
            {
                Gravity = DeveloperConsole.Number(gravity.StoredValue)
            };
            Player.ApplyConsolePhysics(PlayerPhysics);
        }
    }
    /// <summary>The desktop message host supplies Pause as press events because
    /// Windows keyboards need not send its release. DirectInput can retain it.</summary>
    public bool UsesWindowPauseKeyEvents {get;set;}
    public void NotifyWindowPauseKeyPress(bool repeated=false)
    {
        if(repeated)return;
        Console.KeyState("pause",false);
        Console.KeyState("pause",true);
        Console.KeyState("pause",false);
    }
    private Key? heldStepBinding;

    private Keys PollConsoleBindings(IKeyboardState state)
    {
        heldStepBinding = null;
        foreach (string name in Console.Bindings.Keys.ToArray())
            // The desktop filter owns console toggle keys, including while the
            // console captures input. Do not toggle twice on its closing key.
            if (!Console.Bindings[name].Equals("toggleconsole", StringComparison.OrdinalIgnoreCase) &&
                Enum.TryParse<Key>(name, true, out var key)&&!(UsesWindowPauseKeyEvents&&key==Key.Pause))
            {
                bool pressed = state.IsPressed(key);
                // KeyState queues commands only on edges. A continuous step is a
                // simulation gate, not repeated execution of the binding.
                if (pressed && Console.Bindings[name].Trim().Equals("host_framestep", StringComparison.OrdinalIgnoreCase))
                    heldStepBinding = key;
                Console.KeyState(name, pressed);
            }
        Console.Flush();
        return ConsoleButtonState;
    }
    private sealed class ConsoleShortcutState(IKeyboardState physical, IReadOnlyDictionary<string, string> bindings) : IKeyboardState
    {
        // An explicit bind/unbind overrides that key's legacy debug shortcut as well.
        public bool IsPressed(Key key)
        {
            return !bindings.ContainsKey(DeveloperConsole.NormalizeKey(key.ToString())) && physical.IsPressed(key);
        }
    }
}
