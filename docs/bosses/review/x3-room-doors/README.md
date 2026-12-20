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
