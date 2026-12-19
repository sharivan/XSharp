# X1 Slide Cannon

Static review used the local X1 USA ROM matching SHA-1 `449A00631208FBCC8D58209E66D0D488674B7FB1`, packet `x1/3f-object-3f`, and the SlideCannon record in `docs/enemies/native/projectile-source.json`.

## Body and platform

- The owner routine at `$82:FE74–FF16` allocates two records. Relative to the gun, the platform is 16 pixels below and 16 pixels toward the firing direction. A direct gun placement creates that sibling at spawn. Destruction leaves its patrol intact.
- `$87:B216–B3D6` sets six HP, two contact damage, and a fixed facing from the low placement byte. The gun uses the common weapon row at `$86:EF7D` and the centered half-extents 13 by 9 at `$86:D1C1`. The center tile disables incoming shots through `$84:90A0` and `$84:9B43`.
- Both roles wait 90 updates, then decrement 69 before each slide step for 68 pixels of travel. Three flashing updates precede each stop. The gun requests a laser on alternate stops, starting with the first. At the firing end, selector 2 in assembly 69 (`$AF:D12B`) reaches its last marker after 18 animation advances. Checking that marker on the following update and waiting 63 more matches the platform's 82-update dwell. The other dwell lasts 30 updates. Stored velocity reverses only at the end of a dwell. Facing never reverses.
- Both existing sprite sheets contain assembly frames 0 through 9. The controllers select the existing Original sequence by frame index. Unloaded tile padding and visual timing still need live confirmation.

## Projectile and limits

`$87:B3D7–B441` requests hostile projectile 13, selector 3, at horizontal offset 23 and speed 2 in the fixed facing direction. The successful allocation queues command 33. `$83:A652` initializes a 96-update counter and expires before the 96th move. The adapter uses the existing single-frame EnemyShot art (frame 6) and the optional eight-slot hostile pool. Its contact bounds still follow the existing 16 by 8 art instead of the native 10 by 10 record at `$86:D1C6`.

The external owner event, owner invalidation, allocation ordering under stage-pool pressure, native offscreen retirement, drops and exact player carry are outside this standalone adapter. Source review and focused tests do not establish runtime parity.

`X1SlideCannonReviewTests.cs` covers both facings, adjacent transition ticks, stored velocity, pose markers, repeated stops, placement, terrain and damage, platform survival, launch, hostile pool admission and projectile expiry. The existing reviewed sound fixture independently exercises generic entity exhaustion.
