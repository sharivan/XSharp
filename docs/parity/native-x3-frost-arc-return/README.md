# P02 and P04 • Frost Shield after Earth Commander releases an arc

The retained arc position does not explain the interruption between
733 and 734. Under the observed interrupt positions, replacing the
old fractions changes two bytes of an empty projectile slot at those
observations. All 138,744 instruction addresses from 721 through 734
occur in the same order. The same substitution for another released
arc first changes a spark's integer Y at 1045.

## The last visit

The [CPU test](../../../tools/parity/test_x3_frost_arc_return.py)
replays 13 selected Frost Shield updates from the preceding scheduler
wait, checking all 8,192 low-WRAM bytes on each. The original player
input and interruption positions are supplied. These visits include
28 arcs entering retirement with an owner in routine 04 or a zero
owner display byte.

On all 28, the counter at +$39 falls before the ADC at $04:ED55.
The child has both new fractions by the parent phase check at
$04:EC85. The eight ordinary arcs enter this ADC with carry clear.
Of the 20 rotating arcs, six enter with carry clear and 14 with
carry set. The [independent ROM controls](../native-x3-catfish-earth/README.md)
give the register widths and separate the attribute comparison from
the incoming carry.

The test follows the two stored fractions until the next reservation.
It checks each intervening observation, including the case where
$1398 leaves routine 04 at 840 and receives a new arc at 841 without
an observed vacant row.

| Next occupant | Changed position on the last projection | Same position |
| --- | ---: | ---: |
| $04 arc | 14 | 4 |
| $09 spark | 7 | 0 |
| $03 rotor | 1 | 0 |
| No new reservation before the recording ends | 2 | 0 |

## Controlled replacements

The paired runs start again at the waits just before the listed ranges.
Only the two fractions of the chosen vacant slots are replaced with
those seen immediately before the old arc's last projection. The test
compares the entire sequence of CPU instruction addresses and every
byte of the resulting low WRAM.

* At 397 both $1358 and $13D8 move from (107,201) to (108,233) in
  their fractional bytes. $1358 keeps these through reservation at
  721 and initialization at 722. Its new arc projects at 723 and
  eliminates the difference.
* $13D8 is vacant on 733 and 734. Only $13DC and $13DF still differ.
  The new arc enters at 777, retains the reservation through 778,
  initializes at 779 and replaces its position at 780. All low WRAM
  agrees at 780 and 781.
* At 917, $1318 retains Y fraction 222 after the last projection.
  Substituting 158 before the spark reservation at 1042 changes no
  integer until 1045. Then the native Y is 1156 and the control Y
  is 1155. Both reach 1154 on 1046. The earlier difference persists
  that step in the previous-position byte at $133C. The integer Ys
  differ again at 1047. The instruction paths agree through 1047.

These controls preserve the interrupt inputs. They do not predict
interrupt times from the cost of skipping an entire native branch.

## Exposure of later sparks

All seven sparks occupy the intervals below in the recording. The test
reconstructs their 16.8 motion for all 557 occupied records. Their
horizontal speeds are ±361 and their vertical speed is 361 upward,
in units of 1/256 pixel. The first two observations hold the spawn
coordinates. Applying the earlier fractions with the same speeds
changes at least one integer coordinate on 279 observations.

| Last arc | Slot | Spark reservation | Occupied rows | Unequal integers | First unequal |
| ---: | --- | ---: | ---: | ---: | ---: |
| 917 | $1318 | 1042 | 98 | 24 | 1045 |
| 918 | $13D8 | 1395 | 98 | 64 | 1397 |
| 918 | $1418 | 1395 | 98 | 65 | 1397 |
| 2059 | $1318 | 2098 | 98 | 25 | 2102 |
| 2059 | $1358 | 2098 | 65 | 34 | 2100 |
| 3029 | $1418 | 3135 | 2 | 0 | None |
| 4742 | $1358 | 4912 | 98 | 67 | 4914 |

This last comparison holds the observed lifetimes fixed. It does not
measure the full gameplay response to a changed collision, an earlier
retirement or a different camera crossing. It also does not count
these observations as field errors in a live XSharp run.

## Reproduction

Set `XSHARP_TEST_ROM_X3` to the pinned USA image and
`XSHARP_TEST_X3_CAPTURES` to the directory of private recordings.

```sh
cd tools/parity
python3 -B -m unittest test_x3_frost_arc_return
```
