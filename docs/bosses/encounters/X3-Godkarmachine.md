# Godkarmachine O Inary on Doppler I

Use the ordinary Doppler Stage 1 row in LevelSandbox and checkpoint 2.
The alternate row and checkpoint 3 lead to [Press Disposer](X3-PressDisposer.md).
The level contains both events. Only the selected corridor should register a
boss with the door. Switching stages must leave the player's inventory intact.

## Original X3 USA dispatch

* Event $45 at $07:8AA3 handles the introduction. The five HP in the catalog
  belong to the event record. The combat owner is $5D at $05:8E14, with
  32 HP and receiver $14. XSharp keeps one door owner across both phases.
* For an automatic route, $1FD8 bit 1 suppresses Bit and bits 2 and 3 together
  suppress Byte. The explicit standard route starts with both present.
  Stage program 13 selects graphics $D5 and assembly $AC. The three messages
  $4A to $4C use the pointer table at $39:C1BC. Cache them per level, even
  when the sprite sheets survived a checkpoint reload.
* Arrival uses the alternating vertical offsets from $05:98CA. The two
  positions converge from room columns 160 and 208. The window at $07:8C32
  expands around column 176, increasing speed at updates 16 and 32.
* Program 12 selects graphics $D0, assembly $69 and scripts at $3F:C78F.
  Per-pose transfers from $05:F64F replace the first 64 OBJ tiles. The build
  records the original transfer lists and static tiles. The reader checks
  that each assembly only addresses resident tiles. The map supplies BG2.
* $05:8FFC selects the orb pair at player column 160 or higher. Otherwise
  one RNG bit selects the hands or cannon. The next draw for a cannon volley
  determines one to four waves. The $40 script markers dispatch projectiles
  and hands. The $80 markers end the corresponding sequences.
* $08:9A28 handles projectile $1D. Its wave divides on wall contact and the
  two orbs wait 30 updates before pursuit. $32:F2E9 handles event $43,
  including the two hands and captive movement. The player capture API
  owns the input lock and immunity checks.

## Regression boundary

GodkarmachineTests checks dispatch, routine hashes, all 38 receiver bytes,
script data, hand markers, height and distance decisions, fill timing and
the fusion window. The source checks require XSHARP_TEST_ROM_X3.
The LevelSmoke switch `--godkarmachine` reloads the packaged stage, reaches
the lower door, advances dialogue through gameplay inputs, checks the HP
cues and attack recovery, applies a controlled lethal hit and checks cleanup.
`--press-disposer` covers the other route. These are logic tests.

X3FusionStageTests exercises the native message HUD, input lock, stage music
fade, convergence, color restoration, hit palette, hand returns and wave split.
See [the two-officer measurements](../../parity/x3-godkarmachine-introduction.md).
The exact BG2/OBJ alignment, hand collisions with X, captive throw timing,
single-survivor routes and post-battle scene still need further comparison.
No movie or complete rendered-frame parity is claimed.
