# Flame Stag pillars and lava transfers

The [pillar controller](../parity/native-code/x2/x2-pool-f59a-12.md)
and [graphics timer](../parity/native-code/x2/x2-actor-02.md)
share the stage, but they use separate pools, coordinates and clocks.

## Pillars

The eight type-zero `$12` placements request assembly `$52` and resource
`$58`. Two 384-byte transfers in consecutive OBJ rows leave a 128-byte
gap. Reading the rows contiguously changes the bottom of the pillar.
The prepared image has a 32 × 176 bounding box and a (16,96) pivot.
A pillar running without slot limits uses the same motion and art. The
bounded instance also owns the type-zero placement and retained bytes.

* Setup adds 88 to the integer Y coordinate. The collision center lies six
  pixels above this anchor, with half-sizes (16,90).
* The support test and the inclusive overlap after correction can both
  start descent. Ten decrements and a separate speed setup precede the
  first movement. The rider follows the integer displacement.
* The vertical travel byte is the low byte of `$06B0 + 96 - anchorY`.
  Shake is horizontal, strength three, alternating each visit. The native
  cue `$71` uses the remaining count after decrement, including zero.
* Odd logic ticks request the small effect `$10/$14` at the lava surface.
  Only successful allocations draw a horizontal offset in [-16, 15].
  The separate Croaker Hopper effect retains both of its random draws.

## Surface and rising columns

In the exported level several initially blank 8 × 8 characters have
coalesced to the same tile. The static lava strip below them survives the
export. This explains the flat central pool even when its palette and
the static pipes behind it are present. The original stage map words
identify the affected cells before the exporter combines them.

| Plane | Transfer directory | Destination | Bytes per image | Affected 16 × 16 maps |
| --- | --- | --- | ---: | --- |
| FG | `$05:85A1` | `$4000` | 480 | `$14B..$150` |
| BG2 | `$05:85B9` | `$4100` | 1,024 | `$007..$015`, `$2BB..$2C6` |

Each transfer has three images. The stage build verifies the source
revision, map indices, transfer destinations, sizes and the hashes of
the resulting intermediate resources. The game patches the selected
in-memory atlas using the original palette indices and tile flips.
It restores the active pages on resource changes. The stored level,
shared resource snapshots and source assets stay untouched.

The foreground timer `$02/$04` checks published horizontal camera scroll
in [1072,2688), independent of Y. It advances the eight-visit sequence
before consuming pending transfers. Both slot policies publish the
selected image. The rising surface in the earlier shaft uses a separate
`$31` receiver and its own BG2 transfer.

## Evidence and limits

`X2StagPillarTests` covers the sheet, pivot, integer rider displacement,
cue requests, small-pool failure, RNG and both slot policies.
`X2SinkingPlatformTests` retains the imported and restricted-pass checks.
`X2StagLavaTests` verifies the three page digests for each plane, a full
foreground cycle, untouched neighbors and the active resource switch.
`X2VolcanoTransferTests` covers bounded allocation and the timer.

These are synthetic tests using the packaged stage and the reviewed
source revision. Verification of final composition, effective camera
timing, sprite admission and all actor states on each recorded frame
still requires a synchronized Windows replay.
