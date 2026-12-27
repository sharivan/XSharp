# Comparing world state in saved-start movies

Use [movie-world-state.json](movie-world-state.json) with the local captures
from the recording session. The manifest lists observations that agreed from
the initial state through the final input in the baseline run. It carries no
frame values and the engine never reads it.

The baseline covers 38 saved-start movies with 75,425 states. Across those
movies, 571 field timelines account for 974,045 comparisons. The fields vary
by recording. Every case checks stage, maximum health, heart tanks and armor.
The suite also checks other independently observed fields such as random
state, camera bounds, task clocks, charge state and weapon energy wherever
the whole timeline matched. For example, 22 recordings include the random
state, including `Penguin Stage.bk2`.

## Running the check

Run `tools/parity/run_movie_scene.py` against the local movies and captures
first. Use an unassisted run with its original report, launch metadata and
managed traces. Set the following variables before running the tests.

| Variable | Value |
| --- | --- |
| `XSHARP_PROGRESS_MOVIES` | Directory containing the original BK2 movies |
| `XSHARP_PROGRESS_CAPTURES` | Native capture directories separated by the OS path separator (`;` on Windows) |
| `XSHARP_WORLD_STATE_RUN` | Run directory containing `report.json` and the corresponding traces |

From the repository root in PowerShell, run

```powershell
Push-Location tools/parity
try {
    python -B -m unittest -v test_movie_world_state
} finally {
    Pop-Location
}
```

With the run variable unset, only the fixture and failure-path tests run.
The recorded test resolves the movie and native data through independent
receipts and rereads the streams. A missing value or a mismatch in a
protected field fails the check, even if the saved report lists a match.
Investigate the first discrepant observation before changing the scope.

The power-on movie has no starting savestate and needs a separate startup
check. Passing this suite leaves unlisted fields, actor behavior, graphics
and whole-scene certification to their respective checks.
