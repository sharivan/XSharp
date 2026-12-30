# Crystal Snail's shell, ground clearance and plume (B169)

## Why the shell looks higher than its collision box

The [original stage-six replay and CX4 measurements](https://github.com/sharivan/XSharp/blob/f7c2dad8/docs/parity/cloud-reviews/b169-snail-jet.md)
separate the actor's center, its contact shape and the final colored
row. At rest the center is Y=686. The 17-pixel radius reaches Y=703,
just before the floor at Y=704. During emergence the center rises to
681 and the radius becomes 22. The contact edge stays at 703.

The 48×48 source has a pivot at (24,24). Its straight copy has 950
opaque pixels and ends on row 38. At zero rotation the CX4 samples it
with a cosine of 4095/4096. The new picture has 1020 opaque pixels and
ends on row 39. This puts the lowermost pixel at Y=701 and leaves two
blank rows at the floor. A straight copy left three. Moving the actor
to close the whole gap would change collisions and disagree with the
measured image.

The first two packed pages come from the local build. For each output
pixel, subtract the pivot and rotate the offsets back into the source.
The signed sine and cosine are truncated at scale 4096 and bounded to
±4095. The source coordinates use the arithmetic shift of the two
products' sum or difference, followed by the pivot. Pixels outside the
48×48 page are transparent. The existing draw transform still applies
the facing after sampling. A private comparison covered all 512 signed
coefficients and all 2304 pixels of each of twelve page combinations.

## Why one angle or a single plume flag is insufficient

The controller writes three bands of sixteen rows. Each retains its own
source choice and angle. The aiming code at $07:BE4C normally submits
a complete picture before subtracting the next rotation rate. In
translation $07:B9D0 can submit the current buffer with just the top
band replaced. The separate rings use the [small-object pass](x2-snail-exhaust.md).

The controlled rush starts at the idle branch. These indices are
observation points in the test. The controller uses actor state,
animation cells and the number of completed bands.

| Visits | Upper, middle, lower source | Opaque pixels |
| --- | --- | ---: |
| 31, 80, 81 | Direct shell | 950 |
| 82–84 | Shell, plume, plume at angle 0 | 1156 |
| 85 | Shell at 511 | 951 |
| 175–176 | Shell at 188 | 950 |
| 177–232 | Shell at 164, 188, 188 | 947 |
| 233 | Shell at 164 | 950 |

[The replay](../../../XSharp.Tests/X2CrystalSnailSamplingTests.cs)
checks both headings, the direct and sampled pictures, and the
arrival-to-idle route through the shipped collision map. The indexed
texture comparison checks all pixel indices with digests, including
transparent padding within the picture. The renderer can use an atlas
staging texture or the original atlas after the immutable cuts have
been copied. With no packed source the legacy cuts and ordinary
rotation remain available. These are local actor and image checks.
Full stage pixels, other actors and an exact match to the reported
screen still need a separate comparison.

## First emergence on the cold checkpoint route (30 December)

The two local X2 USA captures use BizHawk with BSNES and the CX4 firmware.
Both start cold and muted at 100%, with clock throttle on and no frame
skipping, turbo or seeking. Each update records the 256×224 video buffer
and hashes WRAM, VRAM, CGRAM, OAM and APURAM. One run pauses immediately
after each advance before reading that update. The other runs normally.
The comparison passed for all **2,570 consecutive frames**, both event logs,
the actor observations, the tile change log and the same 152 memory slices.

To reproduce the route, count from 1. Press Start for one frame every
44 frames from 281 through 1029. Hold Right and Y on 1051–1150, then
Right on 1420–1594. Leave other inputs clear. At the first execution of
`$00:9761` set WRAM `$1FAD` to 6 (902), and at `$00:9779` set `$1FB4` to
3 (936). Make each write only once. This selects a level and checkpoint
for a controlled comparison. It does not qualify as a movie replay.

| Sample | Result |
| --- | --- |
| 631 | The 32 bytes at VRAM byte address `$FEC0` acquire their final digest. |
| 2291 | Boss slot `$0D18` still uses group 47, pose 2 at (5584,686). |
| 2292 | The body changes to group 46, pose 19 at (5584,681). Camera (5376,512). OAM still shows the previous pose. |
| 2293 | The 21 projected parts agree with OAM slots 24–44 in order. At most 15 objects and 19 eight-pixel columns are active on a sampled row. |

The resource worker for `$21` produces the resident tile at offset `$0400`.
That region of VRAM already had its final value before the level selector
ran. The body upload stops at `$FEC0`. At (188,169) OAM slot 41 uses tile
`$F6` behind the earlier `$08` in slot 25 at (186,167). Respecting that
order gives 1,149 opaque actor pixels. Clearing only `$F6` leaves 1,138.
At body-relative (−20,+3) there is no ink and at (−20,+5) the palette
index is 195. These counts isolate the actor from the background.

The [paired check](../../../tools/parity/test_x2_snail_emergence.py)
takes `XSHARP_TEST_X2_SNAIL_ENTRY` pointing at the private parent of
`normal/` and `paused/`, and `XSHARP_TEST_ROM_X2` for the worker and OAM
checks. Use `python3 -B -m unittest test_x2_snail_emergence test_native_obj_order`
in `tools/parity`. The test pins the video and domain digests. The initial
selector alone cannot prove the history of the tile.

## Same emergence in the cold rematch

Keep the same cold input through display 1150. Release all buttons after
that. At the two selector instructions above, write stage 12 on 902 and
checkpoint 7 on 920. Two muted, normal-speed runs on BSNES, one paused
between consecutive advances, produced identical results for 2,400 video
buffers, all five domain hashes on each display, the selector, tile and
actor observations and 220 saved memory slices. Each run reported two
X11 BadMatch messages, zero waterbox mismatches and no lost buffers.

On 1741 the body publishes group 46 pose 19 at (208,1193) relative to
camera (0,1024). Display 1742 uses the same 21 OAM entries and resident
`$F6` tile as the first arena. Both bodies have their screen origin at
(208,169). The difference at the bottom comes from the foreground.

| Display | Lowest sprite row | BG1 at screen X 207, 208 and 209 | Opaque body pixels visible |
| --- | --- | --- | ---: |
| Stage 6, 2293 | 191 | `$5200` then `$1200`, low priority | 1,149 |
| Stage 12, 1742 | 191 | `$2841`, high priority in both cells | 1,146 |

The camera projection and the BG1 sampler use different Y conventions.
The screen sample at Y 191 reads the map at Y 192 plus the submitted
vertical scroll. In the rematch, the three last pixels show RGB
(41,41,66) from BG1 instead of palette index 207 of OBJ priority 2.
The regression checks every RGB value in the actor's 1,149 occupied
pixels against the layered result, separately for both rooms. Moving
the whole body would displace pixels that already agree.

Use `XSHARP_TEST_X2_SNAIL_REMATCH` for the second private capture root.
The two environment variables are independent. These controlled entries
both retain the transfer made on 631. They do not establish which tile
survives a different route through preceding rooms.

## Foreground and retained tile in the host

X2 writes ordinary object graphics in 32-byte tiles. The
[transfer queue](../../../XSharp.Gameplay.X2/X2GraphicsTransferQueue.cs)
records a source only after the host acknowledges a complete tile.
A partial overwrite or an unrecognized source loses the claim. The
[tile tests](../../../XSharp.Tests/X2ResidentTileTests.cs) cover pending
and completed work, the two OBJ pages, same-queue replacements, saves,
a rejected interrupt and switching stages.

For group 46 pose 19, tile $08 supplies the foreground. Recovering its
overlap from pose 18 removes one stray pixel at (−20,+3). The first
41 × 39 cut contains 1,138 opaque points. A host reporting resource
$21 at decoded offset $0400 for tile $1F6 supplies the additional
eleven. Seven other nonzero points in that tile stay under $08. The
empty position remains transparent in both cuts. With no transfer
history or a different writer the foreground alone remains available.
The sandbox can load a checkpoint directly without replaying the
introductory transfer.

The [indexed checks](../../../XSharp.Tests/X2SnailResidualTileControls.cs)
and [original checks](../../../tools/parity/test_x2_snail_emergence.py)
compare the same two 1,599-byte cells. CGRAM entries 4 and 6 in OBJ row
4 both hold $1138. Coalescing these entries gives the atlas numbering.
The [stage controls](../../../XSharp.Tests/X2SnailWestWallStageTests.cs)
vary the resource and offset through emergence, loss of ownership and
a turn. They use the normal stage update and an explicit source provider.
A missing source never authorizes a layer based only on the stage number.
