# X2 turning between grounded arm shots

[ROM notes](../native-code/x2/x2-shared-08a7cf.md) ·
[CPU test](../../../tools/parity/test_x2_bank08_stored_ground.py) ·
[.NET test](../../../tools/parity/native_buffer_turn.py) ·
[Comparison](comparison.json)

Begin facing right at (128,943). Hold Y for the specified visit count,
release on visit 0, press Y again for one visit and press Left for one
visit. No other buttons are held. Coordinates below are integer pixels.

| Hold | Y edge | Left | ROM shot 2 visit | C# visit | ROM shot 2 X | C# X | First difference |
| ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| 141 | 2 | 16 | 24 | 24 | 104 | 152 | 16 |
| 201 | 2 | 15 | 24 | 24 | 152 | 152 | — |
| 201 | 2 | 16 | 24 | 24 | 104 | 152 | 16 |
| 201 | 2 | 17 | 24 | 24 | 152 | 152 | — |
| 201 | 16 | 16 | 24 | 24 | 104 | 152 | 16 |
| 201 | 17 | 16 | 26 | 26 | 152 | 152 | — |

## When the direction changes

The first shot leaves at visit 7, at (152,940). At the end of visit 15
the player marker is $95. A new shot edge through visit 16 can still set
the buffer before the first action checks the marker. On that path the
ROM calls $08:B96A from $08:A820 and tests held Left then Right. Left
on visit 16 changes +$69 from 64 to zero. The request for action $4C
follows. No displacement is required. Visit 17 installs selector $23.
The second shot leaves from (104,940) on visit 24.

In the recorded player run, SnesArmFiringControl.Step schedules that same
selector. AdvanceNativeArmFiring returns after applying DeferredMotion
with the existing Direction. The first changed value is facing on visit
16. At the second launch, FireX2StoredArmShot takes the current direction
and places the root at (152,940). Check the buffered ground branch before
changing the gun offsets. The earlier and later Left controls agree.
Delaying the Y edge to visit 17 also agrees. That request follows the idle
transition, uses selector $2F and launches on visit 26.

## Reproduction and limits

- The [CPU samples](native.csv) use X2 USA, stage 12 checkpoint zero
  with 40 neutral visits and arm equipment at $1FD0. Stage selection,
  map preparation, video queue draining and clock assumptions follow
  the [pad fixture](../../../tools/parity/test_x2_crab_rematch.py).
  Track the first projectile and three purple parts on their creation
  visits. CPU launch columns are zero otherwise.
- The [managed samples](managed.csv) use the production X2 profile
  and arm equipment, a flat solid floor and the existing in-memory
  player host. Step player input, animation and physics. Translate Y to
  the release height. Compare subsequent displacement and gun offsets.
  The weapon entities are allocated but receive no independent updates.
  Compare each root only on its creation visit. The columns following
  the case name are `t x y facing first second state pending firstId firstPose firstX firstY parts secondPose secondX secondY`.
- State 74 is the first ground action, 76 the second and zero inactive.
  Facing 64 means right. Each visit compares facing, normalized player
  coordinates, both stocks and active action. Compare the two launch
  visits, type of first shot, count of second parts, root poses and root
  origins separately. The pending selector belongs to the controller.
  Enemy hits, shot flight, video, audio and interrupt timing are open.

Run `python -B tools/parity/native_buffer_turn.py` with
`XSHARP_TEST_ROM_X2` configured. Pass `--compare-managed` to run the
.NET 9 test again and add `--write` to refresh the evidence.
