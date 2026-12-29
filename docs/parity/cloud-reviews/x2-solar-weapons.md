# X2 · Six stage weapon paths against Sole Solar

The three X2 families added in the 29 December stage weapon follow-up
can agree on motion while diverging on damage. Across all 1,666 occupied
slot updates the compiled controllers agree with the CPU on position,
velocity and routine at the comparison point. Four charged Sonic Slicer
contacts land while the compiled controller has damage disabled.
The numeric damage returned by the Sole Solar handler also differs for
Silk Shot and Magnet Mine.

## Scope and starting point

Use USA stage 02, placement 10, enemy ID `$1A`, parameter 2. Let the
placement scan and the existing [charging control](../../../tools/parity/test_x2_solar_descent.py)
run for 143 updates. Sole Solar is at (904,888) with 8 HP and row 3.
X is fixed at (968,888), facing left for the request. The fixed camera
is (776,840). Each fork requests an ordinary or charged shot through
`$08:B711` with the weapon meter initially at `$1C00` after masking
the flags. Age 0 is the first weapon pass after this reservation.

Run `$00:CEAB` to `$00:CF10` and the late effect pass at `$00:D008`.
This keeps the target and its attack active. Player movement, input,
room transitions, other possible receivers and G03 palette comparisons
are outside this test. A slot update is one occupied weapon slot on
one age. The end column gives the first age with all nine slots free.

| Selection | Form / ID | End | Slot updates | Meter after purchase | Body hit ages, source | Other hits |
|---|---|---:|---:|---:|---|---|
| `0A` Sonic Slicer | Ordinary `0B` | 95 | 163 | 7040 | 37 at `1118`, 39 at `10D8` | — |
| `0A` Sonic Slicer | Charged `14` | 92 | 404 | 6656 | 63–70 at `1198` | 72,73 |
| `06` Silk Shot | Ordinary `09` | 87 | 167 | 6912 | 56 at `11D8` | — |
| `06` Silk Shot | Charged `12` | 74 | 431 | 6400 | 10 at `1118` | — |
| `0E` Magnet Mine | Ordinary `0D` | 50 | 50 | 6912 | 25,27 at `10D8` | — |
| `0E` Magnet Mine | Charged `16` | 451 | 451 | 6400 | 92,94 at `10D8` | 72 |

The meter is in 1/256 units. The charged Silk Shot reservation shows
6912 at age 0 and 6400 at 1. The separate `$0A0D` counter reaches 8
at 0 for that group. Ordinary Silk Shot reaches 5 at 47 when the
fragments appear. In the charged Sonic Slicer group the counter stays
at 1 until retirement. The other hits in the table are on the
enemy projectile `$1318`, ID 8, with two HP and the same row 3.

## Damage on row 3

At each of the 19 natural arrivals `$08:DAD4` runs with DBR 06,
M8 and X16. The cell is `$06:F4C8` plus the weapon ID.
The compiled column invokes `GetWeaponDamage` on a real Sole Solar
instance with the attacker's own `BaseDamage`. This isolates the
numeric handler before hit flash, immunity, notification or deletion.

| Weapon at the contact | Cell | CPU amount | Compiled amount |
|---|---|---:|---:|
| Ordinary Sonic Slicer | F4D3 | 4 | 4 |
| Charged Sonic Slicer | F4DC | 1 | 1 |
| Ordinary Silk Shot, member 1 | F4D1 | 15 | 1 |
| Charged Silk Shot, member 8 | F4DA | 30 | 1 |
| Ordinary Magnet Mine | F4D5 | 5 | 1 |
| Charged Magnet Mine | F4DE | 5 | 1 |

The compiled ordinary Silk parent separately resolves to 2. Its
fragment makes the actual hit on this CPU path. The numeric result
alone cannot certify what the full engine will subtract on a given
frame. In particular, different HP after a hit can change the
following collision history.

## First repeated hit that the controller blocks

The [charged Sonic Slicer](../native-code/x2/x2-pool-f90d-14.md)
has a flight box at `$06:B9F1` and an end box at `$06:B9F5`.
The toggle at `$01:A658..A65C` applies to `+$30`. The first end
substate also clears this byte at `$01:A66F`. The
[receiver](../native-code/x2/x2-boss-damage.md) checks it at
`$08:D7B6` before trying the overlap at `$08:D7BB`.

| Age | CPU before the receiver | Response on `$1198` | Compiled contact gate |
|---:|---|---|---|
| 63 | Flight 2/4, inhibit 0 | HP 8→7, routine 8, phase 0, inhibit 1 | Open |
| 64 | End 8/0, inhibit 1→0 | HP 7→6, inhibit 1 | Open |
| 65 | End 8/0, inhibit 1→0 | HP 6→5, inhibit 1 | **Closed** |
| 66–69 | Same toggle before every scan | HP 5→1, inhibit 1 each time | Open only at 66,68 |
| 70 | End 8/0, inhibit 1→0 | HP 1→0, routine 6, inhibit 0 | Open |
| 71 | End 8/0, inhibit 0→1 | No eligible scan of this slot | Closed |
| 72 | End 8/0, inhibit 1→0 | Projectile HP 2→1, inhibit 1 | Open |
| 73 | End 8/0, inhibit 1→0 | Projectile HP 1→0, inhibit 0 | **Closed** |

The earliest internal difference is at age 63 after the debit.
`$08:DB13..DB23` sets routine 8, clears the phase and increments the
slot inhibit on a survivor. The compiled `Contact()` sets 6/4 with a
zero scan block. At age 64 both sides use routine 8 and permit the
next contact. Each new survivor in the CPU increments the inhibit
again. In the compiled controller `Contact()` leaves routine 8
unchanged, so its next step blocks the age-65 hit.
`X2ScriptedWeapon.Present` derives damage from `CanDamage`.

Two bounded controls separate the cause from motion.

* Give the body one HP before 63. The lethal path `$08:DB28..DB31`
  leaves 6/4 and inhibit zero. The next three toggles begin from
  0,0,1. The first end substate clears the initial toggle.
* Keep eight starting HP and undo only the inhibit increment after 64.
  The age-65 toggle now blocks the scan. The body lasts through 70
  and dies at 71. The two projectile hits move to 73,74.

## Motion and final occupied slots

The compiled trajectory check uses the .NET 9 test projection of
`ca446c28`. It verifies the matching PDBs and source checksums.
Supply the private stage materials directly over stdin. Give the
controllers the original camera, player, launch point (968,894) and
member order. Charged Silk members begin at X, then follow the gun.
Ordinary Silk fragments begin at the integer parent position. There
are no additional mine peers or absorbed projectiles in this control.

The CPU samples each slot before a hit response or at the end of
the pass if untouched. The compiled controllers receive a contact
request only at the measured ages and only if `CanDamage` is true.
No positions or velocities are fed back after launch. This tests
motion with aligned requests. It does not predict an independent
managed collision schedule.

* X/Y and horizontal/downward velocity in 1/256 units agree at all
  1,666 slot updates. The occupied age/slot pairs and routine bytes
  agree. The phase differs on charged Sonic Slicer slot `$1198`
  at 64–81 (CPU 0, compiled 4), and ordinary Magnet Mine at 26–49
  (CPU 2, compiled 0).
* Comparing the zero-inhibit predicate with `CanDamage` gives 29
  differences. Eleven concern charged Sonic Slicer slot `$1198`,
  at 65,67,69,73 and 74–80. The first four coincide with CPU hits.
* The other 18 are routine-10 slots at the last occupied update,
  with the compiled gate closed. On independent CPU forks, isolate
  each such slot, align a fresh row-3 target at its anchor and call
  `$08:D79A`. All four charged Slicer members leave the synthetic
  target at seven HP, the thirteen Silk cases leave zero, and the
  ordinary Mine leaves three. These are overlap probes. None of
  those terminal hits occurred on the six original trajectories.

## Reproduce

From `tools/parity`, use the approved `XSHARP_TEST_ROM_X2`.
For the compiled tests also set `XSHARP_TEST_CA_BUILD` to the test
output directory at the pinned revision and
`XSHARP_TEST_X2_WEAPON_PROGRAMS` to the local directory produced by
the `ExtractX2WeaponPrograms` build target. The private programs and
material samples stay out of the repository.

```sh
python -B -m unittest -v test_x2_solar_weapons test_x2_solar_weapons_managed
```
