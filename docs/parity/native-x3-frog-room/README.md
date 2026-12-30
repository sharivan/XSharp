# B141 • X3 Frog and Hotareeca's entrance

A player on foot stays at X 4400 throughout the wait. A player already
aboard the Frog at the same X can move during that wait. The
[CPU regression](../../../tools/parity/test_x3_frog_room.py) presses Right
for the first time on the first rising step and reaches X 4478 at release.
**A mounted entrance remains unverified.** The lower channel, the change
of object selector and the chamber start from separate supplied states.

## What constrains the lower approach

The stage 04 foreground at X 4064–4127 has three rows of material $0D
between rows of $3B. This leaves Y 1376–1423 open. The
[motor battle](../native-x3-current-motors/README.md) changes $3E to
zero at (4032,1120) and (4032,1184). Each of the four columns through
the lower passage retains its two solid rows and three clear rows.

The occupied vehicle at $0CC8 uses descriptor $06:B503. In the
[terrain service](../native-code/x3/x3-service-04c0f7.md), $04:C1E5
compares integer X with the saved word at +$22. For a rightward step it
checks X+15 at Y−1, Y−24 and Y+22, in that order. Only **Y 1400 and
1401** fit all three tests. Running $04:C0F7 for every candidate Y from
1328 through 1455 confirms that just these two retain X 4049 from 4048.

The vertical pass at $04:C126 immediately changes either accepted Y.

| Input | Resulting Y | Contact at +$2B |
| --- | ---: | ---: |
| Moving up a pixel, or stationary with native velocity +256 | 1410 | $08 |
| Moving down a pixel, or stationary with velocity 0 or −256 | 1391 | $04 |

From either corrected height the next step of one or two pixels to the
right needs at least **nine pixels of vertical displacement** to stay inside
the opening. The test tries −10 through +10 and retains X only at −10 and
−9 from 1410, or +9 and +10 from 1391. This explains the limited penetration
of the three lower approaches in the XSharp `999a448e` review
`docs/parity/cloud-reviews/x3-toxic-seahorse.md`. Other starts, changes
of direction and dismounts remain outside the test.

[Event 91](../native-code/x3/x3-event-14.md) at (4128,1400) is a second
condition. Initializing its type 2 record with X 4128 establishes the
current side and leaves set 09 alone. A supplied 4126, 4127, 4128 sequence
executes $39:BFD7, picks the low nibble of $48 and calls $00:B1DC for
set 08. Supplying the occupancy and pilot flags leaves this result unchanged.

## Who moves the pilot

The [boarded vehicle](../../../tools/parity/test_x3_frog_motion.py)
starts inside the chamber at (4400,1439). This places its left edge past
the doorway. The on-foot control starts at (4400,1455). Both use the
original foreground, fixed camera (4352,1280), water enabled, object set
08, cleared output queues and no other contacts. One neutral visit lets
the player consume the pending boarding request where applicable. The
test supplies the successful placement of event 96 in $0D18. It runs the
input mapper and $00:D96E through the enemy pass on every visit.

| Visit | Native order and result |
| ---: | --- |
| 0 | After player processing, [Hotareeca](../native-code/x3/x3-actor-hotareeca.md) switches to set $0C, sets bit 0 of $1F5F and requests $9E at $0A7B. |
| 1–11 | Both players accept action $1E with substate 04. The body sees $0040 set. |
| 12 | The loader has cleared $0040. The body starts at (4480,1536). |
| 13–84 | The body rises two pixels each visit after the player dispatcher. At Y 1392 it requests $80 and clears $0A46. |
| 85–87 | Idle resumes on 85. Holding Right on foot moves the first pixel on 87. |

The worker waits eight times as measured on foot. A separate execution
of the original stage 04 set $0C scatter service yields 32, 32 and 10
units, then clears $0040. The test applies its completion before visit 12.
This is a controlled schedule. It does not simulate the worker in parallel,
the video clock or the door crossing.

| Starting condition | First Right | First change to integer X | X at release |
| --- | ---: | ---: | ---: |
| On foot | 0 or 13 | 87 | 4400 |
| Frog | None | None | 4400 |
| Frog | 0 | 4 | 4481 |
| Frog | 13 | 17 | 4478 |

On the fresh press, $03:93EF and $03:93F4 read $0100 from both $0A0E
and $0A12. The [vehicle](../native-code/x3/x3-pool-f7a8-19.md) sees
the edge once and the held word thereafter. Its
[position writes](../native-code/x3/x3-shared-03a39e.md) to $09DD
and $09E0 precede $04:8213. The pilot's integer coordinates match the
vehicle on every visit through release, including (4410,1422) on visit
32. The [wait](../native-code/x3/x3-boss-door.md) at $04:936E still
runs on every visit from 1 through 84. Thus a moving pilot can coexist
with an accepted wait.

At XSharp `999a448e`, `Hotareeca.cs` uses `TryLockSceneInput` and
`X3PlayerWaitControl`. In `XSharp/Engine/Entities/Player.cs` the mounted
branch passes buffered `Keys` and edges to `ReadRiderInput` and can return
before `UpdateSceneControl`. That order allows rider input. It also leaves
a separate question for a managed trace, whether the waiting player and
release state advance while the vehicle remains occupied. No managed or
movie run here demonstrates a mounted route to this room.

With `XSHARP_TEST_ROM_X3` set to the reviewed USA image, run
`python3 -B -m unittest -v test_x3_frog_room` in `tools/parity`.
