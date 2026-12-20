# Crush Crawfish projectile $24

Static review of the local X3 USA cartridge image, SHA-1
`B226F7EC59283B05C1E276E2F433893F45027CAC`. Addresses are LoROM CPU
addresses. Velocities below use positive Y down. The original integrates
X by addition and Y by subtraction at `$02:D78E`.

## Dispatch and setup

`$03:D664` initializes the free slot, copies the integer coordinates,
facing and art group, then links the owner at `$38`. `$08:A7CA` selects
the mode, with the active role dispatch at `$08:A7F6`. Construction of
`CrushCrawfishProjectileControl` consumes the script and velocity setup
for visible roles. The contact carrier needs the map on its first update.

| Role at `$37` | Factory | Active handler | Combat radii | Terrain inset |
| --- | --- | --- | --- | --- |
| 0, claw | `$03:D5F4` | `$08:A803` | 22 × 18 | 3 |
| 2, volley | `$03:D61A` | `$08:A8DD` | 8 × 8 | 4 |
| 4, unused | `$03:D62E` | `$08:A9E1` | — | — |
| 6, reverse dash | `$03:D642` | `$08:A9E5` | 18 × 18 | 3 |

Role 4 jumps directly to slot clear at `$02:D933`. No body caller has
been identified. The descriptors are at `$06:EF74/EF88/EF7E`.
See [terrain](Terrain.md) for the flat-tile probe rules.

## Claw

- `$08:A81E` reads the windup height saved at `$03:D449`. A player Y
  low byte below 128 selects the diagonal throw at (±722, −722) subpixels
  per update. The other throw travels (±1024, 0). Both double entries
  in `$06:E18E`. The same X3 vector table and aim routine are shared with
  Blast Hornet.
- `$08:A883` counts each outward integration, including the first contact.
  The corrected position survives. Any terrain flag reverses both speed
  components. `$08:A8B7` decrements the counter before moving back, so
  a count of one signals attachment to the owner without another move.
- Group `$68` uses `$3F:B659`. Horizontal script 8 cycles poses 8, 9,
  10, 9 at five ticks each and returns on script 7, pose 10. Diagonal
  script 10 cycles 11, 12, 13, 12 and returns on script 9, pose 13.
- The claw has four HP and deals four contact damage. `$04:CB74`
  polls weapons before `$04:CB31` tests the player. Row `$0D` at
  `$06:E667` has only blocked and zero responses. Neither destroys the claw.

## Volley

`$08:A8F4` sets horizontal speed ±4 and script 16, cycling poses
26–28 every three ticks. The overlap tests at `$08:A92A/A970`
precede movement. `$08:AA89` starts upward travel at the first wall.
Floor and ceiling contacts send the shot up and down, respectively.
Every flagged update counts once. After eight, the next update still
moves with the old speed before `$04:D308` selects a doubled vector
towards the player. Aimed flight uses the previous visibility flag
before the common `$02:D636` refresh.

Overlap stops movement. The following update places the child 14 pixels
below the player's integer coordinates with speed −1. Each subsequent
`$02:D6F8` adds 64 subpixels of downward acceleration before integration.
While the low byte of child Y is below `$A8`, movement copies integer
coordinates back to the player with the 14-pixel offset removed.
Reaching the threshold releases without writing another player position.
The host's capture reservation protects the player during this sequence.

## Horizontal carrier

`$08:A9EE` starts at the player with speed 4 opposite the body's facing.
Decrementing the previous X low byte forces the initial right-side probe,
even for leftward motion. A wall already there can trigger damage without
a carry. Otherwise `$08:AA1F` moves horizontally and copies the proposed
integer coordinates to the player **before** terrain corrects the carrier.
A wall releases the player and requests a single six-point hit.
Both carries preserve the player's subpixel remainder.

## Validation boundary

`X3CrushCrawfishProjectileControlTests` covers the four launch vectors,
script timing, both return paths, eight contacts, delayed culling, carry
boundaries, slot clearing and snapshot restoration. Cases derive from
the code and synthetic flat tiles. Owner removal and unavailable-player
cleanup are host safeguards. The model exposes requests to the host
for weapon interaction, player ownership and damage. It does not emulate
the original global allocation order, the owner's unused low-bit child
count or special-mode cleanup effects. Live encounter timing and rendering
require separate validation.
