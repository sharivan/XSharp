# X3 Victoroid Customer

The reviewed event is X3 USA 1E, variant 1, from `x3/1e-victoroid` at
`$07:D41D` (SHA-1 `B226F7EC59283B05C1E276E2F433893F45027CAC`).
The existing roster selects the variant. The shared Victoroid controller
owns the first three volleys, facing, horizontal projectile and recovery.

* `$07:D6DC` selects four grenade releases after the normal volleys.
  `$07:D614..D667` consumes one on each flag-1 marker of script 18
  (`$3F:94B2`). On the first three recoveries the 16-update timer starts
  on the end marker. An airborne player can trigger one upper shot per
  interval. The fourth release immediately selects idle 0F for 48 updates.
* `$07:D723` reads the remaining count before decrement. The offsets at
  `$06:C133` alternate between 2 and 14 pixels towards the target, 26 up.
  Horizontal velocity in subpixels is eight times the integer X distance
  from the body. The muzzle offset does not enter the calculation.
* Projectile 0E's grenade branch at `$04:FB56` selects script 1A (frame 29)
  and the bounds at `$06:D295`. It launches four pixels up per update.
  `$04:FC67` calls `$02:D7C2` before terrain and contact tests, so the
  first displacement is 3.75 pixels up. The grenade has no item drop.

The focused tests cover release markers, both facings, alternating launch
ports, the special shot latch, recovery, the first flight update, apex
and terrain contact. They are source-derived tests without a movie comparison.
Player +2F at `$0A07` is approximated from the engine's jump, ascent,
fall and hurt states (`$04:A702`, `$04:9D92`, `$04:D081`). The native
melee helper, uncommon player states, exact collision order, weapon
receiver 0D damage, projectile allocation pressure and death effect
timing remain outside this review.
