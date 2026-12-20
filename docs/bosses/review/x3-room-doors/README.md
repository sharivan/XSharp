# Intermediate doors and the opening-stage hatch

The level exporter and compatibility loader decode the native events into the same
`boss_door` entity. The foreground still owns the closed collision surface.
Opening reveals the six authored maps immediately. The actor draws only the
near panel during opening, hides during the crossing and draws the far panel
during closing. Closing reinstalls the two foreground strips at the original
coordinates. The `secondDoor` property remains separate from the choice of
sound so none of these transitions admits a stage boss by itself.

| Source | Properties | Opening / closing updates | Camera target |
| --- | --- | --- | --- |
| [X2 Intro](../x2-intro-door/Logic.md) | Orientation = HORIZONTAL, FinalSound = true, MaximumScroll = 1296 | 52 / 82 | Top = 767, next lock at 768 |
| [X3 Maverick rooms](Timing.md) | Style = Room | 92 / 93 | Left = door X + 8 |

The engine consumes the first animation update on entry. Each native sequence
therefore includes one extra copy of the first pose. The crossing duration
depends on the actual camera position. In Toxic Seahorse the special exit
uses `PostCloseHoldFrames` to represent the water controller's 255-update
release delay. This models the hold on X independently of the water effect.

## Motion and release timing

The [X2 hatch](../x2-intro-door/Logic.md) writes vertical speed at
`$01:DD65`. The [X3 room door](Timing.md) writes horizontal speed at
`$01:E191`. Both writes happen on the transition to open. The first
displacement belongs to the next update. Each door advances just its own
axis before comparing the camera position, including the update on which
the two scroll coordinates match.

The original LevelSmoke check waited two frames before reading speed.
With the earlier implementation the first open update still reported
4.5 pixels/update down at the X2 hatch and 1.46875 pixels/update right at
the first Buffalo door. Those were the approach speeds in the test.
The expected values are 192/256 down and 116/256 right. The room controller
now applies each displacement once regardless of whether the chosen
player profile runs physics before or after actors. The ordinary boss
doors retain their player-driven motion.

At the special Toxic Seahorse exit, `$01:E23B` restores horizontal speed
and releases the camera-event mask on closure. The water controller
retains the input hold until `$39:B876`. The stored speed must not move
the waiting player. A headless regression touches a camera lock before
and after closure and checks the held position and input for 255 updates.
The last held update can release X before the pending player physics pass.
At the Toxic Seahorse exit this previously produced an extra 376/256 pixel
step to the right in the packaged test. The handoff now keeps the restored
speed available until the next input update without displacing idle X.
The test distinguishes a buffered turn from an unintended forward step.
The packaged test runs this exit with X2 and X3 player profiles.
This covers the split release timing independently of rendering the water.

## Trigger ordering

The Genjibo area has a genuine conflicting write. At $03:E297 the lock at
[2560,2800) × [1280,1472) requests maximum scroll 2304 ($03:F344) and
minimum Y 1280 ($03:F3F0). The preceding door has already set minimum X
to 2560. The exported right edge of 2560 includes the width of the camera.

During the crossing $01:E11A sets $1F2A. The dispatch at $00:DA23 skips
ordinary lock triggers until the hold ends. Afterwards $00:E3B9 advances
the effective upper scroll bound by a limited step, and $00:E2A2 applies
the right edge before the left. A direct conversion of the request to a
zero-width world box pushed X back through the entrance. The X3 host keeps
the near edge and at least one viewport of usable width for these conflicting
far-edge requests. This preserves the room without claiming exact interpolation
of the effective registers. The regression crosses both doors of this room.

## Reproduction

Run from the repository root with the supplied game data and .NET installed.

```powershell
python -B tools/levels/regenerate_levels.py --game X2 --stage 0
python -B tools/levels/regenerate_levels.py --no-build --game X3 --stage 1 --stage 2 --stage 3 --stage 4 --stage 5 --stage 6 --stage 7 --stage 8
python -B -m unittest discover -s tools/levels -p test_native_boss_doors.py
```

The [X2 art](../x2-intro-door/Art.md) and [X3 art](Art.md) notes document
how to rebuild the strips. [Rooms](Rooms.md) lists all 25 X3 events.
`tools/Test-Regressions.ps1` runs the packaged level smoke cases with
`--room-doors`. These tests place X on the approach to each door, then use
gameplay updates to check the foreground, entry, animation timing, movement,
camera handoff, sound commands and input release. They do not simulate the
entire route, the encounter decisions for Bit and Byte or the complete
color-math effect. They are not whole-scene movie comparisons.
