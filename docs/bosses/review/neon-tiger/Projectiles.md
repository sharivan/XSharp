# Hostile slot $25

The local X3 USA image has SHA-1 `B226F7EC59283B05C1E276E2F433893F45027CAC`.
The stage adapter owns the boss reference and initializes each child from
one successful allocation. The same controller can run without the host.

## Dispatch and ownership

- `$13:E401..E492` claims a 64-byte slot via `$02:D8DE`. It installs type
  `$25`, copies the integer origin, assembly number plus one, facing and
  palette attributes, and saves the parent's address in `+$38`. Rays use
  the offsets at `$06:ECC7`. The parent owns launch cues and consumes the
  opportunity even if no slot is free.
- The hostile pass runs before the body pass. The adapter uses priority −1
  and lets the engine defer a new spawn to the next update. `$08:AAB6`
  dispatches to initialization, active work or removal. Initialization
  ends before movement, contact or drawing. Entering removal spends one
  more update in the pool until `$08:AB97` clears the slot via `$02:D933`.
- `$04:CB31` tests the player or a mounted vehicle. The adapter runs one
  explicit hit pass, with the weapon and automatic touching passes disabled.
  The two forms set receiver `+$28` to 2. The defensive shield scan skips
  claws via bit `$40` of the slot flags.

## Rays

At `$08:AAD9` a ray receives health and contact damage 2, collision
record `$06:EF9A`, assembly `$7A` script 1, and twice the signed components
from `$06:E18E + 4 × angle`. The controller inverts Y for engine coordinates.
The probe at `$08:AB44` retires a ray on defeat before moving. Otherwise
`$02:D78E` applies both velocity registers. The `$02:D636` visibility check
then accepts integer screen coordinates in [−32,288) × [−32,256).
An accepted ray offers contact and advances the script via `$04:B94A`.
The script cycles through poses 0, 1 and 2 for two updates each, with
the first age consumed by the first successful movement. A failed check
enters retirement without advancing the animation.

## Claws

`$08:AB07` installs health and contact damage 8 and selects the ground or
air rectangle from `$06:EFA4` or `$06:EFAE`. `$08:AB64` copies only the
low bytes of the parent's integer coordinates. The original page and
allocation direction survive. Marker `$40` temporarily sets `+$0E` to
`$81` for player contact, then clears it before drawing. The body supplies
the visible art. The first clear marker after contact starts retirement.
A clear marker before the active interval leaves the slot waiting.

## Regression scope

`X3NeonTigerProjectileTests` checks the 32 ROM velocity pairs with
`XSHARP_TEST_ROM_X3`, the four viewport boundaries and adjacent positions,
pose cadence, both save formats and owner defeat. The two claw cases drive
the live charge controller. The contact windows in body script ages are
[6,16) for ground and [3,15) for air. The air case crosses a page boundary.
These tests exercise controller state. Exact OAM priority, overlapping
slot order and complete original encounter parity need separate evidence.
