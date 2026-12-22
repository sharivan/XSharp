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

## Receiver and contact order

- $06:E2A7 assigns the body 5 HP, contact 2 and receiver 03. $04:EB3E
  gives the rotor 12 HP, no player contact and the same damage row.
  Each stores its own previous submission. The body scans weapons at
  $07:99DE and skips $07:99EA player contact on a lethal hit. The rotor
  checks the 64-pixel window before $04:EBB0 and submits at $04:EBBC.
- The two mode 0A entries ($07:99C6 and $04:EB83) call $02:DDF6.
  A surviving drill target skips 16 updates with Tornado Fang selected
  or 17 on the ordinary countdown. The body still copies its position.
- $07:9B5E requests selectors 8,8,9,9 for weapon defeat. $04:EBD2
  requests 8,9 for the rotor. $3F:864B and $3F:8650 hold existing poses
  25 and 26. The next dispatch releases the record without rolling a drop.
  With native slots the run limit enters 04/02 (blast alone) and a missed
  body submission enters 04/04 (release alone).
- At $04:EC85 an arc requires its owner outside mode 04 and the last owner
  submission flag. After the 64-pixel test it can hit the player even on
  the seventh projection, using its own prior submission. $04:ED33 uses
  +3A for the pose, then doubles +0B into an eight-bit index. Variants
  80 and 81 read $06:D157 and $06:D159, giving $06:D15F (32 by 12)
  and $06:D173 (24 by 24, vertically flipped). Changing the pose leaves
  this geometry intact. Ordinary arcs use $06:D17D (24 by 12).

X3EarthCommanderReviewTests covers slot order, two damage receivers,
range boundaries, drill recovery, last projection and a complete rotation.
The X3/04 level smoke uses placement 18 and two X3 Buster shots. It
checks the body, rotor, fragment poses and release in both slot modes.
Terrain, special attack linkage and whole-scene frame parity remain open.
