# Strict X1 jumping and falling

## Controllers and artwork

X1 USA Rev 1 keeps the player at `$0BA8`. The jump initializer at
`$81:8491` and fall initializer at `$81:854C` choose separate scripts.
They count the initialization update. Each entry lasts four controller
updates, and only the final entry repeats. The prepared jump state
`$06/$00` and delayed fall state `$08/$00` have yet to initialize their
scripts. Those states can still carry the outgoing pose.

| Action | Script | Images | Existing XSharp atlas sequence and offset |
| --- | --- | --- | --- |
| Jump `$06/$02` | `$AF:A3BE` | `17 18 19` | Jumping 0, Jumping 3, GoingUp 0 |
| Jump with shot | `$AF:A46F` | `20 21 22` | ShootJumping 0, ShootJumping 3, ShootGoingUp 0 |
| Fall `$08/$02` | `$AF:A3D1` | `19 1A 1B` | GoingUp 0, Falling 0, Falling 4 |
| Fall with shot | `$AF:A47A` | `22 23 24` | ShootGoingUp 0, ShootFalling 0, ShootFalling 4 |

The shared `Jumping` animation ends while the second native jump pose
still has several ticks left. Also, the first fall pose uses the final
rising cell. Selecting a different offset in the current sequence alone
cannot cover either transition. `Player.X1AirPresentation` derives the
row, offset, image and remaining ticks from the accepted jump or fall
controller. The renderer uses that frame for the player and equipment
without starting another animation or moving the contact box.

The shot pose timer at `+$50` decrements at `$81:9540` after the jump and
fall controllers. A prepared jump through `$81:95EC` and a lost-support
request through `$81:9662` return before the decrement. The ordinary
walking jump goes straight into the jump controller and consumes the
tick. Only the strict X1 buster with strict X1 physics uses this timer
adjustment. It does not suspend charge or projectile requests.

## Intro evidence

* **First Bee Blader, samples 918–928.** The second jump image is
  `$18` at 918 and 919, then `$21` at 920 when firing begins.
  `$22` starts falling at 921. `$23` lasts from 924 to 927 and
  `$24` appears at 928.
* **Falling floor area, samples 646–649.** The timer at `+$13` remains
  at 2 on samples 646 and 647 with the same pose and position. It
  reaches 1 at 648 and reloads to 4 at 649. This is why counting
  presented video frames can drift from the controller clock.
* **TAScar, samples 718, 1121 and 1125.** The jump request retains
  `+$50 = 14`. The two support-loss requests retain 11 and 8.
  Without the holds, the firing row ended early at samples 733,
  1132 and 1133.

## Coverage and limitations

Before the presentation fix, the shared atlas selected a different cell
from the native script on 558 of 1,619 active air samples. This comparison
uses the accepted, post-update animation index and frame. It counts pose
choices, independently of the player position or video output.

| Intro movie | Active air samples | Firing samples | Incorrect cells before the change |
| --- | ---: | ---: | ---: |
| First Bee Blader | 366 | 88 | 122 |
| Second Bee Blader | 175 | 94 | 70 |
| Falling floor area | 588 | 127 | 182 |
| Jamminger area | 156 | 49 | 48 |
| TAScar | 267 | 54 | 104 |
| Cars before Vile | 67 | 38 | 32 |
| Vile | 0 | 0 | 0 |

The first Bee Blader normal-speed capture provided a visual check of the
atlas mapping. Samples 915, 918, 541, 737 and 744 cover images `$17–$1B`.
Samples 2130, 920, 921, 924 and 928 cover `$20–$24`. Comparing opaque
RGB555 colors from the ten existing `X[small].png` cells against the
following video frame at nearby offsets gave at least 96.5% agreement
in each example. The best local match identifies the pose. It cannot
establish pixel equality at the rendered origin, coverage of every
palette, or parity of the previous pose on request-only updates.

The C# test filter `FullyQualifiedName~X1AirPresentation` exercises
the shared clock, immediate and prepared jumps, firing and support loss.
`tools/parity/x1_intro_air.py` checks WRAM `+$0F` (script entry),
`+$13` (duration) and `+$17` (image) against the reported atlas sequence,
index, image and remaining time. Run
`python -B tools/parity/test_x1_intro_air.py` with
`XSHARP_TEST_ROM_X1_REV1` and `XSHARP_TEST_X1_INTRO_CAPTURES` set to
verify the four ROM scripts and all seven capture directories. The
scope is ordinary jumping and falling. Wall jumps and other controllers
require separate checks.
