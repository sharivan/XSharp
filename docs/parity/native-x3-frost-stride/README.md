# P04 • Frost Shield from pause through the ordinary casts

The [managed comparison](../../../tools/parity/test_x3_catfish_managed_frost_stride.py)
follows X3 USA Frost Shield to 2759, immediately before the first
charged cast. The current controller reproduces the timing and size
of the fourth drop. A second difference crosses a weapon-slot reuse.
A byte retained by an arm orbiter appears as a shield timer at 1426.

## Starting from pause

The [earlier control](../native-x3-frost-earth/README.md) covers the
player and moving actors through 1120. The extension also needs the
small-effect pool. Three headers at $1858, $1878 and $1898 have value
$0100 at the paused start. The first-free allocator tests a word.
Importing them unchanged would reserve three extra slots and move
the first reader to $18B8.

[The CPU pause control](../native-x3-frost-schedule/README.md) now
runs first. It checks all 8,192 low-WRAM bytes on the twelve startup
observations. Those three words become zero at 3. The two active
records at $1818 and $1838 remain reserved. The managed host starts
from the resulting gameplay state. It also restores the four original
sub-tank entries, three owned, using `RestoreMovieReserves`.
Only the buttons and the previously measured hold schedule enter the
managed run after startup. No subsequent actor positions, occupancy,
weapon state, pickups or RNG values enter the host.

The host keeps each of the four Catfish markers associated with its
live owner. When the camera crosses the column at X 2096 again at
1674, the Earth Commander at $0D98 is still present. Another
reservation there would push the next Crablaster into the wrong slot.

## A controlled change of sign

Both paths now keep the controller's own
[final arc projection](../native-x3-frost-arc-return/README.md).
The comparison through 1416 reverses the horizontal displacement
of each walking Crablaster after its managed update. Collision and
terrain checks inside that call are unchanged. The full run uses
the production patrol direction. The [independent CPU experiment](../native-x3-frost-turn/README.md)
tests both the shift and forward probe decisions directly.

| Observation | Reversed step | Controller |
| --- | ---: | ---: |
| First different X at 1120 | 2130 | 2126 |
| X at 1394 | 2152 | 2104 |
| Frost Shield hit | 1395 | 1414 |
| Next health drop | Small at 1396 | Large at 1415 |
| Game RNG at 1396 | $4389 | $E98C |
| Game RNG at 1415 | $27D5 | $27D5 |

Actor outputs differ from 1120. Shield outputs differ from 1395 and
item outputs from 1396 through the comparison end. Player fields
and the arm shot agree between the runs. The game RNG differs for
exactly nineteen observations. The controller gives the recorded
result, including the later two-unit reserve credit.

## Weapon and item lifetimes

The arm shot at 1127 contains one $1D core and three orbiters.
The test compares 279 weapon records, with position, speed, inhibit
flags, pattern, timer and render class. It checks animation only
where the controller initializes it. Six [$32 readers](../native-code/x3/x3-pool-f527-32.md)
contribute 297 more records. The checks include their original slots,
subtypes, submission decisions, integer positions and selectors.
They start on the $7F00 sentinel and retire as their circular pages
drain.

At $01:C2CE, the [orbiter](../native-code/x3/x3-pool-f7a8-1d.md)
with variant 3 selects $7F:BA00. The address word at +$39 of $1118
is still $BA00 after the orbiter leaves at 1205. The next ordinary
shield reuses +$3A. XSharp's logical history page does not publish
its address there. The managed timer stays at 2 while the recorded
byte is $BA for seventy observations, 1426–1495. Both become zero at
1496. All 2,849 ordinary shield observations agree in routine, phase,
position, image and remaining animation duration.

Six drops in $1518 give 596 item records. The first two refill HP.
Full-health collections at 847, 1489, 1659 and 2498 raise the first
reserve to 1, 3, 5 and 7 units. The three large reserve pickups stay
in the pool during a four-update cue. The control checks the slot
and meter without playing any sound.

## Recovery and remaining differences

The headless host manually activates the selected actors in pool order.
It now removes each pending entry before firing its spawn notifications.
Otherwise the life pickup at 349 lets the recovery pass initialize the
same four fragments twice. The extra eight draws at 350 leave $1462
instead of the recorded $C4EE at $09D6. The test checks every game
RNG word, the six pickups and all four reserve changes.

Across 2,747 observations after pause the selected player fields,
RNG and reserve units agree. All 6,795 enemy and projectile records
have the expected slot, kind and activity. The earlier differences
in rotating arc position, direction, timers, Crablaster death action
and lateral spark orientation have closed. The test compares those
fields directly, including the carry on the two arcs at 2045–2058.

The remaining actor differences are 241 observations of Earth
Commander's managed sweep angle and raw +$36, which also stores
support and inactive values. The test compares death steps separately
from the last live movement phase. The seventy shield observations
described above retain the slot-history difference.

These are controlled gameplay measurements in a headless test stage.
The host does not predict NMI timing, run the graphics pipeline,
verify sound or render the effects. The local enemy build uses
collision and sequence metadata, zero palettes and empty frames.
The displacement and arc projections are confined to test objects.

Use the same `XSHARP_TEST_ROM_X3`, `XSHARP_TEST_X3_CAPTURES` and
`XSHARP_TEST_X3_EARTH_MANAGED` as the
[actor host](../native-x3-catfish-earth/README.md). In addition, set
`XSHARP_TEST_X3_FROST_INITIAL_WRAM` to the matching private initial
WRAM dump. From `tools/parity`, run the three consumers of
`native_x3_catfish_enemy_control.py` together.

```sh
python3 -B -m unittest test_x3_catfish_managed_earth \
    test_x3_catfish_managed_frost_earth test_x3_catfish_managed_frost_stride
```

The [B167 receiver study](../cloud-reviews/b167-x3-frost-managed.md#reproduction)
uses a separate build at `b278f85d`. Point
`XSHARP_TEST_X3_EARTH_B2_MANAGED` at that build to run the four
historical groups together. Only these groups enable `X3_B167` in the
probe. They retain the old arc projection and patrol reversal. The
current controller already applies those rules.

```sh
python3 -B -m unittest test_x3_b167_frost_managed test_x3_b167_earth \
    test_x3_b167_tail test_x3_b167_child
```
