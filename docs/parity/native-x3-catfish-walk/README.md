# B99 and P04 • Resuming an X3 walk after an HP drop

**The second half of the walk starts with a new first cell.**
On the Frost Shield recording, clearing both managed walking counters
once at 4369 removes all 111 differences in image and duration through
4479. Clearing either counter by itself still leaves 111 differences.
The next eight dash poses agree in all four controls.

This is the X3 comparison for ordinary health drops in B99. The primary
X2 report and permanent Heart Tanks have different evidence.

## The CPU starts a new row

The [ROM tests](../../../tools/parity/test_x3_pickup_walk.py) start
action $04 at (512, 192) with 14/22 HP, DBR=$06, M=8 and X=8.
They supply held left and floor bits, dispatch from $04:8213 through
the return to $04:8244, then call the [item action](../native-code/x3/x3-sub-tanks.md)
at $01:D820 after the player. This starts at successful contact,
without a collision query.

Both the two-HP and eight-HP pickups enter the hold through $04:D0E8.
The player consumes $98 and remains at $18/00 for 9 or 33 visits.
HP increases every fourth visit. Horizontal position, script pointer,
image, ticks and firing timer are unchanged throughout the hold.
The release at [$04:D130](../native-code/x3/x3-boss-door.md) posts
$84 and clears bit 7 of $0A7D through $04:D15C. On the next player
visit $04:B900 gives $04/00 and $04:8238 is skipped. The [walk setup](../native-code/x3/x3-player-states.md)
sets the substate to two, loads the speed and installs the row via
$04:83FE. This happens before the direction and support checks.

| Contact row | Distinct image/tick pairs | New script | After moving left |
|---|---:|---|---|
| Neutral | 26 | $3F:CEE3 | Image 3, one tick |
| Firing | 28 | $3F:CF88 | Image 13, two ticks |

All 108 combinations of phase, row and size take the same path for
their row. The firing control supplies a long positive +$50 to keep
the selector stable over the whole cycle. It tests the timer branch,
without claiming a natural single-shot duration of 31 visits.

After contact on moving visit 19, reversing moves +376/256 and
consumes the first tick. Releasing the direction or supplying a
blocking wall requests idle without moving. The resume count at
+$4F is ten on release and zero at the wall. Losing floor requests
fall. Those three exits keep the full duration of the newly installed
cell, two ticks for neutral or three for firing.

## The two counters

The [original health comparison](../native-x3-catfish-managed-health/README.md)
found the first different walking cell at 4369. At `999a448e` the
screen clock calls `ResumeX3PickupMotion` after release. The player
continues to report `WALK` throughout the hold. Since `SetState`
only resets the walk counters when entering from a different state,
the next free update continues the previous cycle.

The [controlled replay](../../../tools/parity/test_x3_catfish_managed_walk.py)
varies two private fields just after that screen call and before
the player tick. The table shows image/ticks.

| Sample | CPU | Original | Clear frame only | Clear ticks only | Clear both |
|---:|---|---|---|---|---|
| 4368 release | 10/1 | 10/1 | 10/1 | 10/1 | 10/1 |
| 4369 first free visit | 3/1 | 11/3 | 4/2 | 10/2 | 3/1 |
| 4479 last walk | 6/3 | 3/2 | 6/2 | 12/2 | 6/3 |
| 4480 dash | 54/1 | 54/1 | 54/1 | 54/1 | 54/1 |

The fields are `x1WalkGunFrame` and `x1WalkGunRemaining`.
Across 576 observations using the recorded input, all four runs
preserve exact relative motion, velocity, HP, capacity and eight
buster and stock fields. The 4343 request has no active walk cell
in the fixture. The comparison of poses starts at 4344 and skips
the interruption at 4355.

The separate size and phase comparison starts from the same
walking entry with 14/22 HP and continuous left and charge. In
3,900 observations before, during and after each hold, the two
runs differ only in image and duration. The first free cell
differs from the CPU in 50 of 52 original entries. On visit 26
the prior cycle happens to be back at image 3 with two ticks,
which masks the difference for either pickup size. With both
counters cleared, all 52 entries and their following cells agree
with the start of the CPU cycle. This managed comparison covers
the neutral row. The firing row and support variants above are
CPU controls only.

## Reproduction

Set `XSHARP_TEST_ROM_X3` to the reviewed USA image. The optional
managed check also needs `XSHARP_TEST_X3_CAPTURES` for the private
Frost Shield recording and `XSHARP_TEST_X3_WALL_MANAGED` for a
trusted .NET 9 test build of `999a448e`.

```sh
cd tools/parity
python3 -B -m unittest test_x3_pickup_walk
python3 -B -m unittest test_x3_catfish_managed_walk
```

Only the second module defines `X3_PICKUP_WALK` for the [screenless
fixture](../../../tools/parity/test_x3_catfish_managed_health.py).
The usual health test omits the diagnostic input and writes.
No engine source changes, rendering, other actors or uninterrupted
stage replay enter these controls.
