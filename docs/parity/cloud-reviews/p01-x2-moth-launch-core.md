# P01 · X2 arm satellite launch address

The satellite receives the core's slot at launch. Its own +$0C still
contains that address after the core leaves. Following the live entity
reference cannot recover that historical value. The bounded X2 weapon
pool now supplies the slot to the satellite when it spawns. A later
allocation at the same address cannot change that value or appoint a
new owner.

During routine $0A the satellite clears +02 before draining the trail.
The previous comparison read that zero as proof of attachment. Neons
518 still has a resident core. On 523 and 531 the slot is empty. The
comparison now verifies all three residence flags, all 74 references
to live cores and all 145 launch addresses. A missing or ambiguous
live owner cannot be resolved through the launch address.

Two allocation tests failed before the new field was exposed.
The current unassisted runs agree on 63,504 actor fields in Neons,
50,253 in Burner and 56,941 in Slope Jumps. The remaining 651, 673 and
199 unavailable fields concern OBJ priority. An absent draw still
supplies no priority evidence. These counts do not certify a scene.
