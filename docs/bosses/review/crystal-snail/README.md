# Crystal Snail in the stage 06 room

The stage package already contains the two doors, checkpoint 3 and event
`1D/00`. The X2 module registers the ordinary fight with the second door.
See [room placement](../../encounters/X2-CrystalSnail.md) and the
[body program](../X2-CrystalSnail.md). Stage 12 still needs its own
teleporter admission and return path.

## Checkpoint 3

The imported record specifies (5248,512) and a descent countdown of 16.
The foreground in that column is solid from Y 512 through 655, empty from
656 through 703 and solid again at 704. The table counts movement updates after beam initialization.

| Update | Beam Y | Foot sample | Observation |
| --- | ---: | ---: | --- |
| 15 | 632 | 648 | The checkpoint still suppresses contact. |
| 16 | 640 | 656 | The first enabled sample reaches open space. |
| 22 | 687 | 704 before correction | The floor stops the beam. |

The original [X2 dispatch order](../flame-stag/Checkpoint.md) puts
`08:A60A` before `08:C31D`. The beam advances before the first enabled
terrain sample. Sweeping from the previous embedded foot left the Sandbox
at (5248,632) with zero velocity after 600 frames. The player now checks
whether the downward step leaves an overhead solid and reaches a clear
foot sample. Enabled floor contacts still use normal collision. This
rule is confined to X2 checkpoint descents.

## Encounter

- [Timing](Timing.md) records the normal dispatch order, HP, sound,
  rotation and slowdown. The body samples successful player weapon
  allocations and the crystal capture owner. Engine admission latches
  the previous boss turn once for the player and player weapons.
  The scanline renderer reads the shorter distortion clock separately.
- [Contact](Contact.md) covers both rooms and the three weapon rows.
  A forced wall impact consumes the body damage opportunity that turn.
- [Shell](Shell.md) covers the linked actor, kick, bounce and retrieval.
  In a full projectile pool the host keeps a logical target for recovery.
  If a permitted follow-up interrupts the pre-launch ejection hold, the
  host also supplies a target. Both cases deliberately avoid reading
  an unowned slot. Their precise behavior on hardware remains open.
- [Projectiles](Projectiles.md) describes the crystal volley, escape,
  shatter, ejection and trail actors.
- [Art](Art.md) documents all 72 atlas poses, including five completed
  with pixels from the supplied sheet. The native program uses 34 selectors.

## Regression

The muted `X2/06 3 crystal-snail` smoke walks through the second door
from the checkpoint. A run with the packaged map and no runtime ROM gave
the following update numbers, relative to the start of the test.

| Update | Observation |
| --- | --- |
| 295 | Door handoff and player lock |
| 297 | Shell starts descending at (5584,512) |
| 641 | Alignment ends, five rebounds follow |
| 896 | HP fill starts |
| 962 | Player control returns at 32 HP |
| 963 | Column 13 dislodges armor and applies three points of damage |
| 1064 | The detached shell is alive, followed by a 15-update save/restore comparison |
| 1108 | Wall impact leaves 27 HP |
| 1178 | Recovery begins |
| 1432 | Slowdown starts, followed by 15 held player updates out of 30 |
| 2001 | A crystal volley is active |
| 2666 | Defeat completes once and all linked actors have retired |

## Verification limits

The regression uses the packaged map, controlled weapon damage probes
and GodMode after the introduction. It is separate from the verified
movie list. Full-scene timing, rendering of Cx4 rotation, palette
transitions, native slot contention, the alternate weapon pass order,
negative-status slots and the room wait latch still need comparison.
