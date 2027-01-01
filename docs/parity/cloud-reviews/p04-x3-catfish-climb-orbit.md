# X3 climb, orbiters and the first three interrupted tasks

The arm emission at 107 has the pending requests covered by
[the repeated pose check](p04-x3-arm-repeat-pose.md). The first
movement and order differences were both at 155. The stage clock
had excluded a jump with active player weapons. The completed
task before that display includes both passes over a live orbit
and a moving capsule shot checked against terrain and the player.

## Instruction paths

* The active weapon count shortens the shoulder check and exits
  preparation through `$04:AB6A`. While a direction remains buffered,
  `$04:A8ED` and `$A938` cost 80 more than an empty parser. The
  buffer is active on the approach to the third interruption.
* The core scans the nine player slots at `$01:C42F` before motion.
  The reviewed free-flight path has a saturated leftward velocity.
  Acceleration still affects displacement before the clamp. The
  three children take their own velocity steps. Each then adds
  the core's integer X displacement at `$01:C3EA`. A zero entry at
  `$01:C3C7` requires a second read after clearing the index. This
  costs 130 additional master cycles.
* Each child writes a separate 256-byte circular history. Two
  short records read each page at `$01:8756`, after the camera
  movement. The independent replay starts before launch so these
  six readers see real high-WRAM history. Starting with the low
  memory just before the interruption would omit six window
  submissions and 3,288 master cycles.
* The receiver pass uses the core and child contact boxes with
  their individual inhibitor bytes. Capsule bodies check the
  window before the weapon scan. The stationary Caterkiller and
  its separate tread are charged in different pools. Its four
  fragments use sheet `$1F`, queue two and physical short-slot order.
* A release through `$04:84B0` reaches the fall handler in the
  same update. `$04:A680..A686` clear the equipment initialization
  bytes. Both active pieces bind again for 716 cycles each instead
  of the usual 544. Holding jump in the same CPU state leaves both
  bytes set and the rise script in place.
* The firing capsule requests the first free projectile through
  `$02:D8DE` after the projectile pass. Each occupied 16-bit header
  adds 174 cycles. The new shot starts on the next admitted dispatch.
  A suspended shot checks its launching owner, with no free-flight
  terrain call. The previous shot continues to fly.
* The ordinary jump cell, the projectile animation and a wrapping
  palette program include their relative loop reads. The hidden
  arm meter still clears eight entries through `$03:92AB`.

## Unassisted results

| Completed task | CPU master cycles | Sprite records | CX4 cycles | Held display |
|---|---:|---:|---:|---:|
| 154 | 276,818 | 19 | 13,166 | 155 |
| 160 | 277,946 | 18 | 11,082 | 161 |
| 191 | 270,716 | 19 | 10,185 | 192 |

The C# test first reported no work for 155. Pricing the active
orbit moved that failure to 161. With the release and suspended
shot paths, all three decisions agree in playback with zero
captured holds. The exact fronts also agree for 12 advancing
neighbors. Position, velocity, camera, RNG, equipment requests,
task and logic counters agree through display 236. The full
1,364-state run first loses movement at 237 during a wall kick.
The saved lists have 5,046 equal pairs, 645 different and 1,780
unavailable, including the divergent suffix.

From 1 through 236, 233 active passes have 1,969 entries and
no duplicate. Of the 5,692 same-plane pairs, 5,200 agree and
492 differ, starting at 224 with capsule fragments. There are
3,850 linked actors and 22 tread records with an unmapped
selector. The two suspended shots have 61 mismatching retained
speeds. The next full arm shot has four. The 472 available
equipment requests agree. These actor issues and the later
interruptions remain open in this regression.

## Checks

* `test_x3_climb_orbit_clock` passed 4/4 instruction checks,
  including index, input and occupied-slot variations.
* `X3CatfishSpriteRowsTests` adds 17 poses and 23,936 clipping
  comparisons against the component walk on the local image.
* The managed suite passed 700/700 cases with the Catfish,
  arm, command dash, projectile, palette, Frost Shield and
  Tornado Fang controls. Independent unassisted replays preserve all
  actor and movement metrics for Catfish opening and neons. Frost
  Shield retains all 5,516 movement comparisons. With the separate
  recovery change, its 11,032 equipment requests agree. This local
  control still predates the Earth Commander fragment ordering
  change and has the same 2,268 inversions as its baseline.

This is an incremental timing check. It does not certify the movie
or compare final pixels.
