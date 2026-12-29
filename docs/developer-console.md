# Developer console

Press **`** (grave/backtick) to toggle the console and **Escape** to close it.
**Enter** or **Submit** executes a command. **Up/Down** recall history while
retaining an unfinished draft; **Tab/Shift+Tab** cycle completions. Output can be
selected/copied and scrolled; double-click a suggestion to insert it.

Click **Undock** for a separate movable/resizable popup, or **Dock** to return
inside the game. `con_docked 0` / `con_docked 1` perform the same operations.
Both modes share output, history and the input draft. Closing hides the console
without exiting the engine. The docking preference is archived in config.

The in-game console captures live gameplay input while open. In popup mode it
captures input while focused; clicking the game allows play with the popup still
visible. Capturing input releases held actions. `con_pause 1` freezes simulation
while entering commands; the default, 0, continues with neutral live input.

## Commands and convars

Names are case-insensitive. A bare variable name prints its current value,
default, bounds, flags and help; supplying a value changes it. The parser handles
quoted arguments, escaped quotes/backslashes inside quotes, semicolon/newline
command lists and `//` comments outside quotes.

```text
help sv_gravity
find camera
cvarlist
cmdlist
status
getpos
sv_cheats 1; god; noclip
setpos 128 256
setvel 2 -4
sv_gravity 0.25
r_drawhitboxes 1
host_timescale 0.5
set map_wave 3
map_wave
alias inspect "status; getpos"
inspect
wait 30; echo ready
```

`sv_cheats` defaults to 1 in LevelSandbox and 0 in XSharpDemo. Hosts can set
`BaseEngine.ConsoleCheatsByDefault` before first accessing the console.
The N noclip shortcut also requires cheats and uses the console command path.
Loading a state (`load` or F7) requires cheats; saving (`save` or F5), recording
and playing demos do not. Loading an individual state remains blocked during
an active demo even when cheats are enabled.
Cheat-protected commands/variables reject changes
until enabled; disabling cheats resets cheat convars. Readonly variables remain
queries. Numeric values must be finite and are clamped to declared bounds.

`sv_noclip` reports the current player's noclip state; `noclip` toggles it.
`sv_god` reports the session's persistent `BaseEngine.PlayerGodMode` state,
also exposed through `Player.GodMode`. `god` toggles that value and prints
`God mode enabled.` or `God mode disabled.`. Boss doors, capsules, hurt recovery
and cutscenes retain their own independent `Player.Invincible` flag/timer. Ending
their temporary protection cannot disable god mode, and turning god off does
not cancel a legitimate temporary immunity period. `Player.IsDamageImmune`
combines god, temporary invincibility and noclip for damage/spike checks.

God mode persists across player replacement and is restored through the console
snapshot; temporary immunity remains owned by the entity's binary state.
God mode also recovers from an abyss to the last safe map-supported position,
preserving HP and ordinary physics. See [abyss recovery](development/god-mode-abyss-recovery.md).

Temporary immunity alone never enables `sv_god`. Enabling god releases an enemy
capture and blocks further capture; normal physics and scripted scenes continue.
Disabling cheats clears god mode. Save/restore regression checks retain the
60-frame temporary duration and elapsed counter alongside persistent god mode.

### Future administrative permissions

When administrator/session roles are implemented, review write access to
`sv_cheats` and other protected convars. Cheat enablement and permission to
change it are separate policies: an ordinary client must not grant itself
administrator privileges by setting a convar. The future permission check must
cover console commands, bindings, config execution, scripting and remote clients
at a shared mutation boundary. This is a recorded future requirement; no
administrator restriction is imposed on the current local development hosts.

| Area | Commands / variables |
| --- | --- |
| Discovery | `help`, `find`, `findflags`, `cmdlist`, `cvarlist`, `differences`, `version` |
| Output | `echo`, `clear`, `developer` (2 also logs successful execution) |
| Globals | `set`, `toggle`, `incrementvar`, `cvar_reset`, `sv_cheats` |
| Queries | `status`, `getpos`, `host_frame`, `mapname` |
| Player | `setpos`, `setvel`, `god`, `noclip`, `sv_god`, `sv_noclip`, `sv_gravity` |
| Rendering | `r_drawsprites`, `r_drawplayer`, `r_drawhitboxes`, `r_drawcolliders`, `r_drawboxes`, `camera_unlocked` |
| Simulation | `pause`, `con_pause`, `host_timescale`, `host_frameadvance`, `host_framestep` |
| Level/session | `map <file.xlevel> [checkpoint]`, `restart`, `checkpoint [id]`, `save [slot]`, `load [slot]` |
| Entities | `ent_list [filter]`, `ent_info <target>`, `ent_fire <target> <input> [value] [delay-seconds]`, `ent_remove <target>` |
| Scripts | `script_scope`, `script`, `script_execute`, `script_call` |
| Demos | `record [file.bk2]`, `stop`, `playdemo [file.bk2] [partial [--clock scene-memory.bin]]`, `playinputs <file.bk2> [startFrame]`, `demoinfo <file.bk2>` |
| Audio | `volume` (0..1), `snd_mute` |
| Config/input | `exec`, `writecfg`, `bind`, `unbind`, `unbindall`, `bindtoggle`, `key_listboundkeys` |
| Buffer | `alias`, `unalias`, `wait` |
| Window | `toggleconsole`, `hideconsole`, `con_enable`, `con_docked` |

`host_timescale` scales simulation ticks per host render interval; 0 freezes the
simulation while command processing remains responsive. `host_framestep`
advances once even at zero timescale or with console pause. `wait` counts host
command-processing ticks, including while simulation is frozen. Coordinates are
engine pixels; gravity is pixels per simulation frame squared.

This follows Source's registered commands, convars, callbacks, bounds, flags and
completion model. Primary references are Valve's
[ConVar interface](https://github.com/ValveSoftware/source-sdk-2013/blob/master/src/public/tier1/convar.h)
and [implementation](https://github.com/ValveSoftware/source-sdk-2013/blob/master/src/tier1/convar.cpp).
Commands act on XSharp's world/capabilities. CS:GO networking, server
administration and binary plugin APIs belong to those games.

## Variable access and lifetime policies

Each `ConVar` has an immutable normalized `DefaultValue`, independent
`ReadAccess` and `WriteAccess` (`Anyone` or `Administrator`), and `Persistence`:

| Persistence | Map change | Process restart |
| --- | --- | --- |
| `None` | Restores the registered default before new-map entities are created | Starts from the default/startup override |
| `AcrossMaps` | Keeps its current value | Starts from the default/startup override |
| `AcrossSessions` | Keeps its current value | Written to config and loaded on startup |

A checkpoint/death reload of the same map is not a map change. The first map
preserves explicit startup/environment settings. Existing non-archive variables
keep the compatible `AcrossMaps` default; `ConFlags.Archive` means
`AcrossSessions`. Explicit persistence takes precedence and the effective Archive
flag stays consistent with it. Environment overrides still do not overwrite an
archived preference unless the user explicitly changes that value.

```csharp
engine.Console.Register(new ConVar("encounter_counter", "0", type: ConVarType.Integer)
{
    ReadAccess = ConVarAccess.Anyone,
    WriteAccess = ConVarAccess.Administrator,
    Persistence = ConVarPersistence.None,
    EnvironmentVariable = "GAME_ENCOUNTER_COUNTER"
});
```

The host owns `DeveloperConsole.Administrator`; a local single-player console
is an administrator by default. There is no console command to elevate it.
An eventual multiplayer host must assign this property from authenticated
session policy. This does not implement networking or change `sv_cheats`'s
current access declaration. Read-only and cheat protection still apply to
administrators.

Queries, help, discovery, completion, read-modify-write commands and config
export honor read access. Every console assignment route honors write access.
Buffered commands retain the submitting authority through aliases, `exec`,
`wait` and snapshots; later elevation cannot elevate an old command, and host
revocation also restricts queued admin commands. Restricted getters are not
invoked during unauthorized discovery. Bind commands are checked when invoked.

`ReadVariable` / `WriteVariable` are the permission-aware host adapter APIs;
scripting `convar_get` / `convar_set` use them. Direct `ConVar.String`, typed
getters and C# `Set` remain trusted host APIs. C# may explicitly pass
`administrator: false` to `Set`. Engine startup import and snapshot restoration
use their separate trusted paths; `RestoreState` accepts trusted save data, not
an untrusted network message. Snapshots retain pending authority, map identity
and custom-variable metadata; older snapshots without these optional fields
remain readable. Registered engine metadata is supplied by the current host.

`BaseEngine.LoadLevel` calls `BeginMap` before `LevelLoading` and entity creation.
An unsuccessful reset reports a warning and allows the remaining variables and
map loading to proceed. Bare-variable queries also display access and lifetime
metadata alongside their default, bounds and effective flags.

## Entities and scripts

Targets accept a target name, `*`/`?` wildcards, class name, `#index`, or
`!player`/`!self`. `ent_fire` exposes registered inputs taking no argument or one
scalar, plus `Kill` and `Enable`/`Disable`/`Toggle` for `IEnableDisable` entities.
It does not reflect arbitrary CLR members. Delayed inputs use simulation frames,
survive saves and clear on level unload.

```text
ent_list logic
ent_info stage_controller
ent_fire stage_timer Disable
ent_fire stage_timer Increment 4
script_scope stage_controller
script engine.call("convar_set", "map_wave", "4")
script_execute scripts/encounter.lua
script_call BeginEncounter
```

`script_scope` selects a `LogicScript` by target name; an empty selection uses
the only scope if there is exactly one. Script files must already be precached
by the level/host. Scripts use the bounded scripting API and embedded assets,
without unrestricted filesystem/CLR access. `engine.call("convar_get", name)`
reads a global; `engine.call("convar_set", name, value)` honors access policy and flags and cannot
enable `sv_cheats` itself.

## Bindings and config

```text
bind space +jump
bind mouse1 +attack
bind f6 "sv_cheats 1; god"
bindtoggle h r_drawhitboxes
writecfg testing
exec testing
```

Arrow/C/V/X/D/L/R/Enter/Escape bindings remain the defaults. Keyboard names use
`XSharp.Engine.Input.Key`, case-insensitively, with aliases `enter`, `ctrl`,
`shift`, `esc`, `pgup`, `pgdn`. The desktop host also accepts `mouse1`..`mouse3`
and `mwheelup`/`mwheeldown`. `+action` bindings send matching `-action` on release;
multiple keys hold the same action independently. Compound bindings release only
their button actions. Explicit bind/unbind overrides a legacy debug shortcut;
backtick remains reserved for the console. Joystick mapping remains unchanged.

Default config directory: `%LOCALAPPDATA%/XSharp/cfg`. Startup loads `config.cfg`,
then `autoexec.cfg`; normal shutdown writes archived variables, aliases and
bindings to `config.cfg`. `exec`/`writecfg` accept `.cfg` files within that
directory; writes replace files atomically. Invalid/oversized configs report an
error. Custom `set` globals survive engine saves; define them in `autoexec.cfg`
for startup persistence. Hosts can set `ConsoleConfigDirectory` and disable
automatic reads/writes with `ConsoleAutoConfig = false` (used by tests).

### Temporary startup preferences

The engine applies explicit bindings before the first level is loaded.
For an archived variable with a successful startup override, the initial
`config.cfg` read keeps the saved value for future exports. It accepts both
`name value` and `set name value` without calling the live setter a second
time. If the override fails validation, the saved preference still applies.
A later explicit assignment, including one in `autoexec.cfg` or a manual
`exec config.cfg`, takes precedence. Loading a state preserves the existing
archive override while restoring the recorded live value.

For example, with `r_vsync "1"` on disk, starting the Sandbox with
`XSHARP_CVAR_R_VSYNC=0` disables VSync for this run. A subsequent launch
without that override still uses 1 unless you explicitly set a new preference.

| Environment variable | Console variable | Purpose |
| --- | --- | --- |
| `XSHARP_CVAR_SV_CHEATS` | `sv_cheats` | Override the host default (off in Demo, on in LevelSandbox). |
| `XSHARP_CVAR_CON_HISTORY_PERSIST` | `con_history_persist` | Enable or disable history storage for the run. |
| `XSHARP_CVAR_CON_HISTORY_SIZE` | `con_history_size` | Limit the number of commands retained. |
| `XSHARP_CVAR_R_DRAWTRIGGERS` | `r_drawtriggers` | Show trigger diagnostics. |
| `XSHARP_CVAR_R_SHOWINFO` | `r_showinfo` | Show diagnostic text. |
| `XSHARP_X3_HEAD_GUNNER` or `XSHARP_CVAR_SV_X3_HEAD_GUNNER` | `sv_x3_head_gunner` | Choose `auto` (default), `customer` (red, 18 HP) or `masspro` (green, 12 HP) for new ordinary Head Gunners in X3 Maverick stages 1–8. The first binding takes precedence. |

`sv_x3_head_gunner auto` follows Blast Hornet progress and the selected
Gravity Beetle stage variant. Changing this setting affects later spawns,
including respawns. It preserves the weapon inventory, active gunners,
Intro and the [fixed Customer placements](enemies/native/review/X3-HeadGunner.md)
in Doppler I.

The other debug rendering switches follow the same uppercase
`XSHARP_CVAR_` convention. Read-only diagnostics have no environment binding.
The standalone library enables its three built-in bindings only when the host
passes a prefix to the console constructor. Custom variables still need an
explicit binding. This setting controls which startup values are read. It
does not grant a console user extra write permissions.

## Module API

`XSharp.Console` is a standalone .NET library without engine, graphics, audio or
Windows dependencies. `BaseEngine.Console` owns the engine-global registry.
`XSharp.Console.WinForms` is the desktop adapter installed by DX9 and the
SDL-based DX11/OpenGL engines. Other hosts can subscribe to output/visibility
events and supply their own presentation.

```csharp
using XSharp.CommandConsole;

engine.Console.Register(new ConVar("map_wave", "1", "Current encounter wave.",
    ConVarType.Integer, minimum: 1, maximum: 20));
engine.Console.Register(new ConCommand("map_nextwave", "Advance the encounter.",
    args => AdvanceWave(), ConFlags.Cheat));
engine.Console.Enqueue("map_wave 2");
```

Commands default to `MutatesWorld = true`, convars to `AffectsSimulation = true`.
Mark queries and client preferences explicitly false. Convars can supply live
`Getter`/`Setter` delegates and `Changed` callbacks. All registry mutation and
world callbacks run on the owning engine thread; worker frontends must marshal
to that thread.

## Engine diagnostics

The console also displays engine messages independently of command submission.
The C# API is `engine.Log(message, source)`, `engine.LogWarning(message, source)`,
`engine.LogError(message, source)` or `engine.WriteLog(severity, message, source)`.
These calls accept messages before the console exists and from background jobs.
A bounded queue delivers them on the engine thread, with distinct information,
warning and error colors; the console need not be open. `engine.Logged` exposes
each delivered `EngineLogEntry` (frame, severity, text, source) to other host sinks.
The queue and visible log each retain at most 4096 entries or lines. Overflow
produces a warning without blocking the simulation.

The desktop game and LevelSandbox also write warnings and errors to
`%LOCALAPPDATA%\XSharp\Logs\` on Windows. The first warning or error opens a
file named for the host, UTC start time of the log and process ID. Each line
records UTC time, game frame, severity, source and message. Line breaks in
the message or source are escaped. The console may remain closed. A graphics
restart keeps the session log. The writer rotates after reaching 2 MiB and
keeps the previous segment with a `.1` suffix. If the folder or file becomes
unavailable, the console reports that once and the session continues with
the other log listeners. Logs are local and may contain private paths.

When an optional spawn is skipped because a declaration was missed during
level loading, the engine also shows a short notice in play. It reports this
once per affected type per level. A missing optional scenery plane only
needs the log and console. Regular camera locks require no warning.
See [the X2 sandbox cases](parity/cloud-reviews/x2-sandbox-recovery.md)
for the recovery boundaries.

Lua uses the same sink:

```lua
engine.call("log", "Encounter started")
engine.call("log_warning", "No free encounter slots")
engine.call("log_error", "Optional encounter could not start")
```

Script faults, save/demo I/O failures and recoverable joystick failures also
report through this API. Script diagnostics are host effects in the existing
journal, so rebuilding a saved Lua scope does not emit them a second time.

`point_console` is a nonphysical mapper-facing log sink. Wire another entity's
output to `Print` (using its configured `Message`/`Severity`) or to the
string-taking `Log`, `Warning`, `Error` inputs. `SetMessage` changes its text;
`OnLogged` signals a successful emission. Disabled sinks do not emit.

```json
{"ClassName":"point_console","Properties":{
  "targetname":"encounter_log","message":"Encounter started","severity":"Information"
}}
```

For example, a timer's `OnTimer` output may call `point_console.Print`; console
I/O can also invoke `ent_fire encounter_log Warning "Missing optional actor"`.
The class loads directly from packaged levels without a C# level subclass.

A full entity pool logs the rejected type and occupancy before allocation.
`Entities.TryCreate<T>(out reference, initParams)` returns false/null for this
recoverable condition. Strict `Create` throws `EntityCapacityException`, which
the ordinary entity frame/pre-think/post-think callback boundaries recover from
without stopping other actors. Callers outside those boundaries should use
`TryCreate` for optional spawns or handle that specific exception. Other coding
errors retain their normal exception behavior.

## Saves, demos and tests

Submitted command recall persists in `%LOCALAPPDATA%/XSharp/cfg/history.json`.
`con_history_persist 1` enables persistence (default); `0` retains only the
current session's recall and leaves the saved file untouched. `con_history_size`
sets the number of commands retained (default100, maximum10000); `0` disables
recall. Lowering the limit immediately keeps the newest entries. Consecutive
duplicates are omitted and total history text is bounded to256Ki characters.
Only explicit submissions enter history; configs, binds and script-generated
commands do not. Loading saved history never queues or executes its contents.

Both history settings and `con_docked` are archived preferences. They are saved
when changed, so an interrupted debugger run need not reach normal shutdown.
New submissions are saved immediately through an atomic temporary-file replace.
Startup reads archived settings/autoexec before deciding whether to restore
history. A failed engine initialization cannot overwrite unread preferences.
I/O failures are nonfatal; history-save warnings are suppressed after the first
failure. Hosts with `ConsoleAutoConfig=false` perform no automatic disk I/O.

History and its limits are UI state, independent of save-state/movie rewinding.
For developer capsule tests, an explicit `player_armor_<slot> none` (including
`set player_armor_legs none`) also forgets that slot's acquired parts/chips in
the GameManager. Reload/respawn then admits its capsules again. This deliberate
console reset differs from ordinary `EquipArmor` calls, which preserve acquired
ownership, and from snapshot restoration, which must not erase progress.

An optional `xsharp-console:v1` save footer contains writable globals/definitions,
aliases, bindings, pending commands, waits and delayed inputs. Earlier states
without a footer load normally. Output/history/window geometry are UI state.

Recording stores successful world-changing leaf commands in `XSharp.Console.json`
inside the BK2, with a SHA-256 field in the existing state manifest. Playback
restores globals and applies each command before its matching upcoming input
frame, once. Live world edits are rejected during playback; queries, UI/audio
preferences and stopping playback remain available. Expanded aliases/configs
record executed leaves instead of replaying disk files. A native movie takes
over pending commands only after its initial state and frame number pass
validation. If opening the movie fails, rollback restores the host queue
and the time left on any `wait`.

A recording started at `host_timescale 0` can contain manual steps or a
resume command on its first accepted input. During native snapshot playback
each such row gets one tick, subject to live frame advance and console pause.
The saved variable remains zero until a recorded command changes it.
Fractional scales keep their usual pacing. Input-only playback uses the
host clock even at zero. Movies with console events cannot export as
original-game input-only movies.

Core coverage is in `XSharp.Console.Tests`; engine/movie checks in `XSharp.Tests`;
mixing checks in `XSharp.Audio.Tests`. `tests/XSharp.ConsoleSmoke` exercises actual
window docking, drafts, buttons, shortcut/repeat handling, pause/frame step and
timescale, full-engine snapshots and frame-exact console-command BK2 replay.
Its channels are physically muted. Run from the repository root:

```powershell
dotnet test XSharp.Console.Tests
dotnet build tests/XSharp.ConsoleSmoke
dotnet tests/XSharp.ConsoleSmoke/bin/Debug/net9.0-windows7.0/XSharp.ConsoleSmoke.dll dx9 --content-root=XSharp
dotnet tests/XSharp.ConsoleSmoke/bin/Debug/net9.0-windows7.0/XSharp.ConsoleSmoke.dll dx11 --content-root=XSharp
dotnet tests/XSharp.ConsoleSmoke/bin/Debug/net9.0-windows7.0/XSharp.ConsoleSmoke.dll opengl --content-root=XSharp
```

Add `--interactive` for a muted five-minute manual inspection window. These
checks establish XSharp console integration/replay behavior, not original-game
physics parity or Source binary compatibility.

## Player maximum HP

`player_max_health` is a cheat-protected integer convar. Values1..255 replace
session capacity; its default0 uses the usual initial capacity plus collected
heart tanks. `status` prints current/effective maximum HP. The override does not
grant heart tanks, upgrades or secret-ability ownership.

```text
sv_cheats 1
player_max_health 32
```

If the live player was full, increasing capacity fills the new capacity. An
injured player retains current HP; reducing capacity clamps it. New spawns start
full at the configured capacity. The value is retained in GameManager session
state, including save states and checkpoint reloads. Use `player_max_health 0`
to restore automatic capacity from collected hearts.

The startup environment binding is `XSHARP_PLAYER_MAX_HEALTH`. It is imported
before precache/spawn, so no debugger or first-frame command is needed:

```bat
set XSHARP_PLAYER_MAX_HEALTH=32
set XSHARP_HADOUKEN=1
XSharp.LevelSandbox.exe --game=X1 --stage=8
```

```powershell
$env:XSHARP_PLAYER_MAX_HEALTH = "32"
$env:XSHARP_SHORYUKEN = "1"
.\XSharp.LevelSandbox.exe --game=X2 --stage=2
```

Visual Studio launch profiles use those same names in `environmentVariables`.
Existing sessions without the optional override retain normal progression.

Controller defaults, archived button overrides and the HUD-based pause settings
page are documented in [input settings](input-settings.md).
Validation on2026-12-03: four focused tests and the6,032-test engine suite pass
(34 existing skips). A muted production-DX9 run imports32 HP before spawn,
checks full/injured HP behavior and clamping, clears the override, restores a
binary save and reloads the checkpoint with the32-HP override intact.

## Debug shortcuts and frame advance

Keyboard **Pause** toggles the simulation freeze, independently of the gameplay
pause menu. Tap **|** for one simulation update. Hold it for 500 ms to run
at the normal host cadence until release. Releasing the key leaves the game
frozen. A direct `host_framestep` command still advances one frame. The delay
also applies to a rebound key. Pipe and backslash refer to the same physical
`backslash` key. Layouts placing pipe on another physical key can bind that key
explicitly, for example `bind oem102 host_framestep`.

```text
bind pause host_frameadvance
bind "|" host_framestep
unbind "|"
bind f6 host_framestep
bind f11 toggleconsole
unbind grave
bind f8 sandbox_level_select
```

`host_framestep` also freezes a running simulation and advances one frame.
Bindings are exported with the archived config and can be replaced/disabled;
`unbind` prevents the former hardcoded action from firing. The desktop console
owns keyboard bindings whose command is exactly `toggleconsole`, so they work
both while the console captures input and while the game is running. Its
`con_enable` switch and key-repeat suppression also apply to the replacement.
Sandbox exposes `sandbox_level_select` for the native level/checkpoint dialog;
an explicit F8 binding or unbind overrides its historical window shortcut.
The system-menu action remains available.

| Default key | Bind command |
| --- | --- |
| Pause | `host_frameadvance` |
| Backslash / pipe | `host_framestep` |
| Grave | `toggleconsole` |
| F5 / F7 | `save` / `load` |
| F9 / F10 | `demo_record_toggle` / `demo_play_toggle` |
| Equals / Minus | `save_slot_next` / `save_slot_previous` |
| N / M | `noclip` / `toggle camera_unlocked` |
| 1 / 2 | `toggle r_drawhitboxes` / `toggle r_drawcolliders` |
| 3 / 4 | `toggle r_drawlevelbounds` / `toggle r_drawtouchingmaps` |
| 5 / 6 | `toggle r_highlighttiles` / `toggle r_drawplayerorigin` |
| 7 / 8 | `toggle r_showinfo` / `toggle r_drawcheckpoints` |
| 9 / 0 | `toggle r_drawtriggers` / `toggle r_drawcameralocks` |
| F1 / F2 | `toggle r_drawbackground` / `toggle r_drawforeground_back` |
| F3 / F4 | `toggle r_drawforeground_front` / `toggle r_drawsprites` |

Cheat and movie authorization is shared with the console commands. For example,
F7 cannot load a state without `sv_cheats 1`, and the camera unlock binding now
uses the same cheat-protected convar as a typed command. Repeated held keys emit
only one denial per press. Rendering/debug commands do not enter the movie's
simulation command timeline.

Validation: 6,501 engine cases pass with 34 existing skips; 52 console cases pass.
A muted DX9 host checks 170 freeze/step/rebind observations. A separate UI-only
fixture runs on a private Windows desktop with no graphics/audio initialization:
12 checks cover open/close/repeat, disabled grave, selector rebinding/disabled F8,
config export and zero simulation advancement. Run it with
`--ui-bindings-only=<absolute-level-asset-directory>` in `XSharp.LevelSmoke`.
D3D9 cannot initialize on that private desktop (`D3DERR_INVALIDCALL`), so renderer
and isolated UI results are intentionally separate tests.
