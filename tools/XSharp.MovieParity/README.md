# Continuous X2 movie comparison

This Windows console host feeds an original BK2 input timeline through the production Direct3D 9 engine, player, world loader and scheduler. It currently supports the idle starting situation in `Gap Jumps.bk2`, X2 USA, Wire Sponge. It initializes the player's original position/subpixels, health, released input history, zero velocity and right-facing standing state once, then applies every movie input without repositioning the player. The starting checkpoint is 1; the stage is loaded from the original ROM.

It is **input-only playback with an explicit initial-state adapter**, not conversion of BizHawk's native state. Original actor state, RNG, animation, camera behavior and enemy behavior are not certified equivalent. The engine still uses its current player graphics/audio resources. Exact X/Y/VX/VY comparisons detect divergence; a completed run is not necessarily a passing parity check.

## Run

Capture an original reference with `tools/parity/capture_bizhawk_movie.py`, using the source movie, matching ROM and BizHawk 2.11/BSNESv115+. The capture must contain frame zero and all input frames. Launching the original emulator paused lets Lua sample frame zero before advancing. Its `metadata.json` must remain beside `frames.csv`.

```powershell
dotnet build tools/XSharp.MovieParity/XSharp.MovieParity.csproj
Push-Location tools/XSharp.MovieParity/bin/Debug/net9.0-windows7.0
try {
    .\XSharp.MovieParity.exe `
        'C:\Program Files\BizHawk\Movies\Gap Jumps.bk2' `
        'C:\path\to\Megaman X2 (USA).sfc' `
        'C:\path\to\original-capture\frames.csv' `
        "$env:TEMP\xsharp-gap-parity"
} finally {
    Pop-Location
}
```

Output must be absent or empty. The source movie, ROM and capture are read-only. ROM/movie/reference hashes and continuous frame indices are validated before initialization. There are no resets, input substitutions, trajectory corrections or per-frame synchronization during playback. Live controls are excluded by the engine input override. Sound channels are muted after warmup; native devices are still used by this full-engine host.

Append `--frames 120` to diagnose a prefix. Omitting it executes all 4,186 inputs. The reference always remains the full capture, preserving original frame numbering.

Append `--verify-state-at 105` to save the pending landing-contact state and, after the continuous capture finishes, restore it and compare 20 subsequent engine updates against that capture. This optional check requires at least 20 following frames. It does not rewind or correct the continuous comparison itself. Shader/audio resources are resolved relative to the executable, so running the console from another working directory is supported.

`comparison.csv` stores the original and engine observables, signed differences, original state/substate, engine state, contacts and camera diagnostics. Frame `n` follows zero-based BK2 input row `n-1`; frame zero is the aligned state. Positions and speeds use 8 fractional bits, with original VY positive upward. Extra precision in the engine is retained in separate residue columns and also causes a mismatch. Original and engine animation/state IDs are diagnostic only and are not numerically equated.

`report.json` records the first observable/position/velocity difference, exact-state counts, maximum positional errors and provenance. Exit codes: 0 = compared player observables match; 2 = completed with differences; 1 = invalid inputs or execution failure. Every input must advance the engine by exactly one simulation tick.

The report also records the first dying/non-alive frame. Playback continues through the engine's normal death/respawn behavior, so downstream errors can become large. It never repairs the run by resetting X to the reference trajectory.

## Initial baseline

The first complete execution is preserved in `docs/parity/gap-jumps-baseline.json`. It executed all 4,186 inputs. The first mismatch was stored horizontal velocity at movie frame 71, the walking-animation transition. The first position mismatch was frame 80, where ground-jump preparation incorrectly continued a dash's horizontal displacement. The original remained stationary on that update; the engine advanced by 885/256 pixels. Later differences accumulate from these initial mismatches, so they cannot independently establish the cause of a later failed ladder-gap jump.

The BK2 reader, immutable movie data and input-session implementation were reused from the existing `feature/demos` work. They do not initialize devices. This does not import the complete recorder/controller/shortcut feature or imply that native SNES save states can be restored by XSharp.

## Opening corrections and next divergence

`docs/parity/gap-jumps-opening-fixes.json` preserves a second full 4,186-input execution after correcting the X2 walking-transition stored speed and horizontal movement during ground-jump preparation. Frames **0 through 103** match X/Y/VX/VY exactly. The next mismatch is horizontal stored speed on frame **104**, followed by position on frame **105**: the engine treats the adjacent floor as a completed landing before the original resolves penetration. That changes the dash-inherited air speed and the fractional landing coordinate.

That full-movie run still fails parity. Later trajectory errors accumulate; XSharp enters its dying state at frame **1584** and becomes non-alive at **1615**, while the original capture retains 18 health throughout. These later outcomes must not be described as faithful playback.

## First landing correction

The first landing/contact transition is now corrected using original ROM write traces and controlled input experiments. The [flat-floor analysis](../../docs/physics-flat-floor.md) documents the executed instructions, fractional correction and delayed consumption of contact. `docs/parity/gap-jumps-floor-fix.json` preserves a further complete 4,186-input run: X/Y/VX/VY match through frame **121**; the first speed difference is now **122** and the first position difference **123**, at wall contact. The optional frame-105 save check passes 20 updates after restoration. Full parity and the later death remain unresolved.

For ordinary interactive Sponge testing in the existing demo, the user's local ROM is selected through `XSharpShared/Engine/Consts.cs`:

```csharp
public const string ROM_NAME = "BestGame.mmx";
public const int INITIAL_LEVEL = 2;
```

The existing local `XSharp/Assets/ROMs/BestGame.mmx` matches the documented X2 USA SHA-1. This comparison host selects the same ROM/stage through `LoadInitialLevel`, so it does not need a global constant change.

## Wall-slide and airborne-input correction

The [wall-slide analysis](../../docs/physics-wall-slide.md) records the next milestone. `docs/parity/gap-jumps-wall-slide.json` is a 500-input diagnostic with an exact X/Y/VX/VY prefix through **158** and a passing 20-update replay from frame **123**. The next mismatch is ceiling resolution on frame **159**. The wall-slide entry frame retains its old speeds, the next eight updates hang with a one-pixel horizontal stored speed, and X2 airborne horizontal input takes effect without the ground delay or turn pause. Complete movie parity remains pending.
