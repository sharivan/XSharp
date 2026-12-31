# B195. Kaiser Sigma in the packaged X3 final room

The [CPU study](b195-kaiser-layers.md), [queue projection](b195-kaiser-occlusion.md),
[physical capture](b195-kaiser-display.md) and [earlier compiled control](b195-kaiser-clock.md)
use different clocks. Here t0 is the first combat state of the second form
in the packaged stage. The CPU control uses the queue at visit 827.
The physical comparison uses the settled command displayed on 6347.
Neither 827 nor 6347 is a frame number for the engine.

## Evidence from the original

With the room camera at (1792, 2560), the secondary plane adds half
of the horizontal position and all of the vertical position.
The reveal at `$05:9A6E` preserves the high bytes of both offsets.
The hardware moves from 768 to 716 through 752, 736 and 720.
On the single 256-pixel page the settled horizontal scroll is 204.
A point at (x, y) addresses (x + HOFS, y + VOFS + 1) on that page.

At (140, 96), the last link `$44/02` has CGRAM index 207.
The opaque high-priority BG2 pixel at index 90 wins.
At (163, 93), the owner also has index 207 over index 90.
There OBJ3 wins. In both cases the first opaque object is selected
before comparing it to the map. The isolated four records cover
1,530 opaque map pixels. Exactly 155 are behind the map.

## Reproduction in Release

On `bec4f69df`, the packaged room failed with both slot settings.
The first five horizontal shadow values were all 76. At t0 the four
objects drew 4,411 opaque points and the page drew 5,822. They shared
zero pixels. The BG2 page was 128 pixels away from its target and
one scanline low. All three links had priority 3. The owner was drawn
behind them. During movement the center link could show the preceding
script image, and with native slots disabled the two page copies could
use different scroll updates.

The hatch-only setup also bypassed stage 13's Y=2816 palette trigger.
Including the preceding ascent selected palette 1 before the hatch.
The active row had the fifteen visible words of `$0C:E4E8`, while the
page kept its checkpoint row from `$0C:E40E`. The fix saves the active
row at the Cap blackout, following `$05:97A8` and `$05:999D`. The
packaged stage already has both rows. The page and armor keep separate
palettes for [the defeat ramps](b195-kaiser-tint.md). A second setup
bypasses the marker deliberately and requires the page to follow the
actual stage row in that case too.

### Admission and live replay

The X3 USA control in `test_x3_sigma_opening` reaches action 10 at
visit 89. From 89 through 516 the original owner keeps queue `$0C`.
The arm scripts can advance, but neither the owner nor any link is
admitted. At visit 517, step 6 clears the hold and the four entries
reach queue 6 together. A separate probe in the packaged stage found
the owner already on queue 6 for those 428 visits, even while its
links remained hidden.

The private opening pair was recreated on BizHawk 2.11, BSNESv115+,
with output muted at normal speed on an isolated display. The original
[opening procedure](b195-kaiser-display.md) selects the stage and
shortens Cap's fight after the first accepted hit. The ordinary and
paused runs agreed on all 7,501 RGBA buffers and the five recorded
domain hashes per update. Both reproduced the archived signature
and had zero Waterbox hash mismatches. Each logged two X11 BadMatch
warnings. The 48 physical display samples and the complete held
display checks passed. The physical owner selects queue `$0C` at
5536, reaches action 10 at 5597, releases at 6027 and reaches OAM at
6028. This replay confirms the queue schedule independently of the
engine checks. It does not certify a movie or the Windows renderer.

The optional link to the physical capture reads OAM, CGRAM, VRAM and
both scroll ports directly. It compares the settled commands on 6347
and 6350 to the t0 projection. The 49 held displays end before the
first combat producer at 6399. The other 18 captured VRAM states
cover t18–21, t102–105, t126–131 and t141–144 with the corresponding
DMA one display later. These comparisons include the full indexed
page and all four records, irrespective of other actors in the scene.

## Engine check

The page copies update after their owner, using its current offset.
The first reveal visits yield 240, 224, 208, 204 and 204 modulo 256.
The owner and links use queue 6 in the order `$5F`, `$44/04`,
`$44/00`, `$44/02`. High BG2 covers only the final link.
The copies consume no native object queue entries. The link returns its
old feedback flags, then selects the image reached by the script step,
as the packer reads the queued pointer later in the update.

`DopplerSigmaLayerTests` runs the packaged stage with the original
object slots enabled and disabled, starting from the hatch approach.
The test shortens Cap's combat through a lethal hit. At Kaiser release
it seeds the RNG with zero to match `$09D6` in the CPU control and keeps
X invulnerable during the volley. The clock advances with neutral inputs.
It checks both traversals, both 255/0 wrap points, the intervening burst
and both landings. The checks cover the action, step, position including
Y fraction, stored vertical speed, four poses and the normalized scroll.
Each of the 48 samples checks the counts of shared and covered points and
the SHA-256 of 256×224 indexed draws in submission order. Other actors,
projectiles, BG1, display latency, color math and the graphics backend
lie outside this indexed comparison.

Run from `tools/parity` with the authorized X3 USA image in
`XSHARP_TEST_ROM_X3`. Setting `XSHARP_TEST_KAISER_LIVE` to the private
opening pair also runs the 20 physical comparisons. Regenerate the [control](b195-kaiser-engine-layers.json)
only when reviewing a source change.

```sh
python -B test_x3_kaiser_engine_layers.py --write
python -B -m unittest test_x3_kaiser_engine_layers test_x3_kaiser_layers test_x3_kaiser_occlusion
```

## Defeat after the first landing

The [early wall route](b195-kaiser-exit.md) lands a lethal charged shot
on the second form on display 6588. Its position, four poses
and BG2 scroll still agree with combat update 175 at the first
landing. For the defeat comparison, restart the local visit count
at zero on the lethal hit.

The packaged test takes the marker and hatch approach above. At
combat update 190 it checks that the body is at (1888,2688)
with the four poses `28/00/0B/0E` in hexadecimal. It applies the
lethal hit directly. X is invulnerable in this setup. The test
isolates the defeat sequence from the wall jump and missile route.

* On every update 153–642, both slot modes issue exactly six
  group draws in the order link 2, the two BG2 repeats, link 0,
  link 4 and the owner. Inspect the actual render call arguments
  before the next update. The engine clears its active tint after
  rendering, so a later palette lookup alone misses the effect.
* The CPU controls recompute the three palette paths through the
  original task, as in the [earlier tint study](b195-kaiser-tint.md).
  The [reference intervals](b195-kaiser-engine-defeat.json) hash
  indices 1–15 of each bank in little-endian BGR555 order. Both
  repeats share the tile path. All four OBJ4 records agree on the
  armor path. The first split on visit 248 tests distinct visible
  colors even when the base rows agree.
* The engine test also projects the actual indexed calls on visits
  153, 154, 248, 316, 522 and 642. At horizontal scroll 33 and
  vertical scroll zero, 1,536 positions overlap. High BG2 hides 185.
  The position and priority checks still run when both ramps reach
  white and the visible colors alone cannot distinguish the planes.
* On update 643 the group submits no further draws. Check OBJ2
  through update 702, including the return to ordinary colors at
  673. A selector probe covers gaps between explosion emissions.
  Every submitted burst must use that same palette.

For the physical control keep both `timed` and `lift` pairs in the
private directory given by `XSHARP_TEST_KAISER_CONTROLS`. Both
normal and paused captures matched on all 7,751 RGBA buffers per
route, with the recorded domain digests unchanged. Each process
reported two X11 BadMatch warnings. The lift check associates each list with the most recent admitted DMA. It
compares the three original palette rows on 727 physical displays.
All 589 BG2-enabled displays from 6743 to 7331 use the first
landing's indexed group projection. Their 490 distinct command
updates include all of 153–642. Reusing a projection requires
identical VRAM, Kaiser OAM entries and scroll words.

The engine checks the logical hide visit. The SNES disables BG2
on display 7332, which still holds the four entries in physical OAM.
The transfer on 7333 drops the entries. The host checks do not
establish physical presentation timing or the final composite with
other actors and backgrounds.

```sh
python -B test_x3_kaiser_engine_layers.py --write-defeat
python -B -m unittest test_x3_kaiser_engine_layers test_x3_kaiser_exit test_x3_sigma_colors
```
