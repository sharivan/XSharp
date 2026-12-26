# X3 player damage on nonlethal spikes

Compare the remaining HP after a single contact from 16 HP. The [recorded observations](comparison.json) include all four managed physics visits. The native and managed paths start at different distances from the hazard. The first managed loss is a fixture visit number, separate from the damage comparison.

| Surface | Body | Immune | Native request | Native HP | Barrier bits | Managed HP | First loss | Δ HP |
| --- | --- | --- | ---: | ---: | ---: | ---: | ---: | ---: |
| Floor | None | No | 2 | 14 | `00` | 12 | 1 | -2 |
| Floor | None | Yes | 2 | 16 | `00` | 16 | – | +0 |
| Floor | Body | No | 2 | 15 | `80` | 14 | 1 | -1 |
| Floor | Body | Yes | 2 | 16 | `00` | 16 | – | +0 |
| Floor | Enhanced | No | 2 | 15 | `20` | 14 | 1 | -1 |
| Floor | Enhanced | Yes | 2 | 16 | `00` | 16 | – | +0 |
| Right wall | None | No | 2 | 14 | `00` | 12 | 2 | -2 |
| Right wall | None | Yes | 2 | 16 | `00` | 16 | – | +0 |
| Right wall | Body | No | 2 | 15 | `80` | 14 | 2 | -1 |
| Right wall | Body | Yes | 2 | 16 | `00` | 16 | – | +0 |
| Right wall | Enhanced | No | 2 | 15 | `20` | 14 | 2 | -1 |
| Right wall | Enhanced | Yes | 2 | 16 | `00` | 16 | – | +0 |

## Native contact

Load the original foreground in stage 04 or 08. Use descriptor `$B404` and run `$00:D9F7` up to `$00:DA08`. The stage 04 right wall is tested from (4025,1136) to (4026,1136). Stage 08 uses (5688,1184) to (5688,1185) for a floor contact. In both cases the [collision code](../native-code/x3/x3-shared-04c8e4.md) writes 2 to `$09FE` before admission. Immunity leaves this request in memory but skips [damage](../native-code/x3/x3-service-04d06f.md) at `$04:D06F`.

Test the body flag `$1FD1.2` and enhancement `$1FD7.6` with `$0A62` zero and one. The result is the low seven bits of `$09FF`. Bit 7 asks for a display refresh. The test executes `$03:8FED` and checks that the displayed HP remains 14, 15 or 16. The barrier column contains the byte at `$1FFF` in hexadecimal. These contacts do not require wall kicking, an attack or a lethal tile.

## Managed contact

Use the X3 physics profile with the actual Player test subclass and one `CollisionData.NON_LETHAL_SPIKE` tile at (128,96). Approach from the top at X=136 with bottom 95 and downward velocity 1, or from the left at Y=104 with right edge 127 and horizontal velocity 1. The floor case ticks with no buttons. Hold Right for the side case. Equipment is assigned through `EquipArmor`. Immune controls call `MakeInvincible(60)` before the first tick. Audio uses in-memory mocks.

Check `Player.OnBlockedRight` and `Player.OnLanded`, both of which pass `NON_LETHAN_SPIKE_DAMAGE` to the ordinary damage pipeline. Compare the base amount before changing `ApplyArmorDamage`. The common constant also has callers in other profiles. Keep X1 and X2 separate until their own contact paths have been measured.

The final column subtracts native HP from managed HP. Managed rows give visit, HP, taking damage, floor and right spike flags, raw X and Y in 1/65536 pixels, and immunity. Recoil can move X away from the tile on the first damage visit. The immune controls verify both material tests independently of that displacement. This comparison omits full stage playback, death, barrier expiration and subsequent hits.

## Recheck

Use `python -B tools/parity/native_spike_damage.py` with the pinned X3 image. Use `--compare-managed` for a fresh device-free .NET 9 build. After reviewing new measurements, use `--compare-managed --write` to publish them.
