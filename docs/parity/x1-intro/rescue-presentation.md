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
the dialogue surface and specific art regions. Occluded parts of sprites,
final GPU composition and unrelated entities are outside the pixel
claim. See [stun and rescue shots](rescue-shot.md) for projectile checks.
This is a partial regression and does not qualify the movie for the
whole-scene registry.
