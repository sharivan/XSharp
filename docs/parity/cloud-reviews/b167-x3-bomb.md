# B167 · X3 Parasitic Bomb during capture

ENG-20261229-08, USA. On Earth Commander, check the **first weapon
visit after capture**. The linked body can already kill its rotor
before the wrapping script has completed. The attack column and box
change on separate visits.

The [six CPU checks](../../../tools/parity/test_x3_b167_bomb.py)
start on the standing fixture at (2495,1439), with weapon selection 4.
At t1 the ordinary Shot input creates `$10D8`. The left-facing shot
starts at (2481,1435). The checks supply the enemy placements. The
player and weapon passes run before the projectile and enemy passes.
At `$04:CF0E` the scanner reads a single response through DBR 6 with
M8 and X16. Times are local visits. No recorded stage encounter is
assumed.

## Capture can work in either direction

Place ID 6 at `$0D58` before t2 and let it allocate its own projectile
3 at `$1318`. Only the initial X changes between these controls. Both
parts use row 3. The rotor tests at `$04:EBB0` before the body tests at
`$07:99DE`. At the end of t3 the previous submission flag is still zero
for the rotor and `$81` for the body.

| Start | Column 8, cell `$06:E58B` = `$82` | Column `$1E`, cell `$06:E5A1` = 15 |
| --- | --- | --- |
| (2481,1435) | t4 body captured at (2481,1433) | t5 rotor HP 12 → 0 |
| (2440,1435) | t7 rotor captured at (2440,1430) | t8 body HP 5 → 0 |

* `$04:D00E` sets the victim's mode to `$0A` with weapon address at
  `+$33`. It writes the reverse link at weapon `+$38` and mode bytes
  `06 FF 02` while keeping `+$30` zero. Both parts still have full HP.
* On the next visit `$01:9761` switches to column `$1E`, sets status
  bit 6, clears the primary and secondary modes and takes the integer
  position from the linked part. At the new response read the primary
  mode is **zero**, the gate is zero and the rectangle is still
  `$06:B925`. A lethal hit leaves weapon mode 6 and target HP byte
  `$80`. One visit later the weapon reaches mode `$0A` with gate 1.
* For body capture the rotor slot clears at t7. At t8 the weapon
  record clears and the body enters mode 4 with its original 5 HP.
  Both enemy slots are empty at t10. For rotor capture both enemy
  slots are empty at t10 and the weapon clears at t11.

To isolate the geometry change, supply rotor `+$30=1` from t5 through
t32 in the first case. The untouched weapon keeps column `$1E` and
gate zero throughout. Releasing the rotor gate in independent branches
at t5, t6 or t31 gives the lethal 15 through `$06:B925`. At t32 the
script-end path through `$01:97FF` selects action 2 and the larger
`$06:B92F` box. Opening the rotor gate here or at t33 still gives 15.
The existing [steering controls](../native-bomb-seek/README.md)
investigate the later motion separately.

**Two captures.** Place a second Earth Commander at (2482,1434) and
repeat with the two positions reversed. The two bodies both reach
`$04:D00E` at t4, in weapon modes 2 and 6. Both point at `$10D8`.
The last receiver at `$0D98` wins the reverse link. At t5 both rotors
reach the lethal 15, in weapon modes 0 and 6. Both bodies copy the
integer point of the last receiver, which changes with slot order.
`$02:DE63` begins the link check and `$02:DE6E` reads the status bit.
The source comment above `X3ParasiticBombWeapon.TryAttach` at
`b278f85d` line 94 cites `$02:DE62`, the displacement of the preceding
branch.

## Ordinary damage, zero and deflection

For Crablaster, insert two initialized bodies at the muzzle. Row 2,
column 8 reads 2 at `$06:E565`. After t2 the initial HP pairs (12,12),
(2,12), (12,2) and (2,2) become (10,12), (0,10), (10,2) and (0,0).
A survivor spends the contact in weapon mode 8 with gate 1. A kill
leaves mode 6 with gate zero. If only the first body is present and
dies, adding the second body on t3 still debits 2 in mode `$0A`.
A separate receiver hold on the first body lets the second take 2.

The following response rows are explicit substitutions. They do not
establish a Crablaster state that uses either row.

* Row `$0D` returns zero, sets the HP marker and closes the gate.
* Row 7 returns `$80`. At t2 `$04:CFEC` leaves weapon mode 4 and
  gate 1 without debiting either body. At t3 `$01:974E` executes with
  M8 and X8. The instruction at `$01:9754` consumes a **byte**
  immediate. Execution continues at `$01:9756` and `$01:975C` with
  indexed subtracts. The only store in this branch restores mode 2.
  Neither velocity changes. The shot stays gated. From t1 to t4 the
  left X values are 2481, 2478, 2478, 2475. The right values are
  2509, 2512, 2512, 2515. Y remains 1435.

For a local comparison, inspect `TryAttach`, `CanHit` and `Reflect`
in `XSharp/Engine/Entities/Weapons/X3ParasiticBombWeapon.cs`.
At `b278f85d` capture holds one reference and sets damage to zero
until the wrap finishes. The reflection method negates X velocity.
These are source observations. The CPU checks use only the private
USA ROM supplied by `XSHARP_TEST_ROM_X3`.

```sh
cd tools/parity
python -B -m unittest -v test_x3_b167_bomb
```
