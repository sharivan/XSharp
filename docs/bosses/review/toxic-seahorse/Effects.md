## Hostile acid impact effects and actor adapter

The adapter uses `ToxicSeahorseProjectileControl` for `$23` subtypes 0/2/4.
A newborn completes the initialization dispatch only. Later dispatches use
controller priority −1 before the boss. The owner remains alive during explosion,
allowing `$39:A61C` and `$39:A95F` to execute in sequence. The shared
`$04:D6E0` death effect requests cue `$23` even if no visual slot is available.
Player and vehicle contact is checked after movement, including the final floor
update for droplets. The paired orbs only retire on successful contact. XSharp
delivers the player weapon hit through `Enemy` with the original weapon column
captured before notification can change it. The simulation receives the accepted
HP difference separately to retain custom and cross-game damage amounts.

Small effects dispatch after the camera via `$00:DB07`. The `$1818` pool has
40 records of 32 bytes in the native-slot configuration. The effect actor reserves
the record and imports its fractional position when that mode is active.

- `$39:A9AD` preselects group `$93` script 4. `$00:F600` dispatches through
  `$02:F263` to `$02:F2CE`. It checks the old marker before advancing. The
  first update follows allocation in the same effect pass. Script `$3F:B8CD`
  therefore exposes 7, 7, 8, 8, 8, 9 and retires on the next check. The
  `$BB` floor form is vertically flipped at Y+5. The `$3B` ceiling form uses Y−4.
- `$39:AA37` consumes one draw for every successful spray allocation. The
  upward speed is `256 + (draw & 255)` subpixels. `$06:D912` chooses group
  `$17`, script 0. Its initialization takes one update. `$02:F35B` tests the
  previous marker, then advances and moves without gravity. `$3F:A98E`
  reaches that marker after 24 movements. This controller preserves lifetime,
  motion and RNG. The group needs a separate atlas before the spray is visible.
- `$39:A986` and `$39:A992` issue four `$2B/00` fragments. `$02:FD2B`
  consumes two draws at first dispatch using `$06:DAE6/DAF6`. `$02:FD95`
  tests the 64-pixel culling window before adding downward gravity 48 and
  moving. Visibility alternates by slot parity with a 32-pixel margin.
  Frozen and normal fragments retain distinct effect kinds. The alternate
  palette for frozen fragments remains to be mapped.

The tests cover script timing, orientation, RNG order, fraction-preserving
motion, save continuation, receiver damage and source tables. Native slot
residue in the projectile pool, ordering of droplets allocated during the
projectile pass, spray Y scratch word `$0002`, cross-module effect pressure
and exact presentation still require an independent comparison.
