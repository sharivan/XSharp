# X1 airport platforms, walls and boarding

The installed X1/05 archive already contains the route information. A red
package test found the ten circuit platforms and twelve later lifts using the
same sheet. The three glass controllers, three falling supports, left-facing
gate and boarding lift each failed their individual admission test. Two
further tests exposed a missing checkpoint, independently in the exporter
and the installed archive. These failures preceded the runtime fixes.

## Routes and evidence

| Source | Contract exercised |
| --- | --- |
| [Circuit decks](native-code/x1/x1-pool-f336-0e.md) and [later lifts](native-code/x1/x1-pool-f336-10.md) | The elevated deck uses group $5B. The low deck uses $5C with separate ascent, wait and descent scripts. Package deck geometry distinguishes them without consulting the authored target name. |
| [Glass and guard](native-code/x1/x1-actor-41.md) | Actor $41 has two independent receivers and a central $80 controller. A fresh ID $00 pellet at either horizontal edge enters the map helper, even with one HP remaining. The center requests one Gun Volt. Loss starts the center program on visit 7 and paired writes every six visits through 55, counting the loss visit as zero. |
| [Falling supports](native-code/x1/x1-pool-f336-10.md) | Family zero $10 rejects X at or right of its anchor. It arms from the previous top contact or the later crossing signal. Sixteen subsequent updates only consume the delay. Downward acceleration starts at 64/256 on the seventeenth. An ordinary rejection rearms on a new camera pass. |
| [Single gate](native-code/x1/x1-pool-f336-16.md) | Family zero $16 accepts approach from the right. Opening edits two columns, travel uses −116/256 pixel per update and closure restores the first column. The held gate preserves $48. |
| [Boarding](native-code/x1/x1-shared-87c242.md) | The actor's marker is an early admission point. $87:C09E replaces the integer position and keeps fractional slot coordinates. Either entrance can reach the top of the same $48 deck. Its contact selects checkpoint 2, folds the lift, then carries X up, left and up. Arena bounds and programs 10 through 20 precede OBJ 7 and one request for Storm Eagle. Event $20 remains the separate checkpoint entrance. |

The geometry tests use the installed stage. The glass occupies six $3B
cells per endpoint. Programs 0 and 1 replace them with passable cells. The
gate occupies three $3D cells. A player who traverses it can descend the
ladder into the corridor over the boarding lift. The lower entrance reaches
the same deck without touching the gate. CPU probes bound the standing
contact at −44 through +54 relative to the deck on its top edge and at
0 through +19 horizontally for the gate. The direct pellet controls use
±12 for contact and ±13 for a miss. These are relative collision tests.

The build reads the approved local X1 source and verifies each intermediate
group and map program bundle by SHA-256. Only the build logic is tracked.
The stage and existing assets stay untouched. A second compositor compares
the pivots, dimensions and every RGBA pixel of all 46 poses in groups $1B,
$29, $5B and $5C.

## Checkpoint export and compatibility

[$87:C0E3](native-code/x1/x1-checkpoint-loader.md) writes checkpoint 2
on boarding. Counting only ordinary checkpoint markers omitted physical
record $86:A9FC. An isolated export of stage 05 changed from two points and
18 resource states to three points and 20 states. OBJ 6, 7 and 8 share
one map snapshot for palette 1. The new record selects (7, 0, 1), spawn
(6800, 0), camera (6672, 0), background (768, 0), limits (6656, 0) with
extent (768, 271), scroll 16 and teleport collision delay 18.

The legacy adapter requires the reviewed source identity, native controllers,
two points and a matching $48 placement and marker. It supplies only the
missing arrival state when both neighbors share its map and the package
does not define OBJ 7. It leaves the serialized archive untouched. Controls
cover an explicit third point, a foreign source, disabled native controllers,
a detached placement, wrong family, missing neighbor and authored OBJ 7.
The fresh export and both the existing and regenerated old archives resolve
the same effective point in isolated loader checks.

## Validation and limits

Run the X1Airport and PathPlatform filters with audio muted. The CPU
controls use test_x1_airport_access, test_x1_eagle_scroll and the four
test_c242 methods in test_x1_banks07_08 with a locally approved X1 image.
All thirteen CPU tests passed. No emulator movie or private capture is
required for these controls.

The tests select individual package events and supply X's approach, the
camera scan and controller visits. They do not replay a continuous stage.
Exact hardware timing of the six gate holds, small debris allocation and
random draws, OBJ loading waits, scroll and sprite priority still need
comparison. The crossing control models the ordering visible to the support
without simulating the full small-effect pass. A Windows run should check
both routes in the Sandbox, checkpoint restart, all invisible entities and
the full camera and player histories before any claim of movie parity.
