# P02 and P04 • Frost Shield through the first Crablaster step

From the paused Frost Shield starting state, the compared XSharp
player and weapon fields agree at all 1,108 observations from 13
through 1120. This includes 865 shield records and three health drops
with 177 item records. The controller projects the retiring arc at
397 and preserves the outgoing fraction for the new spark at 1042.
Crablaster steps from X = 2128 to 2126, retaining fraction 206.

## Inputs and scope

The [actor control](../../../tools/parity/native_x3_catfish_enemy_control.py)
is shared with [Tornado Fang](../native-x3-catfish-earth/README.md).
It uses the current gameplay types in the private headless
host. The ROM supplies foreground cells and the four placements.
The initial save supplies X, charge, energy, HP, object reservations,
retained slot fields and the game RNG. The test verifies that the
compared player fields, RNG and gameplay counter hold across the
first twelve pause observations. It begins the gameplay loop at 13.
It does not emulate the pause transition.

The subsequent inputs are P1 buttons and the previously established
[interruption schedule](../native-x3-frost-schedule/README.md).
A held observation repeats the previous output. At 828 the CPU
reached the late wait and the gameplay counter advanced. The test
does not predict NMI latency. A repeated output checks the selected
fields only, with no claim that the entire scene is idle.

The [comparison](../../../tools/parity/test_x3_catfish_managed_frost_earth.py)
advances the player, real Frost Shield attacks, both enemy pools,
health drops and selected effects. It supplies no subsequent actor
coordinates, shot reservations, damage, item amounts or RNG values.
One stationary slot at $0D18 remains occupied throughout. The clock
and camera follow the same controlled update order used in the
earlier probes. The four placements enter when the scanner crosses their camera
bands. No admission timestamps are supplied.

## Drops and held visits

The test checks player velocity and displacement, shooting, charge,
weapon selection, energy and HP. For the shields it checks type,
routine, phase, position, timer, image and remaining duration.

The gameplay RNG at $09D6 advances with the managed update. Crablaster
and Frost fragments must also initialize. Advancing those two kinds
of fragments alone eventually exhausts the shared small-effect pool
because the frost trails and dash effects do not return their slots.
With those other effects active, all 1,108 end-of-visit RNG words
agree. The snapshots do not prove a particular ordering of rolls
within an update.

| Drop | Managed request | Original +$0B | Collection | First resumed item pass |
| ---: | --- | ---: | ---: | ---: |
| 291 | Small health | 02 | 349 | 358 |
| 721 | Large health | 00 | 763 | 768 |
| 787 | Small health | 02 | 847 (sub-tank) | No hold |

The first pickup takes HP from 19 to 21. The second reaches the cap
of 22. At 847 the recording credits one unit to the first sub-tank
($1FB7 changes from $80 to $81). The managed host checks the third
item and its collection at full HP. Its comparison excludes reserve
energy because this host does not import the sub-tanks.

For the first two pickups the item gate holds the body pass, then lets it
resume one update before the player. The test checks the item slot,
size, activity, both coordinates in 1/256 pixels, vertical speed and
collection. It also checks the recorded camera holds at 349–357 and
763–767. During the first crossing of the interruption, both 733 and
734 have game RNG $37E0, two live shields and the same item state.

## Enemy and projectile differences

Both runs have the expected occupancy, IDs and activity over 1,701
enemy and projectile observations. The one remaining field difference
is the Earth Commander angle. Raw +$36 and the managed angle differ
thirteen times, including eleven observations from 905 through 915.

The earlier comparison at `999a448e` differed on Crablaster's lethal
action, the first two-pixel patrol step,
outgoing arc timers and the facing of six rotating arcs. It needed a
test-only projection to move the first outgoing arc at $1358 by
1/256 pixel in X and 32/256 in Y at 397. Without that projection a
new spark at $1318 inherited Y fraction 158 instead of 222 at 1042.
The quarter pixel changed 79 positions through 1120, including
nineteen integer coordinates. The [CPU controls](../native-x3-frost-arc-return/README.md)
isolate the final ADC and slot reuse.

The test now requires equality of the controller and the independent
projection on every visit. It checks the first arc against the exact
integer and fractional coordinates, then checks all 79 spark records
against WRAM. It also requires the original lethal action and patrol
direction on both paths. See the [stride control](../native-x3-frost-stride/README.md)
for the negative patrol test, the shared spawn queue and the limits of
these comparisons.

## Running the checks

Use the [private X3 actor build](../native-x3-catfish-earth/README.md)
and the same three environment variables, `XSHARP_TEST_ROM_X3`,
`XSHARP_TEST_X3_CAPTURES` and `XSHARP_TEST_X3_EARTH_MANAGED`.
The isolated build used original collision and animation metadata,
empty one-pixel frames, zero palettes and muted output. No media or
recordings are part of the test. The shared controller replaces the
inline host formerly in `test_x3_catfish_managed_earth.py`. Run both
paths after changing it.

```sh
cd tools/parity
python3 -B -m unittest test_x3_catfish_managed_earth test_x3_catfish_managed_frost_earth
```
