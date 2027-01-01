# P04 · Catfish work before the first interrupted submission

In the X3 USA [opening](p04-x3-catfish-buster-order.md), display 537
finishes the movement and camera work. The following display at 538 holds
both counters. The [interrupt trace](p04-catfish-interrupts.md) finds the
deck at `$03:8F9C`. The control at 832 also leaves `$09CE=FF` in the
sample. Here `$00:812E` clears the post 126 master cycles before vector
entry and 833 advances. The posted byte alone cannot decide admission.

## Stationary deck

The [route-four lift](../native-code/x3/x3-actor-26.md) checks progress
before consuming its upper stop delay. At `$07:E49B` the lower stop jumps
straight to DEC. Its byte wraps from 0 to 255. At the upper stop fewer
than two weapons, eight weapons or either story flag in `$1FD8 & 30`
leave the delay untouched. An eligible zero delay reaches the two
integer transfers even with no passenger. A transfer can therefore call
the terrain service for the empty vehicle.

[CPU variants](../../../tools/parity/test_x3_catfish_actor_work.py)
change only the incoming direction, delay, acquisition bytes and story
flags at deck dispatch. The corresponding
[import tests](../../../XSharp.Tests/X3LiftDelayTests.cs) failed seven
of twelve cases before the deck update. All twelve pass now.

## Master cycles

The new clocks replace work previously left in the measured remainder.
Each body excludes its nested motion, terrain, window, hit, animation and
receiver services where present. The tests check each service index,
the incoming actor and the resulting state. Unsupported branches stay in
the remainder.

| Service | 537 | 832 |
| --- | ---: | ---: |
| Remaining before | 15,936 | 23,514 |
| [Crablaster sparks](../native-code/x3/x3-actor-crablaster.md) | 1,034 + 1,280 | 0 |
| Waiting deck | 4,076 | 0 |
| [Idle Head Gunner](../native-code/x3/x3-actor-head-gunner.md) | 3,318 | 6,636 |
| [Camera regions](../native-code/x3/x3-event-00.md) | 1,522 + 2,588 | 3,130 |
| Continuing fall or jump | 2,118 | 1,876 |
| Remaining after | 0 | 11,872 |

The spark reads its previous submission at `$04:CB3C`. Only the second
spark reaches the player comparison. Each gun checks both hit regions.
The first camera region misses the player while the second writes two
limits. In the fall, `$04:AFA6` chooses horizontal speed before the
signed clamp and gravity. Direction, signed extra displacement, clamp
equality and an active kick have independent controls.

At 537, 114,276 actor cycles, 30,166 dispatch cycles and 132,798 camera
cycles give all 277,240 CPU master cycles from `$00:9987` to `$00:9C54`.
Display refresh stalls are added separately. At 832 the remaining work
covers a missile, two large health items and five trail particles.
Frost Shield through 733 has 161 supported spark calls across 94 tasks.
137 used the player path. Together they account for 200,176 more cycles,
reducing the measured remainder from 870,718 to 670,542.

## Repeat privately

Use the US X3 image and the three existing private capture directories.
In `tools/parity`, set `XSHARP_TEST_ROM_X3`, `XSHARP_TEST_X3_CAPTURES`
and `XSHARP_TEST_MOVIES`, then run

```sh
python -B -m unittest test_x3_catfish_actor_work test_x3_catfish_interrupts
python -B linux_x3_task_clock.py "$XSHARP_TEST_X3_CAPTURES" --work "$XSHARP_TEST_X3_CLOCK" --complete-frost
```

Point `XSHARP_TEST_X3_CLOCK` to a private output directory and run the
Release tests matching `X3TaskClockCaptureTests` and `X3Lift`.
The existing capture logs report one Waterbox hash warning and two X11
BadMatch warnings per game run. Verification covers 5,516 Frost, 1,355
opening and 1,364 climb samples. Only the derived service inputs feed
these timing tests.

The deck fix leaves the unassisted opening's first position difference
at 538. Closing the measured actor remainder at 537 still requires a
separate integration of the live scheduler. Neither movie is certified by
this measurement.
