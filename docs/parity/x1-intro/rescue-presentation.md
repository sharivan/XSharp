# X1 Intro dialogue and rescue frames

## Reference

Clip 6 is the user's `X1 Intro Stage (Vile).bk2` (SHA-256
`33B7F1F19346CD393A9AC55B123B589ADD7D301B1310FCF2CF74E4E7AD3344E9`).
See [the normal-speed and frame-advance comparison](frame-advance-vile.json).
The existing BSNESv115+ capture provides the US 1.1 WRAM and video
samples. Compare the initial state separately, then each of 3,107 inputs.
The image submitted by a text update is visible in the next video sample.
The last 186 inputs are outside the gameplay controller comparison.

## Window and text

The old HUD revealed a short translated document with the host font.
The US program now drives the existing X1 BG3 canvas. The window keeps
its own mask. Its first visible scanline is 1, which puts the first
glyph at screen y=39. A native program cursor includes command operands.
Only printed glyphs count towards reveal progress in the localized HUD.
Portuguese keeps the Unicode renderer for the accented letters and the
same confirmation and scroll clock.

The two message streams at US 1.1 $84:C8D6 (556 bytes, farewell) and
$84:CB02 (89 bytes, warning) are identical to the contiguous 645 bytes
starting at headerless US 1.0 offset 0x248CC. The X1 module checks their
digest at build time and embeds only this slice. The sandbox needs no
external ROM at runtime. See $80:E79B for fast printing, $80:E7FE for
confirmation and $80:E89F for scrolling.

`X1IntroPortraitArtTests.NativeGlyphsColorsAndScrollMatchEveryTextUpdate`
checks the RGB555 channels of all 134 warning updates (1079–1212) and
313 farewell updates (2290–2602). It covers screen x=[40,216) and
y=[32,112) or [32,128), including the prompt. The two portrait regions
are excluded where applicable and have [separate checks](portrait-art.md).
The two cleanup updates explain the difference from 445 live text samples.

## Sprite selection

* X uses assembly $66. The five rescue cells on the player atlas cover
  the captive and kneeling poses and the change of gaze. The transition
  into the exit routine retains the last rescue image for its first tick.
  Checking only the player controller previously missed generic fallback
  animations for these poses.
* Zero uses assembly $53. The charge script at $AF:C849–C8AE changes
  cadence. Images 8–10 include a second layer centered at (+28,-2)
  relative to the actor. The portrait pixel suite checks all 80 visible
  charge samples against the three sheet cells, excluding the color key.
  The approach cycles through four hair frames. The lowered head follows
  $88:A639. When $88:A667 requests cue $26, the previous visible image
  survives the transfer until OAM is submitted again (2146–2148 here).
* $88:A678–A6B9 reads the preceding speaker and mouth signals at
  $1F3C/$1F3D. Text waits restart the mouth sequence. The departure at
  $88:A6C5 uses images 12 through 17, including the beam silhouettes.
  The NPC, player and portraits all reuse existing project art.

## Rescue NPC motion and submission

The [enemy transitions](6.json) identify the support actor as type
`$33` in slot `$0EE8`. The [rescue observations](rescue.csv) contain
714 samples spanning 698 gameplay updates including allocation.
The dash moves exactly 48 times from 1627 through 1674. At 1734, 1957
and 2693 the actor is stationary with horizontal speed still `$0400`.
At 2719 both speed words are present, `$0400` and `$0AA6` upward.
These are controller values, independent of position changes.

* `$88:A5B7` writes horizontal speed. `$88:A5D7` advances X only during
  approach. The wait, second charge and farewell retain the speed.
* `$88:A6DA` sets the upward velocity on the last ground pose.
  `$88:A6F5` checks the preceding draw flag, then applies only the Y
  step even when requesting stage exit. The two recorded endpoints differ
  by 19 vertical steps. In the managed test a second run moves the
  camera after the first hidden update to distinguish the previous
  submission from another distance threshold.
* `$88:A3ED` calls `$82:80B4` after dispatch. At the original viewport
  size, the horizontal window is [−32,288) and the vertical one is
  [−16,240) relative to the scroll origin. The actor enters at the
  inclusive left edge. Invisible actors still move and occupy the pool.

Run `RoadAttackerPassengerLiveShotsCaptureAndReleasePlayer` and
`python -B -m unittest discover -s tools/parity -p test_x1_intro_zero.py`.
The [fresh replay check](README.md#continuous-and-segment-replay) requires
the single NPC's lifetime, both full coordinates, signed speed words and
submission on all 1,417 occupied records in both `transfers0` and
`transfers6`. An unexpected actor before allocation or after retirement
also fails. During the `$26` transfer only the displayed cell and draw
flag come from the preceding submission. Position and velocity always
use the current record. The historical `zeroPresentation` count alone
measures image selection. These checks do not establish the slot address
owned by the simulated NPC, final pixels or whole-scene equivalence.

## Captive player, armor and discharge

In US 1.1, assembly $66 uses table $8D:9C47. Image 4 at $90:A1E7
includes the 16 × 16 head part at (-7,-20) before horizontal mirroring.
The grip cell of the supplied player sheet has two pairs of blue helmet
highlights that differ from the displayed frame. In the 19 × 42 crop
the pair at (5,1) needs palette index 5 instead of 4 and (4,2) needs 7
instead of 8. Only that cached indexed texture is adjusted at load. The
source PNG, other poses, and the shared player palette are unchanged.

The first displayed grip at 977 still uses the kneeling pose. At 978 the
body switches to image 4. At 983 the passenger changes from image 33 to
32. On both position changes the electric effect still uses the preceding
attachment point for one update. The correct overlap draws X first, then
the pilot and chassis, then the eleven pieces of the discharge. The gold
differences in the [single-passenger check](vile-poses.md) at 977 and 985
are covered by those pieces. Keep the existing draw order.

With XSHARP_TEST_GRAPHICS_HOST set to the Sandbox directory, run
`IntroGripComposesPlayerArmorAndShockInSlotOrder` in XSharp.Render.Tests.
The muted Direct3D 11 and OpenGL hosts use an actual attached projectile,
the rescue cell and the passenger render path. The test sets poses and
positions to isolate the render passes. It hashes screen x, y, R5, G5, B5
in scanline order for the opaque output. The eight reference combinations
come from normal-speed displays 977, 978, 979, 981, 983, 984, 985 and 987.

With XSHARP_TEST_X1_INTRO_VIDEO also set, the test identifies the
combination from the previous WRAM sample for each display from 977 to
1536 inclusive. Each backend reuses its eight readbacks for the 560
displays (1,783,274 opaque pixel comparisons). The rescue projectile
enters the silhouette at 1537. The test excludes that later overlap and
does not compare the background. The Direct3D 9 tests verify the indexed
texture and source rectangles separately.

## Capture and release

The capture controller uses assembly `$00` before returning to the
kneeling poses in `$66`. In US 1.1, images 51, 52 and 53 (decimal)
start at `$8D:B162`, `$8D:B187` and `$8D:B1AC`. The program at
`$AF:A44F` holds 51 for four updates and 52 for two. It sets bit 6
while showing 53 on zero-based updates 6–7, 10–11 and 14–15.
Image 52 fills the gaps and holds through update 28. Image 51
returns on update 29. The test also checks the transition back to
`$66` on landing. The branch at `$81:8F18` selects OBJ palette zero
during each flash.

The Intro uses its own pivots on the existing X sheet. The normal
hit spark retires during capture at `$81:F103`. Two clear portions
of the sheet join at actor Y + 10, keeping sparks out of the flash.
The two whites share a color on the sheet, so the isolated indexed
frames distinguish outline index 1 from accent index 13. The shared
gameplay art remains intact. Equipping armor selects the layered
damage sequence, whose first flash starts at index 6.

`IntroReleaseRendersAllThreeRecoilPosesAndRestoresTheKneelingPalette`
compares X and the shock on displays 783–812 of clip 6 when
`XSHARP_TEST_X1_INTRO_VIDEO` is available. It supplies positions
and the shock cell from the preceding memory sample. X's pose and
palette advance independently. The release checks use three exposed
poses on displays 1580, 1586 and 1594. These tests isolate the actor
layers and do not establish continuous, full-scene parity.

## Reproduction and limits

Run `tools/XSharp.X1MovieParity` with `--intro-transfers <capture-root>
XSharp.LevelSandbox/Assets/Levels/X1/00.xlevel <output> 6 6` and compare
the trace with `tools/parity/compare_x1_intro.py`. The autonomous run
models transfer stalls. No input frame needs a pose override from the
movie. The initial state and subsequent samples had no mismatches in the
compared fields.

| Field | Matching / applicable samples |
| --- | ---: |
| Camera, dialogue state, portrait state (each) | 3,107 / 3,107 |
| Player controller and motion/camera/HP (each) | 2,921 / 2,921 |
| Rescue animation | 1,938 / 1,938 |
| X rescue sheet and cell | 1,863 / 1,863 |
| Zero sequence and cell | 1,417 / 1,417 |
| Vile pose state | 1,806 / 1,806 |
| Player exit pose | 202 / 202 |

The movie checks animation selection and timing. The pixel tests cover
the dialogue surface, grip, capture, selected release poses and specific
art regions. Full-frame output and unrelated entities are outside the
pixel claim. See [stun and rescue shots](rescue-shot.md) for projectile checks.
This is a partial regression and does not qualify the movie for the
whole-scene registry.
