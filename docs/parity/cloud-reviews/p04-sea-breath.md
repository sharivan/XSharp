# P04 · The breath on 145 precedes the floor correction

Sea Canthller's **player breath** is small object `$0C`, subtype 3.
It uses the forty slots starting at `$1818`. The
[enemy bubble](p04-sea-bubble.md) uses projectile ID `$12` and a
different pool. On display 145 the player's breath appears three
pixels lower than a calculation using the final player position.

## Why the two positions differ

The [single-display CPU test](../../../tools/parity/test_x2_sea_breath.py)
starts with the archived high memory, the [earlier trace's](p04-sea-clock.md)
low memory after 144, the input for 145 and the observed idle vector
phase (`$8100`, +120 clocks). It executes from the interrupt to
`$00:CF49`. Four observation sites agree on the clock and the
captured CPU registers. Interior steps come from the CPU model.

| Master clock | PC | Event |
| ---: | --- | --- |
| 5,384,756,964 | `$00:CEA4` | Observed player call. Integer Y is 959 with fraction 233. |
| 5,384,765,876 | `$08:962F` | Observed player branch. |
| 5,384,771,396 | `$08:C12D` | The player is now at X 392, Y 962 with Y fraction 202. The breath counter is 59. |
| 5,384,772,904 | `$08:C16A` | Left gives X 385 and carries into Y. Slot `$1878` now holds Y 957. |
| 5,384,773,576 | `$00:CEA8` | Observed return from the player call, still at Y 962. |
| 5,384,805,336 | `$08:D261` | The floor response applies 0 − 3 to integer Y and retains fraction 202. |
| 5,384,820,130 | `$01:EB6A` | Small-object setup sees the earlier request at Y 957. |
| 5,384,822,978 | `$01:EBD7` | Rising speed 320/256 has moved the object to Y 955 + 192/256. |
| 5,384,843,858 | `$00:CF49` | Observed actor boundary. Player Y is 959 + 202/256. |

The positions in this table are internal memory reads along the
reconstructed path. The observer samples WRAM at the display
boundary. Replacing the admission Y with 959 would produce
952 + 192/256. The player action, object request, contact and
first displacement must be compared separately.

## Eleven requests

Count `$00:CEA4` admissions, starting with 35 already stored at
`$0A49` in sample zero. In the 805-display interval the player
has both a nonzero tile-water flag and a nonzero HP byte. The
667 admissions produce eleven expirations and a final count of
42. The first request takes 25 turns. Every later request takes 60.

| Slot | Display numbers |
| --- | --- |
| `$1878` | 25, 145, 205, 268, 390, 510, 721 |
| `$18B8` | 85, 330, 450, 629 |

The previous sample's first vacant word and the retained coordinate
fractions explain the selected slot and first displacement on this
route. The [cartridge tests](../../../tools/parity/test_x2_tile_breath.py)
also force the [allocator](../native-code/x2/x2-pool-f653-0c.md)
to scan forty nonzero words. Even when only the second byte is
occupied, the slot is unavailable. Failure clears the timer at
`$08:C16C`. Opening `$1CF8` immediately afterward still requires
sixty more qualifying visits. A dry or zero-HP interval preserves
the partial count. These are synthetic cases. The recorded eleven
attempts all succeed.

The b278f85d source for `PlayerWaterEffects.cs` already resets
`breathTicks` before calling `EmitWaterEffect`. This corrects the
earlier note's assumption that a failed allocation retries on the
next visit. Host pool exhaustion and landing order are still open
for an integrated comparison.

## Reproduction

Set `XSHARP_TEST_ROM_X2` for the five ROM-only controls. For the
two private comparisons also set `XSHARP_TEST_SEA_TIMING` and
`XSHARP_TEST_SEA_BUBBLE` as in [the continuation study](p04-sea-bubble.md).
The single-display replay needs only the first of the two folders.

```sh
python -B -m unittest discover -s tools/parity -p 'test_x2_*_breath.py'
```
