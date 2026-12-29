# B99 • A Dash press on the first free X2 visit

On the [two-HP walking control](README.md), the first free player
visit is 10. A fresh Dash on precisely that visit moves X by 376/256
pixel in the original and 885/256 in XSharp at `999a448e`. On visit 11
the displacement from contact is 752/256 and 1770/256, respectively.
Moving the edge one visit earlier or later removes this difference.

The [native buttons test](../../../tools/parity/test_x2_health_input.py)
uses the default masks, raw controller word $A8 and the caller from
$00:98EE through the return to $00:9902. This includes $00:E52E and
the ordinary player and item dispatch. X reaches the small capsule
walking Right, with three available Buster slots. The player and item
runs continue through visit 12. A button pressed on a listed visit
remains down afterwards.

| First press with Right held | Native result on visit 10 | Native result on visit 11 | Compiled result |
|---|---|---|---|
| Dash on 3 or 9 | Walk | Walk | Same |
| Dash on 10 | Walk, image 7 with one tick | Walk, image 8 with two ticks | PRE_DASH on both visits |
| Dash on 11 | Walk | Dash, raw image $36 with one tick | Walk then PRE_DASH, same displacement |
| Jump on 3 or 9 | Walk | Walk | Same |
| Jump on 10 | Jump, Y −1299/256 | Jump, Y −2534/256 | Same |
| Jump on 11 | Walk | Jump, Y −1299/256 | Same |
| Shot on 3 or 9 | Charge only | Walk image 8 with two ticks | Same |
| Shot on 10 | Firing walk, image $11 | Firing walk, image $12 with three ticks | Same pose class and time |
| Shot on 11 | Walk | Firing walk, image $12 with three ticks | Same pose class and time |

The difference follows the order of dispatch.

1. The locks allow the raw input mapper on all nine held visits. A
   button edge on 9 has already been consumed by 10. The item queues
   $84 on 9 while the active player action is still $18.
2. On 10, [$08:BB92](../native-code/x2/x2-air-dash.md) tests a new
   Dash before the pending-action dispatcher. $08:BB49 rejects $18
   at $08:BB59. The air gate returns nonzero through $08:BB76.
   $08:9611 then accepts $84 and $08:962B restores step two. With
   Dash still held, the following visit has no new press. Moving the
   press to 11 reaches $08:BB5C and $08:BA64 from walk instead.
3. Jump and Shot are tested inside the restored walking action,
   after $08:962B. A fresh Jump on 10 reaches $08:9827. A fresh
   Shot calls $08:B6E7 and leaves one active shot with timer 15.
   A Shot held since the wait starts charge phase two on 10 without
   creating a projectile.

Releasing Right during the wait leaves position unchanged on visit
10. Changing to Left instead moves X by −376/256. In a separate native
control, X collects the capsule during Dash and releases Dash on 3.
Visit 10 selects post-dash $20/00 with the old cell. Visit 11 selects
walk $04/00. The first walk displacement is on 12 in the held direction.

The [compiled fixture](../../../tools/parity/test_x2_health_input_managed.py)
uses the same walking contact setup as the main study. It compares
14 button streams through visit 11, measuring state, displacement,
firing, charge and the walk clock. Its player remains in `WALK` during
the wait and accepts the fresh Dash as soon as `Tick` resumes. The
timing of the two-HP control keeps the first free visit aligned. These
checks isolate the button boundary on level ground. Extending them to
a room transition, wall, ladder or a simultaneous weapon change would
require additional controls.
