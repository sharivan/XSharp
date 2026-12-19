# X3 Gravity Beetle body, event $59

Static source review used the supplied USA revision
`B226F7EC59283B05C1E276E2F433893F45027CAC`, the catalog and the existing
X3 receiver study. The event dispatch reaches `$13:F239`. The initializer
at `$06:E446` selects assembly $5B and graphics $59. The body overrides
initial health to zero, contact damage to three and saves receiver $14.

## Update contract

* Start with the event origin after room admission. At `$13:F2D5..F345`,
  $0040 must be clear and the player grounded. Facing is sampled before the
  camera-relative placement (+208, -32). `$13:F35D..F3E9` waits eight ticks,
  descends three pixels per update, and probes only below camera Y + 152.
  A grounded probe starts twenty wait updates. The next update selects
  script 13. After its terminal marker the health counter pulses every two
  ticks, releasing the player on the first pulse already at 32.
* `$04:B967` and `$04:B94A` read the script table at `$3F:B288` via
  `$3F:8111`. The initial placement returns directly after script selection.
  Subsequent updates read the current marker before advancing the script.
  The controller keeps pose numbers, durations and release markers only.
* `$13:F4B2..F5CA` defers the jump while player state $74 requests a wait.
  The jump applies gravity before motion through `$02:D6F8`. The launch
  speed is four pixels upward or six with the field active. Acceleration
  drops from 64 to 32 subpixels on the first downward step. Landing rechecks
  the decision count on script zero before selecting the next attack.
* `$13:F868` maps the low two random bits to counts 1, 1, 2, 3. Keep
  `RandomSeed` synchronized with the host's $09D6 state. The draw at
  `$13:F56E` precedes the field check. A zero roll or an active field
  selects the dash. Otherwise the signed health comparison and the low
  X byte in [80, 176) gate the field. The remaining branch draws again
  for one or two throws. `$04:BE35` updates the shared seed on every draw.
* `$13:F5CB..F743` and `$13:F87C..F978` issue projectile $22 requests.
  The horizontal and vertical offsets use `$06:ED22..ED2D`. The second
  release requires a cleared marker. Failed allocations consume their
  markers and the field latch still sets. A dash wall hit takes priority
  over player contact. The dash consumes an effect RNG draw every fourth
  global frame. The host supplies the frame counter and palette completion.
* The host resolves weapon contacts and supplies the effective hit result.
  `$13:F3F7..F493` and `$13:F744..F789` handle the reaction after the
  action, including weapon IDs $0B, $14 and $1C, receiver recovery and
  defeat handoff. `$02:DF64` restores the saved receiver when recovery
  expires. Terrain input supplies post-motion flags and optional corrected
  origin from the host's equivalent of `$04:C0F7`.

## Scope and coverage

`X3GravityBeetleControlTests` covers entry and fill boundaries, player wait,
jump reversal, wall response, repeated decisions, RNG state, low X and health
thresholds, both release directions, failed allocation, field activation,
dash contact priority, recovery and the defeat signal.

The controller is unregistered. Room selection and rematch setup, sweeps,
child simulation and field lifetime, damage resolution, palette effects,
audio, rendering and the defeat sequence are outside this controller.
Save/load continuation and live frame parity have not been verified.
