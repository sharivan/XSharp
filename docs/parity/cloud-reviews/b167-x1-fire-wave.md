# B167 · Fire Wave against Mole Borer in X1

A single ordinary flame hits twice. Holding fire produces a sequence
of overlapping shots. Charged fire creates stationary children which
can each hit repeatedly. One charged release removes all 60 HP on
visit 87 with the original starting HP and recovery code.

Two contacts identify differences in b278f85d. At +128 on visit 25
two drill responses consume both eligible slots where the CPU chooses
one. At +88 on visit 53 the CPU accepts a body hit at the inclusive X
edge. The compiled receiver misses those four points.

## Release and recovery

The [CPU observer](../../../tools/parity/native_x1_wave_contacts.py)
uses the [Storm Tornado fixture](b167-x1-storm.md) and follows all
eight weapon slots. In X1 USA v1.0 stage 03 marker 5 starts at
(416,2476). Supply a player at the same Y, facing the actor, and add
the signed X offset below. Hold this position. Set the camera to
(288,2460), selection 8, its dependent byte and $1F8D = $DC00.

Run $81:819E to seed $0C20 = 4. Each ordinary pass clears $1F0D
through $80:D21C, supplies the held and rising words, and enters
$81:8151 and $81:97C8. Admit the initial request and any subsequent
pulses through $81:93A8. A 26-pass hold produces 13 releases at
0, 3, 5, …, 25. Each consumes 16 units. For a charged request set
player +$59 = 4 and enter $81:93A8 once. This consumes 768 units.

Age zero is the first $80:D3F3 sweep. Weapons run in ascending slot
order from $1228 with stride $40. Then $80:D546 services the actor.
$83:BF5B tests the body with row 9 and $83:BFA0 tests the drill with
row 0. Each $84:9B43 scan takes its first eligible overlap.

| ID | Body response at $84:9E40 | Drill response | Nonlethal weapon routine and +$30 |
|---|---|---|---|
| $0A | $86:F077 = 3 | $86:EFC3 = $80 | Body 8/1, drill 4/1 |
| $13 | $86:F080 = 4 | $86:EFCC = $80 | Body 8/1, drill 4/1 |

After a nonlethal debit, $83:BF6F sets recovery to six. The current
visit spends the first tick. During recovery the body restores its HP
at $83:BF6B after the weapon response. An ordinary shot at −48 thus
contacts at 2, 4, 6 and 8 and costs HP only at 2 and 8.

| Request | X offset | Visits | Ages reducing HP | Final HP |
|---|---:|---:|---|---:|
| One ordinary | −48 | 11 | 2, 8 | 54 |
| Hold 26 | −64 | 36 | 4, 11, 17 | 51 |
| One ordinary | +104 | 11 | None, drill at 4, 6, 8 | 60 |
| Hold 26 with $0C18 = 1 | −64 | 31 | None | 60 |
| Charged | +128 | 76 | 33, 39, 45, 51, 57, 63 | 36 |
| Charged | +88 | 58 | 17 through 53 by six | 32 |
| Charged | −60 | 110 | 53, 63, 73, 83, 89, 95, 101, 107 | 28 |
| Charged | −40 | 88 | 2, 8, then 15 through 87 by six | 0 |

The dry hold reaches five active slots and scores through 0, 1 and a
reused 0. The synthetic submerged flag allows two active slots at most,
all blocked with +$30 = 2 or 3. Selection, charge request and water
state are supplied. No full player input sequence is implied.

## Which flame wins?

The charged source enters phase 6 and drops its draw bit at age 10.
At $83:9F41 it requests a subtype $80 child every ten visits starting
at 11. Each receives the parent's integer position from the previous
visit, starts with +$30 = 8 and occupies the next free slot. Player
+$35 and +$7D count each active charged record. At +128 both scans
respond on 33, 35, …, 53. Age 33 chooses slot 3 for the body and
slot 2 for the drill. Age 39 chooses 2 then 1.

At −40 the parent scores twice and the children score in slots
1, 1, 2, 2, 3, 3, 4, 4, 1, 1, 1, 1 and 2. The last hit at $12A8
changes 4 HP to zero and leaves weapon routine 6 and +$30 = 0. Stop
at the start of breakup. Compare [X2 Speed Burner](b167-speed-burner.md)
at Sole Solar (968,952), where the ordinary main and child hits at
4 and 11 use separate slots. Its charged airborne hits at (912,952)
use a single moving slot on 0, 2, 4, 6 and 8.

## Independent compiled control

The [managed observer](../../../tools/parity/managed_x1_wave_contacts.py)
runs the matching controllers in b278f85d130287be3f85d863e2b8356148211937.
Set flat ground at 192 and translate positions by (288,2304) for
comparison. Supply first-free slot order, step the actor and pass the
active shots in slot order to ResolveOriginalWeapons. No sampled
trajectory is replayed. Across 421 visits the actor positions and repeat
gates agree. Across 1,446 active weapon samples the positions including
fractions, subtypes, phases, visibility bits and scan blocks agree.

* At +128 age 25 slots 1 and 2 are both eligible for the drill.
  The CPU selects slot 1. The compiled pass takes eligible mask $06
  to $00 despite no HP loss.
* At +88 age 53 slot 3 reaches X 444 and the body reaches X 482.
  Separation equals 27 + 11. The compiled eligible mask is $3C.
  CanHit and the two part checks give zero. The inclusive intersection
  gives $08. HP stays at 36 through visit 57 where the CPU has 32.
* All other sampled HP values agree, including the start of the
  180-tick breakup at −40 age 87.

These are isolated receiver passes. The automatic broad phase, full
stage scheduler and rendered output are outside this comparison.

## Reproduction

Set XSHARP_TEST_ROM_X1 to the verified local input. For the compiled
pass set XSHARP_TEST_CLOCK_BUILD to the matching .NET 9 test output
and XSHARP_TEST_WAVE_BANK to the local FireWave.bin produced by the
[same private project](b167-x1-storm.md). The test projection here
omitted the unrelated X3GravityWellLightTests.cs. The control checks
source documents and resource identities. Keep local inputs, build
products and weapon banks private.

```sh
python tools/parity/test_x1_wave_contacts.py --replay
python tools/parity/test_x1_wave_contacts.py --managed
```
