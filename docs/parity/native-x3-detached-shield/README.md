# P04 • Detached Frost Shield launch and receiver damage

The dry charged shield uses weapon column $16. Its detached child
uses $21. Against a row-two receiver with 12 HP the parent kills
and the child leaves 3 HP. The [CPU test](../../../tools/parity/test_x3_frost_detached_column.py)
exercises that distinction and a second one at launch. The child
can enter the same weapon walk with a different integer position
from the one copied out of its parent.

## Two position writes during launch

Use the [stage 01 setup](../../../tools/parity/test_x3_frost_scan.py)
and a dry parent in phase 4. Supply one remaining timer unit and
seed the next free slot with independent fractions. The weapon walk
sees the new child later in the same pass.

1. At $01:BC09 the 16-bit decrement reaches zero. Byte stores set
   timer and receiver lock to 180. The parent enters mode 10 and
   clears the player's firing timer.
2. After the fragment request, $01:BD43 finds $1118. $01:BD4E
   writes ID $21 and $01:BD53 writes parameter $80. The indexed
   16-bit stores at $01:BD5A and $01:BD5F copy the parent's X and
   Y integer words. The fractional bytes stay in the child slot.
3. The shared [shield initializer](../native-code/x3/x3-shared-01bad9.md)
   calls $01:8B99 before testing the parameter. This looks up the
   current player's weapon anchor. A valid pose writes Y and X again
   at $01:8BFE and $01:8C1C. With a zero anchor entry the helper sets
   carry at $01:8BE4, leaving the copied words in place.
4. The negative parameter selects $01:BB25. The child enters phase
   12 with lock zero. $01:BB3E writes only the low timer byte, so
   the test's high-byte sentinel survives.

For each lookup case the test leaves the player in place or shifts
the player by (−4, 0) or (+7, −3) before the weapon walk. These are
isolated tests of allocation, with no intervening player update.

## Receiver row 2

[Receiver entry $04:CEDC](../native-code/x3/x3-buster-hit.md) uses
the attack ID at weapon +$0A. The parameter at +$0B contributes no
bits after the mask at $04:CEE6. The row offset is $B8, relative
to $06:E4A5. The same 16-bit Y index reaches the byte load at
$04:CF0E and subtraction at $04:CF3D.

| Slot | ID | Y | Cell | Damage | 12 HP minus damage | Weapon mode before the next walk |
| --- | --- | --- | --- | ---: | --- | ---: |
| Parent $10D8 | $16 | $CE | $06:E573 | 15 | $FD, N set | 6 |
| Detached $1118 | $21 | $D9 | $06:E57E | 9 | $03, C set | 8 |

The direct test checks both columns for seven incoming HP values.
An exact match sets Z and C, reaching the lethal branch through
$04:CF42. Underflow reaches it one branch earlier. Positive
remainders write HP and inhibit the weapon. The companion test
enters the actual receiver scan at $04:CB74 for 9 and 12 HP. It
skips the retiring parent and publishes $1118 and $21. Feedback
and a terminal effect are opaque in these controlled calls.

The test supplies the receiver, including its hitbox and HP.
It does not require a movie, external graphics or a managed build.
Set `XSHARP_TEST_ROM_X3` to the pinned X3 USA image and run from
the repository root.

```sh
python -m unittest discover -s tools/parity -p test_x3_frost_detached_column.py
```
