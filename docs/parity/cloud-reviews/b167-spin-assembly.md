# B167 · Spin Wheel on a moving assembly and a single receiver

This extends [ordinary and charged parent contacts](b167-spin-wheel.md)
with a linked receiver, a moving fragment, two receivers and multiple
shots. All numbers below are for X2 USA. These are controlled CPU
encounters. The request did not specify an input movie.

## Pararoid S-38

[The four branches](../../../tools/parity/test_x2_spin_assembly.py) use
the existing B95 second-room fixture. It starts at visit 2197 with the
actual Morph Moth event 118, controlled camera (3840,1792) and player
entry. Run the neutral prefix through the visit before each attack.
Select weapon 8, player +$67 = 2 and resource word $DC00. Ordinary fire
sets $4000 on that visit only. The charged control supplies queued code 4
at player +$59, with neutral pad. These tests delimit charge delivery.
They do not simulate charge accumulation. The scheduler runs from
`$00:CE73` with actual player, terrain and receiver movement. $08:B7EA
admits the slot. Player (3914,1967) yields muzzle (3930,1964).
The resource word becomes $DB00 or $D900 respectively.

| Launch | Shot | Contact | Weapon position | Receiver, position | Result |
| ---: | --- | ---: | --- | --- | --- |
| 2421 | ordinary $10D8 | 2512 | (4010,1975) | armor $0E58 (4034,1969) | 30 → 5 HP |
| same | same | 2523 | (4010,1975) | armor $0E58 (4032,1964) | 5 → 0 HP |
| 2461 | ordinary $10D8 | 2555 | (4021,1975) | lower guard $0F18 (4032,1948) | reflection |
| 2461 | charged fragment 3 $1258 | 2492 | (4006,1964) | upper guard $0D98 (4032,1980) | reflection |
| 2487 | charged fragment 3 $1258 | 2520 | (4014,1964) | armor $0E58 (4034,1965) | 30 → 0 HP |

* The wheel has radius 9. Armor `$06:C3C5` on the first contact has
  center (4033,1956) and radii 14 and 22. Horizontal separation 23
  exactly equals the summed radii. The first lookup at `$06:F4D2` gives
  25. The assembly keeps moving while the wheel stays put. Weapon +$30
  remains set through 2522. Reopening at `$07:8818` on 2523 permits the
  second lookup. The resulting weapon state is 6 / 2 / 0 at offsets
  +1, +2 and +$30. The next visit has 6 / 2 / 1 and timer 9.
* During ordinary overlap, `$08:D79A` runs in order for $0D18, $0D98,
  $0E58 and $0F18. The two arms that touch the player have no separate
  weapon scan here. At lethal armor contact the lower guard no longer
  runs that scan. The next visit has just the armor scan. Remaining
  weapon eligibility by itself cannot force a second target to test.
* On the later ordinary branch $06:F460 gives $80 against the lower
  guard. For the charged branches, the root tries eight allocations on
  launch +14. The child in slot $1258 uses $06:F469 = $80 at the
  upper guard, changing to 4 / 0 / 1 and retiring next visit. Moving
  the launch later by 26 visits puts the same child on the armor,
  where $06:F4DB gives 50. It continues in state 6 with +$30 clear.

## Sole Solar and fragment 7

[The moving-fragment controls](../../../tools/parity/test_x2_spin_fragments.py)
start from the charging Sole Solar at stage 02 event 10, (904,888),
8 HP, row 3. The fixed player at (968,888) fires left. Age 0 is the
scheduled weapon visit at clock 143. The root at (968,894) emits at
14. Direction 7 occupies $1158 at (960,894), with parent $10D8,
private role +$39 = 2 and inhibit +$30 = 1. From 15,
`$07:8A95..8A9B` clears inhibit, moves four pixels left and tests for
drawing. At age 23 it is at X=924. At age 24 X=920 overlaps the body
and delivers 50. It moves to X=916 on 25, preserving main state 6,
phase 2 and eligibility. The fragment reaches X=708 at 77. The
pre-motion range test `$00:D813` rejects that position on 78 and
`$07:89E9` selects 8. Retirement follows at 79. The last surviving
child retires on 97. The root observes count one at 98 and retires
on 99. The real count is checked against all nine slots on every pass.

Controlled variations fork immediately before age 24.

| Change | First contact | Next visit |
| --- | --- | --- |
| Receiver HP 50 | lethal, 6 / 2 / 0 | advances |
| Receiver HP 51 | leaves 1 HP, 8 / 0 / 1 | retires |
| Row 5 | numerical zero, 8 / 0 / 1 | retires |
| Row 0 | reflection, 4 / 0 / 1 | retires |
| Camera X 952 → 953 | draw status $81 → 0 | same lethal response |

A second same-position receiver in $0D58 can consume fragment 7 after
the first lethal hit within age 24. Giving the first receiver 100 HP
instead inhibits the fragment, leaving the second untouched. Two
receivers at 50 both die. A separate, stationary arbitration test
holds the late root and fragments 8 and 7 at the same point using the
restricted weapon pass. With two 100-HP receivers, the first takes
the root and the second takes fragment 8. Suppressing the root gives
fragments 8 then 7. Reducing the first receiver to 50 lets the second
reuse the same winning slot in either case. The scan restarts per
receiver and respects each projectile's own gate.

## XSharp comparison

[The compiled control](../../../tools/parity/test_x2_spin_assembly_managed.py)
uses ca446c28. The armor, enemy and weapon classes and both Spin Wheel
controllers have the same sources in b278f85d. Place a fresh armor at
the two first damaging positions in the table. At (4010,1975) the
ordinary wheel passes `CanHit`. At X=4009 it fails. Charged fragment 3
starts at the muzzle and takes 19 steps to (4014,1964). It passes at
X=4014 and 4013. Thus the two tested overlaps are accepted. The first
difference here is the resolved amount. `GetWeaponDamage` gives **2 for
each**, against native 25 and 50.

Independently supply the native amount via `NotifyHit` on a silent
receiver at 30 or 60 HP. Keep the original armor at the same position
to check a possible second overlap before another weapon update.

| Controller | HP | Routine after notification | Immediate CanHit | CanDamage after one step |
| --- | ---: | ---: | --- | --- |
| Wheel | 30 or 60 | 4 | yes | no |
| Fragment 3 | 30 | 2 | yes | yes |
| Fragment 3 | 60 | 4 | yes | no |

The lethal fragment keeps moving in both implementations. Nonlethal
contact leaves a window for another hit in this direct XSharp check.
`CanHit` reads the weapon's cached `Damage` and the boxes. `OnHit`
changes controller state and `Sync` refreshes damage later. Native +$30
already excludes the shot from the next receiver's sweep. This isolates
the eligibility rule. A claim of two applied hits in a rendered XSharp
frame still requires the actual receiver traversal, including any
removal or invulnerability before the second overlap. The compiled check
neither simulates the room movement nor tests the guard reflections.

From `tools/parity` run the following with `XSHARP_TEST_ROM_X2` pointing to
the local USA image and `XSHARP_TEST_CA_BUILD` to the ca446c28 .NET 9
test output with portable symbols. Missing inputs skip their tests.

```sh
python -m unittest -v test_x2_spin_assembly test_x2_spin_fragments test_x2_spin_assembly_managed
```
