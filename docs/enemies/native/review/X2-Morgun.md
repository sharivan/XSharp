# Morgun (X2, event 1F)

Static review of the supplied USA revision and the existing Morgun animation packet.

- Walk dispatch at `$02:BC28` chooses `$00:D957` or `$00:D974`. Both add eight to the initial native vertical speed of −512 before moving. With engine Y increasing downward, the first three vertical displacements are 504, 496 and 488 subpixels. The old subtraction yielded 520 on the first update.
- The last preparation update at `$02:BB1D` samples whole pixel coordinates through `$08:DD6A`. The existing integer selector and an actor-local fold of the reachable `$06:B04F` octants feed Morgun's remap at `$06:C899`. At an offset of (80, −50), sector 6 selects code 7 while trigonometric rounding selected 5 and code 3.
- `$02:BBAD` flips the facing bit before signing the horizontal offsets at `$06:C891`. A left-facing body launches to its right at (+11, −25) and (+15, +1). A right-facing body mirrors both X offsets. Projectile 0E uses the motion table at `$06:F324` in `$15:FA1F`.

The `X2Morgun` cases in `CommonEnemyIntegrationTests` cover both walk directions, script advancement, integer aim boundaries, aim retention across target movement and the first two releases. The firing fixture enters the final preparation update directly. Terrain contact order, later release behavior, native projectile slots, culling and complete scene parity remain unverified.
