# Wire Sponge contact and weapon response

Static evidence uses X2 USA SHA-1 `637079014421563283CDED6AEAA0604597B2E33C`. The offsets are signed pixels for left-facing sprites. The game reverses only the X offset when facing right. The center and half sizes below come from the combat half of each ten-byte record.

| Selector | Address | Center | Half size | Timing |
|---|---|---|---|---|
| Standing | `$06:C989` | (0,0) | (17,25) | Load, normal choice, reversal, climb release and recoil |
| Pull | `$06:C993` | (−8,−4) | (14,23) | From the return signal in `$04:A003` until the reversal marker at `$04:A08B` |
| Ceiling | `$06:C99D` | (−1,−3) | (14,29) | Hook setup at `$04:A359` until release at `$04:A4A7` |

The pulling hurtbox changes independently of the terrain descriptor. See [terrain](Terrain.md) for the second half of each record. Contact checks at `$08:D865` include integer edges. A host that already mirrors its sprite should request the unmirrored box. A direct overlap test needs the facing direction.

## Arbitration

During the entry and fill dispatcher the body does not execute the fight scan. During combat `$04:9CBF` runs the selected action first. `$04:9CC4` checks player contact, then zero raw player health at `$09FF` sets the body suppression byte +$30. `$08:D79A` requires nonzero body health in the low seven bits, clear +$30 and a nonzero display byte +$0E. It scans active, eligible weapon slots in ascending order from `$10D8` to below `$1318`, stride `$40`.

At `$08:DA9B`, receiver R and native X2 weapon column W index the byte at `$06:F3A4 + word($06:F3A4 + 2R) + W`. The following rows cover all 38 native columns. A value of zero absorbs the shot. The code `$80` selects reflection. Positive damage below `$80` reduces the low seven health bits.

| Receiver | Table | Selection |
|---|---|---|
| 9 | `$06:F560` | Ordinary. Columns `$0B` and `$14` deal 2 and 5. Column `$04` deals 16 and `$07` reflects. |
| 5 | `$06:F430` | While +$37 is nonzero, including its final tick. Column `$04` deals 8, `$1D` deals 1 and `$07` reflects. Other columns are absorbed. |
| 0 | `$06:F456` | Charge initialization at `$04:A507` sets the row to zero. All 38 columns reflect. |

The post-action check at `$04:9CD1` skips row selection during action `$0A`. The decision update that first chooses charge leaves the prior row untouched. The initialization update installs row 0. The terminal recovery update clears the action at `$04:A663`, which allows immediate normal or flashing row selection in that same scan.

Nonlethal hits set +$37 to 60 at `$04:9D12`. `$04:A8ED` decrements it after the scan, leaving 59. Both weakness columns request recoil. The hit direction at `$08:DB39` faces right for a leftward shot or for a stationary shot at or to the right of the body. On lethal hits the body saves the accepted weapon column in +$3D and enters the defeat dispatcher. Only column `$0B` selects the split path at `$04:A70C`. Charged `$14` follows the ordinary explosion.

`X2WireSpongeContactTests` checks mirrored bounds, inclusive edges, scan eligibility, hit direction, reflection, absorption and damage. Two controller tests sample the actual weapon callback across pull and reversal, and across the shield activation and recovery updates. Set `XSHARP_TEST_ROM_X2` for the optional comparison of every native column and all three pairs of descriptors. These checks do not prove complete fight playback parity.
