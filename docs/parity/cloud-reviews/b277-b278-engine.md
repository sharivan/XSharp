# B277 and B278. Neo Sigma in the X2 final arena

The controlled encounter starts in stage 5, variant `X2Final`, with X on
the floor at (3712, 3503). T0 is the first attack decision. The two
orientations place Sigma on either side of X. The managed fixture loads
the packaged level and its normal roster, moves to the lower room and
advances the introduction. It isolates the encounter from Zero.

At `42079e206`, applying only the three incoming managed tests reproduced
all three failures. On the rightward slash the center was (−26, 8)
relative to the claw instead of (+26, 8). On the leftward slash X was
already at 14 HP on the first displacement. The boss had no original
OBJ palette assignment for the yellow charge.

## B277. Carry and release

`test_x2_bank2a_neo_combat.py` runs the X2 USA CPU from `$00:CE73`
through the terrain pass. Stopping at `$00:CF10` would leave the old
floor contact. The claw at `$06:E231` has a left-facing center of
(−26, 8) and radii (24, 24). The engine mirrors the local box once.
The captive uses the player terrain descriptor at `$06:A158`.
`$2A:EE84` advances private integer coordinates, preserving the player's
fractions and the unclipped origin for the return leg.

| T | CPU observation |
|---:|---|
| 10 | The grip consumes no HP. The old foot bit clears. |
| 11–24 | The claw travels 8 px sideways and 4 px up per visit. Side contact clamps X to 3606 or 3817 at Y 3431. |
| 25 | The wall costs 2 HP. The claw reverses once. |
| 26–43 | X retains the recoil fractions. Head contact occurs at Y 3362. |
| 44 | The second impact costs 2 HP and releases X. |
| 45–74 | Recoil runs for 30 visits. The first loads the impulse. Head contacts on 47–50 and 52 correct integer Y while vertical speed continues under gravity. |
| 75, 90, 91 | X enters fall, makes floor contact, then lands. |

The horizontal impulse is 138/256 px per visit away from the direction
X faces, independent of which wall was hit. With the X2 body armor the
two hits cost 1 HP each, initial vertical speed is halved, recoil lasts
21 visits, fall starts on T66 and landing on T87. The lethal controls
start at 2 and 4 HP. Neither should leave an active grip.

## B278. Charge and object palettes

The [continuous shaft study](b275-sigma-descent.md) measured
`$212C/$212D = $13/$00` at the start of the arena lighting. With this
initial state the introduction probe observes BG3 enabled during the
dialogue, then disabled again on visit 610. The charge keeps BG1, BG2
and OBJ on the main screen, with BG3 and BG4 disabled. The CPU
introduction leaves `$2131` at `$10`. The charge at
`$2A:E318..E33E` adds the same fixed intensity to red and green, with
blue zero. Intensity increases to 31 on T31, then decreases by two each
visit, reaching zero on T47. The first beam slot is written on T76.
The managed test observes the live beam actor on T77.

The world renderer identifies Neo Sigma as palette 4. The active charge
uses the existing SNES color pass for OBJ banks 4–7. Tests cover
saturation, the unchanged blue channel, transparent pixels, lower OBJ
banks, all four BG layers and the backdrop. The CF-0 window has its own
settings.

## Reproduction and limits

From `tools/parity`, with the local USA images available, run
`python -B -m unittest test_x2_bank2a_neo test_x2_bank2a_neo_combat test_x23_recoil_contact test_x2_bank08_jump_clearance test_x2_room_effects`.
For the engine use the Release `XSharp.Tests` filter
`FullyQualifiedName~X2NeoSigmaFightTests` with the local stage package
and resources. These are controlled CPU visits and device-free managed
ticks. The pixel checks exercise the software color operator. Whole-scene
movie parity, final device pixels and audiovisual timing remain untested.
