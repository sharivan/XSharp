# B167 • X3 Spinning Blade recontact and penetration

**An ordinary blade scheduled for removal can still hit.** In the
controlled 12 HP then 1 HP case, both blades hit once. On the next
logic visit the second blade in mode $0A kills the surviving body,
even with its display byte cleared. Only its weapon gate prevents
that overlap in the paired control. A charged disc behaves differently.
Killing both bodies leaves the disc attached. A surviving body releases
it on the same update.

The [CPU test](../../../tools/parity/test_x3_b167_blade.py) launches the
weapons from the existing [standing setup](../../../tools/parity/test_x3_bank01_successors.py).
It supplies the charged-release flag for that variant and drives
the player plus actor passes at $00:D98B through the boundary
$00:DA08. The stationary controls place initialized enemy slots
$0D58 and $0D98 at the first weapon's position. The first encounter
is logic visit 6 for the normal pair and 22 for the extended disc.
These are fixture clocks, independent of the Catfish movie.

## Ordinary pair

The early weapon walker runs before the enemies. Both $10D8 and
$1118 use player column $0A, geometry $B9BC. Row 2 costs 9 HP.
The [shared scanner](b167-x3-scanner.md) jumps to the first overlap.
A hit that leaves the target alive locks that blade. Both the first
and second Crablaster therefore lose nine when starting at 12.
On the next visit both blades enter $01:A150. They become pending
mode $0A, retaining both occupied slots. $01:A182 and $02:D933
free them one visit later.

With only one target, $10D8 debits it first and $1118 is still
available next time. A 12-HP Crablaster goes to 3 then zero.
[A 31-HP Hamma Hamma](b167-x3-hamma.md) goes to 22 then 13.
The two HP changes use separate blades.

| Starting HP | First pass | Blade modes after that pass | Following pass |
| --- | --- | --- | --- |
| 12, 12 | 3, 3 | $08, $08 | 3, 3 |
| 1, 12 | 0, 3 | $08, $02 | 0, 0 via $1118 in mode $02 |
| 12, 1 | 3, 0 | $08, $06 | 0, 0 via $1118 in mode $0A |

The latter two controls change only initial HP. With 1 first, the
same $10D8 is seen in mode $06 by the next body. With 1 second,
$1118 enters its next weapon dispatch with a lethal response and
+$30=0. It switches to $0A **before** $04:CF60 selects $06 again.
Clearing $1118+$0E before dispatch still admits that hit. Setting
+$30 to 1 in the same hidden state prevents it. The blocked blade
clears on visit 8. The accepted one clears on 9.

## Charged disc, hub and cable

The three records use column $13. The disc at $10D8 has descriptor
$BA82. The hub at $1118 and cable at $1158 have +$30=1 and
descriptor zero. Only the disc delivers the 30-point row 2 debit
at $06:E570. The late weapon walker resolves the response
**after** the bodies.

| Initial HP in scan order | After visit 22 | Weapon modes at end of 22 | After visit 23 |
| --- | --- | --- | --- |
| 12, 12 | 0, 0 | $02, $02, $02 | Disc attached, both links present |
| 31, 12 | 1, 12 | $08, $0A, $0A | Disc released, links gone |
| 12, 31 | 0, 1 | $08, $0A, $0A | Disc released, links gone |

The 31-point cases are checked both with the ordinary guard's real
HP and with a Crablaster seeded to 31 to keep the actor type fixed.
In the 12,31 order the second body still sees the disc in mode $06.
In the reverse order the first survivor blocks the second debit.
The 12,12 run ends with a lethal response. $01:B753 clears +$30
and restores mode 2 before the hub and cable inspect the leader.

Modes 4 and 8 both reach $01:B75C and set substate 8. $01:B52E and
$01:B535 inspect the leader mode and gate. Both links schedule
removal at $01:B53A on the same pass. $01:B7A9 decrements the
counts on the next one. $1F35 and $0A0D then go from 3 to 1.
The same release occurs for the explicit row 1 zero value
and row $0D reflection controls. No receiver loses HP in either
case. With the ordinary guard and left-facing disc, the display
byte clears at 45. Mode $0A follows on 46 and the last slot and
counts clear on 47. No other debit occurs.

## Why the released velocities differ

$01:B48E stores $E0 at +$1F on both headings and $01:B490
clears +$1E. Each response visit sets nominal velocity at
$01:B765 and $01:B76B. $01:B689 calls $02:D6F8, which subtracts
the **unsigned** +$1F from the horizontal component at $02:D715.
The resulting horizontal rates in 1/256 pixel units are
+1824 after facing left and −2272 after facing right. Both rise
eight pixels per update. The ±2048 nominal rates reappear if
the test clears just +$1F at the encounter. Four consecutive
coordinates and fractions on each side verify the repeated write.

## Reproduction

Set `XSHARP_TEST_ROM_X3` to the pinned private US image. The test
uses the response observer from [the Fang comparison](b167-x3-fang.md).
Run from the research root

```sh
python -B -m unittest discover -s tools/parity -p 'test_x3_b167_blade.py' -v
```
