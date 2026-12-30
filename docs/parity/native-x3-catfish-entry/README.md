# P04 • X3 Catfish from READY to the first landing

The two stationary visits before descent and the READY latch through the
last landing pose have separate effects. The [managed control](../../../tools/parity/test_x3_catfish_managed_entry.py)
matches both counters on **323 transitions** in Begin. From 240 through
323 it also matches both positions and velocities, the collision guard,
the image index and time, and both charge bytes. That interval includes
the initial dash, jump, charge release, fall and return to walking.

## First live task

The [CPU tests](../../../tools/parity/test_x3_stage05_teleport.py) start
with the stage-05 foreground, the checkpoint selectors, empty pools,
the player equipment and maximum health from Begin, a live camera
and a deliberately stale guard of 11. The dispatcher runs at $00:D957.
The input adapter supplies current, previous and edge words in the
player record. The two $01:802B and $01:8000 services return immediately.
Outgoing queues are available on each visit.

| Begin | CPU observation |
| --- | --- |
| 239 | After READY, task and logic counters are 99 and 30. The incoming origin is (384,2560). |
| 240 | $04:80E9 clears the old guard. The [checkpoint reader](../native-code/x3/x3-checkpoint-loader.md) at $00:E5D7 installs 18 at +$64. Action $22/00 has zero velocity. |
| 241 | $04:91ED selects $22/02 and $04:9202 stores $F800 at +$1C. Both coordinates and the guard stay put. |
| 242–259 | $04:921A decrements the guard before movement. The step is eight pixels downward. Terrain checks start on the visit that reaches zero. |
| 261 | The twentieth step would land at Y 2720. $04:C61E corrects it to 2719 and sets the lower contact in +$2B. |
| 262 | +$5E now carries the contact. $04:9224 requests $22/04. This branch also cancels a remaining guard if the old contact was supplied early. |
| 269 | The pose reaches image zero with time 255. +$0F bit seven is set after the action checks it. |
| 270 | $04:9236 tests and clears +$C3 bit seven. With that bit clear, $04:9241 reads the deferred top. The idle request retains $F800. |
| 271–272 | $04:82F4 initializes idle, clears vertical speed and starts held charge at $0200. On 272 the charge is $0201 and +$50 decrements from zero to 255. Both visits show image zero with time 80. |

The synthetic contact controls replace +$64 just before visit 258.
With 4, 5 or 6 ticks left, first contact occurs at 261, 262 or 263.
The first two end at Y 2719. The third ends one cell below at 2735.
Setting bit seven of +$C3 before completion takes $04:923C and preserves
a supplied top of 2544 instead of applying 2560. Both paths reach
[$04:A81C](../native-code/x3/x3-shared-04a81c.md).

A fresh Shot on 269, 270 or 271 cannot allocate a projectile by 272.
A fresh edge on 272 creates selector zero at $10D8 with +$50=15 in
the player, image 49 and time 4. The movie holds Shot through 312.
Its release produces selector $01 at 313, followed by $06 at 319.

## Moving viewport and weapon state

The [recording test](../../../tools/parity/test_x3_catfish_entry.py)
carries player RAM forward from the controlled start. Only the independent
P1 log enters the loop. The real map and event directory come from the
ROM. Camera follow runs inside the task and $00:DE3A scans moving
columns after it. From 240 through 445 the comparison covers the entire
198-byte player record, the two counters, 14 camera words and four
header bytes per 64-byte slot from $0D18 through $1317.
This check excludes effects, actor work areas and the rest of low WRAM.
The separate [scheduler replay](../native-x3-catfish-complete/README.md)
covers the full low-WRAM state from earlier observations.

- Fixing the viewport at X 256 immediately before 312 clips X to 504.
  The moving camera permits 508.
- The scanner admits selector $3D at $0D18 on 304 and $11 at $0D58
  on 346. The two shots reach state eight at 348 and 349. The second
  retires on 350 and player offsets +$35 and +$63 fall to 1 and 0.
- The first R input at 446 exposes the omitted inventory. Player offsets
  +$33, +$67 and +$82 differ. Supplying the two starting $DC values at
  $1FC8 and $1FCA before this command selects $0E and restores all
  198 bytes. The selected resource is still $DC. The
  [weapon meter](../native-code/x3/x3-shared-039005.md) at $03:919F
  consumes the refresh bit at $03:920F and finishes at $5C.

## Managed controls at `999a448e`

The pilot uses the existing headless player fixture, X3 profile, actual
armor masks and the local collision classes from $04:BE53. It translates
the checkpoint to (128,64) without changing the low coordinate bits.
The setup calls `X3StageOpening` and `AdvanceImportedX3Task` as in
`BaseEngine`, starts the beam with `BeginImportedTeleport`, then runs
ordinary player ticks. It sets `DemoController.readyFrames` to exercise
the real `ImportingReady` branch and observes `EndReady` clearing it.
It reads no poses or future counters back into the managed player.
Images are compared by index and duration only.

| Deliberate change | First differing result |
| --- | --- |
| Admit movement on both setup visits | At 240 the guard is 17 and Y is eight pixels ahead. Floor contact moves to 259. The first pose difference is 260, charge phase 269 and charge count 270. |
| Keep setup but leave `ImportingReady` false | At 270 the vertical register is zero one visit early. Position, presentation, guard and charge stay exact through 275. |

With both conditions present, `Player.OnAnimationEnd` preserves downward
velocity on the idle request and `Player.IntegratePhysicsVelocity` holds
the origin. This isolates player scheduling and motion. It does not run
a whole imported scene, allocate the stage's enemies in .NET or test
rendering.

Run from `tools/parity` with the local X3 USA image. The recording
check also needs `XSHARP_TEST_X3_CAPTURES` with Begin as in the
[scheduler review](../native-x3-catfish-workers/README.md).
For the last module, point `XSHARP_TEST_X3_WALL_MANAGED` at the absolute
`net9.0` directory of the locally built `XSharp.Tests.dll` and dependencies
and make .NET 9 available on the path.

```sh
python -B -m unittest test_x3_stage05_teleport
python -B -m unittest test_x3_catfish_entry
python -B -m unittest test_x3_catfish_managed_entry
```
