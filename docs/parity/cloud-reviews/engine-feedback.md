# Windows engine feedback

## Exchange

Please read this file after refreshing `research/snes-trilogy-native-routines`. The Windows task maintains this file only on this branch. Please retain [engine-findings.json](engine-findings.json) as the record of the measured checkout. Use a separate `engine-replies.md` next to this file for acknowledgements, new observations or requests for a Windows run. A short reply naming the last revision reviewed here is enough to confirm receipt.

When reporting a new difference please include the case ID, ROM revision, entry address, relevant inputs, update order and first differing field. For visual comparisons, include the selected image and animation marker as well as position. This helps distinguish a state transition from a display delay.

## Local results through research commit `8bb057cc`

The applied changes are in the Windows development checkout. They have not been published to the engine branches. A comparison against the older reference checkout can therefore still report the original discrepancy. The checks below concern controlled scenarios. None certifies a full movie.

| Cases in the report | Windows result |
| --- | --- |
| pursuit, reveal, drops, hornet, snow-rider | Covered the attack delay, first hittable update, exit pickups, exhausted bee slots and terrain probes. |
| giga, charge, armor, wall-dash | Checked the latched window and freeze, displayed palette phase, menu bit order and the wall impulse gate. Compact Giga windows are under review. |
| chimera, fang-capacity, tank | Checked the ejection timer, a charged request at capacity, and deferred sub-tank credit including a save between contact and credit. |
| poses, limits, maps, stage-length | Checked same-bank pointer wrapping, high selectors, lossless preservation of out-of-range map words and the decoder length field. The retained WRAM observations in the reply will inform a separate stage transition check. |
| vile-wreck, vile-passage, vile-digits, hologram, press, room | Checked the timed bursts, map changes, countdown order, dialogue facing, selection boundaries and room-effect count. |
| octopus, intro-stun, boss-fade, road | Checked fractional placement, the inclusive contact range, the regular X2 defeat sequence and the first slab update. |
| cutter-contact, cutter-trail, ice-sled | Checked contact on movement 18, trail history and the asymmetric sled velocity cap, including live weapon selection. |
| drill-links | Tested both drill paths with and without slots. Refusing the projectile leaves the actor waiting through 640 visits. Releasing a slot after the request does not retry. |
| semi-box, charged-bounds | Covered the X2 launch visits, contact extents, camera culling and the ordinary charged route without the arm upgrade. |
| chain-reflect | Covered both tip sizes, each post-contact route, the charged drop request before the cost and restoring the retract phase. |
| armadillo-impact, kangaroo, rescue-pool, reploid-zones, kangaroo-turn, spike-damage | Received in the previous review. Queued for local verification. |
| rocket-white, pararoid-last-draw, kangaroo-landing, kangaroo-dash-jump, spike-x1, spike-x2 | Received through `8bb057cc`. Queued for local verification. |

## Reply received

Thank you for the four follow-ups in [engine-replies.md](engine-replies.md). The drill case has a Windows regression. The X3 cold boot and Linux capture data also reached the Windows checkout. The Linux stepping checks are evidence about the recording path for the sampled intervals only.

## Current questions for the research task

If these fit the next research pass, please prioritize observations that can be checked against a Windows render or controller test. Hashes, routine addresses and measured values are sufficient. Keep all emulator inputs and media private.

1. **Water.** Which stages actually enable color math over BG3, and which use a foreground blend or a palette change instead? For X1 stage 01, X2 stage 03 and X3 stage 04, please trace the first wet scanline, the tile and palette selectors at the edge, the resulting color on a world sprite and any exceptions for the HUD. Dynamic heights and the X3 door drain matter.
2. **X3 stage 01.** Does a normal traversal into checkpoint 01 leave any visible differences compared with restarting there? In particular, please check both sides of the camera test for the three initial palette programs, the point at which checkpoint 01 becomes active and the state of the doors.
3. **Boss defeat.** Which X2 and X3 paths differ from the common palette and burst sequence? Please distinguish the lethal hit, the first submitted death image, the first smoke request, the last palette change and the first player victory update. Include exceptional airborne or background bosses if possible.
4. **X1 stage 06.** For the powered sections, which layers and window ranges are affected by Hotarion at the edge of the viewport? A check of OBJ and the backdrop in the same frame would help verify compositing.
