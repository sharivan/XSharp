# Chameleon Sting graphics in X1

This review uses the local X1 USA 1.0 image with SHA-1
`449A00631208FBCC8D58209E66D0D488674B7FB1`. Addresses are SNES bus
addresses. The runtime needs the existing common weapon sheet and the X1
metadata package. It does not read a ROM.

## From selection to a visible OBJ

| Original instruction or table | Consequence for the presentation |
| --- | --- |
| `$81:9A38` and `$80:8A87` | Weapon byte `$04` plus `$3E` indexes the word at `$86:9907`. It points to `$86:99E1`. |
| `$86:99E1` and `$86:99E8` | Copy `$180` bytes from `$AE:D220` to VRAM word `$6200`, then `$160` from `$AE:D3A0` to `$6300`. The second row starts 16 tiles after the first. |
| `$81:9A48`, `$81:9A50` and `$82:8000` | The projectile selector `$44` resolves to `$86:83E2` and colors `$85:B900`. The caller supplies offset `$30` on top of destination `$80`, matching OBJ palette 3. |
| `$83:91E8`, `$80:D6C9` and `$80:D735` | The slot clears its tile offset at +`$18`. The OAM writer adds zero to the assembly tile. |
| `$8D:802D` and `$8D:8645` | Assembly `$0F` points to the image directory. The four scripts at `$AF:ABB2` address images 0 through 12. Their 56 OBJ records run from `$8D:DEB7` through `$8D:DFA3`, including the counts. |
| `$80:D73F`, `$80:D7AF`, `$80:D7BE` and `$80:D7DD` | Facing right changes the left edge to `-x-size` and toggles horizontal flip. Vertical flip stays local to the OBJ. Test each transformed left edge and top against the viewport before submission. |

The direct comparison decoded the two OBJ rows as SNES 4bpp and matched
the following unflipped crops in `XSharp/Assets/Sprites/X/Weapons.png`.
Coordinates are zero-based and include transparent margins.

| Tile | Left | Top | Size |
| --- | ---: | ---: | ---: |
| `$22` | 397 | 787 | 16 |
| `$24` | 431 | 791 | 16 |
| `$25` | 439 | 791 | 8 |
| `$26` | 451 | 783 | 16 |
| `$28` | 485 | 783 | 16 |
| `$2A` | 519 | 791 | 8 |
| `$2B` | 538 | 791 | 8 |
| `$35` | 439 | 799 | 8 |
| `$3A` | 554 | 791 | 8 |

The burst quadrants overlap by one row and one column. The earliest
native OBJ wins on overlapping opaque pixels. The presentation submits
the pieces in reverse order and mirrors around each piece's center.
An offline index comparison of those placements against the source
assemblies matched all 13 images in both directions, totaling 2,506
visible samples per direction across the 13 images.

## Timing

* The [normal controller](../native-code/x1/x1-pool-f6a5-08.md) initializes
  at `$83:91E4` without enqueuing a sprite. `$83:9518` selects the parent
  origin from `$86:BE39`. All 34 X/Y pairs match the existing shared
  muzzle table in `X1ShotgunIceData.Gun`. The first action both installs
  and ticks the emitter script. On active tick 20, image 9 requests the
  split. The terminal action at tick 22 still returns through `$83:9211`
  and queues image 9. The next visit releases the parent.
* `$80:D3F3` scans weapon slots in ascending order. A ray allocated below
  the parent waits for the next pass. `$83:9261` selects image 10, 11 or
  12 and installs velocity at the split coordinates. The first movement
  occurs at `$83:9291` on the following visit. Rightward offsets are
  `(40,-1)`, `(34,-15)` and `(34,12)`. Leftward fire negates X only.
* The [charged controller](../native-code/x1/x1-pool-f6a5-11.md) hides
  the shot. On release, `$81:9E85` requests player palette `$0104` from
  `$85:CC60`. On update 6, `$83:9C22` first requests `$01A2`. Eight
  rows at `$85:CD40` through `$85:CE20` cycle every six updates.
  With uninterrupted normal dispatch, the final request at zero
  remaining is `$01A0`. The next visit restores `$0104`. XSharp keeps
  the existing 480-update protection boundary and uses a presentation
  palette for that last color. The earlier open question about immediate
  removal in the charged controller notes describes the previous code.
  The updated controller runs the last blink and palette change before
  releasing the slot on the following visit.

## Regression scope

`ChameleonStingTests` checks the placement, priority and flips in both
directions, the stationary and split scripts, slot ordering, blink and
color timing. The conditional extractor test
`StingExportRecreatesSplitScriptsCloakPalettesAndProfile` compares the
generated C# metadata, palette JSON and profile against the checkout.
The exporter no longer creates artwork. Both the asset package and
extractor fixtures exclude the old `ChameleonStingX1.png`.

The `--chameleon-sting` level smoke reads back the nine indexed textures
and ten palette rows, checks their SHA-256 values and follows the emitter,
three rays, cloak and restoration. It fires a volley in each direction and
checks all 13 isolated DX9 images per volley. For a left-facing shot, it
reads each scanline backwards and maps pixel X relative to the actor to
`-x-1`. This preserves the original pivot and reuses the same 13 source
signatures for both directions.
A scene comparison with original video is still pending. Additional gaps
include the global palette hold at `$1F1A`, queue
saturation, interruptions, damage on the expiry boundary, and the
optional impact effect in the separate short-object pool.
