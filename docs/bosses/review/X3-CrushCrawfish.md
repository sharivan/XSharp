# X3 Crush Crawfish body

Event `$54` on X3 SHA-1 `B226F7EC59283B05C1E276E2F433893F45027CAC` enters
`$03:D03D`. The [receiver study](../../parity/x3-saber-damage-source.json)
identifies row `$17` at `$06:E809`. The initializer at `$06:E42D` and the
body's overrides select group `$68`, clear HP and set contact damage to four.

## Reviewed updates

- `$03:D082..D1E1` gates the room and rematch. Facing is chosen before
  camera-relative placement (+192, -32). The descent moves three pixels
  before probing below camera Y + 152. The model accepts resolved floor and
  wall coordinates from the caller. Landing leaves the stored vertical speed
  intact. The horizontal routines do not integrate that component.
- The address at `$3F:8138` selects the timing table at `$3F:B659`.
  `$04:B967` selects a sequence and `$04:B94A` clocks it after the handler,
  including on selection. The controller encodes only the timings, pose
  numbers, markers and loop points for the nine body sequences it uses.
  Health fills every two updates. The transition to combat waits another
  two updates after the 32nd increment.
- `$03:D2BC..D438` selects the first dash immediately. The dash runs 29
  horizontal moves unless blocked or interrupted by a grab. The grab
  offsets come from `$06:EC6F..EC86`. The escape check at `$03:D695`
  counts updates with input in 30-update windows.
- `$03:D439..D552` alternates the claw and two-shot attack for player Y
  low byte below `$90`. Otherwise only HP below 16 consumes a random
  result. The input exposes this result and the body reports its use.
  The factories at `$03:D5F4..D694` request projectile `$24`. Claw
  release clears the attached bit even on allocation failure. No timeout
  or synthetic return is added. The caller supplies any return signal.
- `$03:D1EF..D2A2` handles a resolved weapon hit after the action. The
  two stagger branches at `$03:D553..D595` differ on timer expiry.
  `$03:D596` and `$02:E0BA..E0FA` start defeat and wait for an external
  effect. Final room bookkeeping stays with the host.

## Coverage and limits

`X3CrushCrawfishControlTests` checks the entry gates, marker boundaries,
stored speed and position, health pulses, dash timeout and wall, escape
threshold, claw allocation failure, volley cadence, low-health decision,
stagger and defeat handoff. These are source-derived model cases.

The caller supplies player state and overlap, accepted damage, collision,
slot availability and effect completion. The model does not implement
the child trajectories, shared weapon or player services, special status
modes, secondary effects or room callbacks. It has no factory, rendering,
sound playback, sprite mapping, save/load verification or live fight comparison.
