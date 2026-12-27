# X2 Crystal Block

Four type 3, ID `51` events in Crystal Snail's stage had scenery but no
runtime controller. The package admission tests failed for all four before
registration. [The route review](../../../parity/native-code/x2/x2-actor-51.md)
and the stage 06 foreground and object programs establish the following
controls. The event subtype selects the route. The engine does not infer
a route from the camera, stage position or a replay.

| Event | Subtype | Source | Release at player X | Route after release |
|---|---|---|---|---|
| 42 | 0 | 1792,1263 | >1712 | Slide left, open the shaft and fall |
| 88 | 1 | 3232,815 | >3222 | Drop, slide right and install |
| 113 | 2 | 4704,895 | >4624 | Slide left, break three sections, fall and install |
| 119 | 3 | 4960,751 | >4880 | Slide left and install |

The release visit removes the placed foreground cells. The shake lasts
48 calls. On odd counts the actor toggles horizontal bit 1. The last
call attempts nine fragments, with each admitted selector drawn before
the velocity draws. An exhausted effect pool leaves the movement intact.
The impact controller supplies the camera offsets independently of the
moving object's lifetime.

The left endpoint accepts equality, the right endpoint requires a strict
overshoot and the fall tests the whole Y word before applying gravity.
Integer endpoint corrections preserve both fractions. The contact probe
uses radii 32,40 and a center nine pixels above the origin. Riders follow
the whole-pixel delta. A side contact alone cannot cause crush damage.

The set 04 row at `$2A:B9EB` selects key `92`, destination `0500` and palette
`014C`. The build verifies the resource, decodes 47 tiles and combines them
with the five group `8B` assembly records. The runtime reuses this bank
for the block and its four debris poses. The source assets stay unchanged.

`X2CrystalRoomTests` checks the installed placements, geometry, pivots and
pixel colors. `X2CrystalBlockTests` checks both sides of every gate, the
four complete trajectories, terrain changes, contact, allocation failure
and untriggered re-entry. The four routes reach their finish or install
states in 135, 203, 241 and 50 movement calls after the shake. These are
actor-level measurements. Simultaneous moving solids, debris, draw order,
camera shake and exact scheduling still need comparison across a complete
Windows replay.
