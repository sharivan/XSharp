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

Engine terrain resolution, projectile allocation pressure, weapon-specific
damage, special hit effects, debris, drop selection, and exact collision or
draw ordering are adapters or remain unverified. Failure to allocate the
rotor leaves flight active. No runtime or whole-scene parity claim.
