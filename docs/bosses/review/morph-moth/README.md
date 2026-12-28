# Morph Moth in the X2 junkyard

The stage 01 module registers type 3, event $3B, variant zero. Checkpoint 4
and the second door already exist in the exported level. The host requires
no stage edits, ROM reads or alternate checkpoint at runtime. The optional
module owns the encounter assets. It reuses the X2 CX4 math shared with
Sea Canthller. This is an integration milestone, with no claim of complete
movie parity.

## Stage entry

The X2 USA camera service at $02:EB53..EB95 applies all three writes from
$02:F023. Selectors $24, $25 and $29 store $1200 at $1E70, $0700 at $1E78
and $1300 at $1E6E. The exporter already adds 256 to the far scroll X.
That leaves the two **world** edges at 4864. Clipping the player against
this zero-width box forced X to (4858,1928) during checkpoint entry.
The camera keeps a full viewport for an explicit lock with coincident
edges. Observers retain the original request and the exporter is unchanged.
Selector $26 at the door advances the near edge to $1400.

## Combat and evidence

- [Controller](../X2-MorphMoth.md) and [dispatch notes](../../encounters/X2-MorphMoth.md)
  cover $03:AA8D and $29:8820. The host keeps one encounter and one HP
  display. The change preserves remaining HP with a minimum of 12.
- [Timing](Timing.md), [thread](Thread.md) and [art](Art.md) distinguish
  the cocoon clock from body and wing selectors. The wing layer renders
  behind the body and its clock continues while hidden.
- [Contact](Contact.md), [terrain](Terrain.md) and [projectiles](Projectiles.md)
  trace the weapon rows, terrain probes, opening roof, scrap, dust and shell
  halves. The host replaces only room-local foreground cells. The eight
  paired writes precede the adult load and expanded camera range.
- The linked HunterBaseStudio X2 profile indexes 155 symbols from
  `mmx2-morph-moth.json`. The original bank spans and the controller,
  animation, contact, projectile, terrain and thread tests are complementary
  checks.

## Presentation and beam checks

The controller and renderer use the same latched Cx4 heading. At $29:8BB1
the original measures player minus body and clamps the result to 32–128
facing right or 128–224 facing left. $29:8E9C submits two copies of
`(128 - heading) & 511` and an 8.8 bias of $0F00. The origin is six pixels
below the body and either six pixels right or twenty left. The window
extends down the screen. The hit test uses the angular interval in the
[controller review](../X2-MorphMoth.md), independently of the raster edges.

$29:8F74 adds a single color from $06:D64F inside window one on BG1–3
and the upper four OBJ palettes. The color cursor resets after the latch
write. The expiry update writes once more before disabling the window.
A normal hit clears this update's window. The next beam visit rewrites it.
A stun leaves that state. [The CPU probe](../../../../tools/parity/test_x2_moth_beam.py)
runs the two original host routines and Cx4 commands with mathematical
table entries. It checks both HDMA pages, facing limits, damage, color
writes, expiry and a second latch. Animation selection and the sound
and player-damage calls end at their service boundaries.

The managed regressions exercise the embedded sheet, all twelve
overlapping thread segments, the pivot in both directions, the merged
flash palette and both ceiling edits per side. The room emits one cue
and attempts two independent small effects per pair. A separate test
checks X2 small-pool availability at zero, one and two free slots.
The compositor tests sample the first active row, a lower row, the
disabled prefix and the final row on both map and object layers.

## Remaining work

Stage 12 still needs teleporter admission and hub return. Check the exact
Cx4 distortion, burn particles, audio cadence, live compositor output and
the native defeat service against a complete capture. The renderer uses
a scaled and rotated cocoon. The package regression uses injected combat
hits and cannot establish frame-by-frame original gameplay parity.

## Package regression

`tests/XSharp.LevelSmoke --morph-moth` runs the X2/01 package at
checkpoint 4 with muted output. On the reviewed run, X landed at
(4992,1967). The second door admitted the encounter at update 295.
Descent started at 296 and the gauge began filling at 393. Control
returned at 459. Restoring a snapshot taken at 812 reproduced the next
114 sampled updates for the body, player, camera, RNG, links and shots.
Spin started at 1673. With buster hits placed by the test, the lift began
at 3192, the shell split at 3349, adult flight started at 3472 and the
encounter cleared at 4843. These are XSharp observations. Compare the
original independently before treating any absolute update as a reference.
