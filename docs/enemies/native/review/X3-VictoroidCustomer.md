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
* $04:FC67 checks terrain before $04:CB31 and only reaches the weapon
  pass after both checks return zero. Player damage at $04:CD6A and
  vehicle damage at $04:CE8F return one for accepted contact. The engine
  uses the attacker's successful damage callback. A refused hit leaves
  the grenade active. With original slots, $04:FC45 requests the small
  explosion and releases the record on the next update. $04:D6E0 requests
  cue 23 even if the effect cannot allocate. The unlimited host keeps
  immediate impact removal. `X3VictoroidCombatTests` checks a boundary
  reached only after movement, both contact outcomes and effect timing.

$07:D7DA allocates projectile 0E variant 4. The receiver protects the body
in both modes, using one of eight records with `--original-object-slots`.
It is an invisible receiver with 10 HP, receiver index 02 and bounds at
$06:D2A9. The body keeps contact damage and skips its own weapon scan while
armored. $04:FCD5 starts 96 destruction updates. $04:FD18 clears the body
variant and dispatcher, and the receiver frees its record one pass later.
If the initial allocation fails, the host keeps the body damageable without
an auxiliary receiver. The original stale pointer case is unverified.

$07:D723 only requests sound 42 on success. $07:D61F consumes even a failed
launch. $04:FC22 checks the grenade at its pre-motion position against both
the 32-pixel draw margin and the 64-pixel live margin.
`X3CarrierVictoroidSlotTests` covers failed launches, retained fractions,
the next port, the two margins and armor loss.

The focused tests cover release markers, both facings, alternating launch
ports, the special shot latch, recovery, the first flight update, apex
and terrain contact. They are source-derived tests without a movie comparison.
Player +2F at `$0A07` is approximated from the engine's jump, ascent,
fall and hurt states (`$04:A702`, `$04:9D92`, `$04:D081`). Uncommon player states,
simultaneous contacts, palette changes, fragment trajectories
and full-scene parity remain open.

$04:FC67 uses receiver 0D ($06:E667). Columns 8, 12, 21 and 30 decimal
do nothing. The other 34 return 80 hex and reflect the shot. No native
entry debits grenade HP. `X3VictoroidCombatTests` checks all 38 responses.

$04:FCDE requests a burst every eight global updates at offsets
(-8, -16) plus independent draws masked with 11 hex. A separate sound
draw occurs every 16 updates. Before decrement, remaining counts 80, 48
and 16 request selector 1B, frame 30 of the existing sheet ($3F:94CD).
`X3CarrierVictoroidSlotTests` checks the fragment counts on all three
boundaries, twelve bursts in 96 updates and the delayed slot release.
