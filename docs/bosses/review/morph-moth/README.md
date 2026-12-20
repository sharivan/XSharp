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

## Remaining work

Stage 12 still needs teleporter admission and hub return. Check hardware
slot exhaustion, the exact CX4 distortion and scanline color window,
burn particles, audio cadence and the native defeat service against a live
capture. The renderer uses a scaled and rotated cocoon and a colored line
fan for the ray. The package regression exercises the host with injected
combat hits. It cannot establish frame-by-frame original gameplay parity.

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
