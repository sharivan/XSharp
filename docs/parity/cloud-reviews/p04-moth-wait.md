# P04 • X2 Moth outer contact and the first wait

The first missing controller comparison in **Moth Stage (reaching
the capsule)** is sample 449. The actor asks X to wait one visit
earlier. The compiled actor and wait controls from XSharp
`999a448e` agree with the recording through release when given
the inputs below. This isolates the action from the earlier
clock difference at 105.

## Contact at 448

The [original CPU control](../../../tools/parity/test_x2_reaching_wait.py)
starts from the pinned sample at 447. The stage 01
[actor $4D](../native-code/x2/x2-actor-4d.md) occupies $0D18 and
stays at (1600,1154). X moves from (1558,1159) to (1562,1163)
in the recording. Vary only X's integer coordinates in a copy of
that pre-contact state, with DB=$06 and D=$0D18. Run $29:9419
through its return, then $08:9611 with D=$09D8.

| Integer X at either Y | After the actor | Lock and pending action | After the next player dispatch |
|---|---|---|---|
| 1558 or 1559 | $02/01 | $00 and $00 | $08/02 |
| 1560, 1561 or 1562 | $04/00 | $80 and $9E | $1E/02 |

The outer test at $29:942D calls $08:D752. On acceptance,
$29:943F calls $08:DCDD and sets $0A46 and $0A7B. The old
$08/02 action survives the actor call in all ten trials.
$08:A73E starts the wait on the next player visit, retaining
position, clearing speed and selecting image $1B with four ticks.
The two nearest integer X probes agree with the compiled outer
collider at both recorded heights.

## Feed the actor and follow the wait

The compiled control supplies the 42 captured player positions,
velocities and camera settlement flags at 407–448. It intersects
player bounds (0,−1,6,14) with X2 colliders 8 and 9, then feeds
the two contacts to `X2ArmorCapsuleWorldControl`. On the scene
request it creates `X2PlayerWaitControl`. After 448 the control
keeps the camera settled and supplies no more recorded player
inputs. For this level floor it snaps the integer Y to 1183
when Y reaches 1184, preserving the fraction. Velocity and
displacement use positive Y down.

All 440 actor state pairs agree from 407 through 846. The
compiled run finds 399 outer contacts and no inner contacts.
It tests the opening and wait without an armor acquisition.

| Sample | Actor state | Player consequence |
|---|---|---|
| 407, 408–447 | $02/00, $02/01 | Outside the outer bounds |
| 448 | $04/00 | X=399953, Y=297902 in 1/256 pixel, velocity (885,1024) |
| 449 | $04/02 | Same position, both velocities zero |
| 450–455 | $04/04 | First six gravity steps |
| 456, 457–462 | $06/00, $06/01 | Seven more gravity steps, then floor contact |
| 463–845 | $06/01 | Grounded wait |
| 846 | $06/01 | $0A46 clears and $0A7B requests $80 |
| 847 | Outside the actor comparison | The recording has $00/02 and no pending request |

The 13 increments of 64 end at velocity 832. Floor correction
takes Y from 303726 to 302958 at 462. The 14 air visits keep
$1B/4. Grounded step $04 starts with image 0 and 80 ticks at
463 and has image 0 and 41 ticks at 846. The test checks all
398 visits for step, image without the high bit, timer, both
positions, both velocities and ground flag. The recording still
has $1E/04 on the release sample.

## Scope and reproduction

At `999a448e`, `compare_movie_scene.py` has no $1E family in
its X2 map. Its special case covers $22, and a missing family
leaves both controller fields unreported. That gap supplies no
evidence of a mismatch. [Door waits](../native-code/x2/x2-intro-door.md)
also use the wait action, so a global $1E-to-capsule label would
lose context. The retained engine state, rendered output and
whole-scene replay remain separate checks. The local source
projection lacks the embedded Planty resource needed to construct
the full engine fixture.

Set `XSHARP_TEST_ROM_X2`, `XSHARP_TEST_SCENE_DIR` and
`XSHARP_TEST_CLOCK_BUILD` to the local pinned ROM, capture root
and compiled .NET 9 test directory, then run
`python -m unittest test_x2_reaching_wait` from `tools/parity`.
The test verifies the low-WRAM digest before reading the samples.
