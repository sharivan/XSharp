# Road Rider pilot

The stage 07 placement is the machine. The
[reviewed event and attachment](../parity/native-code/x2/x2-actor-road-rider.md)
require a separate small-slot actor. The machine selects assembly
`$22`, and the pilot selects assembly `$78` with resource `$7A`.
The two outdoor load sets share this resource, a single 960-byte
transfer, and palette selector `$012C`. The checked build output has
15 images including the two projectile images. No stored sprites change.

An unavailable small slot retires the machine. The attachment copies
integer X and Y minus twelve, retains both small-slot fractions, follows
facing and maps machine poses zero and two to pilot poses zero and one.
The animation is updated on the late small-effect pass. On a multiple
of 64 the player side, including equality on the right, and the pilot's
facing select a forward throw or a backward lob. Both use a separate
projectile record. The pilot owns the throw timer. The machine samples
the [Ride Chaser](x2-ride-chaser.md) speed column while X is mounted.
Both use the same signed descent comparison and optional trail slots.
On breakup the machine requests the common 19 fragments before its
three pilot-specific pieces.

The first test run failed nine new cases and passed the 22 earlier
Road Rider controls. `X2RoadRiderPilotTests` checks sheet pixels, pivots,
the slot failure, ownership, direction, pose and both launch directions.
The combined Road Rider checks passed after implementation. The native
comparison for the four actual placements, high-speed pursuit, rebound
corner cases, projectile responses, exact draw order and lifetime after
every damage path remains open.
