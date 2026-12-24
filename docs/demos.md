# Demo recording and SNES BK2 interchange

## Recording and playback in the engine

To keep a named recording, open the console and run `record "demos/Penguin - doors.bk2"`. Close the console, play, then run `stop` before exiting. Replay it with `playdemo "demos/Penguin - doors.bk2"`. Use a different filename for each take. These commands leave the shortcut path unchanged.

Press **F9** to capture the current simulation state and begin recording. Press F9 again to finish an atomic save to `demos/latest.bk2`, relative to the working directory. `BaseEngine.DemoPath` changes that shortcut's path. A failed save leaves the recording active and preserves the previous file so it can be retried. Finish recording before closing the application.

Recording and playback are integrated into `master`. Rebuild `XSharpDemo` before using F9/F10; older executables do not contain these shortcuts. To report a gameplay problem, start recording before the trigger, reproduce it, press F9 to save, then preserve the resulting BK2 before recording another session. The default path is reused. Keep the matching executable/core build for full snapshot playback; changing the build requires an aligned input-only replay instead.

Press **F10** to restore that demo's initial XSharp state and replay it. Press F10 again to stop playback. The last frame remains held at end of file, including for an empty movie, until playback is explicitly stopped. Live gameplay buttons are ignored during playback. Pause/Break and the frame-advance shortcut continue to control the host scheduler. A held frame-advance pause consumes no input rows. Game pause and hit-stop frames still occupy rows because they are accepted simulation ticks.

F7/state loading and the N/M debug shortcuts are blocked during an active demo. Visual debug overlays and F5/state saving remain available. Programmatic callers must likewise avoid modifying simulation state or changing configuration during a session. Start a new recording after making such changes.

User state loading through `load`, F7 or `BaseEngine.LoadState` additionally
requires `sv_cheats 1`. Saving states, recording demos and demo playback remain
available with cheats disabled. Demo playback restores its own initial snapshot
through `IDemoStateHost`, independently of the user state-loading command.

### Future campaign and multiplayer session boundary

When campaign progression and multiplayer sessions are introduced, every demo
playback entry point (console, shortcuts and programmatic full/input-only
playback) must first ask the session owner to permit playback. An active campaign
or server connection must either reject the request or be explicitly stopped /
disconnected before restoring the demo. A demo must never restore its snapshot
into the live campaign or network world. `sv_cheats` alone is not permission to
replace those sessions. This session transition policy is pending those systems;
the current standalone Sandbox/demo hosts do not implement a network session.

The starting snapshot contains the existing engine save-state payload, including RNG, entity state, player input history, camera and frame counter. Movie/session state is separate from that snapshot. Full snapshot playback requires the same core assembly build identifier, engine type, ROM SHA-1 and player physics profile name. It validates the stored starting frame and rolls back if restoration fails. The ROM, assets and configuration must remain available and unchanged; custom physics values and runtime camera/weapon policies must also stay fixed. Current snapshots retain the existing save-state implementation's assumptions about resource paths and serialized callbacks.

```csharp
using XSharp.Engine.Demos;

engine.Demo.StartRecording(@"demos\jump-test.bk2");
// Let the ordinary game loop run, or advance it with scripted controller input.
DemoMovie recorded = engine.Demo.StopRecording();

engine.Demo.StartPlayback(@"demos\jump-test.bk2");
// Playback reaches DemoMode.Completed and holds the last state.
engine.Demo.StopPlayback();
```

Call the API on the simulation's owning thread between complete ticks. `DemoController`, `DemoSession`, `DemoMovie`, `IDemoStateHost` and `Bk2MovieFile` do not create graphics or audio devices. The full `BaseEngine` loop still runs PostThink/physics through its rendering lifecycle; separating that lifecycle is a further modularization task. Passing the independent controller tests does not establish that the complete engine can initialize headlessly.

## BK2 compatibility

Files use the BK2 ZIP layout and SNES joypad `Input Log.txt` syntax. The native XSharp variant sets `Core XSharp` and adds these entries:

| Entry | Contents |
| --- | --- |
| `Header.txt` | SNES platform, source ROM SHA-1 when available, engine type and movie metadata |
| `Input Log.txt` | One controller row per accepted simulation tick, with an explicit `LogKey` |
| `BizState 1.0` | BK2 archive marker |
| `XSharp.Movie.json` | Extension version 1, core assembly build GUID, initial frame and state SHA-256 |
| `XSharp.State` | Native XSharp save-state bytes |

The XSharp snapshot cannot be loaded as a SNES emulator state. Opening a native XSharp movie directly in BizHawk does not provide a playable original-game movie. Use a matching movie recorded by BizHawk as an export template. The exporter preserves its original header, core, sync settings, starting state, SRAM and other opaque entries, and replaces its input log. The template's starting state must already correspond to the XSharp starting situation.

```csharp
DemoMovie movie = Bk2MovieFile.Read(@"demos\jump-test.bk2");
Bk2MovieFile.ExportForBizHawk(
    @"demos\jump-test-bizhawk.bk2", movie, @"demos\aligned-bizhawk-template.bk2");
```

The template and recorded movie must use the same ROM SHA-1 when the recording specifies one. Preserve the template's emulator core and sync settings when running the export. Export copies original header metadata and annotations verbatim, so timing summaries, subtitles and comments inherited from a differently sized template may need updating. Align the game revision, checkpoint, position/subpixels, velocity, RNG, input history and first input frame before interpreting a difference as a physics defect. An import/export round trip confirms controller encoding, without proving behavioral parity between engines.

SNES button mapping follows the default original-game controls:

| SNES control | XSharp input | Keyboard |
| --- | --- | --- |
| D-pad | LEFT / UP / RIGHT / DOWN | Arrow keys |
| Y | SHOT | V |
| B | JUMP | C |
| A | DASH | X |
| X | WEAPON | D |
| L / R | LWS / RWS | L / R |
| Start / Select | START / SELECT | Enter / Escape |

The reader follows the file's `LogKey`, including reordered player-one buttons. Reset, Power and player-two controls may appear in the schema only while unpressed. Active reset/power/player-two input, non-SNES platforms, analog devices, unsupported controls, malformed logs, duplicate ZIP entries and corrupted XSharp state hashes are rejected explicitly. Current limits are 2,000,000 input frames, 256 MiB per ZIP entry and 512 MiB total uncompressed archive size.

Use `demoinfo "movie.bk2"` to inspect the source, core, starting state and input length without changing the simulation. Both tools write BK2 files. Only an XSharp snapshot has the engine state manifest and XSharp core. A BizHawk core state, save RAM and power-on recording have distinct startup requirements.

Playback and template export check `StartsFromSavestate` and
`StartsFromSaveRam` against the ZIP entries before using the state. Older
files may omit either field. If present, it must be a boolean and match
the corresponding entry. Conflicting states and XSharp-only data in a
foreign movie are rejected. An incompatible recording at the F10 path
reports the error once per press and leaves the current simulation running.

### Partial BizHawk startup

To preserve original pool limits and recycled subpixels, launch LevelSandbox
with `--original-object-slots`. The read-only console variable
`sv_original_object_slots` shows the startup policy. It stays independent
of player physics and cannot be changed while pools own actors. For the
X1 Intro use `XSHARP_PLAYER=x1-strict` with
`--game=X1 --stage=0 --checkpoint=1 --original-object-slots`, then wait
for a standing player and run one of these commands in a fresh level.

```text
playdemo "C:\Program Files\BizHawk\Movies\X1 Intro Stage (Jamminger area).bk2" partial
playdemo "C:\Program Files\BizHawk\Movies\X1 Intro Stage (TAScar).bk2" partial
playdemo "C:\Program Files\BizHawk\Movies\X1 Intro Stage (cars before Vile).bk2" partial
playdemo "C:\Program Files\BizHawk\Movies\X1 Intro Stage (Vile).bk2" partial
```

For X1 this restores retained enemy records where both slots are free
and can resume active Jammingers from unambiguous home positions when no
local Jammingers are in use. [The two carrier starts](parity/x1-intro/README.md#independent-carrier-imports)
also restore a carrier in flight or holding X before passenger deployment,
the stopped unloaded Road Attacker pair, supported temporary big ammo,
road fragments and ongoing small explosions when present. A held player
requires the corresponding carrier and its prepared assets. Later portions
of the fight need separate adapters.

### Consecutive BizHawk recordings

For a single X3 movie with a companion low-WRAM capture, use
`playdemo "source.bk2" partial --clock "scene-memory.bin"`. Supply paths
to both files. The clock file is a separate analysis artifact containing
8 KiB at the initial state and after each video input. It is optional and
must match the movie's X3 start, controller samples and interrupt sequence.
The importer checks the stream before applying the starting state. A busy
task consumes an input without stepping the world. READY keeps its own
timing. The `stop` command clears the clock. This mode uses observed timing
and remains a partial replay. Ordinary BK2 playback requires no clock file.

Use `playdemo "first.bk2" partial "next.bk2" "last.bk2"` for recordings made
one after another in the same stage. Supply the paths in recording order.
The console reads every input log before importing the first start. Each
recording needs a supported BizHawk core state and at least one input. The
game, ROM hash, stage and core must agree. The combined limit is 2,000,000
inputs. XSharp recordings keep their separate snapshot and command timeline.

A boundary consumes no additional update. XSharp keeps the running camera,
entities, pending transfers and input history. Subsequent saved states are
used only for compatibility checks. A BK2 file has no guaranteed ending
state, so the console cannot detect an omitted section or an overlap. The
parity test independently checks the low WRAM at each boundary against
the reference captures.

For the complete X1 Intro, launch LevelSandbox with `XSHARP_PLAYER=x1-strict`
and `--game=X1 --stage=0 --checkpoint=0 --original-object-slots`. This slot
option also lets the Sandbox show the Intro password after the rescue.
Wait for X to stand still, then enter each line in the console. Use
`stop` to return to live input after playback.

```text
sv_x1_transfer_timing 1
playdemo "C:\Program Files\BizHawk\Movies\X1 Intro Stage (ultil first Bee Blade).bk2" partial "C:\Program Files\BizHawk\Movies\X1 Intro Stage (ultil second Bee Blade).bk2" "C:\Program Files\BizHawk\Movies\X1 Intro Stage (falling floor area).bk2" "C:\Program Files\BizHawk\Movies\X1 Intro Stage (Jamminger area).bk2" "C:\Program Files\BizHawk\Movies\X1 Intro Stage (TAScar).bk2" "C:\Program Files\BizHawk\Movies\X1 Intro Stage (cars before Vile).bk2" "C:\Program Files\BizHawk\Movies\X1 Intro Stage (Vile).bk2"
```

### Optional X1 Intro transfer timing

With strict X1 physics, run `sv_x1_transfer_timing 1` before the carrier
encounter or before `playdemo`. To enable it at startup set
`XSHARP_CVAR_SV_X1_TRANSFER_TIMING=1`. The default is 0. The setting
models four music uploads and the passenger graphics queue. It does
not change playback speed or require original ROM data at runtime.
During a wait the engine consumes a video input but preserves the last
gameplay input for button edge detection. A request already in progress
finishes even if the setting changes. XSharp demos record the initial
setting and reject an incompatible playback configuration.

For the Vile movie the [timing comparison](parity/x1-intro/README.md#autonomous-transfer-timing)
covers the encounter through teleport. Other causes of slow frames in
the Intro and the next scene still require separate analysis.

Load the same game and stage in the Sandbox, configure the desired profile and wait until the player stands still. Use `playdemo "movie.bk2" partial` for an initialized standing, walking or ladder start. The importer sets position, subpixels, velocity, facing, HP, camera and RNG before input row zero. It also reads X1 camera limits when valid, the walking restart timer and charge fields. The import replaces the four armor slots and sets the session HP capacity override before restoring the recorded HP. Use `set player_max_health 0` to return to normal capacity progression. Other inventory, most active entities and pending events remain from the current session. It cannot guarantee identical simulation. Other startup phases, riding and unsupported actions need separate adapters. A failed validation leaves playback idle.

The [Snes9x adapter](parity/x1-snes9x-start/README.md) reads X1 USA 1.0
states from the verified BizHawk 2.11 build with an initialized player. It
uses the same `playdemo "file.bk2" partial` command. The offset varies with
the pages written by the core. If the required pages or layout are missing,
the input log remains available. READY imports on Snes9x need their own
reference data.

The decoder reads a bounded Zstandard stream for the observed BizHawk 2.11 BSNESv115+ Waterbox layout. It checks the game revision and the video timing bytes preceding the low WRAM block. The observed offsets are 0x2F048 for X1 USA Rev 1 and 0x33048 for X2 and X3 USA. A loose timing-byte search also matches unrelated data. Other revisions and layouts need separate validation. The 8 KiB view does not contain the whole console state.

For the first X1 Intro movie, load the X1 Intro at checkpoint 0, then use
`playdemo "C:\Program Files\BizHawk\Movies\X1 Intro Stage (ultil first Bee Blade).bk2" partial`.
The [Intro loader](parity/x1-intro/stage-opening.md) recognizes a specific
interrupted graphics task, restores the scroll and shows READY before
handing control to the player. Other loading routines may still require
manual alignment.

For the X1 Penguin opening, use `playdemo "Penguin Stage (begin).bk2" partial` with the path to the original recording. The importer reads the READY script cursor and remaining ticks from low WRAM ($1CFC and $1CFB) while $D3 is 2. Input rows advance during READY while gameplay stays frozen. The teleport starts on the following dispatch. Use `stop` to return to live input.

`tools/parity/run_x1_penguin_begin_replay.py` runs the console path from row zero with `--verify-ready` and separately checks the aligned gameplay replay. The opening fixture compares player position, velocity, HP, integer camera coordinates and RNG through frame 991. The pose checks read the recorded player state and substate for teleport, landing, standing, walk startup and walking. This does not compare rendered pixels or restore the full emulator state.

To run the optional local import tests, point XSHARP_TEST_BIZHAWK_MOVIES at a directory of supported movies. The X1 movie parity host accepts `--verify-bizhawk-start` to exercise the console import against an independent frame-zero capture and consume the first input.

### Controller rows only

In the developer console use `playinputs "C:\\Movies\\sample.bk2" 158` after aligning the game. The optional zero-based input index defaults to 0. Only controller rows are applied. Snapshots and recorded console commands are ignored. Use `stop` to return to live control, including at the end of the movie. Skipping rows does not simulate them or move the player to the corresponding position.

To apply a foreign BK2 or a recording from another core build, first align the current state manually and opt into **input-only playback**:

```csharp
engine.Demo.StartInputPlayback(@"demos\original-bizhawk.bk2", startFrame: 120);
// No foreign emulator state is restored. Input row 120 is the next row consumed.
```

Offsets are zero-based. Import uses the current engine state, game resources and configuration. The caller is responsible for alignment. Finishing input-only playback holds the final frame in the same way as native playback.

## Frame traces

`BaseEngine.DemoFrameCompleted` observes each accepted demo tick after its PostThink/physics phase, including paused and frozen game ticks and the final movie row. It is not raised for a held host frame or repeated renders at end of file. `movie_frame` is zero-based. `engine_frame` is the restored engine counter after the tick. Player values are blank when there is no player.

```csharp
using var trace = File.CreateText(@"demos\jump-test.bk2.csv");
trace.WriteLine(DemoFrame.CsvHeader);
void WriteFrame(DemoFrame frame) => frame.WriteCsv(trace);
engine.DemoFrameCompleted += WriteFrame;
try
{
    engine.Demo.StartPlayback(@"demos\jump-test.bk2");
    // Run the ordinary loop until the movie completes.
}
finally
{
    engine.DemoFrameCompleted -= WriteFrame;
}
```

CSV columns are `engine_frame,movie_frame,input,x_raw,y_raw,vx_raw,vy_raw,player_state,rng`. Coordinates and velocities use signed **16.16** fixed point with positive Y downward. Divide raw values by 65536 for pixels or pixels/tick, or by 256 for the original games' 8-bit subpixel unit. Original WRAM addresses and state identifiers vary between games and revisions. Normalize their scale, Y velocity convention and frame boundary before comparing. XSharp `player_state` is its own enum identifier. It is useful for repeatability checks but has no direct numeric equivalence with original WRAM state bytes.

## Validation

The ladder-transition and wall-jump clearance calibration on 2026-11-06 passed 469 core/demo/combat/content tests and 42 physics tests. A native Direct3D 9 probe on Wire Sponge with the X2 physics profile recorded 360 accepted ticks and reproduced the observed player/physics/RNG trace exactly twice, including held-frame and EOF checks. Original `Gap Jumps.bk2` import/export preserved all 4,186 input rows and the template's core/settings entries. These are deterministic XSharp replay and file-interchange checks, not full gameplay equivalence with the original ROM. The [scene comparison](physics-scene-parity.md) records the separate continuous original-game comparison and its remaining divergences.

The unit suite runs without opening a graphics window or audio device:

```powershell
$env:XSHARP_TEST_ROM_X1 = 'C:\path\to\Megaman X (USA).sfc'
dotnet test XSharp.Tests/XSharp.Tests.csproj
```

Demo tests exercise all 4096 supported input combinations, 2000 deterministic fake-host ticks, snapshot ownership, replay input suppression, offsets, EOF, incompatible build/ROM metadata, restoration rollback, failed atomic file replacement, BK2 schemas and template preservation. The fake-host tests verify the controller's contract independently of engine physics.

The Windows integration probe uses the actual Direct3D 9 engine, ROM loader and physics. Build it, supply a local ROM under the configured `Consts.ROM_NAME`, and run from its output directory so the copied assets can be found:

```powershell
dotnet build tests/XSharp.DemoSmoke/XSharp.DemoSmoke.csproj
Push-Location tests/XSharp.DemoSmoke/bin/Debug/net9.0-windows7.0
try {
    New-Item -ItemType Directory -Force Assets/ROMs | Out-Null
    Copy-Item -LiteralPath 'C:\path\to\Megaman X (USA).sfc' -Destination Assets/ROMs/ShittyDash.mmx
    .\XSharp.DemoSmoke.exe "$env:TEMP\xsharp-demo-smoke.bk2" 'C:\path\to\original-SNES.bk2'
} finally {
    Pop-Location
}
```

The second argument is optional. The probe records 360 ticks with movement, jumps, dashes, shots, game pause and initial hit-stop. It replays twice with conflicting live input and compares every observed player position, velocity, state and RNG value. It also checks held-frame boundaries, EOF and manual-load rejection. An optional original BK2 round trip compares every input row and every retained template entry byte for byte.

Local validation also loaded an exported 7,600-frame Mega Man X2 USA movie through the installed BizHawk 2.11 `BasicMovieInfo` reader. This establishes archive recognition and input-count preservation. Running that export in the original game and measuring XSharp/original physics parity remain separate checks. No ROM, original movie or complete native state/trace is committed. Selected controller observations and source hashes are retained as regression evidence under `docs/parity`.

BK2 reference implementation: [BizHawk movie code](https://github.com/TASEmulators/BizHawk/tree/master/src/BizHawk.Client.Common/movie/bk2).

The [developer console](developer-console.md) also records successful world-changing
commands in an optional integrity-checked `XSharp.Console.json` timeline. Replay
executes them once before the corresponding upcoming input frame, using the
initial console snapshot. Live world edits are blocked during replay. Movies
with these XSharp-only commands cannot be exported as original-game input-only
movies; older movies without the timeline remain supported.
