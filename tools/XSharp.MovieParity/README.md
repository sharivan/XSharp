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

`comparison.csv` stores the original and engine observables, signed differences, original state/substate, engine state, contacts and camera diagnostics. Frame `n` follows zero-based BK2 input row `n-1`; frame zero is the aligned state. Positions and speeds use 8 fractional bits, with original VY positive upward. Extra precision in the engine is retained in separate residue columns and also causes a mismatch. Original and engine animation/state IDs are diagnostic only and are not numerically equated.

`report.json` records the first observable/position/velocity difference, exact-state counts, maximum positional errors and provenance. Exit codes: 0 = compared player observables match; 2 = completed with differences; 1 = invalid inputs or execution failure. Every input must advance the engine by exactly one simulation tick.

## Initial baseline

The first complete execution is preserved in `docs/parity/gap-jumps-baseline.json`. It executed all 4,186 inputs. The first mismatch was stored horizontal velocity at movie frame 71, the walking-animation transition. The first position mismatch was frame 80, where ground-jump preparation incorrectly continued a dash's horizontal displacement. The original remained stationary on that update; the engine advanced by 885/256 pixels. Later differences accumulate from these initial mismatches, so they cannot independently establish the cause of a later failed ladder-gap jump.

The BK2 reader, immutable movie data and input-session implementation were reused from the existing `feature/demos` work. They do not initialize devices. This does not import the complete recorder/controller/shortcut feature or imply that native SNES save states can be restored by XSharp.
