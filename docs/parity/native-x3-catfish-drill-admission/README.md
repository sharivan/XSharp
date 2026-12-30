# P04 • The last split request for Tornado Fang

An ordinary drill marks its slot for 60 updates. If another request
arrives on the exact update that clears the mark, the order of the two
slots determines whether the second shot splits.

## One visit changes the number of projectiles

The [controlled CPU and .NET comparison](../../../tools/parity/test_x3_catfish_managed_fang_admission.py)
starts at Tornado Fang observation 456, shoots at 457, then replaces the
remaining input with neutral until the listed second edge. This is a
counterfactual. The recorded second edge is at 467.

| Interval between edges | Second edge | $10D8 +$3A after dispatch | CPU slots | XSharp slots | Earlier first slot in the control |
| ---: | ---: | ---: | ---: | ---: | ---: |
| 59 | 516 | 1 | 3 | 3 | 3 |
| 60 | 517 | 0 | 2 | 3 | 2 |
| 61 | 518 | 0 | 2 | 2 | 2 |

At 517 the CPU runs $01:AB41 in the existing $10D8 drill before
$01:AB54 in $1118. The second slot sees a cleared mark and starts a
single drill. In XSharp `999a448e`, `BaseEngine.FireTornadoFang` decides
to split during player input. `X3TornadoFangControl.AdmissionMarker`
still sees one tick. The second slot therefore starts the upper drill
and a third slot starts the lower one. The player's fields, energy of
25 units, first drill and the initial movement of the second all agree.
The second parameter differs at entry, $01 instead of $00.

The order control advances the one existing weapon before the player
only on the second edge, then visits just the new weapons. This matches
the compared player and drill fields for all three intervals. The
synthetic CPU tasks resume at the same $00:8103 poll each time and run
through the next wait. They make no claim about exact interrupts in a
changed recording.

## Slot order and capacity

The [ROM-only probes](../../../tools/parity/test_x3_fang_admission.py)
use stage 01, the stationary player, a fresh press, and neutral input
between presses. They supply the reset of $1F1E from $00:D973 before
each $00:D98B visit. Two negative controls interchange the existing
drill with a later slot before the second press. Each exchange moves
all 64 bytes and leaves the active count intact.

| Earlier shot in | Next free slot | Slots after 59 visits | After 60 | After 61 |
| --- | --- | ---: | ---: | ---: |
| $10D8 | $1118 | 3 | 2 | 2 |
| $1118 | $10D8 | 3 | 3 | 2 |
| $1158 | $10D8 | 3 | 3 | 2 |

The [ordinary controller](../native-code/x3/x3-pool-f7a8-0e.md) sees
bit 6 of the other slot's active byte when it reaches the scan. A later
slot still has that bit in the 60-visit case. Any change to the managed
ordering must preserve this distinction. Advancing every earlier shot
first would misrepresent those two controls.

At $01:AA07 with D=$1118, M=8/X=8 and two reservations, the $01:AA7F
search may fail. The full-pool control marks all seven remaining slots
occupied. Carry returns set, $1118 retains parameter one and the count
stays at two. On success the count becomes three, $1158 gets parameter
$81 and carry returns clear. The split copies the integer coordinates
and preserves both slots' own fractions. The two projectiles cost one
unit together.

## Recorded input through both charges

The extended managed comparison runs the production player and weapon
entities from two neutral states. Each entry imports sub-tile position,
facing, walking timer, charge, logic clock, energy and nine retained bytes
in each of the three available slots. $04:BE53 supplies a local grid
of 47 by 13 collision cells. On each step the previous player X centers
the horizontal camera, with top fixed at 1024 in stage space. The
recording confirms that relation. No later launch position, pose,
contact or charge record drives the comparison.

| Visits | Steps | Ordinary starts | Charged starts |
| --- | ---: | --- | --- |
| 181–1340 | 1160 | 276, 457, 467 twice, 643 | 784 |
| 1651–1910 | 260 | 1679 | 1820 |

All 1,420 positions, velocities, energy values, charge and stock fields
and active counts agree. All 679 ordinary records agree on position,
velocity, animation, movement, contact budget, split variant, timers
and pending cleanup. The two shots at 467 differ by 48 subpixels in X
because $1118 retains fraction $30 and $1158 retains zero.

The uninterrupted charge build-ups reproduce the [same differences](../native-x3-catfish-drill-return/README.md)
in the firing timer and the 484 occupied charged records. In particular,
the first 15 versus 16 at 784 persists when the preceding ordinary
drill, weapon retirement and 140 charging visits are included. The
three ordinary launches between these windows encounter active enemies.
Those 473 records require receiver simulation. The controls here omit
enemy contact, rendering and sound.

## Reproduction

Set `XSHARP_TEST_ROM_X3` to the reviewed USA image. The optional managed
test also needs `XSHARP_TEST_X3_CAPTURES` for Tornado Fang and
`XSHARP_TEST_X3_WALL_MANAGED` for the directory of a trusted .NET 9 test
build of `999a448e`.

```sh
cd tools/parity
python3 -B -m unittest test_x3_fang_admission
python3 -B -m unittest test_x3_catfish_managed_fang_admission
```
