# P02 · X3 OBJ ordering and the Frost Shield command

## Submission and drawing are separate

The US CPU sends six pointer lists to `$03:8F70`. The body, legs,
arms and player are fixed calls between lists three and four.
The earlier emitted object wins an OBJ overlap. XSharp paints the
actors from back to front, so its world queue must reverse that order.
The `+$11` priority bits set the plane relative to the maps. They do
not distinguish two occupants of the same list.

The [CPU test](../../../tools/parity/test_x3_frost_submission_order.py)
replays complete tasks from the preceding BizHawk observations. It
compares every resulting low-WRAM block, records the lists at
`$03:8DAE` and checks the emitters in execution order.

| Observation | CPU result |
| --- | --- |
| 119 | Dust `$1858` precedes the spark `$1878` on separate lists. |
| 120 | Dust `$1858` precedes `$1898` on the same list. |
| 242, 691 | Crablaster initializes before its first submission. |
| 264–266, 712–714 | Earth Commander reserves the rotor after the projectile sweep. The body appears one tick before the rotor. |
| 292, 336 | Shots precede pickups and shatter fragments. Shell and body pieces use different lists. |
| 572–573 | `$18B8` is vacant before `$10D8` enters in front of the remaining dust. |
| 722, 733 | The fixed armor pieces separate the charge particles and the enemy. Alternating fragments remain in their physical slot order. |
| 2839, 3166 | The charged pass follows `$1518`, including the detached child on the release tick. |
| 5034–5035 | Shell images 13–16 use selector 2, distinct from selector 6 for destroyed-body images 17–20. |

The late windows are isolated task checks. The independent managed
comparison below stops at 733.

## Packaged Release

Capture the [complete private CPU export](p02-x3-player-tail-clock.md).
Set `XSHARP_TEST_X3_CLOCK`, `XSHARP_TEST_MOVIES` and `XSHARP_TEST_ROM_X3`.
Run `X3FrostSubmissionOrderTests` and `X3FrostSlotOrderTests`. The latter
also exercises the released entry at either end of the queue, X1, X2
and X3 without the native slot limit.

The packaged game receives the original startup and movie inputs only.
The comparison reads the active actor queues once per step and checks
them against the CPU export. Starting at `3ff30e17c`, all 3,057 nonfixed
submissions on 13–733 used map priority 2. That still left 4,371 reversed
pairs out of 12,927, including 2,844 pairs inside a single list. These
are order comparisons, including objects that do not overlap.

At 119 the test first reported `1878,1858,09D8` in place of
`1858,1878,09D8`. The group and slot rules reduced the disagreement
to 15 pairs. At 573 the pending removal of an empty dust record
still split the live list. Ignoring that record during a native X3
slot insertion removes the last 15 reversals. Explicit priorities
and the insertion rules for X1 and X2 stay unchanged. Delaying the
streamed setup also removes six premature submissions and fixes 70
rotor images.

Across the 721 visits, all 12,927 pairs now agree. Including X and
1,442 armor pieces gives 5,220 records. The test compares their sheet,
image, flips and vertical position, and the camera top used for CX4
clipping. The export precedes both meter calls. A control that used
the earlier reserved count of zero overestimated the 722 command by
176 device cycles. The HUD actually reserves 16 entries at
`$03:9194`, shortening the unused tail by 16 times 11 cycles.

| Task | Device cycles | Page reads | Command reads | Resume | Post held |
| --- | ---: | ---: | ---: | --- | --- |
| 722 | 7,948 | 14 | 118 | `$00:8103` | No |
| 733 | 8,899 | 6 | 135 | `$03:8DF0` | Yes |

For these two controls the clock builds the six lists and the device
geometry from the independent gameplay observations. It still takes
the phase, pre-camera work and other task inputs from the CPU export.
That separation matters. The same 5,515 inputs in a standalone
packaged trace still show X, camera and RNG advancing at 734.
Neither the two interrupt checks nor the queue census establishes
complete scene, pixel or audio parity.

## Continuous display check

The next control in `X3FrostSubmissionOrderTests` starts at the saved
pause wait. It uses the 13 exported pause services to reach the first
game update. The clock then carries its own beam position across
721 successive submissions. No later counter resets the phase.
The BK2 supplies both JOY samples and their edges. Each meter's
refresh flag follows the change in health or the selected weapon's
energy. The test also checks the task and logic counters and every
nonfixed queue selector.

The two camera records start at their saved positions and advance
from packaged player coordinates. Contact with the health pickup
on 349 suspends both cameras, including the prior player coordinates.
There are nine suspended and 712 active visits. When the camera
resumes on 358 the prior position is still the one at 348. The
resulting strip cursor is zero 577 times, 136 bytes on 73 visits
and 272 bytes on 71 visits.

The running phase agrees at 46 camera entry observations and at
the independent interrupt controls on 722, 732 and 733. Only the last
of those calls discards a post. The actor work, transfer requests,
event links and remaining machine state still use the CPU export.
The test never writes a projected value back into gameplay.
