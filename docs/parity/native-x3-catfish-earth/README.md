# P04 • Earth Commander and the last position of a retiring arc

## Current controller check

The unmodified arc now retains its final position. The test checks
that explicitly applying the old correction has no effect. Omitting
the carry still changes both $1358 and $1398 at 1882, 1980 and
1981, so the comparison exercises reuse of the same physical slots.
The live angular sweep is checked separately from the inactive
contents of +$36. The isolated firing timer still gives 15 instead
of 16 at 784 and 1820.

## Earlier investigation

The six X3 recordings in the field report include a complete Tornado
Fang route. The historical reader matched all 1,057 moving enemy
records and 1,470 projectile records on this route. A finer comparison
finds a difference on a retiring Earth Commander arc. A position
omitted at 1536 changes the fractions on a later shot at 1793.

The [controlled XSharp run](../../../tools/parity/test_x3_catfish_managed_earth.py)
uses the initial pool state and the four ROM markers. Once X starts
moving, the only further inputs from the recording are controller
buttons. This removes the external projectile reservations and body
fractions used by the [previous Crablaster test](../native-x3-catfish-drill-full/README.md).

## One pass from the initial state

The scanner reads the managed position of X after movement, using
integer X minus 128 for the left edge and 1024 for the top. These
bounds hold through all 2,035 steps in the recording. Camera movement
exposes [placements 62–65](../native-placements/x3.md#stage-05).
The two $11 markers create Crablaster bodies. The two $06 markers
create Earth Commanders. The managed 15-slot enemy pool begins with
$0D18 reserved throughout by the [stationary platform](../native-x3-gravity-deck/README.md).
All eight projectile slots begin vacant.

| ID | Record | Newly reserved | Initialized | Total |
| --- | --- | ---: | ---: | ---: |
| $11 | Crablaster | 3 | 526 | 529 |
| $06 | Earth Commander | 4 | 524 | 528 |
| $03 | Rotor | 4 | 520 | 524 |
| $04 | Arc | 48 | 348 | 396 |
| $09 | Spark or ring | 7 | 543 | 550 |
| | Total | 66 | 2,461 | 2,527 |

Every address, ID and transition from reservation to initialization
agrees. This includes the third Crablaster at $0D98. The previous Earth
Commander leaves fractions (107,217) there at 1420. Those bytes reach
the new body at 1732 through the managed slot release and reuse paths.
The player comparisons retain the two firing timer differences at
784 and 1820. Position, velocity, health, energy, selection, active
weapon count and charge state stay in agreement.

## The write before removal

`EarthCommanderArc.UpdateController` in XSharp `999a448e` requests
retirement and returns early when its owner disappears, retires or
loses submission. The [CPU control](../../../tools/parity/test_x3_earth_arc_return.py)
starts the projectile dispatcher at $04:EC0A with DBR=$06, D=$1398
and both register widths at eight bits. It makes two distinctions.

* On an ordinary arc, $04:ED03 can mark the child for retirement.
  $04:ECB3 still decrements the timer. At 1535 this leaves five
  native ticks and six managed ticks on both $1318 and $1398.
* On a rotating arc, $04:ECC3 compares the owner's attributes with
  the child's cached byte. The timer helper preserves the resulting
  carry. $04:ED55 adds the owner's horizontal speed and this carry to
  its 16.8 X position. $04:ED6B sets carry again before subtracting
  vertical speed. The test checks positive and negative speeds across
  a word boundary. The owner phase and display tests at $04:EC85 and
  $04:EC8C come after the coordinate writes.

A released owner still has readable fields. Its header can be zero.
With attributes $2B and cache $6B the compare clears carry. With
attributes $6B and cache $2B it sets carry. The latter converts
fraction 231 to 232 on the first and only active projection at 1882.
The assembly check varies the incoming carry and both rotating
variants. The same two fractions survive $02:D933, the pair request
at $07:9CF1, and initialization of the next ordinary arc.

| Slot | Last rotating projection | Next reservation and initialization | XSharp fractions | CPU fractions |
| --- | ---: | --- | --- | --- |
| $1418 | 1536 | 1793 and 1794 | (0,176) | (25,151) |
| $1358 | 1882 | 1980 and 1981 | (231,7) | (232,7) |
| $1398 | 1882 | 1980 and 1981 | (96,192) | (232,7) |

The standard managed run has nine unequal X fields and six unequal Y
fields across these nine slot observations. A second control writes
only the final rotating position in the test host. It uses the last
managed owner origin and velocity. On these first rotating visits the
cached byte differs only in bit six, so right-facing owners contribute
one subpixel. That shortcut is restricted to this trace. The second
run gives all native positions. A third control omits the carry and
keeps six one-subpixel X errors, in $1358 and $1398 on all three
listed observations. None changes integer coordinates, player fields
or the other recorded actor fields.

## Separate raw fields

The test keeps these differences in all three runs.

* At 1355, $0DD8 enters hover with +$36 equal to one. The managed
  `angle` field starts at zero. The raw values differ on 224 body
  observations outside the active sweep. These include hover residue,
  the vector index after the last sweep step and reuse as a support
  flag. The active sweep indices agree.
* The managed direction and bit six of +$11 differ on 199 Crablaster
  child observations starting at 1365. Both components of movement
  agree for the 511 lateral spark observations and 32 stationary ring
  observations. The pending death action still differs at 1538.
* Six last arc visits retain an extra timer tick. On four rotating
  exits the facing change is also missing. The first different arc
  timer occurs at 1535, before the first coordinate difference.

## Reproduction and limits

Set `XSHARP_TEST_ROM_X3` to the pinned X3 USA image. For the managed
test set `XSHARP_TEST_X3_CAPTURES` to the directory of private recordings
and `XSHARP_TEST_X3_EARTH_MANAGED` to a trusted current .NET 9 build
with XSharp.Tests, XSharp.Enemies.Common and XSharp.Enemies.X3. The
enemy assembly needs Crablaster and Earth Commander metadata and the
Crablaster animation table under their usual resource names.

The historical local build compiled unchanged enemy source with the
logical indices, timings and collision geometry. It had a zero palette
and empty one-pixel entries for all 34 Crablaster and 32 Earth Commander
frames. The control drives the production player and selected
controllers on a blank test stage using the ROM foreground. It does
not measure graphics, sound, the complete effect bank, the RNG stream
or exact interrupt positions. Its two alternate writes are experiments
confined to the test process. The engine and recordings are unchanged.

```sh
cd tools/parity
python3 -B -m unittest test_x3_earth_arc_return
python3 -B -m unittest test_x3_catfish_managed_earth
```
