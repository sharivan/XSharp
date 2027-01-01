# X3 first dry receiver scan

The [initial dry phase](p02-x3-dry-parent.md) starts one receiver
pass before the usual interception. On allocation $01:BAE3 increments
the slot's byte at +$30. The animation reaches phase four with timer
360 and keeps the inherited byte. The receiver sees that value before
$01:BC27 clears it in the delayed scan, at which point the timer is
359. The detached branch clears the byte at $01:BB43 during setup.

With initial values 0, 8 or 180, the first scan skips the pair and
leaves the receiver at 12 HP. With 255 the byte wraps to zero. The
same receiver then takes the lethal hit and both pair calls run before
the late scan. The isolated checks repeat the receiver on a copy of
the next state, where all four inputs allow the hit. The managed
controller previously enabled damage immediately in the zero seed case.

The corrected lock now allows the budget checks at 2804, 3863, 4617
and 5338. At 2804 and 4617 the inherited lock avoids 2,522 and 2,468
collision clocks respectively. All 4,317 earlier estimates and the 21
holds remain unchanged. Of 5,481 ordinary visits 4,321 match on CPU
clocks, device clocks and records. The other 1,160 remain open.
