# B167 • Triad Thunder, surviving hits and the last field marker

For a natural 31 HP Hamma Hamma, a 15-point Triad Thunder hit
can be the only hit from the field during the rest of a long
overlap. The same field can hit three times in five visits when
the first hit comes earlier. The deciding state is on the shot
and the player's cast.

The [CPU controls](../../../tools/parity/test_x3_b167_triad.py)
start selection $06 on standing X3 USA, with level 4 for
the charged release. We count the first shot update as **t1**.
The earlier [Triad timing study](../native-triad-clock/README.md)
counts from zero. The tests run $00:D98B up to $00:DA08 with
supplied clocks, invoking the player, weapon slots and enemy
controllers. The ordinary Crablaster and Hamma Hamma bodies
start at 12 and 31 HP through $07:B68F and $07:F1AD.
Their insertion time and position are controlled. Each test
inserts the body before the indicated visit.

## Four row $02 contacts

The [shared enemy scanner](b167-x3-scanner.md) reads the
following cells at $04:CF0E with DB=$06, M=8 and X=16.
During a visit an eligible receiver checks slots in ascending
order and takes its first qualifying overlap.

| Part | Column | Cell | Debit | First eligible visit here |
| --- | --- | --- | ---: | --- |
| Node | $09 | $06:E566 | 15 | t9 |
| Connecting arc | $1B | $06:E578 | 5 | t44 |
| Charged field | $12 | $06:E56F | 15 | t26 |
| Ground discharge | $0F | $06:E56C | 9 | t85 |

On survival, $04:CF4E..CF57 sets mode $08, clears action
+$02 and increments +$30. A lethal hit instead writes mode $06
at $04:CF60, retaining action and gate. This allows the dead
receiver's shot to reach a second enemy in that pass. Which of
the following visits can hit depends on the controller.

## Ordinary nodes and connecting arcs

At t9 the first node reaches (2495,1399). $01:9B09 clears
the gate on each of the three nodes. The pair trials start
the two receivers at the node's previous position (2495,1403).

| Ordered bodies | HP after t9 | First node at t9 | t10 |
| --- | --- | --- | --- |
| Hamma Hamma, Crablaster | 16, 12 | $08, gate 1 | Interrupted |
| Crablaster, Hamma Hamma | 0, 16 | $08, gate 1 after the second debit | Interrupted |
| Crablaster, Crablaster | 0, 0 | $06, gate 0 | Resumes |

$01:9CD0 enters $01:9B7E on interruption. The leader clears
its +$3A link. Both satellites see a broken link via $01:9B1B
and also discharge. At the end of t10 all three have phase
$06, zero link flags and gates 2, 1, 1. Three new $1B
records were requested, distinct from the original nodes.
$01:9CC5 instead restores mode $02 on a lethal-only pass.
Inserting Hamma Hamma at t10 after the node killed just one
Crablaster costs the newcomer 15 HP. After a prior survivor
the newcomer takes zero.

In the uninterrupted cast all three $01:9B45 calls occur
at t39. Place two Crablasters at the first connecting arc's
position before t44. The receivers each lose 5 HP at t44,
from **different** records $1198 and $11D8. Only the first
loses another 5 at t45, from $1218. At t46 they meet the
$1118 node and both die. Starting the first body at 1 HP
lets $1198 serve both at t44. Starting the second at 1
instead lets $11D8 resume and hit again on t45.

## Charged field and the gate after a survivor

The field at $10D8 covers a stationary Hamma Hamma at
(2378,1454). Its current display state is immaterial to the
receiver's scan. The waiting handler at $01:B1C2 tests
player +$0F bit $20. A set bit advances the field to action
$02. Only the next active visit clears +$30 at $01:B1EC.

* On t26, t28 and t30 the field takes the 31 HP guard through
  16, 1 and zero. On t27 and t29 it is still in mode $08
  with gate 1. The marker lets it restore action $02.
* With a second 12 HP receiver in line, that receiver waits
  until t30, when it takes the same field in mode $06. Put it
  first instead and it dies on t26 before the guard's first
  debit. A fresh guard inserted on t27 after a lone kill can
  also be hit on t27 because the active phase survived.
* Supplying row $01 gives zero damage and still gates either
  the node or the field. Row $0D gives $80. The charged field
  bypasses the increment at $04:CFFE and can hit a second
  receiver even in mode $04. The ordinary node cannot.

### Crossing the marker edge

| First eligible hit | Field hits through t89 | HP at t89 |
| --- | --- | ---: |
| t82 | 82, 84 | 1 |
| t83 | 83, 85 | 1 |
| t84 | 84 | 16 |

Player +$0F switches from $20 to $40 at t85. An active
field on t85 still hits. A field waiting for $20 cannot
rearm. Adding just bit $20 at t86 in the t84 case, then
returning to $40 at t87, gives exactly one further debit
at t87 through t89. This separates a lost marker from a
receiver cooldown.

The t84 case continues with unchanged input and no pulse.
The body remains at (2378,1454). $01:B1C2 keeps running
and $01:B1EC never runs again. Gate 1 and the field clock
59 persist through t211. After 22 visits without damage,
**the ground record $1118** takes HP from 16 to 7 at t107.
The field stays present. The cast exits via $01:B1B6 at t212,
with the field removed at t213. The body still has 7 HP.

## Ground pair in isolation

Setting the two Crablaster receivers' +$2F to 1 at the launch
point skips the field. At t85 both ground records clear +$30
at $01:B2DA. Full bodies end at 3,3 through t86. With one
body at 1 HP, both die by t86 in either order. The 1,12
order preserves the second ground shot in mode $02 for t86.
In the 12,1 order the second shot is already pending removal
in mode $0A when it takes the final 3 HP. This mask is supplied
to isolate the ground shots. The t107 guard case above needs
no supplied mask.

Run `python -B -m unittest -v test_x3_b167_triad` from
`tools/parity` with the pinned private `XSHARP_TEST_ROM_X3`.
For further details see [node dispatch](../native-code/x3/x3-pool-f7a8-09.md)
and [charged dispatch](../native-code/x3/x3-pool-f7a8-12.md).
These are controller visits in synthetic placements, without
a claim that the exact alignment occurs in a particular movie.
