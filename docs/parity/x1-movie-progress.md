# X1 movie progress checks

Run this opt-in check after producing unassisted LevelSmoke traces. It protects specific measured fields across four recordings. A passing result still has `wholeSceneParity: false`. Neither the simulation nor the verified movie registry reads this fixture.

## Inputs and replay

Use the original BK2 files named in [the fixture](x1-movie-progress.json) and their matching, complete low-WRAM captures. The source inventory pins each BK2 and the uncompressed native bytes by SHA-256. Each native state is 8,192 bytes starting at WRAM address zero. State zero precedes the first input.

| Movie | Stage and checkpoint | States | Original scene |
| --- | --- | ---: | --- |
| X1 Intro Stage (ultil second Bee Blade) | X1/00, 0 | 704 | Local capture for [Intro receipt 1](x1-intro/1.json) with `metadata.json` and `scene.bin` |
| X1 Intro Stage (Jamminger area) | X1/00, 1 | 350 | Local capture for [Intro receipt 3](x1-intro/3.json) with `metadata.json` and `scene.bin` |
| Iceless | X1/07, 1 | 419 | `docs/parity/iceless/native/scene.bin.gz` |
| X Physics Collision Regresion in XSharp | X1/07, 0 | 1,150 | `docs/parity/x1-collision-regression/native-scene.bin.gz` |

From the checkout root on Windows, use a built Release LevelSmoke and matching LevelSandbox content and levels. Set the movie folder and both Intro capture directories first. Run the following PowerShell commands to produce new private traces and recheck them. All original measurements are read offline.

```powershell
$movies = 'C:/Program Files/BizHawk/Movies'
$intro = @('D:/private/intro14/1', 'D:/private/intro14/3')
$captureArgs = @()
foreach ($folder in $intro) { $captureArgs += @('--captures', $folder) }
$root = Join-Path $env:TEMP ([guid]::NewGuid().ToString('N'))
$fixture = Get-Content -Raw -LiteralPath 'docs/parity/x1-movie-progress.json' | ConvertFrom-Json
$runs = @()
$check = @('--movies', $movies) + $captureArgs
foreach ($case in $fixture.cases) {
    $movie = Join-Path $movies $case.movie
    $run = Join-Path $root $case.movieSha256
    python -B tools/parity/run_movie_scene.py --movie $movie --output $run --trace-x1-transfers @captureArgs
    if ($LASTEXITCODE) { throw "Trace failed for $movie" }
    $runs += $run
    $check += @('--run', $run)
}
python -B tools/parity/check_x1_movie_progress.py @check
if ($LASTEXITCODE) { throw 'X1 movie progress check failed' }
```

To recheck existing traces, pass one `--run DIR` for each directory holding `report.json` and the matching `<movie stem>.jsonl.gz`. One combined run containing all four movies also works. Every case must occur exactly once. Keep the local `--movies` and `--captures` arguments. The offline command does not launch the game or emulator.

For unittest discovery, the local test is disabled until `XSHARP_PROGRESS_RUNS` is set. Its three environment variables use paths from the example above. Multiple run or capture directories use the system path separator.

```powershell
$env:XSHARP_PROGRESS_RUNS = $runs -join [IO.Path]::PathSeparator
$env:XSHARP_PROGRESS_MOVIES = $movies
$env:XSHARP_PROGRESS_CAPTURES = $intro -join [IO.Path]::PathSeparator
python -B -m unittest discover -s tools/parity -p test_check_x1_movie_progress.py
```

## What passing protects

The check reopens all four BK2s, native state streams and managed traces. It compares the BK2 identity against both the source inventory and the run receipt. It verifies frame order, input values, exact lengths and digests, diagnostic flags, strict X1 profiles, original slot allocation, transfer timing, and the starting stage and checkpoint. All launches must identify one host build and X1 asset package, with one level digest per stage. The receipt binds a run to its trace. Fresh comparisons determine success independently of the saved metric totals.

| Baseline | Frame fields equal / measured | Slots with matching selector / occupied | Pool and selector pairs with field coverage | Actor fields equal / measured |
| --- | ---: | ---: | ---: | ---: |
| Jamminger | 13,024 / 13,024 | 941 / 941 | 8 | 10,446 / 10,446 |
| Iceless | 16,173 / 16,173 | 1,404 / 1,404 | 10 | 8,089 / 8,089 |
| Collision | 43,768 / 43,768 | 3,546 / 3,546 | 5 | 18,645 / 18,645 |
| Second Bee | 26,374 / 26,374 | 3,958 / 3,958 | 16 | 28,401 / 28,401 |

All 2,623 states had matching player position, controller velocity, health, projected image and timer, controller family, facing, buster firing state, foreground scroll, requested and effective camera bounds, RNG, stage and checkpoint. The collision check includes effective bounds at frame zero. Iceless includes facing at frame 189 and wall side on frames 124–129. The second Bee recording includes the action timer on frames 527–529 and 609–614. Frame totals include the combined motion, camera, health and RNG metric. Diagnostic projections can overlap and do not establish rendered pixel equality.

Each `full` field must still match on every observation. The `equal` lists protect sparse matching spans. The optional `measured` lists preserve comparisons even where the old values differed. Indices are zero-based, inclusive and ordered. A prior difference may become equal. No difference is required. A newly matched frame cannot compensate for losing an old match elsewhere.

Frame field indices are movie frames. Each actor pool and hexadecimal selector has its own indices in ascending frame and occupied WRAM address order. Every entry in `actors` requires one active or spawning managed owner with the exact address and selector, including hidden and logical actors. Each actor field is checked at the corresponding frame and slot. For example, event selector `00` exposes position on just two of its 1,060 occurrences in Collision and two of 806 in Second Bee. The report separates omitted fields from explicit unavailable observations.

## Second Bee actor coverage

The Second Bee totals include 758 occupied slots and 6,993 matching fields for the following five selectors. Each occurrence must retain the recorded managed `owner` type, unique active address and independent [X1 selector mapping](../../tools/parity/movie_scene_actors_x1.py). An owner of the right type with an unknown selector fails.

| Pool and selector | Managed type | Occupied slots | Matching fields | Coverage |
| --- | --- | ---: | ---: | --- |
| `child/0D` | `BeeBladerShot` | 542 | 4,283 | Seven fields on every observation plus 489 images |
| `item/08` | `BeeBladerDeck` | 57 | 511 | Seven fields on every observation plus gravity and image on occurrences 1–56 |
| `event/1B` | `X1ForegroundEdit` | 3 | 15 | Lifecycle, phase, position, mode and patch |
| `effect/22` | `HighwayCollapseEffect` | 110 | 1,540 | Fourteen fields per observation including palette |
| `effect/25` | `HighwayImpactDebris` | 46 | 644 | Fourteen fields per observation including animation frame |

The shot and deck comparisons include position, stored velocity, health, phase, lifecycle and visibility. The source mapping excludes images during reservation. Both effect selectors include animation cursor, flags, image and timer.

## Scope and remaining gaps

All 9,849 occupied observations require a unique managed owner at the native address with a matching dispatcher selector. This includes the foreground edits at WRAM `$1D38` on frames 659, 660 and 685 of Second Bee. The [independent census](x1-native-census.md) also records changes to inactive storage. The progress check covers 99,339 frame fields and 65,581 actor fields. It includes the shot animation cursor and flags, Jamminger facing during active updates, and both the saved scroll and raw player controller on every Iceless frame.

The four recordings remain outside the verified collection. Address and selector alone cannot establish uninterrupted identity between samples. Exact ownership of other logical controllers, inactive state, unmapped actor fields, global state and complete savestate import still require independent review.
