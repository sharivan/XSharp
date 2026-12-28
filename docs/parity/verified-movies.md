# Whole-movie verification

The [regression runner](../development/regression-testing.md) checks every
report in [verified-movies.json](verified-movies.json). An empty list means
zero certified movies. Keep partial or assisted comparisons out of the list.

## Independent entity inventory

Before deriving the five state digests, enumerate the original game's
entities from the captured pools and logical controllers at frame zero and
after each input. Use stable, unique identifiers, including invisible,
offscreen, pending and logical actors. Review the enumeration against the
game's slot layout and lifecycle. Deriving this list from XSharp, a visible
sprite list or the same filtered objects used to compute the entity digest
would hide shared omissions.

Store this inventory in `docs/parity/entity-inventories/<movieSha256>.json`.
The filename uses the lowercase SHA-256 of the complete BK2 file. This
synthetic example shows an invisible slot and a controller that retires
after input one.

```json
{
  "game": "x1",
  "movieSha256": "aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa",
  "inputs": 1,
  "frames": [
    {"frame": 0, "planes": ["BG1.low", "OBJ2", "BG1.high", "OBJ3"],
     "entities": ["slot42", "door-controller"],
     "nonSpatial": ["door-controller"], "nonAnimated": ["door-controller"],
     "noHealth": ["door-controller"]},
    {"frame": 1, "planes": ["BG1.low", "OBJ2", "BG1.high", "OBJ3"],
     "entities": ["slot42"]}
  ]
}
```

An empty list is valid when the original has no entities in that domain.
Preserve any meaningful inactive slot state under the reviewed mapping.
The verifier compares exact identity sets and then checks the full state
digest, including position, visibility and timers. Inventory order is
irrelevant to the identity comparison. The inventory pin covers the entire
parsed document, including the original order.
Use unique JSON field names throughout the registry, reports, inventories
and engine rows. Duplicate keys can conceal a second actor or an incomplete
mapping and fail verification.

For each frame, the optional lists `nonSpatial`, `nonAnimated`, `noHealth`
and `noTimers` identify entities that actually lack those properties.
Derive the lists independently from the native classes. Every listed ID
must occur exactly once in `entities`. An invisible sprite with an active
animation still needs the sequence, cell and clock. The door controller
above still needs its state and timers.

## Exact observations

Use one UTF-8 JSON object per line, starting at the imported state before
any input. Frame `n` follows exactly `n` input lines. Include only `frame`,
`complete`, `assisted`, `unmapped` and the five domains below. Put every
additional observation inside its appropriate domain so it enters the
digest. Use signed 16.16 integers for positions, bounds, stored velocities
and health. Y increases downwards as in `DemoFrame`. Scale 8-fractional-bit
values by 256 and reverse the native Y velocity sign where it is positive
upwards. Keep all engine low bits.

- `player` carries `position` and `velocity` as `[x,y]`, controller `state`,
  boolean `visible`, `health`, a `timers` map of named integer counters,
  and `animation` with `sequence` (ID or name), `frame` (sequence cell)
  and `timer` (remaining ticks). Preserve direction, substates, separate
  native pose clocks, control latches and every other mapped field.
- `entities` maps every census ID to the same actor fields. Use the
  literal string `"none"` only for the independently declared absences.
  `nonSpatial` requires both `position` and `velocity` to be `"none"`
  and `visible` to be false. `nonAnimated`, `noHealth` and `noTimers`
  apply to `animation`, `health` and `timers` respectively.
- `camera` includes `position`, `state`, `bounds` and `requestedBounds`
  in `[left,top,right,bottom]` order, follow `target` and `transition`.
- `layers` maps every plane, visible piece and background priority mask.
  Include the player and every entity, even on frames when nothing is drawn.
- `other` covers the integer `rng` state, `timing` including clock values,
  `level`, `triggers` and all remaining globals, events and pending changes.

Keep all state, including values of zero, on held and lagged frames.
Nulls, floats, blank strings, missing observations, extra rows and skipped
inputs fail verification. The field checks establish a minimum. Review
the semantic mapping and the source of the observations separately.

## Drawing order

Independently enumerate the enabled planes in each inventory frame. Derive
them from the original display registers and submitted graphics, including
planes with no visible pixels. The order in the inventory is immaterial.
On each side record the actual `stack` from back to front. Its order enters
the digest. The following synthetic `layers` object corresponds to frame zero.

```json
{
  "stack": ["BG1.low", "OBJ2", "BG1.high", "OBJ3"],
  "backgrounds": {"BG1": "bbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbbb"},
  "player": [{"plane": "OBJ2", "order": 5}],
  "entities": {"slot42": [], "door-controller": []}
}
```

Use planes `OBJ0` through `OBJ3` and `BG1` through `BG4` with suffix
`.low` or `.high` for tile priorities. Record pieces in stable order,
using the effective OAM overlap rank for `order` (nearest first, starting
at zero). Include every submitted piece of a composite actor. Empty lists
require an invisible owner. A high-priority sprite can still lose an
overlap with another sprite. Record the rank independently of the plane.

For each background hash the normalized priority mask with SHA-256.
Use one byte per pixel, 256 by 224 in row order from the top left,
0 for absent, 1 for low and 2 for high. Apply scrolling, transparency
and window clipping before overlap with other planes. Record additional
display states such as scanline changes inside the domain whenever the
simple stack would lose information. A WRAM flag or a single final image
cannot establish these observations. Leave incomplete movies unregistered.

## Preparing or migrating a report

1. Retain the reviewed movie, ROM revision, source capture and mapping.
   Generate the independent inventory and set the report's top-level
   `entityInventorySha256` to `verified_movies.digest(inventory)`, where
   `inventory` is the parsed JSON object. The existing `movieSha256` still
   identifies the raw BK2 bytes. The review manifest also needs `movie`
   (basename), `game`, `inputs`, `core`, uppercase `romSha1` and lowercase
   `originalSha256` of the exact external original JSONL bytes. Check the
   BK2 identity with `movie_identity.inspect_movie`. Keep the original
   capture, movie, binary states and controller log outside Git.
2. For every original frame and every engine JSON line, record `frame`,
   `complete`, `assisted` and `unmapped` from the corresponding observation.
   Only `complete: true`, `assisted: false` and `unmapped: []` qualify.
   Retain the same declarations at report level. Generate new observations
   if an old capture lacks this information. Never fill missing declarations
   with assumed success.
3. Preserve all five original digests and the corresponding engine objects
   for `player`, `entities`, `camera`, `layers` and `other`. The production adapter
   receives only the BK2 and an output path. It must run autonomously without
   reading the inventory, reference states or timing information.
4. Review the inventory source and coverage of all states before registering
   the report. Run `tools/Test-Regressions.ps1`. A matching inventory proves
   agreement with the recorded IDs. Review still determines whether the
   original census and each state mapping cover the game completely.

### Importing a reviewed original

Use `review_case` only after the independent census and a production
`tools/parity/run_<game>_full_scene.py` adapter exist. The manifest must
contain exactly the metadata and declarations above. Omit `frames` and any
success claim. An ordinary partial CSV, low-WRAM dump or diagnostic replay
lacks the required observations. Never use engine output as the source.

Run this from the repository root with `XSHARP_TEST_MOVIES` pointing at
the BK2 directory. The private review directory contains `review.json`
and `original.jsonl`. Use a fresh output directory for each replay.

```powershell
@'
import json, os, sys
from pathlib import Path
sys.path.insert(0, "tools/parity")
from verified_movies import review_case
work = Path(r"D:\evidence\review")
report = review_case(work / "review.json", work / "original.jsonl",
                     Path(os.environ["XSHARP_TEST_MOVIES"]), work / "replay")
with (work / "report.json").open("x", encoding="utf-8") as output:
    json.dump(report, output, indent=2)
'@ | python -B -
```

The helper validates every original observation, hashes the five domains,
runs the same fresh muted production replay as the registry and returns a
positive report only after exact agreement. It leaves registration to the
reviewer. Add the reviewed report under `docs/parity` and its repository
path to `verified-movies.json` in the same change. Duplicate movie hashes
cannot increase coverage.

The isolated verifier tests use synthetic data and require no ROM or emulator.

```powershell
python -B -m unittest discover -s tools/parity -p test_verified_movies.py -v
```
