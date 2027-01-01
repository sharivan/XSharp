# X1 Slide Cannon

Static review used the local X1 USA ROM matching SHA-1 `449A00631208FBCC8D58209E66D0D488674B7FB1`, packet `x1/3f-object-3f`, and the SlideCannon record in `docs/enemies/native/projectile-source.json`.

## Body and platform

- The owner routine at `$82:FE74–FF16` allocates two records. Relative to the gun, the platform is 16 pixels below and 16 pixels toward the firing direction. A direct gun placement creates that sibling at spawn. Destruction leaves its patrol intact.
- `$87:B216–B3D6` sets six HP, two contact damage, and a fixed facing from the low placement byte. The gun uses the common weapon row at `$86:EF7D` and the centered half-extents 13 by 9 at `$86:D1C1`. The center tile disables incoming shots through `$84:90A0` and `$84:9B43`.
- Both roles wait 90 updates, then decrement 69 before each slide step for 68 pixels of travel. Three flashing updates precede each stop. The gun requests a laser on alternate stops, starting with the first. At the firing end, selector 2 in assembly 69 (`$AF:D12B`) reaches its last marker after 18 animation advances. Checking that marker on the following update and waiting 63 more matches the platform's 82-update dwell. The other dwell lasts 30 updates. Stored velocity reverses only at the end of a dwell. Facing never reverses.
- Both existing sprite sheets contain assembly frames 0 through 9. The controllers select the existing Original sequence by frame index. Unloaded tile padding and visual timing still need live confirmation.

## Projectile and limits

`$87:B3D7–B441` requests hostile projectile 13, selector 3, at horizontal offset 23 and speed 2 in the fixed facing direction. The successful allocation queues command 33. `$83:A652` initializes a 96-update counter and expires before the 96th move. The adapter uses the existing 16 by 8 EnemyShot art (frame 6) and the optional eight-slot hostile pool. The independent contact box uses the five bytes `00 00 05 05 00` at `$86:D1C6`, centered with half extents of five pixels.

## Camera placements in stage 07

The [owner review](../../../parity/native-code/x1/x1-event-1e.md) covers the eight type 2 records in column 1536. The exporter preserves their order as `logic_slide_cannon_spawner` with editable `FacesRight`. Each event owns one type 2 slot. The regular pool attempts the base first, then the gun. Each failed attempt still consumes its turn and stops the regular loop for that update. A separate small child retries until success, including when the regular pool is full.

The marker retires outside X [-64, 320) or Y [-64, 288) relative to the camera. Its linked children check for a live owner after their own update. The gun may be destroyed separately from the platform. Reentering the column starts a fresh placement. The linked $38 child now masks the right-facing gun and platform where the tower wall covers pose 9. See [B325](../../../parity/cloud-reviews/prioridades-2027-01-01.md). Drops, exact rider behavior and comparisons of the complete scene remain open.

`X1SlideCannonReviewTests.cs` covers both facings, adjacent transition ticks, stored velocity, pose markers, repeated stops, placement, terrain and damage, platform survival, launch, hostile pool admission and projectile expiry. The existing reviewed sound fixture independently exercises generic entity exhaustion.

`X1SlideCannonOwnerTests.cs` covers admission failures, retained fractions, the independent latch and exact camera boundaries. The muted `--x1-slide-cannon` smoke case exercises all eight packaged rows in both allocation modes. In the first encounter it compares the opaque rest pixels presented by DX9 against the wall mask and the emerging poses with the scattered transfer applied, checks the launch and repeats 174 updates after a snapshot. This protects the current presentation against regressions. The atlas metadata still lists unresolved contextual tiles.
