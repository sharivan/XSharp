# B167 • Acid Burst after a kill, on the floor and in a reused slot

A lethal collision can leave a **stationary or pending** Acid
Burst record available to another ordinary enemy. Even a new
splash whose display byte is still zero can hit. The weapon's current +$30 is
decisive even when its last drawing or controller mode looks finished.

The [CPU tests](../../../tools/parity/test_x3_b167_acid.py) execute
X3 USA from the standing player fixture. Selection $02 fires an
ordinary shot or releases charge level 4 on visit 1. Times here are
local to this fixture. Each visit executes $00:D98B up to $00:DA08
with the clocks supplied as in the existing foreground tests.
Receivers begin at selected weapon coordinates through the actual
$07:B68F Crablaster and $07:F1AD Hamma Hamma initializers. We
supply 1 HP for a wounded body. These are controlled placements.
No recorded route through this combination is assumed.

## First contact and re-entry

The [common scanner](b167-x3-scanner.md) visits the $40-byte
weapon slots starting at $10D8 in order. At $04:CF0E, DB=$06, M
is 8-bit and indexes are 16-bit. A body in row $02 reads the
following cells. The profiles in this table are the initialized ones.

| Part | Column | Profile | Cell | HP debit |
| --- | --- | --- | --- | --- |
| Ordinary | $07 | $B87F | $06:E564 | 9 |
| Charged high or low arc | $10 | $B875 | $06:E56D | 9 |
| Charged floor splash | $10 | $B889 | $06:E56D | 9 |
| Ordinary child droplet | $18 | $B8A3 | $06:E575 | 5 |

At t2, a 12 HP body drops to 3. A surviving hit takes the
weapon to mode $08 and gate +$30=1. Supplying row $01 instead
produces a zero debit with that same mode and gate. Row $0D
reflects the ordinary shot to mode $04, also gated. None of
those three cases allows the same ordinary shot through the
second receiver. The body row substitutions only isolate response
handling. The linked guard below exercises live row selection.

A 1 HP body falls to zero, leaving mode $06 with gate zero.
A second Crablaster already in the path can use this same slot
during t2. If admitted later at the first impact, it still takes 9
at t3, t30 or t31. We measured the same window for the charged
high arc. The impact stays at (2479,1432) for ordinary and
(2480,1430) for high. Both are queued for deletion on t31
at $01:92BC..92C2. The second receiver sees mode $0A and
can still turn it into $08. Without that second hit, by t32
the old position is clear.

| Initial HP in order | Ordinary t2 | Charged t2 | Charged t3 |
| --- | --- | --- | --- |
| 12, 12 | 3, 12 | 3, 3 | 3, 3 |
| 1, 12 | 0, 3 | 0, 3 | 0, 0 |
| 12, 1 | 3, 1 | 3, 0 | 0, 0 |

In the charged 1,12 order the high arc serves both at t2 and the
low arc first reaches the second on t3. In the reverse order the
low arc already killed the second on t2. Its mode $06 impact
remains available for the first on t3.

## Four ordinary droplets

In the unobstructed launch the parent contacts the floor at t45
at (2431,1451), goes to action $02 and sets its gate. At t66
$01:92D8 admits four children. They initialize at $01:93AC later
in that same pass. Each starts with +$30 and +$39 both 10.
$01:9402 begins the countdown before the enemy scan. The first
eligible visit is **t76**, with +$30 zero. A receiver inserted at
the floor before the countdown takes no earlier damage.

For the order trials we insert the bodies at that same floor point
after t75. Number the four children 1 through 4 by slot.

| Initial HP | Droplet visits at t76 | HP after t76 | After t77 | After t78 |
| --- | --- | --- | --- | --- |
| 12 | 1 | 7 | 2 | 0 |
| 12, 12 | 1 then 3 | 7, 7 | 2, 7 | 2, 7 |
| 1, 12 | 1 twice | 0, 7 | 0, 2 | 0, 0 |
| 12, 1 | 1 then 3 | 7, 0 | 2, 0 | 0, 0 |

The lone target is hit by 1, 3 and 4 on successive visits.
The two wounded-body orders leave 4 available at t78. In the
reverse order the third droplet still hits in mode $06 at t77.
An independent late-entry check gives droplet 1 a lethal hit at
t76. A new target at its impact can take 5 in mode $0A at t80.
When inserted a visit later, it takes 5 from droplet 2 instead.

## Charged splash and linked defense

With both arcs still in flight the low arc reaches the floor on
t32. $01:9634 places its splash in $1158, after the current slot.
$01:9529 runs immediately on that slot and installs $B889.
Hamma Hamma placed there at the end of t32 has 31 HP.
It receives the low arc for 9 at t33 and the splash for 9 at t34.
When inserted after t40 instead, the same enemy takes 9 from
the splash at t41, then the linked box reflects the low arc
through row $0D on that visit. See [the two receiver checks](b167-x3-hamma.md).

The initialized splash's contact branch at $01:95FC restores
action $04 and jumps into the ordinary action table. With
+$39 zero, $01:9270 queues deletion on the next visit.
A lethal splash at t41 can still score a second hit that visit
or at t42 in mode $0A with display $01. It has gone by t43.

## When the child goes behind the cursor

The order changes if the high arc kills the first receiver at t2
and reaches cleanup at t32. The low arc then finds the vacated
**earlier** slot. The test inserts a fresh 12 HP Crablaster at
the low arc's floor contact (2419,1451) before t32.

1. $01:961C..9627 decrements $0A0D and $0A55 and calls
   $02:D933. The common clear preserves the old profile +$20,
   timer +$13, marker +$3E and gate +$30. It clears the word
   at +$0E, including the script flags.
2. $01:962B..9655 allocates the splash at $10D8 behind the
   $80:DBA4 cursor. The new record is active with column $10,
   subtype 7 and floor coordinates. Mode, display and gate are
   zero. Normally its initialization must wait until t33.
3. During t32 the receiver already selects $10D8 with the old
   $B875 profile. It loses 9 HP. Mode $08 now bypasses
   initialization at $01:948A and $01:9529. On t33 the low arc
   finishes the receiver. Both counts are still 1.
4. The stale +$3E at $01:960D bypasses the new impact setup.
   The retained one-tick timer advances with cleared flags.
   The resulting timer lasts until t273. The low arc exits
   earlier, at t63, leaving **zero counted shots with one live
   record**. At t274 the extra release decrements both counts
   from zero to $FF.

With a horizontal displacement of +27 the same early collision
occurs. At +28 it misses, the splash initializes on t33, both
counts reach 2 and the new $B889 now hits. Supplying that
profile alone in the previous slot makes +28 hit at t32.
In a separate counterfactual setting the old +$30 to 1 at zero
displacement diverts t32 to $1118 and restores initialization
at t33. These controls distinguish the old gate and box from
the new child's subtype.

### The next trigger

The long control uses neutral input from t34 through t274.
For a fresh Shot press at t275 we clear $1F1E as $00:D973
would before the isolated tick. At $04:A414..A416, count
$FF exceeds the old limit 2 and rejects that request. Zeroing
only $0A55 leaves the same rejection. Zeroing only $0A0D
moves rejection to $04:A438 because $0A55 is still nonzero.
Resetting both admits a normal $07 at $04:A456. This tests
the immediate follow-up. Whether another part of a full-stage
run clears the counters later remains open.

## Reproduction

Use the pinned private X3 USA image in `XSHARP_TEST_ROM_X3`.
From `tools/parity` run
`python -B -m unittest -v test_x3_b167_acid`. The tests include
the full unaccelerated late release. The [ordinary controller](../native-code/x3/x3-pool-f7a8-07.md),
[charged controller](../native-code/x3/x3-pool-f7a8-10.md) and
[droplet controller](../native-code/x3/x3-pool-f7a8-18.md)
give the dispatch and movement details.
