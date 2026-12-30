# B61 · X2 Morgun in Flame Stag

The [original controller](../native-code/x2/x2-actor-morgun.md) uses
type 3 ID $1F. The [movement listing](../native-code/x2/x2-shared-02b982.md)
and [CPU cases](../../../tools/parity/test_x2_morgun_path.py) separate
the two-vent run from a different direction issue further down the shaft.

## Reproduce the two-vent path

Enter stage 04 column 83 from either horizontal edge. At camera Y 152,
the marker scan admits Morgun 76 at (2672,264), then gas pipes 77 and 78
at (2662,295) and (2666,343). For the controlled run, center the camera
on the marker, place the player at (2592,214) or (2752,214) on the
approach side, and hold both still. Set the random word at `$09D6`
to `$0D37` before actor setup. Both runs use the same non-firing branch.

Visit zero is the first actor pass after admission. The pass runs
`$00:CEAB` through the boundary at `$00:CF10` and then `$00:D008`.
The test observes intermediate animation flags, the remaining frame
timer, position fractions and both gas pipe requests. Positive native
VY means upward motion. Velocities are in 1/256 pixel per update.

| Visit | Integer X, Y | VX, VY | State after the visit |
| --- | --- | --- | --- |
| 0 | 2672, 264 | 0, 0 | One HP, one contact damage, no script selected |
| 1 | 2672, 264 | -128, -512 | First action draw, frame 0, countdown 3 |
| 2 | 2671, 265 | -144, -504 | Fractions 112 and 248. The single look-ahead point returns $3B. Frame 14 starts |
| 3 | 2670, 267 | -160, -496 | First terrain sweep |
| 21 | 2649, 297 | -448, -352 | Left contact. X was 2648 before correction. Fraction 224 survives |
| 37 | 2649, 297 | 128, -512 | Frame 21 starts. First pipe reaches the ignition request |
| 43 | 2654, 308 | 224, -464 | Second pipe reaches the ignition request |
| 47 | 2658, 315 | 288, -432 | Tenth return movement, turn right, new action draw |
| 48 | 2659, 317 | 304, -424 | New look-ahead hit |
| 61 | 2678, 336 | 512, -320 | Right contact |
| 87 | 2670, 354 | -288, -432 | Turn left |

Frames 14 and 15 alternate every three visits until the first wall.
Frames 16 through 20 last 3, 4, 3, 3 and 3 visits respectively. Frame
21 clears bit six and arms retreat. The return advances on visits 38
through 47. The new program on 47 immediately replaces the terminating
marker `$82`.

## Distinguish the six markers

These controls retain the ordinary setup and first action draw, then
dispatch one selected actor via `$00:D211` so both previous integer
coordinates are copied before each update. They use the unedited stage
foreground. All six markers have a wall response in the selected run.

| Marker | Parameter | Start | First $3B | Side contact | Stop position | First turn |
| --- | --- | --- | ---: | ---: | --- | ---: |
| 70 | $40 | 2626, 601 | 53 | 55 | 2742, 662 | 81 |
| 71 | $40 | 2642, 720 | 48 | 59 | 2774, 782 | 85 |
| 76 | $00 | 2672, 264 | 2 | 21 | 2649, 297 | 47 |
| 79 | $00 | 2678, 408 | 21 | 32 | 2633, 454 | 58 |
| 86 | $00 | 2712, 896 | 42 | 49 | 2617, 955 | 75 |
| 87 | $00 | 2690, 1068 | 27 | 37 | 2633, 1119 | 63 |

**Marker 71 isolates the saved direction.** After visit 85, the live
direction is left and VX is -288. Run visit 86 twice from that state.

| Input at +$33 | Facing after $02:B984 | VX | X fraction | Walk step |
| --- | --- | ---: | ---: | ---: |
| Leave saved flags alone | Right | -272 | 112 | 2 |
| Clear only bit six | Left | -304 | 80 | 0 |

Both integer positions are (2765,802). The first path samples 32 pixels
to the right and 24 down, sees $3B and starts the terrain branch.
The next visit corrects Y from 804 to 803 with floor bit four. Jump
preparation begins on 88, holds through 118 and moves on 119. At the
apex on 132 the upward speed is zero. On 145 the descending body reaches
its saved whole Y of 803, clears the mode and starts another walk on 146.
A forced side-only jump contact reverses speed. A simultaneous floor
and side contact changes facing and enters landing with speed unchanged.

## Comparison with XSharp

At `999a448e642383ac27becbd99b747a622864db12`,
`XSharp.Enemies.X2/Enemies/Functional/Morgun.cs:42–54` sets direction
from StartsRight and selects program eight on spawn. The controller
skips its first update before the random draw, consistent with the
first displacement above. The original setup visit has no selected
script. In `Morgun.cs:91–149`, the return reverses direction and the
next walk retains it. For marker 71 the first difference in that
matched state is the missing restoration at visit 86. Marker 70 has
the same issue on 82. **At marker 76, clearing saved bit six changes
nothing.** This is a separate control for the reported two-vent path.

The original walk applies a split terrain rule. At (2649,297) on the
first movement with marker nine, changing only walk step zero to two
keeps speed (-144,-504) and fractions (112,248). Step zero reaches
(2648,298) and arms the sweep for next time. Step two reaches (2649,298)
and detects a left wall immediately. Neither step zero nor retreat
calls the terrain sweep. In `XSharp.Enemies.Common`,
`Native/OriginalAnimatedEnemy.cs:61–65` calls physics for every
MoveOriginal. `ContentEnemy.cs:66–78,92–100` enables world collision
for Patrol and uses the same definition box for terrain and hits.
Compare the first corrected integer X and the selected shape in a
live engine trace before assigning the observed drift to one cause.
No XSharp runtime, player movement or displayed pixels were measured.
