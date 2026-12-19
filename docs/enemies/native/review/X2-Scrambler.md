# X2 Scrambler

Event 0A, packet `x2/0a-scrambler`, X2 USA SHA-1 `637079014421563283CDED6AEAA0604597B2E33C`. This is a static controller review using the supplied source and assembly frames.

## Evidence

- `$02:B192..B284` initializes one HP and one contact damage, limits ordinary admissions to three, and retries the small-object allocation. Nonzero placement data bypasses admission. The body waits for the preceding draw check at `$00:D859` before rising past the saved player Y minus 64.
- `$02:B288..B43B` and `$02:B558..B5CF` drive the oscillation, opening, dive, contact-dependent spin, closing and drift. Group 06 at `$2F:A8AB` supplies the markers. The opening marker starts the attack before the frame timer expires. A successful contact adds two complete spin cycles. One draw at `$02:B3E6` selects both drift direction and wait.
- `$04:81C1..8331` selects a ballistic vector using the angle table at `$06:B332`. The controller computes Q13 sine/cosine pairs with truncation, checked against all 65 angle entries used by the search. The dive starts at the sampled position. Subsequent updates add 64 subpixels of upward acceleration before movement. The two extended damage zones and common terrain probes come from `$06:C175..C192`.
- `$07:F647..F6C8` runs object 08. Assembly frames 12 through 16 belong to this harmless spinning attachment. It follows integer body coordinates, retains its own fractions and accelerates upward after release. There is no horizontal projectile call in the reviewed controller.
- `$02:B43C..B4C2`, `$01:F068` and `$06:EB38` request five small debris objects on destruction. Camera eviction skips debris. The body uses the engine explosion and pickup path.

## Coverage and limits

`X2ScramblerReviewTests` covers the profile, admission flag, allocation retry, visibility and rise boundaries, solid ceiling, opening and launch updates, aim and tether boundaries, both recovery paths, contact geometry, rotor release and debris selection. A companion test in the existing engine fixture checks spawning, absence of enemy shots and destruction.

The adapter counts admitted ordinary Scramblers instead of sharing the original global count with other actor types. Terrain resolution handles solid blocks. Slope and special terrain behavior, weapon tables beyond the Crystal Hunter row, native drop selection, fragment vertical flip, exact removal order, historical save-state compatibility and scene playback remain unverified. Engine damage acceptance is inferred from player health loss. No full parity claim.
