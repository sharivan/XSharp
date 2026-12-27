# X1 movie progress checks

Run this opt-in check after producing unassisted LevelSmoke traces. It protects specific measured fields across three recordings. A passing result still has `wholeSceneParity: false`. Neither the simulation nor the verified movie registry reads this fixture.

## Inputs and replay

Use the original BK2 files named in [the fixture](x1-movie-progress.json) and their matching, complete low-WRAM captures. The source inventory pins each BK2 and the uncompressed native bytes by SHA-256. Each native state is 8,192 bytes starting at WRAM address zero. State zero precedes the first input.

| Movie | Stage and checkpoint | States | Original scene |
| --- | --- | ---: | --- |
| X1 Intro Stage (Jamminger area) | X1/00, 1 | 350 | Local capture for [Intro receipt 3](x1-intro/3.json) with `metadata.json` and `scene.bin` |
| Iceless | X1/07, 1 | 419 | `docs/parity/iceless/native/scene.bin.gz` |
| X Physics Collision Regresion in XSharp | X1/07, 0 | 1,150 | `docs/parity/x1-collision-regression/native-scene.bin.gz` |

From the checkout root on Windows, use a built Release LevelSmoke and matching LevelSandbox content and levels. Set the two local source directories first. Run the following PowerShell commands to produce new private traces and recheck them. All original measurements are read offline.

```powershell
$movies = 'C:/Program Files/BizHawk/Movies'
$intro = 'D:/private/intro14/3'
$root = Join-Path $env:TEMP ([guid]::NewGuid().ToString('N'))
$fixture = Get-Content -Raw -LiteralPath 'docs/parity/x1-movie-progress.json' | ConvertFrom-Json
$runs = @()
$check = @('--movies', $movies, '--captures', $intro)
foreach ($case in $fixture.cases) {
    $movie = Join-Path $movies $case.movie
    $run = Join-Path $root $case.movieSha256
    python -B tools/parity/run_movie_scene.py --movie $movie --output $run --trace-x1-transfers --captures $intro
    if ($LASTEXITCODE) { throw "Trace failed for $movie" }
    $runs += $run
    $check += @('--run', $run)
}
python -B tools/parity/check_x1_movie_progress.py @check
if ($LASTEXITCODE) { throw 'X1 movie progress check failed' }
```

To recheck existing traces, pass one `--run DIR` for each directory holding `report.json` and the matching `<movie stem>.jsonl.gz`. One combined run containing all three movies also works. Every case must occur exactly once. Keep the local `--movies` and `--captures` arguments. The offline command does not launch the game or emulator.

For unittest discovery, the local test is disabled until `XSHARP_PROGRESS_RUNS` is set. Its three environment variables use paths from the example above. Multiple run or capture directories use the system path separator.

```powershell
$env:XSHARP_PROGRESS_RUNS = $runs -join [IO.Path]::PathSeparator
$env:XSHARP_PROGRESS_MOVIES = $movies
$env:XSHARP_PROGRESS_CAPTURES = $intro
python -B -m unittest discover -s tools/parity -p test_check_x1_movie_progress.py
```

## What passing protects

The check reopens the BK2, native state stream and managed trace. It verifies frame order, input values, exact lengths, digests, diagnostic flags and original-slot X1 strict transfer settings. The three launch receipts must identify one host build and X1 asset package, with one level digest per stage. Freshly calculated measurements determine success. The receipt binds a run to its trace but its saved metric totals cannot make a test pass.

| Baseline | Frame fields equal / measured | Occupied slots | Pool and selector pairs | Actor fields equal / measured |
| --- | ---: | ---: | ---: | ---: |
| Intro | 12,950 / 12,950 | 941 | 8 | 7,880 / 7,880 |
| Iceless | 15,495 / 15,681 | 1,404 | 10 | 7,233 / 7,233 |
| Collision | 43,767 / 43,768 | 3,546 | 5 | 16,345 / 16,345 |

The frame totals include X1 dash facing and firing coverage from the current reader. Every state had matching player position, controller velocity, health, projected image and timer, controller family, foreground scroll, requested camera bounds, RNG, stage, checkpoint and several auxiliary clocks and resources. Totals include the combined motion, camera, health and RNG metric. These are comparisons of diagnostic fields, including projections, so they do not count independent bytes or rendered pixels.

Each `full` field must still match on every observation. The `equal` lists protect sparse matching spans. The optional `measured` lists preserve comparisons even where the old values differed. Indices are zero-based, inclusive and ordered. A prior difference may become equal. No difference is required. A newly matched frame cannot compensate for losing an old match elsewhere.

For frame fields, the indices refer to movie frames. For each actor pool and hexadecimal selector, indices refer to its occupied slots in ascending frame and WRAM address order. A native occupant requires one matching active or spawning managed owner, even for hidden or logical actors. Extra links to empty slots fail. Each actor field is checked at the corresponding frame and slot. JSON reports distinguish fields omitted by a selector or phase from observations explicitly scored unavailable.

The recorded differences were Iceless previous scroll on frames 230–317, facing on frame 189 and 97 raw controller-family differences, plus the effective collision-movie camera bounds at frame zero. Other fields have limited or absent coverage. For example the collision movie's event selector `00` exposed position on only two of its 1,060 occurrences. Hidden, logical and pending counts describe managed ownership. They do not establish native visibility for every actor. Unlinked managed entities, inactive slot bytes, unprojected actor state, remaining global state and completeness of the initial import remain outside this guarantee. Review any fixture expansion against independent native captures.
