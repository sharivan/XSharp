# X2 Moth slope jumps progress

This opt-in check protects 24 player and scene metrics plus seven animation measurements on 569 consecutive states, including state zero and the result of every BK2 input. Passing leaves `wholeSceneParity` false and does not register a verified movie.

## Run locally

Use a Release build of LevelSmoke with matching LevelSandbox content and levels. Set the two source directories to the private BK2 collection and the folder containing the matching low-WRAM capture. Run from the checkout root in PowerShell.

```powershell
$movies = 'C:/Program Files/BizHawk/Movies'
$captures = Join-Path $env:TEMP 'xsharp-x23-dec13'
$movie = Join-Path $movies 'Moth Stage (slope jumps).bk2'
$run = Join-Path $env:TEMP ([guid]::NewGuid().ToString())
python -B tools/parity/run_movie_scene.py --movie $movie --output $run --original-ground-jumps --trace-x2-animation --captures $captures
if ($LASTEXITCODE) { throw 'Movie trace failed' }
python -B tools/parity/check_x2_moth_progress.py --movies $movies --run $run --captures $captures
if ($LASTEXITCODE) { throw 'Moth progress check failed' }
```

For an existing single or combined run, use the second command with the directory containing its `report.json` and compressed trace. The check is offline. The trace host receives the original movie and reads no comparison state, external holds or scripted input schedule. The runner reads native measurements only after playback ends.

The unittest suite also accepts `XSHARP_X2_MOTH_RUN`, `XSHARP_PROGRESS_MOVIES` and `XSHARP_PROGRESS_CAPTURES` set to these directories. Without the run variable, discovery runs the fixture-free checks and skips the private recording.

## Scope

The gate binds the BK2 and native stream to [the source inventory](movie-coverage.json). It checks the X2 CoreState launch at stage 01, checkpoint 0, the original jump policy, the three X2 profiles and original slots. It checks one engine tick per input, physical and effective keys, and foreground scroll on every frame. It validates the trace digest and recomputes every protected measurement against all 569 native records of 8,192 bytes. The host, asset and level digests identify the reported build.

* Movement covers position, controller velocity, health, active and raw state families, projected image and image timer.
* Scene fields cover foreground camera, current and requested bounds, RNG, stage, checkpoint, logic counter, brightness and the combined motion, camera, health and RNG check.
* Player resources cover invincibility timer, health capacity, lives, heart tanks, armor, sub-tanks, weapon ownership and energy.

The independent player animation script must report all 568 updates, three accepted shots and no restarts. The gate checks image, frame byte, countdown, flags, script cursor, cached frame and dispatch on all 569 states. A matching projected image alone cannot satisfy these checks. There is no independent transfer queue receipt for this recording.

The same pass checks 3,901 occupied slots in three actor pools. Each sample needs one active owner at the original address, the matching selector and type, and exact values for the covered fields. The check recomputes the samples from the native stream and the trace before comparing the totals with the report.

| Native pool | Samples | Covered comparisons |
| --- | ---: | --- |
| $0AE8 | 1,707 | All three fixed armor components per state, including position, image, attributes and submission flags |
| $0B48 | 807 | 477 Strike Chain segments with animation and hook ownership, plus 330 charging particles with stage and image |
| $1818 | 1,387 | 933 palette programs, 325 dash dust, 12 wall kick dust, 87 support and 30 dash spark samples, all with positions |

The gate checks palette phase on all 933 samples. Only the 888 phase-4 samples have a live instruction and timer. The three phase-0 and 42 phase-2 slots still contain bytes from the previous owner.

The comparison permits checkpoint changes when they agree with WRAM. It does not certify every controller substate, actor, graphics transfer, charge clock, weapon selection, import field or global. Keep traces and private source files outside the checkout.
