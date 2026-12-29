# B167 and G03. Electric Spark against a moving X1 receiver

A reflected ordinary shot stays blocked during the six visits preceding
its split. The compiled controller makes it eligible again and the
drill repeatedly restarts the delay. A charged shot legitimately
reopens on the next visit. The difference between **blocked now**
and **eligible next visit** changes damage to a second receiver.

## Matched conditions

The [CPU observer](../../../tools/parity/native_x1_spark_contacts.py)
uses the [same stage 03 fixture and scan observer](b167-x1-storm.md).
The first Mole Borer, A, starts at the marker (416,2476) with natural
HP 60. Two ordering controls also instantiate B at X 352 or C at X 320,
same Y. The offsets in the tables are from A. All releases start from
a stationary player at Y 2476 facing A. These are controlled receiver
layouts, including a case with the player between two actors.

With selection $0C and the dependent byte from $86:BABE, $81:93A8
takes $1F91 from $DC00 to $DB00 for ID $0C or $DA00 for ID $15.
The initial slot is $1228. Age 0 starts with the $80:D3F3 weapon
sweep. Each sweep precedes $80:D546 in the supplied actor order.
The response lookup at $84:9E40 runs with M8, X16 and DB $86.
For the body, row 9 reads $86:F079 = 1 or $86:F082 = 2. For the
drill, row 0 reads $86:EFC5 or $86:EFCE, both $80. The
[test](../../../tools/parity/test_x1_spark_contacts.py)
checks 238 responses across 387 sweeps, 529 live slot observations
and 535 actor visits. It also checks return paths, shot counters,
descriptors and the per-slot inhibit byte +$30.

The [compiled control](../../../tools/parity/managed_x1_spark_contacts.py)
uses the actual b278f85d controller, weapon hit callbacks, animation
program, Mole Borer step and Enemy.ResolveOriginalWeapons with
stopAfterContact false. The harness supplies the order explicitly
because this actor does not own the automatic weapon collision pass.
It mirrors first-free projectile allocation, Begin on the birth
visit and Step on later visits. It translates by (288,2304), uses
a flat floor at Y 192 and checks receiver positions against the
actual foreground run on every paired visit. The harness excludes
the full engine update, generic touch scheduling, playback and
display. No result depends on an image comparison.

## Ordinary shot

| Player X offset | Native contacts by age and slot | First child age on CPU | First child age in compiled control |
| ---: | --- | ---: | ---: |
| −48 | Body at 1 on slot 0 | None | None |
| +105 | Drill at 4 on slot 0, 14 on slot 2 | 11 | 16 |
| +78 | Drill at 1 on slot 0, 9 on slot 1, 11 on slot 2 | 8 | 16 |

The [ordinary routine](../native-code/x1/x1-pool-f6a5-0c.md) uses
$BF34. A body hit leaves routine 8 and +$30 = 1. At −48 the actor
ends at HP 59 and the slot is gone by age 8. A drill hit leaves
routine 4 and +$30 = 1. For the primary, $83:96A4 restores routine 2
and puts the controller in phase 2 with material zero. $83:9710
starts the delay without clearing +$30. The parent remains blocked
even while visible. Its split puts two children into phase 4 with
+$30 = 2. Each child becomes eligible at $83:9736 one visit later.
At +105 both start at (496,2473) on age 11. The first movement on
age 13 yields Y 2483 + 10/256 and 2462 + 246/256 respectively.
Reflection of a secondary does not restart the primary split.

In X1ElectricSparkControl.CanDamage, visible routine 2 qualifies.
At +105 this lets the drill trigger Reflect on ages 4–9. Each
subsequent step handling routine 4 calls Transition(2) again. The
last delay starts at 10 and the children appear at 16. The same
mechanism at +78 extends a single primary reflection to ages 1–9.
The first fragment positions after movement agree when aligned to
birth. The difference starts before allocation.

## Charged shot

The [charged routine](../native-code/x1/x1-pool-f6a5-15.md)
clears +$30 at $83:A127 when resuming after contact. It grows through
descriptor rows based at $86:C000. At age 10 the opposite shot
appears in slot 1. Both are eligible and stationary at 11. At 12
their X positions diverge by eight pixels each. The compiled control
matches every charged slot's subtype, position and fraction, phase,
routine, visibility and animation flags before each receiver pass.

| Player X offset | Order | HP loss ages per actor on CPU | Compiled HP loss ages in the same order |
| ---: | --- | --- | --- |
| +36 | A | 1, 7, 13 | 1, 7, 13 |
| −48 | A | 1, 12, 18 | 1, 13, 19 |
| +105 | A | 15, 21 | 16, 22 |
| +78 | A | 12, 18 | 13, 19 |
| −48 | A then B | 1, 12, 18 / 7, 13 | 1, 13, 19 / 2, 8, 14 |
| −48 | B then A | 1, 7, 13 / 19 | 1, 7, 13 / 2, 19 |
| −48 | A then C | 1, 12, 18 / 13, 19 | 1, 13, 19 / 13, 19 |
| −48 | C then A | 13, 19 / 14, 20 | 13, 19 / 14, 20 |

Three independent controls distinguish the causes.

* At −48, age 12, X 392 is exactly 39 pixels from A at X 431.
  The body and shot half widths sum to 27 + 12. The CPU accepts
  this edge. In the compiled pass the inclusive probe sees slot 0,
  while CanHit misses it. HP remains 58 until age 13.
* With A then B, age 2, A is recovering. Row 9 tentatively writes
  $B8, then the CPU restores HP 58. The weapon still has +$30 = 1
  when B starts scanning. B stays at 60. In the compiled control
  MoleBorer.OnTakeDamage declines the recovering body before the
  weapon callback. The shot remains available to B, taking B to 58.
  B ends at 54 against 56 on CPU. Reversing the order changes the
  affected actor. At the wider separation the final HP totals agree.
* At +78, age 11, both shots intersect the drill. The CPU commits
  slot 0. The compiled pass reflects both. At +36, age 13, the CPU
  takes slot 0 on the body then slot 1 on the drill. The compiled
  pass stops after HP changes on the body. These distinguish the
  per-part limit from the later recovery gate.

## Reproduction

Use XSHARP_TEST_ROM_X1 for the pinned X1 USA v1.0 image. For the
compiled pass set XSHARP_TEST_CLOCK_BUILD to the local .NET 9 test
directory at b278f85d130287be3f85d863e2b8356148211937 and
XSHARP_TEST_SPARK_BANK to ElectricSpark.bin generated by the
[same private project](b167-x1-storm.md). The test projection here
omitted the unrelated X3GravityWellLightTests.cs. The control checks
the weapon bank, Mole Borer metadata and source documents. Keep
local inputs and generated resources outside the repository.

```sh
python tools/parity/test_x1_spark_contacts.py --replay
python tools/parity/test_x1_spark_contacts.py --managed
```
