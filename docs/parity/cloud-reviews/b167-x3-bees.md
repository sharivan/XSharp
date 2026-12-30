# B167 · Where the two charged Parasitic Bomb hits land

ENG-20261229-08, USA. With two Crablasters occupying the same point,
two cursors reserve different enemy slots. Both resulting children
can still hit the **same** ordinary receiver. Compare the response at
`$04:CF0E` separately from target selection at `$01:B025`.

The [charged CPU probe](../../../tools/parity/test_x3_b167_bees.py)
uses the same standing launch and player point as the
[ordinary shot](b167-x3-bomb.md). At t1, selected weapon 4 has
`+$58=8`, `+$5B=1` and `+$8E=+$8F=1` in the player record, with
Shot held. These are setup fields. The charge buildup is outside
the experiment. Two initialized Crablasters at (2412,1435) enter
before t2. No stage placement is implied.

| Checkpoint | First child | Second child |
| --- | --- | --- |
| Parent cursor | `$10D8` | `$1118` |
| Reserve | t3, `$0D58` | t7, `$0D98` |
| Snap to (2412,1435) | t17 | t23 |
| Delay reaches state 6 | t33 | t39 |
| Child admitted at (2481,1435) | t34, `$11D8` | t40, `$1218` |
| Pursuit state `$0E` | t44 | t50 |
| First open gate | t53 | t59 |

`$04:B78D` runs four times on t1. The weapon word `$1FBD` is
`$5C00` at t1 and t33, `$DB00` at t34, `$DA00` at t40. Parent
`+$0C` names the target and child `+$0C` names the parent.

## Measure before the movement and after the scans

The first child ends t51 at X 2428, t52 at X 2424. At t53 the
cursor overlap test at `$01:AED6` enables `$01:AEDC` to clear
weapon `+$30`. Then `$01:AEF4` integrates to X 2420, and the
ordinary scan reads row 2 column `$11` at `$06:E56E` for 5.
The gate uses the previous child coordinates. Setting the incoming
X at t53 to 2427 produces a hit at 2423. Setting 2428 leaves it
gated at 2424, with the next hit at t54.

| HP just before t53 | After t53 | After t59 | Which scan continues? |
| --- | --- | --- | --- |
| 12,12 | 7,12 | 2,12 | Each hit leaves the first target alive. |
| 5,12 | 0,7 | 0,2 | First child reaches the second receiver on t53. |
| 12,5 | 7,5 | 2,5 | Both children still debit the first target. |
| 6,12 | 1,12 | 0,7 | Second child reaches both targets on t59. |

The extra contact occurs with the child in mode 6 and gate zero.
Move the second body away to X 2352, then back before t54. With one
HP on the first, the same child debits the second at t54 in mode
`$0A`, with its display byte down to 1. With 12 HP on the first, the
spent gate prevents that debit. Releasing Shot immediately before
t53 still gives both hits in this two-child setup.

## Receiver substitutions

A supplied first receiver hold of 1 directs the first hit to the
second body. Row 1 returns zero and spends the gate in mode 8.
Row 7 selects deflection. At t54 `$01:AF0D` initializes motion,
and the first child reaches (2420,1437) by t59 while the next
child also deflects. These row inputs isolate the responses.
The native Crablaster initializer selects row 2. Clearing the first
receiver or cursor display byte before t53 also permits a hit here.
Both supplied bytes return to `$81` in their respective controls.

Set `XSHARP_TEST_ROM_X3` to the private USA image. From
`tools/parity` run `python -B -m unittest -v test_x3_b167_bees`.
