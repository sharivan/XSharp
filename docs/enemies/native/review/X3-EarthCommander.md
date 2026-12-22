# X3 Earth Commander, event 06

Static review used the local X3 revision identified in conversion-progress.json
(SHA-1 `B226F7EC59283B05C1E276E2F433893F45027CAC`) and the existing
projectile-source.json entry for projectile 04.

- $07:995D through $07:9AE6 initialize the body, move before testing the
  asymmetric 48-pixel hover bounds, and use the player window [-64,64) at
  the lower turn. The sweep consumes the previous velocity before selecting
  its next signed 8.8 vector from $06:E20E. Each step includes a countdown
  from six and a separate zero tick. The descending half ends in braking,
  a 40-count wait and an upward acceleration.
- $07:9CB4 creates projectile 03. Its handler at $04:EB26 keeps a separate
  12-HP rotor above the body, with no contact damage. $07:9C44 detects the
  lost rotor, increases contact damage, starts the second pair and selects
  animation 2. $07:9AE7 through $07:9B5D govern falling, a run toward the
  player, wall reversal, height limits and an 80-count run timeout.
- $07:9BC9 and $07:9CF1 through $07:9D64 attempt two allocations, then
  request Common 13 even on rejection. First regular pair on tick 9, then
  every 24 updates. Projectile 04 at $04:EC0A follows the owner's projected
  position ($04:ED4F). Regular arcs expire on tick seven or on rotor loss.
  Rotating arcs switch selectors after five ticks and every six thereafter.
  Assembly 09 selectors 0 through 7 at $3F:85B8 use existing sheet indices.
- X3EarthCommanderReviewTests covers the initial movement and animation,
  both sides of the turn gate, the first sweep vector change, mirrored arcs,
  sound order and cadence, rotor loss, landing, timeout and owner cleanup.
  ReviewedNativeSoundTests additionally exercises rejected allocation.

## Shared projectile slots

With original slots enabled, the rotor and arcs compete for the same eight
records at $1318 as other enemy projectiles. $07:9CB4 and $07:9D19 call
$02:D8DE independently. A pair can therefore emit only its mirrored member.
The first pass initializes without submitting. $07:9BE3 copies integer
coordinates every flying tick and leaves the rotor fractions intact.
$04:ED4F instead projects both full fixed-point coordinates for an arc.

The rotor uses the 32-pixel submission boundary inside the 64-pixel
range check. Failed submission or owner loss leads to silent release.
Lethal damage keeps the record occupied during the first death pass
($04:EBD2, blast and sound 23), then releases it on the second. The
body sees mode 4 before that release and can request its rotating pair
while the old rotor still consumes a slot. The damage extractor reads
receiver 03 at $06:E583. Column 08 dispatches $04:D00E without direct
damage. Its attack linkage remains outside the ordinary HP calculation.

$04:ECB0 sets mode 4 on pass seven or after flight ends but returns to
$04:EC7E for the last projection and submission. The next pass frees
the record. $04:ECDA seeds the opposite facing, so rotating arcs flip
horizontally on their first active update and track later turns. Only
variant 81 also flips vertically. The tests cover zero through three
free records, retained fractions, contact gating, opposite facing,
expiry, damage selection and both rotor removal paths.

No stale pointer is followed when the initial rotor request fails.
The managed body keeps flying. The original leaves +3C untouched in
this case, so the effect of earlier occupants remains unverified.
The owner submission check for arcs uses the camera window as an
approximation. Rotating collision geometry, special attack linkage,
debris, terrain, drops and exact live ordering still require review.
No whole-scene parity claim.
