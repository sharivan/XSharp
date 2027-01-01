# X3 climb, reflected spark and charged projectiles

After [the last hold](p04-x3-catfish-climb-kick.md), the spark
at $1318 still requested one extra draw at 269. The saved lists
showed 36 inversions from 295. Inspecting the active lists before
packing through 320 also exposed 26 inversions between charges.

## Two independent requests

At 268 the spark at $1358 creates a copy in $1318. $04:F4B3
requests both draws immediately. Since the dispatcher has already
passed the copy's slot, $00:DCB7 clears its draw bit at the next
visit. $04:F254 initializes the slot and returns. Only the parent
is in the live list at 269. Both slots submit again at 270.
This changes visibility on the initialization visit alone.

At 294, $04:EDA1 writes queue two in both Caterkiller projectile
records even when the old queue is eight. Neither draws on the
initial visit. At 295 both follow the dust. Its selector +$12 is
zero, which puts it in the second list (counter index 1). The
list with selector two contains $0B48, $1318 and $1358 in
ascending slot order.
The charges now submit by their physical projectile slot.

## Controls

Both unassisted assertions failed before the change, with one
extra request and 62 reversed pairs. The expanded
`test_x3_climb_actor_slots` passes 10/10 using
`XSHARP_TEST_X3_CATFISH_CLIMB_TRACE` and the private sources.
Displays 1–320 link 5,072 records. All available actor fields
agree, including 90 belt records and 65 retained velocity pairs.
All 7,471 comparable pairs agree across the 2,509 live entries.
The eight holds are unchanged.

All 8,111 available saved pairs in the 1,364-state run agree.
Another 2,964 pairs lack saved indices. The 1,234 unlinked
records and the later idle, velocity and camera differences
remain open. These counts cover the measured records only.

The two prefix checks now sample the same uninterrupted CPU pass.
The test copies outcomes, field counts, order, holds and discrepancies
at 236 and 320, then validates the rest of the trace and both digests.
Those observations were identical to the two independent runs. A
local Python 3.14 measurement on the same input used 10.93 CPU seconds
instead of 19.04 for these checks.

The focused C# controls passed 220/220, including the
Caterkiller and MetaCapsule families, the complete task
admission checks, terrain, collisions and arm projectiles.
