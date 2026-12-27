# Launch Octopus • Utuboros

## Reproduction and evidence

The shipped X1/01 package already contains both type 2 $14 events. The first
four admission tests failed because there was no live marker at either column,
with both allocation modes. The package and all existing graphics remain
unchanged. The module consumes the two reviewed parameters through the camera
scanner and uses group $30 from the existing ocean resource build.

| Event record | Parameter | Entry | Controlled observations |
| --- | --- | --- | --- |
| 46 | 1 | Leftward from the room table | Two setup visits and 60 moves of −1.5. The first pursuit starts at 6086. The tail becomes visible on visit 128. A pellet at X 6148 on 129 reflects from the body. X 6149 reaches the tail. |
| 52 | 0 | Live integer player X at Y 736 | The first descent oscillates beneath the room. The rising probe sees material $0D before the 60-visit hold. With the controlled camera, the tail first draws on 434 and first receives a shot on 435. |

Visit numbers count from controller admission in a controlled actor sweep.
The logic reads event parameters, camera requests, terrain, player state,
animation and local timers. The tests use the real foreground with deliberately
controlled camera and player inputs. The ROM comparisons used the approved
X1 USA revision and the route setup in
[test_x1_terminal_segment.py](../../tools/parity/test_x1_terminal_segment.py).
Two local CPU probes continued the same trajectories through 950 visits each.
The committed assertions sample movement through 435 and subsequent defeat
states. The later unasserted visits are exploratory.

## Actors and lifecycle

- [Event $14](native-code/x1/x1-event-14.md) consumes one controller visit to
  clear the regular pool. The next creates the head. Initialization removes
  the first water-surface follower, saves four requested camera edges and
  starts six independently addressable body links and the terminal link.
  XSharp defers its automatic follower repair while the head lives. If a
  custom stage refills the regular bank between these steps, incomplete
  groups release the camera and retire.
- [Turn selection](native-code/x1/x1-shared-82c125.md) uses the player side,
  direction, boundary flag and health. Horizontal motion and the vertical
  setup use distinct substates. Signed half-speed table components round
  down, including odd negative values.
- The five-byte trail advances only on integer motion. Each link reads a
  multiple of 80 bytes behind the next write offset. [Body support](native-code/x1/x1-shared-82c533.md)
  is resolved at the previous center before carrying the player by the
  displacement. Weapon checks use the new center and the prior submission bit.
  At the lowered camera on visit 117, Y 693 misses, 694 through 746 reach
  the terminal, 747 through 751 reflect and 752 reaches the head.
- Head and terminal share 72 HP. A lethal head hit starts defeat across the
  group in the same sweep. A [lethal terminal hit](native-code/x1/x1-shared-82c7ce.md)
  instead walks back through the trail in 40-byte steps, starting with a
  centered explosion. Only the start address wraps. The final request can
  combine bytes from older records. The controlled example yields (537,1539)
  on the 57th subsequent visit. The 61st defeats the head.
- [Follower retirement](native-code/x1/x1-shared-82c4e5.md) includes
  staggered falls, the six terminal drop attempts, and the alternating wake
  clock. Camera release waits for the head countdown and the last terminal.
  Aborting the head releases links and the held water follower.

## Checks and limits

Run the C# filter `FullyQualifiedName~X1Utuboros` with
`XSHARP_MUTE_AUDIO=1`. The 26 controlled cases cover load, slot addresses,
entry motion, contact boundaries, shot precedence, pool pressure, history wrap,
defeat and cleanup. The two Python checks in `test_x1_terminal_segment`
also require the three approved local images. These are separate results.

The Windows route replay remains open. Verify the two approaches in normal
play, player contact on adjoining moving links, intermediate animation
markers, partial hit flashes, secondary death effects and camera transitions
under normal stage load. Effect substitutions and authored interactions
outside the reviewed shot rows still need comparison. The checks above do
not establish complete movie, entity, offscreen, audio or rendering parity.
