# BK2 coverage by recording

39 files, 82,987 inputs, 83,026 states counting each start. **0 [registered whole-scene references](verified-movies.md).**

The [machine-readable inventory](movie-coverage.json) joins original file SHA-256 values, ROM revisions,
core headers and input counts to selected historical receipts and regression sources. This offline index
runs no emulator or XSharp host. A registration still requires the independent verified-movies replay.

* **Input** counts controller lines. The [managed importer](../../XSharp.Tests/DemoMovieTests.cs) has
  a separate corpus test. A dash means no reviewed native receipt was linked.
* **Trace** covers selected native observations. Low WRAM covers 8 KiB. Queue events are sparse.
* **Component** checks isolated behavior. **Assisted** uses recorded timing.
* **Uncorrected** uses no ongoing state or timing correction. It can start with alignment, depend on
  earlier clips, skip domains or diverge. All ranges are inclusive local samples, with 0 before input 1.
  Ranges identify inspected windows. A match across the window requires checking the linked metrics.
  The first reported motion mismatch appears in parentheses where a report provides it.

The JSON marks retained low WRAM with repository paths and lists external captures by digest.
The savestate flag comes from the header. A missing flag alone cannot identify a boot method.
In a chain, add the segment offset to a local frame to obtain the comparison frame.

| Game | Recording | Inputs | Native receipt | Managed evidence |
| --- | --- | ---: | --- | --- |
| X1 | Iceless | 418 | [low-wram 0..418](iceless/native/metadata.json) | [uncorrected 0..418](iceless/landing-fix/README.md) |
| X1 | Kuwanger Stage (after Iceless) | 1409 | - | input |
| X1 | Kuwanger Stage (before Iceless) | 1341 | - | input |
| X1 | Kuwanger Stage (elevator) | 1573 | - | input |
| X1 | Kuwanger Stage | 1684 | - | input |
| X1 | Penguin Fight | 3253 | [low-wram 0..3253](penguin-fight/native/metadata.json) | [assisted 1..3147](penguin-fight/native/validation.json) |
| X1 | Penguin Stage (begin) | 991 | [low-wram 0..991](penguin-stage-begin/native/metadata.json) | [uncorrected 158..991 (difference at 381)](penguin-stage-begin/slope-fix/engine/report.json) |
| X1 | Penguin Stage (capsule) | 1609 | [low-wram 0..1609](penguin-stage-capsule/native/metadata.json) | [uncorrected 0..1609](penguin-stage-cave/README.md), [assisted 0..1609](penguin-fight/native/validation.json) |
| X1 | Penguin Stage (ending) | 838 | [low-wram 0..838](penguin-stage-ending/native/metadata.json) | [assisted 1..838](penguin-fight/native/validation.json) |
| X1 | Penguin Stage (entering the cave) | 2838 | [low-wram 0..2838](penguin-stage-cave/native/metadata.json) | [uncorrected 1..468](penguin-stage-cave/README.md), [assisted 1..2838](penguin-stage-cave/README.md) |
| X1 | Penguin Stage (non stop ostrich) | 701 | - | input |
| X1 | Penguin Stage (post capsule) | 732 | [low-wram 0..732](penguin-stage-post-capsule/native/metadata.json) | [uncorrected 1..75](penguin-stage-post-capsule/README.md), [assisted 1..732](penguin-fight/native/validation.json) |
| X1 | Penguin Stage (ride armor) | 604 | [low-wram 0..604](penguin-stage-ride-armor/native/metadata.json) | [assisted 1..604](penguin-fight/native/validation.json) |
| X1 | Penguin Stage | 2744 | [events](../../docs/native-sound-movie-observations.json) | input |
| X1 | X Physics Collision Regresion in XSharp | 1149 | [low-wram 0..1149](x1-collision-regression/native-metadata.json) | [uncorrected 0..1149](x1-collision-regression/README.md) |
| X1 | X1 Intro Stage (cars before Vile) | 489 | [low-wram 0..489](x1-intro/5.json) | [uncorrected 1..489](x1-intro/slot-replay.json) |
| X1 | X1 Intro Stage (falling floor area) | 1108 | [low-wram 0..1108](x1-intro/2.json) | [uncorrected 1..1108](x1-intro/slot-replay.json) |
| X1 | X1 Intro Stage (Jamminger area) | 349 | [low-wram 0..349](x1-intro/3.json) | [uncorrected 1..349](x1-intro/slot-replay.json) |
| X1 | X1 Intro Stage (TAScar) | 1170 | [low-wram 0..1170](x1-intro/4.json) | [uncorrected 1..1170](x1-intro/slot-replay.json) |
| X1 | X1 Intro Stage (ultil first Bee Blade) | 2415 | [low-wram 0..2415](x1-intro/0.json) | [uncorrected 234..2415](x1-intro/slot-replay.json) |
| X1 | X1 Intro Stage (ultil second Bee Blade) | 703 | [low-wram 0..703](x1-intro/1.json) | [uncorrected 1..703](x1-intro/slot-replay.json) |
| X1 | X1 Intro Stage (Vile) | 3107 | [low-wram 0..3107](x1-intro/6.json) | [uncorrected 1..3107](x1-intro/slot-replay.json) |
| X2 | Basic Movements | 6842 | [player 1..6842](../../XSharp.Tests/Fixtures/X2/movie-captures.json) | [component](../../XSharp.Tests/X2StageOpeningTests.cs) |
| X2 | Chop Register Floor Travel With CSG | 7600 | - | input |
| X2 | Gap Jumps | 4186 | [low-wram 0..4186](gap-scene-source.json) | [uncorrected 0..4186 (difference at 2185)](gap-camera-request-fix-autonomous-audit.json), [assisted 0..4186](gap-camera-request-fix-cadence-diagnostic-audit.json) |
| X2 | Gator Capsule | 7395 | [low-wram 0..7395](gator-capsule-source.json) | [uncorrected 906..7395 (difference at 952)](gator-capsule-baseline.json) |
| X2 | Moth Stage (begin with burner) | 797 | [low-wram 0..797](x23-movies/movies.json) | [component](../../XSharp.Tests/PairedMovieClockTests.cs) |
| X2 | Moth Stage (begin with neons) | 917 | [low-wram 0..917](x23-movies/movies.json) | [component](../../XSharp.Tests/PairedMovieClockTests.cs) |
| X2 | Moth Stage (capsule) | 1468 | [low-wram 0..1468](x23-movies/movies.json) | [component](../../XSharp.Tests/PairedMovieClockTests.cs) |
| X2 | Moth Stage (reaching the capsule) | 967 | [low-wram 0..967](x23-movies/movies.json) | [component](../../XSharp.Tests/PairedMovieClockTests.cs) |
| X2 | Moth Stage (slope jumps) | 568 | [low-wram 0..568](x23-movies/movies.json) | [component](../../XSharp.Tests/PairedMovieClockTests.cs) |
| X2 | Sea Canthller | 6086 | [scene-csv 0..6086](cloud-reviews/linux-wram.json) | [component](../../XSharp.Tests/SeaCanthllerRouteTests.cs) |
| X2 | Stag Final Climb | 3487 | [low-wram 0..3487](stag-final-climb-source.json) | [uncorrected 0..3487 (difference at 216)](stag-camera-request-fix-autonomous-audit.json), [assisted 0..3487](stag-camera-request-fix-cadence-diagnostic-audit.json) |
| X3 | Catfish Stage (begin) | 1354 | [low-wram 0..1354](x23-movies/movies.json) | [component](../../XSharp.Tests/PairedMovieClockTests.cs) |
| X3 | Catfish Stage (climbing to body armor) | 1363 | [low-wram 0..1363](x23-movies/movies.json) | [component](../../XSharp.Tests/PairedMovieClockTests.cs) |
| X3 | Catfish Stage (heart tank) | 481 | [low-wram 0..481](x23-movies/movies.json) | [component](../../XSharp.Tests/PairedMovieClockTests.cs) |
| X3 | Catfish Stage (neons to heart tank) | 701 | [low-wram 0..701](x23-movies/movies.json) | [component](../../XSharp.Tests/PairedMovieClockTests.cs) |
| X3 | Frost Shield | 5515 | [low-wram 0..5515](x23-movies/movies.json) | [component](../../XSharp.Tests/PairedMovieClockTests.cs) |
| X3 | Tornado Fang | 2035 | [low-wram 0..2035](x23-movies/movies.json) | [component](../../XSharp.Tests/PairedMovieClockTests.cs) |

## Reproduce

Use a dedicated directory of supported USA trilogy recordings. Each row identifies the complete BK2
by hash. A renamed file can still link to historical evidence. The registry also requires the exact name.
Review file names before publishing. Controller data, savestates, authors and absolute paths stay local.

```powershell
python -B tools/parity/movie_coverage.py --movies "$env:XSHARP_TEST_MOVIES" --check
python -B tools/parity/movie_coverage.py --movies "$env:XSHARP_TEST_MOVIES" --output docs/parity
```
