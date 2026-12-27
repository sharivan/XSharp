# X2 Ice Block and the stage 06 wall

The cyan wall in front of the door is a stack of ordinary solid
foreground maps. Two visible 32-pixel squares share a single 32 by 64
receiver. Before registration, none of the 26 retained type 3, ID `40`
placements could create that actor. Its two damage stages and falling
state differ from both the [large green crystal](X2-CrystalBlock.md)
and the static Spin Wheel drilling targets.

## Logical placement

The [type 2 initializer](../../../parity/native-code/x2/x2-event-11.md)
at `$04:DD8C` clears eighteen damage bytes and seeds eighteen Y words.
The stage dispatcher owns that memory. It is shared across the three
markers and is recreated for a fresh pool. The source X table at
`$06:D50D` and the Y table at `$06:F17C` distinguish the blocks from
their event positions.

| Selector | Original event X,Y | Logical X | Starting Y |
|---|---|---|---|
| 0 through 7 | 1808,1008 | 1584 to 1808 every 32 | 1008 |
| 8 | 1552,1264 | 1552 | 1264 |
| 9 | 2256,1152 | 2256 | 1152 |
| 10 through 13 | 2416,1152 or 2512,896 | 2512 | 960 to 1152 every 64 |
| 14 and 15 | same pair | 2480 | 1088 and 1152 |
| 16 and 17 | same pair | 2448 | 1088 and 1152 |

The duplicate guard compares occupied slot headers, ID and selector.
Reaching a distance of 256 on either axis from the original marker
schedules removal on the next visit. Re-entry restores the saved damage
stage and integer height. A terminal `FF` suppresses both markers. The
8 KiB replay seed supplies low slot headers but cannot supply bank
`7F` history for a mid-stage start. Named saves retain the running arrays.

## Contact, weapon response and terrain

The [map service review](../../../parity/native-code/x2/x2-shared-03cd05.md)
documents five calls to `$03:CD05`. The receiver radii are 15 and 32.
A supported block draws through the foreground only. It adds no second
player collider. The center, left and right floor probes check the loaded
maps after motion. Losing support clears eight cells without spending
a damage stage. The falling actor suppresses lookahead and caps downward
speed after integration. Landing persists Y and restores the current
foreground recipe. All installed supports are flat.

The intact and cracked recipes alternate two rows of cells 8 through 11
and 12 through 15. Clearing uses map 16. Each depletion resets HP to
eight and attempts six fragments in two rows. The second depletion
marks the logical block destroyed. The supported path applies the
replacement immediately. Both paths clear again at final release. An
airborne overlap with the vehicle advances a stage directly.

[The receipt](../../../parity/x2-spin-wheel/drillable-block-source.json)
contains all 38 response bytes of row `15`, also used by the
[Wheel Gator barrier](X2-WheelGatorBarrier.md). The relevant key is the
weapon slot's current ID. Only six columns return numeric damage.

| Hex ID | Damage |
|---|---|
| 04 | 16 |
| 19 | 1 |
| 1A | 2 |
| 23 | 1 |
| 24 | 7 |
| 25 | 127 |

The other columns return `80`. This includes Spin Wheel `0A/13`, purple
buster `1D` and ordinary and charged Speed Burner `0E/17`. The converted
Speed Burner alias `23` has its own numeric entry. Natural overlap after
conversion remains unverified. Attack power alone cannot open this wall.

## Evidence and limits

The set 01 transfer at `$2A:B9B2` and its repeats in sets 02 and 03 use
key `7B`, palette `013A` and group `79`. The build checks 37 tiles and
five poses. Debris selectors `EF..F1` index `$06:ECF4` after masking bit
seven. No stage package or original artwork changes.

`X2IceBlockTests`, `X2IceSlotTests`, `X2CrystalAndGatorReceiverTests`
and `X2CrystalRoomTests` cover the installed markers, wall cells, purple
shot, numbered weapon priority, state, landing, fragments and drawing
assets. Direct hits alone missed the absence of the receiver's weapon
scan. The additional tests drive the actor with live weapons. The wall
check isolates the receiver from wall-kick and arm-pose control. Full
player movement, mixed frame scheduling and a contiguous Windows replay
remain separate checks.
