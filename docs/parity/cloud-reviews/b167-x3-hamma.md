# B167 • Hamma Hamma, two regions and a linked projectile

For ordinary X3 enemy $2D the body can take a hit **from the front**.
The reflecting region is above it. A separate linked mace can intercept
the drill earlier than either body scan. This gives three distinct
ways for an overlapping weapon to leave the body at its original HP.

The [CPU controls](../../../tools/parity/test_x3_b167_hamma.py) bind
[Hamma Hamma's actor code](../native-code/x3/x3-actor-hamma-hamma.md)
to the [shared receiver](b167-x3-scanner.md). They initialize $0D58
through $07:F1AD at (1952,1168), move X 100 pixels to either side,
and reach $07:F272 through a normal update. The probes use controlled
positions, without requiring a Hamma Hamma on the Catfish recording.

## Ordered regions

1. $07:F272 calls $04:CB74 with descriptor $06:C3B9. It is centered at
   the origin with half-extents (17,16). The primary response is row
   2 for subtype zero and row $0F after $07:F204 for subtype two.
   A lethal result takes $07:F2B4 immediately.
2. $07:F280 checks the action after the controller update. Action 4
   alone skips the upper box. Otherwise $07:F289 installs $C3C3.
   $07:F292 selects row $0D, and $07:F294 calls the same scanner
   again from the first slot. The upper center is (−8,−24) for a
   left-facing body and (+8,−24) for right, with half-extents (14,7).
3. $07:F29D and $07:F2A2 restore the primary descriptor and row
   before $07:F2A4 calls the separate player-contact service.
   The second scan clears the HP marker even when a new drill hold
   immediately blocks it. A skipped second scan leaves the marker set.

At the center or four pixels to either side, both headings lose 2 HP
to an ordinary Fang and 6 HP to a charged one. Subtype two loses
one point in either case. At (0,−28) both variants and both shots
read $80 from row $0D, select weapon mode 4, leave the body at 31 HP
and spend no receiver hold. At (0,−40) neither region accepts the shot.
On action 4 the same (0,−28) visit misses.

## Boundaries inclusive of equality

Offsets below compare weapon **record origins** against the body.
The ordinary shot faces right with center (+5,0), half-extents (9,7)
at $06:BA32. The held charged tip uses (0,−6), (4,6) at $06:BAEE.
Tests visit each X endpoint and its exterior neighbor at Y=0 for
the primary check and Y=−28 for the upper check. They visit the
vertical limits at X=0. The primary body wins in the overlap.

| Shot | Body X | Body Y | Upper X facing left | Upper X facing right | Highest Y accepted |
| --- | --- | --- | --- | --- | ---: |
| Ordinary | −31…21 | −23…23 | −36…10 | −20…26 | −38 |
| Charged | −21…21 | −16…28 | −26…10 | −10…26 | −31 |

The entry action also changes the primary row. At the last countdown
visit, $07:F45F selects $0D and $07:F465 clears the gate.
At $07:F49E a landing cell of $3C keeps that row and enters action
$0A. Zero instead reaches $07:F4A8 and restores row 2, action 0.
These are inputs at the countdown and cell-result boundaries.

## Two different weapons

The paired checks place one record at the body center and a second
at (0,−30). Both orders of $10D8 and $1118 give the same table.
These are record substitutions for geometry and response. They
do not assert that the inventory can launch both weapons together.

| At body | Above body | Final HP | Upper result |
| --- | --- | ---: | --- |
| Parasitic Bomb $08 | Spinning Blade $0A | 29 | Reflect, weapon mode 4 |
| Spinning Blade $0A | Parasitic Bomb $08 | 22 | Zero debit, mode 8 and HP marker |
| Tornado Fang $0E | Spinning Blade $0A | 29 | Second scan sees body hold 16 and leaves the blade alone |

The first two cases execute $04:CEDC twice in the same actor visit.
The last reaches both scan calls but executes the debit once.

## A third region supplied by a linked slot

$07:F4F2 allocates the first mace at $1318. Its owner link +$3E
points back to $0D58. The body keeps the slot in +$3C. The projectile
has ID $15 in the hostile pool, descriptor $D3B1 and row $0D.
Its origin relative to its owner is (+1,−26) on the left-facing
body and (−1,−26) on the right. That ID belongs to a separate
directory from player-weapon column $15.

Running $00:D9B1 through the boundary at $00:D9D8 visits
$08:C803 before $07:F272. With action 4 selected on the body,
both normal and charged drills at (0,−14) overlap the mace and
the primary box. The projectile reflects the drill, so its +$30
gate prevents the body debit. Clearing just the mace occupancy
exposes the body. Moving the shot to (0,+10) does the same with
the mace still active. Both headings agree. The body loses 2 or
6 and its HP marker remains set because action 4 skips the upper
scan.

Two owner states suppress the projectile's own weapon and player
calls despite the original overlap. Owner mode 4, action 0 detaches
the mace as action 8. $08:C801 skips $08:C803 and $08:C807.
Owner mode 4 with nonzero action routes to $08:C80C and projectile
mode 4, action 4. These exits precede both scans. The test supplies
the owner state directly and does not simulate the death effects.

## Reproduction

Supply the pinned private image as `XSHARP_TEST_ROM_X3`.
The tests use the [scanner fixture](../../../tools/parity/test_x3_b167_scanner.py)
and do not need movie captures. From the research root run

```sh
python -B -m unittest discover -s tools/parity -p 'test_x3_b167_hamma.py' -v
```
