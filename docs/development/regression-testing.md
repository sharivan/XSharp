# Regression protection across the engine and tools

Validated behavior must remain repeatable through automated checks, including
work validated before this policy and future changes. A historical screenshot,
manual playthrough, passing unrelated test, or generated inventory is not proof
that the behavior has automated protection. Gaps remain explicitly open until
an assertion exercises the actual behavior.

The dispatcher self-tests bound each temporary PowerShell process to 60
seconds by default. On a shared host the mock packaged run can exceed this
limit while visiting all the probes. Set `XSHARP_VALIDATION_PWSH_TIMEOUT_SECONDS`
to a positive whole number of seconds for these child processes (for example
300). This changes neither the selected phases nor the actual engine tests.

## Choose a validation scope

1. During an edit, use `-TestFilter` to reproduce the discrepancy and verify the fix.
   This runs one managed project in Release with incremental dependency checks and
   muted playback. The default project is `XSharp.Tests`. A filter matching zero
   tests fails. The output directory keeps `filter.txt`, a focused phase name,
   TRX results and per-phase wall time in milliseconds (`elapsedMs`).
2. At a feature boundary, widen the filter to the whole affected subsystem and
   its dependencies. Include the applicable level smoke tests and movie checks.
   Use the same reviewed captures across runs. Run independent checks in parallel
   when their build directories, devices and output paths do not conflict.
3. Before merging a batch into `master`, run the full checks below. Leave both
   selection parameters out. The full run discovers all test projects and
   includes the verified movie registry. Record any unavailable fixtures.

For example, these commands check a single physics class, then a wider group
of related stage effect tests. Each is a partial run.

```powershell
./tools/Test-Regressions.ps1 -NoRestore -TestProject XSharp.Physics.Tests -TestFilter 'FullyQualifiedName~ObliqueLaunchTests'
./tools/Test-Regressions.ps1 -NoRestore -TestFilter 'FullyQualifiedName~StageEffectArt|FullyQualifiedName~Lift|FullyQualifiedName~CurrentParticle|FullyQualifiedName~Magnetic'
```

## Run the repository checks

From the repository root on Windows, with .NET 9, Python and restored packages:

```powershell
python -m pip install -r tools/requirements-test.txt
pwsh -NoProfile -File tools/Test-Regressions.ps1 -NoRestore
```

Omit `-NoRestore` when restoring dependencies is required. Each execution creates
a new directory below `%TEMP%/XSharp-regressions`, prints its path and retains
phase logs, TRX results and `phases.json`. It stops at the first failed phase.
The inventory checks also protect review invalidation and platform-independent
text identities before the managed test phases start.
It discovers every project declaring `IsTestProject=true`, rather than assuming
that `XSharp.Tests` is the entire test suite. It also runs Python tests for
extraction/distribution, parity tooling, level processing and BizHawk tools.
Lua tool checks require `lupa` but do not launch an emulator.
The weapon HUD check compares the complete PNG byte streams. Install the
pinned `zlib-ng` wheel in the same Python environment as the test runner.
Different encoders can preserve every pixel and still change the IDAT chunk.

Supported ROMs in the ignored `XSharp/Assets/ROMs` directory are selected for
source-backed tests when explicit `XSHARP_TEST_ROM_X1`, `XSHARP_TEST_ROM_X2` or
`XSHARP_TEST_ROM_X3` paths have not been supplied. Tests retain revision/hash
checks; a ROM's mere presence is not proof of original-game parity.

The runner enables complete native-file decoding if the ignored
`XSharp/Assets/Sounds/Native` collection exists. Muted/silent device tests are
enabled by default; set `XSHARP_TEST_AUDIO_DEVICE=0` to opt out on a machine
without an audio device. Explicit environment paths take precedence and the
runner restores the process environment afterward. Missing external fixtures
are reported as unavailable coverage, not as passes.

The muted `--penguin-native-audio` save checks use the regular sound channel
and stop only its output worker before serializing the finite storm and
breath cues. The logical stream stays active. On restore the test requires
the original source, active stream and a restarted output worker. A slow
save can otherwise outlast the clip before the serializer reaches the
channel. This fixture checks continuation, not real-time playback duration.

### Selecting local recordings

The managed BK2 import test discovers the two USA X1 revisions and the
USA X2 and X3 recordings by the SHA1 in each movie header. In the shared
`XSHARP_TEST_MOVIES` directory, other consoles, other ROMs and XSharp
snapshots are excluded. A malformed SNES identifier or an unreadable archive
still goes through validation. Recognized movies must pass their input and
initial-state checks, even when renamed. These are separate from the
individual named fixtures used for gameplay and rendering checks.

Set `XSHARP_TEST_BIZHAWK_MOVIES` for strict validation of **every** BK2 in a
dedicated directory. That directory must contain at least one recording.
`XSHARP_TEST_PENGUIN_BEGIN` can override the
individual file used for the console playback and stage opening tests.
The [Kuwanger wall replay](../parity/x1-collision-regression/README.md)
uses `XSHARP_TEST_X1_WALL_MOVIE` or the named BK2 in the selected corpus.
An explicit file must exist and match the retained input and state evidence.
If the named movie is absent during discovery, the runner records the missing
external file and the terrain tests use the archived button rows.
When present, the full suite also runs `x1-wall-production` through
`playdemo ... partial`. The muted host restores the BK2 start and consumes
its own inputs. The audit checks all 1,150 samples including facing,
locomotion, HP, RNG, both camera positions and the occupied elevator.
Other actors, animations and effects are still outside this contract.
For the [X1 Snes9x adapter](../parity/x1-snes9x-start/README.md), set
`XSHARP_TEST_X1_SNES9X_CAPTURE` to the paired `camera-normal` capture.
The external test compares eleven compressed states against independent
WRAM dumps. Synthetic layout and rejection checks always run.

The runner reports missing fixtures and restores all derived environment
variables after focused and complete runs, including on failure.

When paired traces are present, `XSHARP_TEST_X1_INTRO_VIDEO` supplies
clips 2 and 3 for the falling floor and Jamminger comparisons.
`XSHARP_TEST_X2_CAPTURES` supplies the two Moth opening folders and
`XSHARP_TEST_X3_CAPTURES` supplies the Catfish opening folder. Each
opening needs its source movie and scene memory. Individual paths such as
`XSHARP_TEST_X3_OPENING` take priority.

For partial regression checks, `tools/Test-Regressions.ps1` first looks for
`XSHARP_TEST_X2_MOVIES` and `XSHARP_TEST_X3_MOVIES` respectively. Each
unset variable falls back to `XSHARP_TEST_MOVIES`, then to the BizHawk
Movies directory under Program Files. The runner resolves these paths
before starting the managed tests and restores the environment on exit.

A missing folder or movie is reported as skipped. The managed movie
fixtures need their complete set for each game. With an incomplete set,
those checks use synthetic data and the separate LevelSmoke runs still
consume each available recording. The Catfish opening requires
`XSHARP_TEST_X3_OPENING` in addition to any BK2-only checks. Its three
profiles and the four X3 palette checks each run once per suite.

Set `XSHARP_TEST_X2_CF0` to the parent of the `normal` and `paused`
[CF-0 controller runs](../parity/cloud-reviews/x2-mechaniloid.md#repeat-the-check).
The offline checks cover the two hatch entrances, the arm order, debris
and departure. The private test checks every image and domain hash.
Set `XSHARP_TEST_X3_TUNNEL` to the directory with the paired `normal`
and `paused` private [Tunnel Rhino runs](../parity/cloud-reviews/tunnel-rhino/README.md)
to compare the captured video and memory domains. The input, reference
receipt, priority rules and failure cases are checked without a ROM.
For the 24 Hell Crusher poses, set `XSHARP_TEST_CRUSHER_POSES` to the parent
of `hcParts1`, `hcParts2`, `hcUp1` and `hcUp2` and supply `XSHARP_TEST_ROM_X3`.
The [pose references](../parity/cloud-reviews/tunnel-rhino/README.md#hell-crusher-assemblies)
list the branch inputs and frame format.

## Complete BizHawk movie parity

A movie qualifies only when **every** state agrees exactly from frame zero
(including the imported initial state) through the last input. This covers X's
position and state, all entities by stable identity including invisible actors,
logical controllers, effects and pending spawns/removals, the camera and every
other state. Include subpixels, velocities, timers, animation, health, camera
position, bounds, pending destinations, follow target, transitions, RNG,
triggers, level changes and timing. Unmapped or unobserved state means incomplete
coverage. A partial checkpoint import, supplied original clock, tolerances,
missing frame, or reference-driven correction cannot qualify.

The mandatory `verified-movies` phase of `tools/Test-Regressions.ps1` checks
`docs/parity/verified-movies.json` against all JSON evidence in `docs` using
`fullSceneParityPassed`, `wholeSceneParity` and `automaticWholeSceneParity`.
Register **every** newly proven movie with its reviewed report in the same
change. Unregistered positive evidence, missing reports, missing or changed
movies and incomplete comparisons fail the phase. The list starts empty.
Zero certified movies is zero coverage. Partial checks run separately.

1. Review the original capture, exact ROM revision, movie SHA-256 and complete
   state mapping. Store the reference path relative to the repository in
   `references`. Keep user BK2s external under `XSHARP_TEST_MOVIES` (defaults
   to the BizHawk Movies folder). Never derive expected hashes from XSharp.
2. A report declares `game` (x1/x2/x3), `movie`, lowercase `movieSha256`,
   `inputs`, `complete: true`, `assisted: false`, `unmapped: []`,
   `fullSceneParityPassed: true` and an ordered `frames` array containing
   `frame` and four SHA-256 digests per frame. Generate these with
   `verified_movies.digest` from canonical original states using exact integers.
3. Supply the corresponding `tools/parity/run_<game>_full_scene.py` adapter
   with the first approved case for each game. It must build and run the current
   production engine muted from channel creation using only `--movie` as input
   and write JSON lines to the new file named by `--output`. Each row contains
   `frame`, `complete`, `assisted` and the four actual objects `player`,
   `entities`, `camera`, `other`. All actors and the camera carry `position`
   and `state`. Empty containers, blank strings and null values are invalid
   for either field. A numeric zero is valid. The camera also has `bounds`,
   `requestedBounds`, `target` and `transition`. Use explicit absent states
   where applicable.
4. Rerun the suite. It compares every domain and stops each failed comparison
   at its first mismatch. The runner verifies the recorded domains, ordering
   and length. Review of each adapter's semantic coverage remains essential.

### Partial timeline checks for saved starts

The [timeline fixture](../parity/movie-timeline-progress.json) names fields
that matched the original from sample zero through the last input in 22
recordings. It covers 31,592 states and 131,542 field comparisons. Eighteen
cases include position, stored velocity, camera, controller family, image
and image timer together. The others protect only their listed fields.
The scope test checks every recording by movie hash against the
[native WRAM receipts](../parity/movie-wram-receipts.json), including the
sample count and scene digest. The simulator receives no timeline fixture,
expected coordinates or timing corrections.

The Gator Capsule check protects all 7,396 camera samples. The separate
player fields still have gaps, including the image timer at 176 and 1753.

The new six-field routes include `Catfish Stage (heart tank)` (482 states),
`Catfish Stage (neons to heart tank)` (702) and `Penguin Stage (capsule)`
(1,610). The cars before Vile add 490 states. The action check follows
the controller that runs the input, including the X3 air handlers and
heart acquisition. These fields must agree even at the first and last
observations.

The six-field checks include `Penguin Stage (entering the cave)` (2,839
states), `Penguin Stage (post capsule)` (733), `Penguin Stage (ride armor)`
(605), `Penguin Stage` (2,745) and `Tornado Fang` (2,036). In the two
X1 ride armor sequences, the checker verifies the linked pilot's atlas
frame and reads the timer from its script while X is mounted. The
controller family tracks the active dispatcher. The separate
`rawStateFamily` measurement can differ while the vehicle handles input.
RNG and other scene fields can also differ.

Use a separate output directory for each build. Supply the BK2 directory
as `XSHARP_PROGRESS_MOVIES`, the output of LevelSmoke as `XSHARP_TIMELINE_RUN`
and one or more capture roots in `XSHARP_PROGRESS_CAPTURES`, separated by
the platform path separator. Generate the diagnostic with
`tools/parity/run_movie_scene.py` and the options `--trace-x1-transfers`,
`--trace-x2-animation` and `--original-ground-jumps`. The checker requires
a complete run of the listed cases. Other recordings may still be under
investigation. Preserve their failures in the diagnostic report.

For a run that covers every saved start, check both the timeline and
[world fields](../parity/movie-world-state.json) in one pass per recording.
Use the same run and capture roots for both scopes.

```powershell
$captureArgs = foreach ($folder in $env:XSHARP_PROGRESS_CAPTURES.Split([IO.Path]::PathSeparator)) {
    if ($folder) { '--captures', $folder }
}
python -B tools/parity/check_movie_world_state.py --with-timelines `
    --movies $env:XSHARP_PROGRESS_MOVIES --run $env:XSHARP_TIMELINE_RUN @captureArgs
```

The command checks the union of requested fields and keeps all timeline
actor observations. It reports each scope separately, so their state counts
overlap. Only matching identities, launch settings and reference digests
can share a pass. Each invocation reads the inputs, trace and native capture
again. Omit `--with-timelines` for a world-only pass.

The [actor fixture](../parity/movie-timeline-actors.json) extends this check
to Kuwanger elevator, Moth slope jumps, the cars before Vile and the Intro
Jamminger area. Each observation links a native slot to one object, including
hidden and logical owners, and distinguishes a pending spawn. The check reads
slot occupancy from the original capture, verifies ownership across slot reuse
and requires the listed fields at each occurrence. It reports newly observed
fields separately.

| Recording | States | Occupied slot observations | Equal fields | Hidden | Logical | Pending |
| --- | ---: | ---: | ---: | ---: | ---: | ---: |
| Kuwanger elevator | 1,574 | 4,594 | 45,651 | 296 | 1,073 | 11 |
| Moth slope jumps | 569 | 5,767 | 53,078 | 145 | 3,657 | 13 |
| Intro cars before Vile | 490 | 4,696 | 33,060 | 940 | 980 | 2 |
| Intro Jamminger area | 350 | 941 | 10,446 | 2 | 431 | 6 |

The [actor pool check](../../tools/parity/check_movie_actor_pools.py)
also runs independently of player and camera matches. Its
[fixture](../parity/movie-actor-pools.json) covers 6,866 states and 25,412
occupied slots. The named pools must retain all their observed links and
208,291 equal fields in total. A pool outside the table can still diverge.
The checker reports those gaps separately.

| Recording | Checked pools | States | Occupied slots | Equal fields |
| --- | --- | ---: | ---: | ---: |
| Intro Vile | All native pools tracked by the comparison | 3,108 | 14,747 | 122,377 |
| Catfish heart tank | weapon | 482 | 18 | 176 |
| Catfish neons to heart tank | enemy, projectile, stage | 702 | 417 | 3,363 |
| Penguin ride armor | enemy, shot, event | 605 | 3,875 | 34,813 |
| Moth begin with burner | event | 798 | 1,571 | 4,312 |
| Intro TAScar | enemy | 1,171 | 4,784 | 43,250 |

The Jamminger area has five pending enemy reservations. Each checks ownership,
position and lifecycle before the 210 initialized observations can check motion
and the animation script. TAScar starts with the same two active Jammingers
that end the previous recording. The enemy pool check covers both at sample
zero and all 422 later observations. The simulator starts each recording
independently.

At TAScar sample 930 the logical carrier has a slot before its first
comparable controller fields. The checker requires ownership at that
occurrence and reports it under `linkOnly`. This adds no field credit.
At sample 1017 the Road Attacker and its body must both be hidden. The
checker also requires each visibility field to be present and equal to
the native value. The TAScar total includes both checks. Additional fields
from later diagnostics are reported separately.

Set `XSHARP_ACTOR_POOLS_RUN` to the run directory and use the same
`XSHARP_PROGRESS_MOVIES` and `XSHARP_PROGRESS_CAPTURES` settings, including
the Vile and TAScar captures. Run the following from the repository root.

```powershell
python -B -m unittest discover -s tools/parity -p test_movie_actor_pools.py -v
```

Pending observations can also be hidden or logical. These counts exclude
unclaimed managed objects with no native slot, inactive slot memory and
fields outside the recorded masks. All of these checks cover partial state.

Run this command from the repository root after producing the traces.

```powershell
python -B -m unittest discover -s tools/parity -p test_movie_timelines.py -v
```

With the run configured, the test reopens every selected trace and its
original capture. Changed identities, altered lengths, assisted frames,
missing measurements and unequal values fail the corresponding check.
Without the local run, only synthetic checks and the committed inventory
are tested. Full-scene verification remains a separate requirement.

## Packaged enemy encounters

The graphics fixture exercises the existing Sandbox assemblies with audio
output muted. The `native-event-<actor>-slots-<mode>.log` checks visit GunVolt
in X1/00 and Aclanda in X2/02 with original slots enabled and disabled. A
camera exit rearms the placement. Direct removal must survive a snapshot
round trip and another camera entry. Each check verifies mute after every
update and after restoration, unchanged caches and no runtime ROM access.

The encounter checks write `enemy-<game>-<stage>-<case>.log` files.
The X2 checks exercise both Pararoid S-38 entrances from Morph Moth
checkpoint 1, the Cannon Driver body, both projectiles and the idle
introductory deployment at checkpoint 0, and Slidame in stages 00 and 09.
The X3 checks exercise an independently placed Trapper and its cached
alarm in stages 05 and 12. The runner selects the matching buster for
each case and restores the caller's environment, even after failure.

These are controlled encounter tests. The camera passes through the
activation band before approaching an arena. The test locations do not
establish a continuous playthrough or a movie parity result.

## Real MP3 regression fixtures

The synthetic MPEG reservoir wrap tests always run, without ROMs or encoders.
For real-file checks, extract a short looping track and a long duration-capped
track using the existing console tool. The long track exposed an upstream
decoder defect that omitted an entire 1152-sample MPEG frame.

```powershell
dotnet build AudioExtractor
dotnet AudioExtractor/bin/Debug/net9.0/XSharp.Tools.Audio.dll `
  --rom XSharp/Assets/ROMs/ShittyDash.mmx `
  --core "$env:LOCALAPPDATA/XSharp/AudioExtractor/core/snes9x_libretro.dll" `
  --ffmpeg "$env:LOCALAPPDATA/XSharp/AudioExtractor/ffmpeg/ffmpeg-9.0.2-essentials_build/bin/ffmpeg.exe" `
  --output "$env:LOCALAPPDATA/XSharp/Tests/NativeMp3/X1-regression-v1" `
  --music --format mp3 --ids 17,39 --seconds 120
```

The output directory must be absent; explicit compatible core/encoder paths may
be substituted. No audio is played and the regenerable files stay outside Git.
The runner discovers this manifest automatically. A different location can be
provided through `XSHARP_TEST_NATIVE_MP3_MANIFEST`. Validation checks actual
decoded length for both entries, natural EOF for the capped entry and exact
PCM loop reads for the entry with a native loop. Lossy MP3 is not compared
bit-for-bit against the lossless waveform. The source fork and its narrow fix
are documented in `ThirdParty/NLayer/README.md`.

## Original-game regression references

With the LevelSmoke host and the three game packages, the X2/01 phases
exercise both [Bubble Splash](../parity/x2-bubble-splash/README.md)
and [Speed Burner](../parity/x2-speed-burner/README.md) with the original
slot limit enabled and disabled. The weapons share the large $31 vapor
effect. The managed tests also cover the last available entity slot with
a new or existing pool. These are controller and packaged-level checks.

The strict X1 clips preserve reviewed source receipts, original controller
states/animation transitions, stored velocities, subpixel position and imported
collision geometry. This includes wall stops from the user's Kuwanger movie,
not merely a test of whether a sprite eventually stops moving.

For the [X1 Intro partial comparison](../parity/x1-intro/README.md), set
`XSHARP_TEST_X1_INTRO_CAPTURES` to the seven local capture directories'
parent. Also set `XSHARP_TEST_X1_BEE_PRESENTATION` to a folder containing
normal-speed captures `0` and `1` with the documented screenshot windows.
The additional phase checks both Bee Blader entrances using the managed
render submissions from the paced traces. It never launches an emulator.
A missing external fixture is reported as skipped. A different pixel
receipt fails the phase. This partial comparison does not qualify either
movie for the verified registry.

The runner also recognizes the paired capture tree used by the render tests.
Set `XSHARP_TEST_X1_INTRO_VIDEO` to its root. The presentation audit uses
`0/normal` and `1/normal`, while the frame-advance comparison uses
`1/normal` and `1/stepped`. A dedicated path overrides the corresponding
pair. Missing normal-speed captures never fall back to stepped images.

Set `XSHARP_TEST_X1_FRAME_ADVANCE` to the parent of the `normal` and
`stepped` directories from the [second Bee Blader capture experiment](../parity/x1-intro/README.md#frame-advance-and-visual-references).
This independent offline check compares all 704 images, frame traces and
memory samples between the two playback modes and against the recorded
digests. Elapsed time may vary. It does not test XSharp gameplay.

For the two additional frame-advance comparisons, keep
`XSHARP_TEST_X1_INTRO_CAPTURES` configured with the original numbered
directories, including their sparse PNGs. The Python suite takes
`XSHARP_TEST_X1_FALLING_FLOOR_VIDEO` and `XSHARP_TEST_X1_JAMMINGER_VIDEO`
independently. Each points to the parent of that movie's `normal` and
`stepped` directories. The latter test also checks when the color changes
reach the framebuffer. With `XSHARP_TEST_ROM_X1_REV1` and the numbered
captures, the suite checks the invisible color controller across all
seven movies even if the PNG sequences are unavailable.

For a full visual capture audit, set `XSHARP_TEST_X1_INTRO_VIDEO` to
a directory with subdirectories `0` through `6`. Each contains `normal`
and `stepped` from the same BK2. Set `XSHARP_TEST_X1_INTRO_CAPTURES`
to the corresponding numbered legacy captures. Run
`python -B -m unittest discover -s tools/parity -p test_x1_intro_video.py`.
The small receipt test runs even without those external files. Only the
full capture test reads all PNGs and memory digests.

Run `python -B -m unittest discover -s tools/parity -p test_x1_intro_opening_pixels.py`
with the same video directory to check the [READY region](../parity/x1-intro/stage-opening.md)
and [Crusher entry, destruction and overlapping HP drops](../parity/x1-intro/crusher-visibility.md).
The continuous comparison also checks the order of the overlapping
sprites, active walking poses and their remaining ticks, and visible
and hidden [hurt pulse records](../parity/x1-intro/intro-pulse.md).
Run `python -B -m unittest discover -s tools/parity -p test_x1_bomb_pixels.py`
for the [Bomb Been wing and screen edge](../parity/x1-intro/bomb-been.md).
These image tests project the existing atlases onto the normal-speed
reference. Their results apply only to the sampled poses and regions.
The Direct3D 11 and OpenGL tests in `CameraPresentationProductionTests` need
`XSHARP_TEST_GRAPHICS_HOST` and `XSHARP_TEST_X1_INTRO_CAPTURES`. They compare
the rendered region against that reference digest on updates 104 through 234.
The partial replay also checks the load and READY controller from the initial
state through update 233 before evaluating the gameplay counters.

The same Intro video directory enables
`python -B -m unittest discover -s tools/parity -p test_x1_intro_portrait_pixels.py`.
This compares the existing atlas crops with the next displayed sample
for every visible portrait in the normal Vile capture.

The [Intro presentation checks](../parity/x1-intro/README.md#presentation-checks-on-the-seven-clips)
use the same video, low WRAM and Rev 1 ROM directories. Run
`python -B -m unittest discover -s tools/parity -p "test_x1_intro_*.py"`
for the air scripts, semi-charge assemblies, clear atlas samples and
earlier Intro checks. The Road Attacker and smoke tests are included in
the full parity suite. Rebuild the replay host before regenerating the
slot report, which now checks projectile ownership and actual semi-charge
draws as well as the air and traffic controllers.

Set `XSHARP_TEST_X1_INTRO_REPLAY` to the new `transfers0` directory
when running the full Python suite to check Road Attacker submissions.
The [passing cars](../parity/x1-intro/highway-cars.md),
[Road Attacker chassis](../parity/x1-intro/road-chassis.md),
[Vile poses](../parity/x1-intro/vile-poses.md) and
[player transitions](../parity/x1-intro/player-request.md) have separate
regressions in `tools/parity`. Set `XSHARP_TEST_ROM_X1` to the pinned
USA source for `X1HighwayCarTests` to compare regenerated and embedded
assets. The replay checks use the Rev 1 captures.

For the historical illustrations, set `XSHARP_TEST_X1_HISTORICAL_VIDEO`
to the parent of `iceless` and `penguin-stage-begin`. Capture each original
movie twice with `tools/parity/capture_x1_ride_armor_movie.py --audit-frames`.
Use the `normal` subfolder for the default run and `stepped` for the
`--frame-advance` run. Then run
`python -B -m unittest discover -s tools/parity -p test_x1_historical_video.py`.
It checks the four memory domains and each PNG against both playback
modes, then locates every occurrence of each archived image without
shifting the input or state trace.

When `Iceless.bk2` is present under `%ProgramFiles%/BizHawk/Movies` (or
`XSHARP_TEST_MOVIES`), the runner additionally executes the muted production
engine using the retained original trace and the imported level. No emulator,
ROM playback, source-assisted cadence or per-frame correction is involved.
The [saved-state regression](../parity/iceless/landing-fix/README.md#saved-state-playback-december-24)
checks full motion, HP, capacity, RNG and both cameras across the initial
state and all 418 inputs. It checks the platform carry at 319, both cannon
shots, 160 heart samples and 217 small-effect samples. The movie remains
a partial comparison until the whole scene can be verified.

When `Penguin Stage (begin).bk2` is available in the same movie directory, the
runner tests `playdemo ... partial` from row zero through input 991. The
READY adapter checks motion, camera, HP and RNG. It also checks teleport,
landing, stand and walk poses by reading the state and substate from each
reference row. Separately, the gameplay adapter checks the suffix 159..991, after
one-time alignment at158. It protects motion through380, stored velocity
through397, camera through380, RNG through419 and HP through412. Standing,
walking preparation and walking transitions through270 are included. The
pre-spawn/teleport opening is unsupported by this gameplay adapter and must be
rejected; later terrain/scene discrepancies remain open. See
`docs/parity/penguin-stage-begin/slope-fix/README.md`; these prefixes are not a certificate
for the entire movie or actor scene.

## Historical coverage audit

Run `python tools/validation/build_regression_inventory.py` to regenerate
`regression-inventory.json`. It lists named validation receipts and test files
across all managed test projects. Discovered receipts initially have
`coverageReview=pending`: discovery is not a semantic coverage assessment.
`regression-coverage-review.json` maps inspected assertions and their limits to
historical receipts. These mappings currently remain partial. Regeneration
invalidates the review if either the receipt or test source hash changes.
Review hashes normalize UTF-8 BOMs and line endings, so a Git checkout changing
LF to CRLF does not falsely invalidate unchanged assertions. The generator
also checks the presence of the listed method names and rejects duplicate
review IDs. A name match alone cannot prove what a method asserts.
Historical policies marked `superseded-policy` retain their receipt hash
and contribute no active test IDs.

The December 24 review links 101 receipts to partial checks. The remaining
receipt records the superseded video catch-up policy. The active mappings
cover 781 distinct source and method pairs. A recorded mapping describes
the assertions in the source. To tell which ran on a particular host,
consult its phase logs, test results and skips.
Unnamed evidence, visual presentation, live-game interactions and cross-game
differences must also be reviewed. Full historical coverage is not complete.

For each validated case, retain the original evidence and configuration, add a
behavioral regression using the real controller/component, and record what the
assertions prove and exclude. Reported bugs should first fail that regression.
Run affected cases and shared-component checks before a local commit/merge.
Do not promote a strict X1 observation to X2/X3 defaults without verifying the
other games; preserve their already calibrated clips throughout.

The shared native slope-contact default is explicitly requested engine policy.
Its source receipt covers the two X1 USA revisions. Six-profile player/world
walking tests and all-game shared regressions protect the adoption; they do not
replace future X2/X3 original-code comparison. Production parity hosts must mute
output channels from construction. The Penguin runner performs the no-playback
factory preflight and checks mute after every compared update.

The Ray Bit follow-up adds original admission/lifecycle, normalized HP, native
phase, facing and8.8 position checks for200..220. Its source-derived item selector
is exercised through the actual adapter for all five drop kinds, empty bands,
allocation exhaustion and invalid arguments. Automatic projectile delivery is
tested in both player-first and legacy order; existing direct-hit combat tests
protect the public damage API. The first remaining RNG discrepancy is420.
See `docs/parity/penguin-stage-begin/raybit-fix/validation.json` for run boundaries.

The Axe Max follow-up extends actual production motion through403, velocity
through404 and camera through403 while preserving the Ray Bit and RNG guards.
It checks live Axe Max admission292/293, phase/subphase/action timer through364,
regeneration through336 and HP through338. Its independent106-update native
clock fixture declares external child/fatal-hit inputs; passing that fixture
does not certify autonomous scene parity. A complete-host test saves mid-burst
and compares120 resumed updates, native displayed frames, prepared sound count,
positions, velocities, HP and RNG with all eight outputs muted. Native art and
source regeneration cover both supported USA revisions. The receipt explicitly
keeps the child-contact337, ordinary-buster and solid-log differences open.

Final Axe Max shared validation:8,089 managed and272 Python cases passed with
no failures/skips in the completed phases. The initial new-receipt hash failure
and shared-build lock are preserved in the receipt; Python/replay phases were
completed separately. Do not describe this as one clean full-runner invocation.

The ordinary X1 normal-shot follow-up preserves native integer gun initialization
and the post-displacement stored-speed clamp. Its pre-fix hosted cases failed
(four motion and two birth cases). Production additionally compares both normal
shots200..210:22 exact X/Y/VX/VY states before impacts. Corrupting any coordinate
or velocity is rejected. The strengthened X velocity bound is405; camera403,
X motion403, RNG419 and HP412 retain their previous bounds. Impact/retirement
and ordinary full/semi charge are explicitly outside this flight certificate.

### Continuous Penguin capsule-to-victory replay

Test-Regressions.ps1 automatically chains the five recorded movies when
they are available in the movie directory. Set XSHARP_TEST_PENGUIN_CHAIN
to reuse an existing joined reference instead. The runner builds the parity
host, replays 6930 inputs using the demo's current exported map and runs the
fight audit. The reference contains the capsule, post-capsule, ride armor,
ending and fight segments. The ride and ending contracts are included in
the audit, as are player motion, HP, camera, controller poses, boss attacks,
reviewed effects and reflected dash shot lifetimes. Recorded native cadence
is explicit assistance. Weapon demonstration screens are excluded.
The phase is reported as skipped when neither the movies nor a joined reference are available.

The continuous Penguin phase now records and restores a production snapshot
before playback. It checks live sprite state and game context immediately,
then uses the original full input/actor audit to detect later divergences.
This covers the active snapshot schema along this one initial world state.

### Blast Hornet projection room

Run `dotnet test XSharp.Tests -c Release --filter 'FullyQualifiedName~Genjibo|FullyQualifiedName~Shurikein|FullyQualifiedName~ChopRegister'`.
The [room reference](../parity/cloud-reviews/x3-genjibo.md) lists the two
private BSNES capture directories and the optional exact-pixel check.
The Windows room-door smoke follows the player hold and supplies a lethal
hit to test the exit timing before walking to checkpoint one.

### X3 Gravity Beetle background

Use `dotnet test XSharp.Tests --filter 'FullyQualifiedName~X3Beetle|FullyQualifiedName~StageEffectArt'`
for both camera markers, door hold, transfer timing, duplicate retirement,
wrapping camera changes, both shaft door approaches and the decoded low-priority map. In `tools/parity`,
run `python3 -B -m unittest test_x3_beetle_sky test_x3_beetle_door test_x3_open_event_audit test_type2_runtime_coverage`
with `XSHARP_TEST_ROM_X3` set for the original CPU paths. The [BG2 reference](../parity/cloud-reviews/x3-beetle-sky.md)
documents separate pixel checks.

Run `dotnet test XSharp.Tests --filter FullyQualifiedName~X3GravityBeetle`
for the boss, its projectiles and the BG1/BG2 window. The Python tests
`test_x3_gravity_window` and `test_x3_beetle_projectile_layers` cover the
CPU writes and the [arena captures](../parity/cloud-reviews/x3-gravity-beetle.md).
The three private run directories are supplied separately by
`XSHARP_TEST_BEETLE_ORBS`, `XSHARP_TEST_BEETLE_FIELD` and
`XSHARP_TEST_BEETLE_CLOSE`.

### X3 shaft elevators

Run `dotnet test XSharp.Tests --filter 'FullyQualifiedName~X3ShaftLift|FullyQualifiedName~X3VerticalLift|FullyQualifiedName~StageEffectArt'`
for the event anchors, mounted and unmounted contact, both rides, the
end shake, out-of-view recovery, slot release and the six rendered poses.
With `XSHARP_TEST_ROM_X3` set, run `python3 -B -m unittest test_x3_shaft_lift`
in `tools/parity` to exercise the USA routines. The [shaft reference](../parity/cloud-reviews/x3-shaft-lifts.md)
records the original input and graphics checks separately.

### X3 stage 06

Run `dotnet test XSharp.Tests --filter 'FullyQualifiedName~Crawfish|FullyQualifiedName~HammaHamma|FullyQualifiedName~StageEffectArt'`
for the ledge, vehicle, camera, retained probes, floor patches, effects,
guard, destruction order and ship transfer through the whiteout. From `tools/parity`, run
`python3 -B -m unittest test_x3_hamma_hamma test_x3_crawfish_control` with `XSHARP_TEST_ROM_X3`
set to the local USA image to execute the original routines as well.
See the [Crush Crawfish reference](../parity/cloud-reviews/x3-crawfish.md)
for the instrumented intervals and the separate mounted fixture.

### Blast Hornet aircraft

Run `dotnet test XSharp.Tests -c Release --filter 'FullyQualifiedName~CarryArm|FullyQualifiedName~MetaCapsule'`.
The [aircraft reference](../parity/cloud-reviews/x3-hornet-cargo.md) lists
two additional private BSNES capture checks and their coverage limits.

### Blast Hornet indoor crates

Run `dotnet test XSharp.Tests -c Release --filter 'FullyQualifiedName~HornetCrate|FullyQualifiedName~HeadGunner'`.
The [crate reference](../parity/cloud-reviews/x3-hornet-crates.md) covers
slot reuse, release timing, wall contact, repeated drops and four
private BSNES routes. It also records the missing per-piece OAM cutoff.

### X3 conveyor contact

Run `dotnet test XSharp.Tests -c Release --filter 'FullyQualifiedName~Conveyor|FullyQualifiedName~NotorBanger'`.
The [Blast Hornet reference](../parity/cloud-reviews/x3-conveyors.md)
tracks the selected floor probe, displacement, wall correction and state
exceptions. For the 450 original updates set `XSHARP_TEST_HORNET_CONVEYORS`
to the private capture directory and run `python -m unittest tools.parity.test_x3_conveyors`.

### X2 ceiling blocks and event lifetime

Run `dotnet test XSharp.Tests -c Release --filter FullyQualifiedName~X2Blecker` and
`python -m unittest tools.parity.test_enemy_event_lifetime` with the three USA images enabled.
The [release tests](../parity/cloud-reviews/x2-blecker.md) cover the two slot
services in each game and all eight Blecker placements through stage rebuild.

### Doppler I REX entrance

Run `X3ApproachSceneTests`, `RexStageTests`, `RexControlTests` and
`LadderGapPhysicsTests.X3FallingWallKick` for the [REX room](../parity/x3-rex-room.md#pilot-occlusion-and-the-first-message).
The managed test checks ordered actor pixels and room state for 927
completed updates. Set `XSHARP_TEST_X3_REX` to the parent of the
`normal` and `paused` captures for `test_linux_x3_rex`. New pairs include
both OBJ dumps. With `XSHARP_TEST_ROM_X3` available, `test_x3_wall_requests`
checks the outgoing shot on both walls with each steering combination.
`test_x3_rex_events` covers timer allocation and recycled slots. The
paired actor check does not establish whole-movie parity.

### Doppler I officers and fusion

Run `X3FusionEntryTests`, `X3FusionStageTests` and `GodkarmachineTests`.
The [door-to-battle check](../parity/x3-godkarmachine-introduction.md#from-the-standard-door-to-the-battle-cue)
covers the door handoff, speakers, object order, window, palette clocks and
BG2 movement. `test_x3_godkarmachine_attacks` uses the supplied X3 USA
image for all three survivor combinations. Set `XSHARP_TEST_X3_FUSION_ENTRY`
to the parent of `fusion/normal` and `fusion/paused` for the paired VRAM
and video check in `test_linux_x3_godkarmachine`. This is separate from
the earlier `XSHARP_TEST_X3_FUSION` recordings without tile data.

### Neon Tiger charge and rising claw

Run `NeonTigerStageTests` and the `X3NeonTiger` tests for the two charge
paths, the visiting X2 armor and the controller. The Python module
`test_linux_x3_neon_tiger` checks the [paired recordings](../bosses/review/neon-tiger/Art.md#charge-timing-and-the-two-claw-paths)
with the X3 USA image. Set `XSHARP_TEST_X3_TIGER` and `XSHARP_TEST_X3_TIGER_AIR`
to the parent folders for the ground and rising claw recordings respectively.
Each contains `normal` and `paused`. Older ground recordings lack the OBJ
payload and cover only the conservative pixel mask.

### Neon Tiger stage miniboss and both projectile variants

[X3 Worm Seeker-R](../parity/cloud-reviews/x3-worm-seeker.md) ties the room
timing to independent CPU, capture and engine tests. Run the XSharp.Tests
filter `FullyQualifiedName~X3WormSeeker` and the Python modules
`test_x3_worm_seeker` and `test_x3_miniboss_defeat` with the X3 USA image.
`XSHARP_TEST_NEON_TIGER` optionally adds the private BSNES runs 31 and 55
for the recorded sweep, 21 composite images, both room outcomes and the
OAM order checks. A 1,697-visit controller comparison does not establish
whole-scene parity. The Windows door smoke also checks the release time.

### X3 Volt Catfish alarm and floor

`X3TrapperReviewTests` exercises both orientations, the sensor switch
between lists 4 and 12, reuse in the effect pool and the rear plane of
the terminal image. `test_x3_trapper_layers.py` needs the X3 USA image.
For [two full discharges](../parity/cloud-reviews/x3-volt-catfish.md#controller-only-replay)
set `XSHARP_TEST_VOLT_TRAPPERS` to the 450-frame private export.
`test_x3_trapper_recording.py` reads the six map cells and verifies each
visible pixel in both 48-frame effects, including sprite ties and BG1.

### X3 Gravity Beetle window and OBJ limits

`test_linux_x3_tunnel.py` checks the two per-line limits on 8/16 pixel
objects. `test_x3_beetle_projectile_layers.py` checks left-before-right
updates and rejects invalid row transitions. `XSHARP_TEST_BEETLE_RASTER`
adds [opening, defeat and release](../parity/cloud-reviews/x3-gravity-beetle.md#when-a-write-overtakes-scanout)
with full VRAM and unscaled video. The original hardware check is
separate from the managed edge-table regression.
