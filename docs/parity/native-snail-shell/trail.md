# B75. Crystal Snail's propulsor, from takeoff to landing

**Track three shell requests and a separate moving trail.** On a dive, the CPU can send six transfer requests when only the first of three rotation parts has changed. A new trail slot starts at the body's integer coordinates before foreground correction. Its first submitted position comes one visit later, after moving.

## First comparisons with XSharp

This comparison is against `999a448e`. A controller-only check used the floor at 704, ceiling boundary 528 and horizontal interval [5392,5616). Each visit used the previous correction, then `Resolve` and `ApplyTerrain` for requested sweeps. With the left target and draws 31, 1, 0, the pre- and post-sweep body coordinates agree at the ceiling, wall and landing. The following differences concern when the engine samples those values.

* At 31 the CPU publishes six **direct** ranges for selector two while the body still stores angle 504. `CrystalSnail.cs` lines 184–195 set a rotation from the stored angle whenever shell animation is active. See the [entrance control](README.md) for the previous three commands, all at zero.
* At 32 the first child initializes without a CPU submission. At 33 its first packed position on the left is (5583,678). `CrystalSnailShot.cs` lines 160–169 set visibility on the first update and defer motion to the second. Compare by child update count before aligning host frames.
* At 42 the CPU reuses a slot with both fractions intact. At 43 the first packed record is (5584,639). Clear only the X fraction to get (5583,639), only the Y fraction for (5584,638), or both for (5583,638). Lines 36–50 initialize the managed trail at a whole-pixel origin.
* At 64 the CPU reserves a child at Y 549, then corrects the body to 550. At 66–78 the difference is four pixels. At 230 the last child is four pixels farther toward the side wall. `CrystalSnail.cs` lines 143–147 correct the body before line 176 calls `Handle`. Using the corrected position already gives a different launch point.
* The speed formula in `CrystalSnailShot.cs` lines 74–81 agrees for both directions. The three latest CPU rotation requests on the moving dive differ by up to 24/512 of a revolution, or 16.875 degrees. One angle for the entire shell cannot describe that command history.

## Shell requests

Visit zero is the first exposed-idle action with a controlled rush. Use stage six, seed 31 and a fixed player target (5400,687) for a left dive or (5608,687) for a right dive. Body X is 5584 or 5424 respectively, Y is 681 + 76/256. Release the rush before visit two. The tests advance weapons through small objects and drain the presentation queues between visits.

| Visit | Command and transfer order |
|---:|---|
| 31–79 | Selector two goes directly to six records through $08:C9B8. The first rise motion is on 32. On 79 the body resets the angle and switches tables after the last direct request. |
| 80–82 | Parts 0, 1 and 2 use angle zero with selectors 2, 3 and 3. The complete queue on 82 precedes storing 511. |
| 83–85 | All three use angle 511 and selector two. The next stored angle is 508. |
| 173–175 | All three use 188. The last part publishes six records, then stores 164. |
| 176 | The target matches. Only part zero requests 164. No complete queue. |
| 177–230 | Each of the 54 motion visits calls $08:E303 from $07:B9D0 with X=8. No new part is requested. The latest commands for the queued ranges are **164, 188, 188**. |
| 231–233 | The opening transition sets rate 32. Parts one and two request 164 on 232 and 233. Only 233 queues the complete set. |
| 236, 239, 242, 245 | The complete requests use 132, 100, 68 and 36. The accumulator ends at four. |
| 246, 278, 279, 292 | Group $2E returns at frame 21. The body reaches floor Y 681 on 278, changes to frame one on 279 and returns to exposed idle at frame zero. |

The CPU supplies the same pivot (24,24) and size (48,48) to all three parts in both directions. The direct path reads six headers at $05:A453. The staged path reads $05:A4A4 or $05:A4AA for selectors two and three. Those two selectors use different source offsets but the same staging destination and count. In `CrystalSnailAtlas.cs` lines 67–70 the two managed entries use the same rectangle and anchor. These facts establish a selector difference. The bounds alone cannot predict a pixel offset.

## Trail requests

Twenty-four requests during ascent, every other visit from 32 through 78, use horizontal velocity −99 on the left or +99 on the right and upward velocity −501. The 27 requests from 178 through 230 instead use +425 or −425 and upward +284. All speeds are in 1/256 pixel per visit. The latter vector is opposite the body's motion at half speed.

| Checkpoint | Left | Right |
|---|---:|---:|
| First reservation at 32 | (5584,677) | (5424,677) |
| First packed position at 33 | (5583,678) | (5424,678) |
| Body after the wall correction at 229 | (5410,667) | (5597,667) |
| Last reservation at 230 | (5406,670) | (5601,670) |
| Corrected body at 230 | (5410,670) | (5597,670) |
| Last child's first packed position at 231 | (5408,669) | (5599,669) |

The display bit comes from +$11 before the body refreshes it. The velocity mirror comes from +$39. Crossing just those two bits independently changes the child facing and horizontal motion without moving the launch point. In free slots, eight moving records follow each initialization. The last one still submits on the visit that loads a terminal control. The last child submits on 238 and disappears on 239. With all forty slots retiring at 32, the search fails before they retire. The next opportunity is 34, after another eight pixels of ascent.

The [instruction review](../native-code/x2/x2-shared-07b9d0.md) and `tools/parity/test_x2_snail_trail.py` cover CPU requests, their address ranges and the packed records. The multiplier is supplied from the two written operands. The result copy is intercepted. Device results, the managed entity scheduler and the final display remain outside this comparison.
