# X2 player CSV replay checks

The [scene runner](movie-scene-trace.md) records the managed state after each
input. The original X2 player captures provide another reference when a full
low-WRAM stream is unavailable. Use the unchanged local movie and its raw CSV.

~~~powershell
$movies = 'C:/Program Files/BizHawk/Movies'
$traces = 'D:/private/scene'
$captures = 'D:/private/physics-movies'
python -B tools/parity/compare_movie_player.py --movie "$movies/Basic Movements.bk2" --trace "$traces/Basic Movements.jsonl.gz" --frames "$captures/basic-movements/frames.csv"
python -B tools/parity/compare_movie_player.py --movie "$movies/Gap Jumps.bk2" --trace "$traces/Gap Jumps.jsonl.gz" --frames "$captures/gap-jumps-frame-zero/frames.csv"
~~~

The [four player receipts](../../XSharp.Tests/Fixtures/X2/movie-captures.json)
begin at frame 1. Later [Basic](../../XSharp.Tests/Fixtures/X2/basic-weather-source.json),
[Gap](gap-scene-source.json),
[Gator](gator-capsule-source.json) and [Stag](stag-final-climb-source.json)
captures also include zero. A receipt must match the raw BK2 and CSV digests,
core, ROM and complete input count. The scene reader checks every managed
input and frame, including zero. The original frame number selects the
comparison row even when no native frame zero is present.

First differences report the original action and substate in hexadecimal.
Positions and controller speeds use signed 16.16 engine units with positive Y
down. Both components of both vectors must agree for a motion match. Health,
camera origin and stage have separate totals. Controller families are coarse
action groups. The active wall-kick counter identifies the first two updates
before the pose changes. The initial READY period has no dispatched action. Unknown
actions and missing fields are counted as unavailable. Numeric values for
the stored player can still be compared during READY.

This diagnostic cannot establish animation, RNG, scene or movie parity. Its
exit status describes evidence validity. Read the counts in each metric for
actual agreement. No observation can change playback speed or game state.

## Focused regressions

With XSHARP_TEST_X2_MOVIES set to the local movie directory,
BasicMovementsFirstWalkJumpAndWallKick replays the first walking and jumping
sequence on an isolated floor and wall. The initial idle pose at 188 is
aligned once. The motion digests cover 189–248, 249–271 and 272–303.
For each CSV row append the four signed little-endian int32 values
`x << 8`, `y << 8`, `vx << 8`, `(-vy) << 8`. Hash the concatenation
for each interval with SHA-256. The action checks span all 115 updates.

X2GraphicsDispatchBoundaryTests reuses the [decoder and clock captures](../physics-graphics-scheduler.md).
Both requests use the same uninterrupted intrinsic CPU work and a separate
measured entry phase. The first VBlank falls in copy 58 with 32 bytes still
pending in one run and copy 63 with no bytes left in the other (zero-based
checkpoint numbers). This accounts for the distinct opportunities to yield.
The simulation stops at the interrupt edge. Autonomous scheduling still
requires the preceding task workload, the interrupt and the dispatcher.
