# Neon Tiger contact, weapon response and guard

Source is the supplied X3 USA image with SHA-1
`B226F7EC59283B05C1E276E2F433893F45027CAC`. Addresses below are LoROM
addresses. `X3NeonTigerContactTests` reads this revision when
`XSHARP_TEST_ROM_X3` is set.

## Guard

At `$13:DEEA` the idle routine turns toward X, decrements its timer and
branches to the decision path at zero. Only the remaining waiting updates
reach these two checks.

| Read | Guard condition | Source evidence |
| --- | --- | --- |
| `$13:DEF2` reads `$0A0B` | Selected weapon is zero (buster) | The menu at `$00:D63E..D670` compares the selection, stores it at `$00:D65D` and takes separate zero and nonzero equipment paths. |
| `$13:DEF7` reads `$0A55` | Active charged projectile count is nonzero | The shot routines increment and decrement this byte at `$01:898B/8AE1` and `$01:8D16/8DBB`. See also the X3 charge study in [player armors](../../../development/player-armors.md). |

Holding charge alone leaves the counter at zero. The adapter tests the
current weapon and the player's active charged buster flag. It models the
zero/nonzero distinction. Native counter accounting across custom combinations
of different games' weapons remains unverified.

On success `$13:DEFC..DF11` resets the wait to 60, sets the active and saved
receiver to `$0D`, selects step 4 and requests script 17. Step 4 counts down
without turning or testing the guard again. The next action selection at
`$13:DF3D` restores `$19`. The charge action stores `$01` at `$13:E0E8`.

## Receiver and contact order

`$13:DE40..DEBF` runs the action before checking weapons via `$04:CB74`.
That scan terminates on columns `$0C` and `$15`. It skips a single `$12`
slot when the flight byte `+$2F` is set (`$13:E2CE`, cleared at `$13:E2FF`).
The receiver selects a word offset at `$06:E4A5 + 2 × receiver`. The weapon
index selects one of the 38 bytes in that row.

| Receiver | Row | Action |
| --- | --- | --- |
| `$19` | `$06:E855` | Normal. Columns `$00..05` debit 1, 1, 16, 2, 8 and 4. |
| `$0D` | `$06:E667` | Guard. Reflect except for zero responses at `$08/$0C/$15/$1E`. |
| `$01` | `$06:E641` | Charge and invulnerability. Only `$04` reflects. All other values are zero. |

`$80` dispatches the projectile reaction via `$04:CFEC` without HP loss.
A zero response is distinct from reflection. A positive nonlethal hit skips
player contact and requests hit audio. Columns `$0A` and `$13` also trigger
recoil and debit 2 and 4 HP respectively. If the scan returns zero, a living
body checks player contact unless the player mode is `$74`. The engine's
general immunity checks still apply.

## Geometry

Each descriptor begins with the signed center offsets, then unsigned radii.
The second five-byte record supplies terrain geometry. `$04:CC5C` uses
integer origins, includes shared edges and mirrors the horizontal offset
according to the facing flag. Local boxes below use left-facing coordinates.

| Actor | Descriptor | Center | Contact radii | Terrain radii |
| --- | --- | --- | --- | --- |
| Body | `$06:ECA1` | (0, 0) | 20 × 24 | 14 × 24 |
| Ray | `$06:EF9A` | (0, 0) | 8 × 8 | 8 × 8 |
| Ground claw | `$06:EFA4` | (−26, −2) | 30 × 40 | 30 × 40 |
| Air claw | `$06:EFAE` | (−26, −8) | 28 × 46 | 28 × 46 |

`$13:E461` copies the owner's facing at allocation. The claws use the pointer
table at `$06:EF96`. During `$08:AB64..AB97` the claw copies the owner's
low position bytes and tests marker bit `$40` before calling `$04:CB31`.
The facing is retained. Rays and claws use contact damage 2 and 8.

These checks cover the geometry, guard predicate, code sites and table bytes.
They leave live weapon-slot arbitration and whole-scene parity open.
