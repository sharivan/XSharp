# X2 Magna Quartz, the inset and the satellites

[Report R16](field-reports-2026-12-29.md#r16-x2-magna-quartz-core-and-drones-b168)
describes missed shots at the rotating crystal. In the X2 USA routines
the artwork and the collision tests have different extents. Rotation is
not a reason to move or rotate the core.

## What receives a shot

At $2A:D001 the first eligible weapon in increasing slot order that
overlaps the crystal selects a descriptor. $08:D79A searches again from
the lowest slot with that descriptor. The selected weapon can therefore
differ from the weapon that chose the area. The response and timer both
use the area chosen on the first scan.

| Receiver | Center relative to origin | Half width and height | Response when ready |
| --- | --- | --- | --- |
| Inset $06:D866 | (0,−4) | 10 × 12 | Row $08, 60 ticks |
| Whole crystal $06:D85C | (0,0) | 24 × 40 | Row $18, 30 ticks |
| Satellite $06:D664 | (−1,0) facing right or (+1,0) facing left | 6 × 6 | Reflect, all 38 columns |

$06:D870 lists 19 IDs that can select the entire crystal. The ordinary
bullet tests the inset. $08:D902 and $08:D949 include equality on both
axes, so the bullet's center at X ±14 or Y −20..+12 can still hit, with
both bounds required at once. The next pixel outside either bound misses.
The satellite receives after movement and its first submission. An
ordinary bullet can reflect at a separation of ten pixels from its
adjusted center. The eleventh pixel misses.

A bullet at X −17, Y 0 can select the inset and miss it. A subsequent
wheel at the center then does 3 points and leaves 59 ticks. Move that
bullet beyond the wide area and the same wheel does 1 and leaves 29.
$2A:D07C consumes one tick on the hit visit. The final protected visit
still reads row $05 before decrementing to zero. A zero response does
not extend resistance.

## Checking the change

The independent original-routine checks in the research branch
(`8b67f98d`, `c64520a0`) use stage 06, marker 80. Twelve CPU tests
passed with the private X2 image. Ten of the first eleven new host
controls failed before the change. The [new contact controls](../../../XSharp.Tests/X2QuartzContactTests.cs)
and five [existing encounter checks](../../../XSharp.Tests/X2MagnaQuartzTests.cs)
passed in the silent managed fixture, 19 total. The probes separate
tangent and corner hits, the two scans, resistance on both rows, drone
admission after motion and reflection from either direction.

## The opening pass and a shared pellet

The first satellite is allocated at 1,279 ticks remaining. A slot after
the crystal has its first controller visit during that pass. An earlier
vacancy has already missed its turn. With zero initial fractions, the
first visit reaches (2994 + 203/256, 910 + 212/256) and submits the
satellite. Its next visit reaches (2998 + 23/256, 913 + 12/256) and
accepts a shot. Both placements follow that sequence, one tick apart.

The [original-routine controls](../../../tools/parity/test_x2_quartz_contact.py)
exercise both placements and a pose 4 pellet fired in each direction.
They set the second request timer and prepare a clean vacancy to test
reuse. The projectile uses the player's actual allocation helper, an
overlap at (2992, 908) and the normal weapon and enemy passes.

| Core health before contact | Core result | Satellite result | Following visit |
| --- | --- | --- | --- |
| 20 | 19, routine 8 inhibits the shot | No second hit | Pellet released |
| 1 | 0, routine 6 retains eligibility | 127 HP, routine 4 reflects | Stationary setup, then motion at four pixels back and three up |

The [packaged stage test](../../../XSharp.Tests/X2QuartzStageTests.cs)
starts at checkpoint 1. Right is held from load, then Jump on update 440
and Shot on 445, counting from zero. After update 444 the test sets X
to 2966 horizontally and optionally lowers the core to one HP. This
places the player at (2967, 916) on the firing visit without moving
the pellet or the satellite. The earlier and later slot checks also
exercise an exact tangent after the first submission.
Before the correction the lethal case ended at routine 6 and the pellet
disappeared on the following visit. The later slot now moves and submits
at initialization. This leaves the first visit ineligible and the next
one ready to reflect. The shutdown signal still starts on the visit
after defeat.

With `709ed5a3`, all 14 original checks passed alongside the six
Spin Wheel receiver cases. The 27 managed Quartz cases include two
checkpoint launches and two allocation orders. This launch checks the
native pool. Unrestricted weapon handoff keeps its separate policy.

The earlier repeated-contact fixture remains useful for resistance.
These controls do not compare the final Windows composition or certify
a recording.
