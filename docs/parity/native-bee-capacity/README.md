# X1 highway wreck under pool pressure

6 of 10 complete trials agree across all 615 compared post-hit visits in those trials.
The first differing field and the release columns list native / managed values.
Ages count CPU updates from the lethal hit at age zero. A dash means no such event before the end of the trial.

| Clip | Occupied objects | Occupied events | First difference | First body difference | Native bounce | Managed bounce | Release |
| --- | --- | --- | --- | --- | --- | --- | --- |
| 0 | 0 | 0 | All checks agree | — | 86 at Y=576 | 86 at Y=576 | 107 / 107 |
| 0 | 15 | 0 | All checks agree | — | 86 at Y=576 | 86 at Y=576 | 107 / 107 |
| 0 | 16 | 0 | 24 · birth (-1 / 24) | 30 | 30 at Y=352 | 86 at Y=576 | 50 / 107 |
| 0 | 0 | 15 | All checks agree | — | 86 at Y=576 | 86 at Y=576 | 107 / 107 |
| 0 | 0 | 16 | 82 · landed (-1 / 82) | 86 | 148 at Y=896 | 86 at Y=576 | 168 / 107 |
| 1 | 0 | 0 | All checks agree | — | 78 at Y=576 | 78 at Y=576 | 98 / 98 |
| 1 | 15 | 0 | All checks agree | — | 78 at Y=576 | 78 at Y=576 | 98 / 98 |
| 1 | 16 | 0 | 22 · birth (-1 / 22) | 28 | 28 at Y=384 | 78 at Y=576 | 48 / 98 |
| 1 | 0 | 15 | All checks agree | — | 78 at Y=576 | 78 at Y=576 | 98 / 98 |
| 1 | 0 | 16 | 73 · landed (-1 / 73) | 78 | 140 at Y=896 | 78 at Y=576 | 161 / 98 |

## Which decision changes the landing surface

In the [USA 1.0 routine](../native-code/x1/x1-event-1b.md), the body asks
for a 48-byte object at `$82:BB0A` after hitting the highway. With an empty
object pool or its first 15 records occupied the deck uses `$1628` or
`$18F8`. With all 16 records occupied, the next object sweep has no deck
to run. The opening at `$82:E623` never happens. The wreck bounces on the
old floor with center Y=352 or 384.

With all 16 camera events occupied, the deck still removes the road.
The queue call at `$82:E6AE` fails. Neither of the two visits which would
place the new surface at Y=592 can run. The wreck continues to Y=896.
The final request from `$82:BB6F` also fails. The empty and 15-occupied
controls run both edits, each twice on consecutive eligible passes.
The first writes are on the same visit that produced the requests.

Compare `BeeBlader.OnThink` setting its two-visit delay, the placement
of `TryReserveUntilDeath` in `BeeBladerDeck.Launch`, delivery of
`DeckLand` and `WreckSettle`, and `BeeBladerMotion.Fall` choosing the
configured landing surface. A failed slot request and a queued edit
can affect movement on different visits. The measurements cover the
two actor callbacks and the emitted signals. They do not follow the
managed level-output bindings into map rendering.

## Controls and ordering

- [test_x1_bee_capacity.py](../../../tools/parity/test_x1_bee_capacity.py) admits
  stage 00 rows 40 and 48 with the native strip scanner, applies the
  object metadata from selector four, and runs the descent in the original
  foreground. It then sets the body phase, step, position, vertical speed,
  remaining recoil and timer from the pre-hit
  [USA Rev 1 samples](../x1-intro/bee-blader.csv), frames 2297 and 579.
  A centered normal buster hits the one-HP actor through `$84:9B43`.
  The source records are controls from a different revision. All
  instruction fetches here use USA 1.0.
- For the unpressured CPU cases, 108 and 99 distinct logic-clock
  observations agree with the source in phase, step, position, speed,
  HP, recoil and both horizontal limits, including age zero. The two
  pre-hit rows and held frames are excluded from those counts.
- After contact both harnesses use alternating clocks 1 and 2 with
  the recorded parity. This isolates recoil and impact physics from
  optional wreck explosions. With an ascending clock starting on the
  first available hit, the independent control stops at the device
  boundary `$84:A46D`. No device response is supplied. The comparison
  excludes random draws, presentation, player damage and a movie replay.
- The CPU runs the object, actor, small-effect and event sweeps in that
  order, with the camera fixed at (2564 or 3204, 256). Player Y is
  controlled. Player X follows the source until it ends, then holds.
  Temporary busy records affect allocation only and never dispatch as
  actors. The [nine deck](../native-code/x1/x1-pool-f3cf-24.md) and
  [thirteen wreck](../native-code/x1/x1-pool-f3cf-25.md) fragments have
  separate first-motion and capacity tests.
- The .NET 9 host enables original slots and X1 timing, allocates the
  specified number of owners in the actual pools, and starts from
  the two verified post-hit states. It calls the real deck callback
  first, then the body callback with explicit ages. The deck begins
  work on the next visit. The launcher uses a device-free test host,
  placeholder sprite resources and the two original JSON definitions.
  The ten cases use fresh hosts. No assumption is made that the full
  pools occur on the recorded route.

## Reproduction

Run `python -B tools/parity/native_bee_capacity.py` with the pinned
X1 image configured. Add `--compare-managed` to rebuild the managed
trial in isolation. Add `--write` to that command only when updating
[comparison.json](comparison.json) and both tables together.

[native.csv](native.csv) uses a header. The headerless [managed.csv](managed.csv)
uses `case age phase step x y upward recoil birth slot removed landed settled freeObjects freeEvents`. Integer positions and upward speed
are measured in 1/256 pixel units. `birth` is the first deck allocation
or managed creation. `slot` is its address, zero for an attempted but
unowned record and -1 before that decision. `removed`, `landed` and
`settled` record the first native edit or the corresponding managed
signal. A timestamp of -1 means no event yet. Free counts are managed
diagnostics after the callbacks. The body comparison ends at recoil,
excluding the cumulative event fields.
