# B167 • What ends the X3 weapon scan

Returning zero from $04:CB74 is insufficient evidence that a weapon
can keep hitting. On the US X3 CPU a zero **table value** can mark a
receiver and spend a contact. A reflected weapon can return zero too.
So can a scan that never reaches geometry. The
[scanner tests](../../../tools/parity/test_x3_b167_scanner.py) check
the writes and overflow flag as well as A.

## Same drill, different response

The control starts at the [Catfish drill](b167-x3-fang.md) enemy
boundary. Both drill variants overlap a 12-HP ordinary body.
The row changes below are explicit inputs to the shared routine.
They do not establish that Crablaster itself selects every row.

| Inputs | A, V | HP byte | Body mode, hold | Drill mode, gate |
| --- | --- | --- | --- | --- |
| Receiver +$0E=0 | 0, 0 | $0C | $02, 0 | $02, 0 |
| Row 1, response 0 | 0, 0 | $8C | $0A, 16 | $08, 1 |
| Row 2, normal column $0E | 1, 0 | $8A | $0A, 16 | $08, 1 |
| Row 2, charged column $17 | 1, 0 | $86 | $0A, 16 | $08, 1 |
| Row $0D, response $80 | 0, 1 | $0C | $02, 0 | $04, 1 |

$04:CB74 clears overflow, uses an 8-bit accumulator and selects
16-bit index registers. The first HP read clears bit 7 in memory,
even if the receiver then fails the HP, +$30 or +$0E test.
Either $01 or $80 alone in receiver +$0E is enough here.
The weapon's +$0E can be zero.

* At $04:CF22 a zero cell clears the primary result. $04:CF3D
  subtracts zero. Surviving at 12 HP still takes $04:CF57,
  $04:CF91 and $04:CFA1. The first drill stores the receiver pointer,
  the second stays untouched, and calling again immediately clears
  the marker but returns before a new scan.
* A negative table byte dispatches at $04:CF19. Entry $80 uses
  the word at $04:CFE4 and calls $04:CFEC. The routine selects
  weapon mode 4 and clears its substate. $04:CFFE increments the
  gate except for column $12. $04:CFE0 sets V. No HP subtraction
  or hurt timer occurs. This is a separate exit from the attachment
  handled at $04:D00E, exercised by the
  [Parasitic Bomb controls](../../../tools/parity/test_x3_weapon_pool_gaps.py).

## Which record gets tried

The tests place a second admissible drill in $1118 after $10D8.
For the filter controls only the first column, position, occupancy
and gate or the actor mask vary. A synthetic column uses the same
geometry to isolate this decision. No alternate weapon controller
runs for those substitutions.

* $04:CB8B and $04:CB90 skip an empty or gated record. A geometry
  miss at $04:CBAE also advances by $40 up to the $1318 boundary.
* Columns $0C and $15 end the receiver's entire scan at $04:CBA4
  and $04:CBA8, even when their origin is far away. Giving that
  earlier record a gate or clearing its status exposes the second.
* Column $12 checks receiver +$2F. Setting that mask skips just
  this record. The mask leaves a regular drill unaffected.
  When a row $0D reflection does occur, $12 skips $04:CFFE,
  so another immediate call can see that same first record.
* The first overlap jumps from $04:CBB0 to $04:CEDC. A caller
  can explicitly invoke the scanner again. This distinction matters
  for the [Hamma Hamma double pass](../native-code/x3/x3-actor-hamma-hamma.md).

## A reflected drill after the deadline

Advancing the weapon pool at $00:DB9F sends the ordinary shot
through [$01:AC4A](../native-code/x3/x3-pool-f7a8-0e.md), halves
horizontal speed and leaves mode 2, substate 4. The first new
position is (1948,1160). The charged shot takes
[$01:BF1B](../native-code/x3/x3-shared-01befe.md), changes from a
held attachment to independent motion and leaves mode 4, substate 1.
Its first new position is (1981,1166). On both paths +$30 stays 1
for all 17 tested updates and the contact count remains unchanged.

At update index 16 the test moves the body to the reflected drill.
$04:CBAA still does not run. Clearing only the weapon gate restores
the same $80 reflection at the same coordinates. This isolates
eligibility from motion. It leaves later offscreen retirement open.

## Reproduction

With `XSHARP_TEST_ROM_X3` pointing at the pinned private image,
run from the research root

```sh
python -B -m unittest discover -s tools/parity -p 'test_x3_b167_scanner.py' -v
```
