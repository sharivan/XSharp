# B306 · Which arm part reaches Armadillo first

At 80 pixels the compiled X1 module and the ROM agree. **The muzzle
triggers the first guard attempt. The central wave touches the boss at
t13.** At 54 pixels the muzzle itself touches at t0. It can be reflected
without starting a counter. Moving one pixel farther away switches
first contact to the central wave at t9.

The host has an additional effect at 54 pixels. With a successful
guard roll the muzzle reports damage before the boss thinks. Sprite
HP falls from 32 to 31 and returns to 32 in that same visit. X1 writes
only 32 to the boss HP byte on this reflected contact.

This extends the [native guard study](b306-armadillo-guard.md) and
[clock comparison](b306-armadillo-clock.md). Here the compiled
[factory](https://github.com/sharivan/XSharp/blob/8a7af9301c118ab7fd0a0ed2444e5d8aa37d093b/XSharp/Engine/PlayerX1ArmBuster.cs#L17-L44) creates
the weapons. The compiled [OnThink](https://github.com/sharivan/XSharp/blob/8a7af9301c118ab7fd0a0ed2444e5d8aa37d093b/XSharp.Bosses.X1/Armadillo.cs#L130-L163) chooses the
threat and calls the collision pass. Neither the chosen weapon nor
the contact column is supplied to the controller.

## Matching claims and first contacts

Each distance below was tested on both sides. X1 USA 1.0 SHA-1
`449a00631208fbcc8d58209e66d0d488674b7fb1`. Hold the boss at (128,112) at the entry
to Wait with delay 30, armored and at 32 HP. Keep X stationary at
the same Y facing the boss. Run a standing arm request `$04` at t0
with no other player weapons. Use the centered control from the guard
study. Distances, times and rolls are decimal. Seeds are hexadecimal.

| Distance | RNG seed | Claims t/part/low nibble | First hit t/part | State after contact | Guard ticks | HP |
| ---: | --- | --- | --- | --- | ---: | ---: |
| 80 | `0004` | 0/M/4 | 13/W0 | CounterStart | 1 | 32 |
| 80 | `0080` | 0/M/1, 6/W0/5 | 13/W0 | CounterStart | 1 | 32 |
| 80 | `1000` | 0/M/0, 6/W0/0, 7/W4/2, 8/W2/9 | 13/W0 | CounterStart | 1 | 32 |
| 80 | `0003` | 0/M/3, 6/W0/3, 7/W4/3, 8/W2/3 | 13/W0 | HurtStart | 0 | 31 |
| 54 | `0004` | 0/M/4 | 0/M | WaitGuard | 1 | 32 |
| 54 | `0003` | 0/M/3 | 0/M | HurtStart | 0 | 31 |
| 55 | `0004` | 0/M/4 | 9/W0 | CounterStart | 1 | 32 |
| 102 | `0004` | 0/M/4 | 17/W0 | CounterStart | 1 | 32 |
| 103 | `0004` | 8/W0/4 | 17/W0 | CounterStart | 1 | 32 |

* M denotes muzzle `$1D` in slot `$1268`. W0, W4 and W2 denote the three
  `$02` waves in `$1228`, `$12A8` and `$12E8`, with variants 0, 4 and 2.
  In this clean host allocation entity indices 4, 5, 6 and 7 are W0,
  M, W4 and W2. This mapping is specific to the fixture.
* At 80 pixels to the right, t0 places W0 at (64,−3) with damage
  disabled and M at (57,0) with positive damage. Coordinates are
  signed hitbox-center X and origin Y relative to the boss. At t5 the
  native child slots are initialized with `+$30=2`. XSharp completes
  their spawn after the actor pass. At t6 all three waves become
  eligible at (64,−3). The muzzle is then at (97,0). It leaves the
  active set at t11. W0 reaches (22,−20) at t13.
* At distances 102 and 103, M's initial horizontal offsets are 79 and
  80. Only 79 qualifies. At 103 the first claim moves to W0 at t8.
  Negative distances reverse the X signs. A failed roll consumes its
  reference. The probe verifies the claimed entity and the RNG advance
  event, including draws that return the same seed value.
* Across 208 paired visits the comparison
  checks live order, positive damage versus native eligibility, signed
  coordinates, first claims, low nibbles, contact, controller state,
  guard ticks and settled HP. It allows only the stated t5 difference
  for the two disabled children. At the first eligible wave overlap
  the compiled receiver consumes the wave's damage.

## Why an HP event can precede guard

Use the [strict X1 timing](https://github.com/sharivan/XSharp/blob/8a7af9301c118ab7fd0a0ed2444e5d8aa37d093b/XSharpShared/Engine/StrictMegaManXPhysicsProfile.cs#L13)
where the [weapon pass](https://github.com/sharivan/XSharp/blob/8a7af9301c118ab7fd0a0ed2444e5d8aa37d093b/XSharp/Engine/BaseEngine.cs#L2392-L2416)
runs PostThink before remaining actors. On t0
[the muzzle](https://github.com/sharivan/XSharp/blob/8a7af9301c118ab7fd0a0ed2444e5d8aa37d093b/XSharp/Engine/Entities/Weapons/X1ArmMuzzleWeapon.cs#L98-L106) calls
[ContactEnemies](https://github.com/sharivan/XSharp/blob/8a7af9301c118ab7fd0a0ed2444e5d8aa37d093b/XSharp/Engine/Entities/Weapons/X1ArmMuzzleWeapon.cs#L79-L89).
At 54 pixels this reaches the registered boss. Its
[damage handler](https://github.com/sharivan/XSharp/blob/8a7af9301c118ab7fd0a0ed2444e5d8aa37d093b/XSharp.Bosses.X1/Armadillo.cs#L323-L329) records an Other attack. The later
[receiver pass](https://github.com/sharivan/XSharp/blob/8a7af9301c118ab7fd0a0ed2444e5d8aa37d093b/XSharp.Bosses.X1/Armadillo.cs#L261-L273) sees this pending attack and skips a
second scan. The guard test can still succeed. The
[health synchronization](https://github.com/sharivan/XSharp/blob/8a7af9301c118ab7fd0a0ed2444e5d8aa37d093b/XSharp.Bosses.X1/Armadillo.cs#L172-L173) then restores sprite HP.

| Roll | Muzzle PostThink | Pending before boss | Sprite HP before boss | Damage event attacker during t0 | State after boss | Final HP |
| ---: | --- | --- | ---: | --- | --- | ---: |
| 4 | called | Other | 31 | M | WaitGuard | 32 |
| 4 | omitted | None | 32 | - | WaitGuard | 32 |
| 3 | called | Other | 31 | M | HurtStart | 31 |
| 3 | omitted | None | 32 | M | HurtStart | 31 |

The omission control skips only this one newborn muzzle PostThink.
The player is stationary. The compiled
[receiver](https://github.com/sharivan/XSharp/blob/8a7af9301c118ab7fd0a0ed2444e5d8aa37d093b/XSharp/Engine/Entities/Enemies/Enemy.cs#L665-L678)
then resolves the same overlapping muzzle through the boss's own
weapon pass. Roll 4 now has no damage event. Roll 3 still produces
one muzzle event and ends at 31 HP. On the ROM the raw HP writes
on damage are `20 → 1F → 9F` in hex, with bit 7 marking damage.
The guard path writes `20` alone.

For engine triage, log both the early damage notification and HP after
OnThink. Check whether a receiver owning its collision pass should defer
the muzzle callback to that pass. Keep the first contact, claim and
controller result separate. These tests do not show a missed counter
at 80 pixels or establish which conditions occurred in the field.

## Executed sites

| SNES bus / headerless file | M/X bits | 65C816 | Observation |
| --- | --- | --- | --- |
| `81:93A8` / `0093A8` | 8/8 | `STA $0000` | D=$0BA8. Service the player request. |
| `83:BA36` / `01BA36` | 8/16 | `BNE $83:BA87` | D=$0E68. Nonzero weapon +$30 skips this slot. |
| `83:BA6C` / `01BA6C` | 16/16 | `CMP #$0050` | Compare absolute horizontal distance to 80. Carry set rejects equality. |
| `83:BA7D` / `01BA7D` | 16/16 | `CMP #$0024` | The vertical limit is 36, also exclusive. |
| `83:BA82` / `01BA82` | 16/16 | `INC $002C,X` | X identifies the claim. The low byte of +$2C was zero. |
| `83:BAA3` / `01BAA3` | 8/8 | `BCC $83:BA94` | Carry clear after CMP #$04 leaves the claim spent. |
| `83:B32A` / `01B32A` | 8/8 | `JSL $849B43` | Enter the separate contact pass after guard selection. |
| `84:9B49` / `021B49` | 8/16 | `STA $27` | Clear the previous damage marker at boss +$27. |
| `84:9E12` / `021E12` | 16/16 | `STX $1F1E` | Save the actual colliding record from X. |
| `84:9E35` / `021E35` | 8/16 | `STA $1F1D` | Publish its weapon column. |
| `83:B32E` / `01B32E` | 8/8 | `BVC $83:B35A` | V set on return takes reflection. |
| `83:B339` / `01B339` | 8/8 | `STA $3B` | Guard duration becomes one on reflection. |
| `83:B343` / `01B343` | 8/8 | `LDA $1F1D` | The guard bit reached the counter test. Read the contact column. |
| `83:B348` / `01B348` | 8/8 | `BEQ $83:B352` | Z set for $02. The muzzle $1D misses this and the $03/$01 tests. |
| `83:B354` / `01B354` | 8/8 | `STA $02` | Select action $06 for the next dispatch. |

## Build, method and limits

The [compiled probe](../../../tools/parity/managed_x1_armadillo_order.py)
uses the trusted Release test directory from `ce0f310a6cdcdf87e155493f6df2f85840e8997f`.
It checks each participating assembly against its portable PDB and
26 source hashes. A comparison with `8a7af9301c118ab7fd0a0ed2444e5d8aa37d093b`
finds one source change in this list, the addition of the X3-only
`PausesX3PaletteCycles` property in Boss.cs. All other checked documents
match byte for byte.

A headless test engine supplies the player and the arm factory, with
empty animation frames and a mock sound channel. The harness invokes
weapon spawn, PreThink, DoFrame and PostThink, then the actual boss
OnThink, followed by late child initialization. It observes the first
CanHit in entity order and verifies the corresponding damage, reflection
or pending event. It does not run a complete stage, the full frame
scheduler, player input, reused slots, rendering or a movie. The X1
weapon and boss results do not imply behavior for X2 or X3.

Set `XSHARP_TEST_ROM_X1` and `XSHARP_TEST_ARMADILLO_BUILD` to the
private image and trusted test directory. The latter requires .NET 9,
the local test assemblies and their portable PDBs.

```sh
python -B tools/parity/native_x1_armadillo_order.py --write
python -B tools/parity/test_x1_armadillo_order.py -v
```

The 212 managed rows, including four omission
controls, have SHA-256 `08d5078428f9890f6dced33b79461341a50cf5786df64e7c41861e12d198f729`.
