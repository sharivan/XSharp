# Toxic Seahorse body controller

The optional X3 module binds event `$57` for the stage encounter.
See the [host checks and limits](toxic-seahorse/README.md). Its data comes from the supplied USA revision
with SHA-1 `B226F7EC59283B05C1E276E2F433893F45027CAC`.

| Source span | Bytes | SHA-256 |
| --- | ---: | --- |
| `$13:E493..EA66` | 1492 | `4184C12713E35236F2F006B215EF17A44EBDDBB577F75BCB4E801347DA74C8BA` |
| `$3F:B75F..B890` | 306 | `170E0FAFAC0BDFFC657C7F3EBE341E1E536A10B463D45F514629A76A806FCA67` |

## Dispatch and inputs

- `$13:E4D1..E594` checks the room and waits before initializing. The host supplies
  `Rematch` when `$1FAE == $0C`, `RematchSlot` from `$1FE0`, `Cleared` from
  bit 6 of `$1FBC` and `RoomBusy` from nonzero `$09DA`. `EntryReady` combines
  zero `$0040` with bit 2 set in `$0A03`. The common initializer at `$02:E15C`
  uses the record at `$06:E43C`. The body then clears HP, sets contact damage
  to 2 and faces X before replacing its integer position with camera + (200, −32).
- `$13:E595..E640` advances 3 pixels down each update, probing terrain only
  below camera Y + 152. The landing pause checks zero before decrement.
  Animation 22's end marker opens the health sequence. Each two-update beat
  adds one HP up to 32, then the next beat hands off to combat.
- `$13:E641..E788` processes the action before the accepted hit and animation
  after both. Horizontal jump velocity is four times the signed integer X
  difference in units of 1/256 pixel. The launch stores 7 pixels per update
  upward. `$02:D6F8` subtracts 64 subpixels before movement. Supply
  `Contact` and optional `ResolvedOrigin` for the post-movement `$04:C0F7`
  result. A floor bit takes precedence over either wall bit.
- The host provides successive low bytes from `$04:BE35` through the random
  callback. The landing decision reuses a masked zero to request one more jump.
  Nonzero rolls select the single attack at 16 HP or above, the pair below.
  At recovery expiry bit 4 controls whether the liquid roll is made. Full
  health also reaches this roll. A failed liquid roll draws again for jumps.
- `$13:E89F..E959` and `$13:E9DC..EA66` issue projectile `$23` requests.
  The single shot uses the body's integer position. The pair uses a facing
  offset of 32 and a Y offset of −38. `FreeProjectiles` reports capacity at
  the allocation point. Zero slots suppress both requests, one slot retains
  only the first. The paired cue still fires. The host owns slot fractions,
  links, projectile simulation and removal.
- `$13:E789..E89E` requests palette targets and polls every fourth update.
  `PaletteComplete` reports a clear carry from `$02:E016`, which checks whether
  all channels were already equal before adjustment. The controller changes
  receiver and contact damage, hides the body one page down and replaces
  the X low byte using `$06:ECEA` on return.
- `AcceptedDamage` and `WeaponColumn` represent an already resolved weapon
  contact. `$13:E64E..E6AD` and `$13:E95A..E990` distinguish ordinary flash,
  stagger columns 13, 22 and 33, and defeat. The airborne stagger handler
  clears velocity on entry and waits for floor correction. The next
  update starts the 50-update grounded countdown before a single jump.
  Mode 4 emits a defeat
  handoff once and leaves the shared defeat sequence to the host.

## Validation boundaries

The movement, script and decision tests in `X3ToxicSeahorseControlTests`
use explicit terrain, random, hit and palette inputs. They include partial
allocation, marker edges, HP thresholds and a midair serialization round trip.
A static comparison checked all 16 translated selectors against the supplied
script table, including 63 frame visits and the relative loop destinations.
Animation timing follows `$04:B967` and `$04:B94A`. Pose IDs are script
metadata. The [stage 04 integration](toxic-seahorse/README.md) maps poses to
tiles, binds the palette and spawns the child actors. Timing across systems,
remaining shared hit modes, defeat choreography and whole-scene parity
remain open.
