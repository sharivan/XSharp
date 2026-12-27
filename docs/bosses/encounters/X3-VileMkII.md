# Vile Mk-II in Doppler II

In LevelSandbox, press F8, select X3 stage 11 (Doppler II with Vile alive)
and choose checkpoint 2 to approach the boss. Both variants use the same
package. The Vile-alive route selects native event stream 14. The [stage 09 encounter](X3-VileFortress.md)
uses a separate vehicle and exit sequence. The two encounters share
the pilot controller. This page covers stage 14, event $63.

## Evidence from the supplied X3 USA image

- $05:AB30 dispatches the armor. The arrival routine at $05:98CA alternates
  the vertical offset around room Y 152 and halves its step every eight
  updates. Message $1C precedes the first 32 HP fill. The actor stays in
  the room reached through the last door, with origin relative to
  (4864, 512).
- $05:AEB3 restricts the random choice based on the previous action.
  $05:ACE2 uses three bomb markers. $05:AD50 and $05:B087 accelerate
  the ram by 32 subpixels per update up to four pixels per update.
  $05:B6C1 and $06:F326 describe the additional frontal attack.
  Shield durations and pulse indices come from $06:EDF6 and $06:EDFA.
  $05:B075 uses bit one of the gameplay clock $09CC. $05:AE60 clears
  it on the transition to the pulse.
- $05:AF56 calls $05:B050 before testing the wait and before the final
  handoff. Every eighth $09CC tick requests an explosion with independent
  X and Y offsets of (draw & $24) minus 16. Every sixteenth tick consumes
  the sound choice ($23 or $26) first. Coordinate draws still occur if
  the effect pool is full.
- $05:AF16 sets a 60-update wait. $02:E1FD then compares CGRAM slots
  16..127 and 192..223 against $7FFF on $09CB multiples of eight.
  Each component advances one five-bit step. The first comparison
  already at white latches completion, observed by $05:AF61 on the next
  visit. In isolated tests starting with both clocks at zero and both
  ranges uniform, $7FFF, $4210 and $0000 transfer on visits 65, 185 and
  313. The engine samples the loaded stage and actor palettes at the
  break. The relative phases and incoming colors of an uninterrupted
  native encounter, competing palette writers and the reverse fade
  after $05:AF73 still need a paired recording.
- $05:AEF0 dismantles the armor. $05:AFC4 changes the graphics and
  shifts Y by 16. $05:B00E replaces the event with $61 in the same
  slot. The engine retains one boss, one health bar and the same room
  through both fights. The receiver changes from $1D to $1C and the
  contact box from $06:EDE9 to $06:EDBB.
- $05:A2D2 selects the pilot branch at $05:A44C. A second 32 HP fill
  precedes the jump. $05:A5BB and $05:A684 govern the jumping shot and
  hovering burst. The variant at $05:A765 fires the snare. The capture
  test at $39:B335 counts eight input edges in a 30-update window.
  $05:A81F and $05:A873 control the two hits and the 60-update hold.
- $05:A895 always selects destruction for the stage 14 pilot. The
  pilot lands, holds for 30 decrements and waits for the existing $1B
  farewell before the [shared X3 defeat](../review/X3-BossDefeat.md).
  Only the stage 9 encounter can select retreat.
- $05:B523 dispatches armor projectiles and $39:AE36 dispatches pilot
  projectiles. The moving flame emits an effect at the previous position
  after traversing 32 pixels ($39:B01D). The effect uses selector 4 of
  assembly $78 and takes no enemy projectile slot.

## Regeneration and checks

`build/StageEffectResources.targets` reads stage 14 programs 7 and 8,
transfer lists $05:F46C and $05:F1D7, assemblies $9C/$9D and $77/$78,
animation tables starting at $3F:C073 and $3F:BEE2 and the dialog bytes.
The X3 package and tests consume the same checked resources.

`VileMkIITests` exercises attack choices, recovery, HP timing, both pilot
attacks and the hold. With `XSHARP_TEST_ROM_X3` set it also checks the
dispatchers, routine fingerprints, scripts and both 38-entry damage rows.
`XSharp.LevelSmoke` with `X3/11.xlevel`, checkpoint 2 and `--vile-mkii` walks
from spawn through the doors, advances the dialog, checks the two fights
and waits for the defeat sequence to remove the boss and its parts. It
uses controlled damage to end each fight and GodMode to keep X alive.
Repeat with `--original-object-slots` to exercise the slot limits.

Before the pilot farewell and shared X3 defeat were integrated, both
local runs at checkpoint 2 reached armor destruction on update
1356, the first stage color step on 1420 and the pilot handoff on 1669.
Restoring the seventh color step reproduced the following 16 updates'
final clocks, step count and one burst command. Defeat was requested
on update 2295 and cleanup finished on update 2899. These values describe
the scripted smoke run. The reference for the isolated color checks
and branch order is research commit `97c19bfa`, file
`docs/parity/native-code/x3/x3-shared-05b050.md`.

Remaining checks include original OAM composition and flashes, hit and
escape timing with a vulnerable player, projectile collisions at room
boundaries, explosion effects, sound timing and full-scene movie parity.
The controller uses room-relative limits and the engine's dialogue and
boss defeat systems. Neither the source comparisons nor the scripted
runs establish frame-for-frame parity.
