# Tunnel Rhino contact review

The supplied X3 image has SHA-1 `B226F7EC59283B05C1E276E2F433893F45027CAC`.
`X3TunnelRhinoContactTests` checks the geometry and response rules. With
`XSHARP_TEST_ROM_X3` set, it also reads the descriptors, all three receiver rows,
weakness comparisons and call sites from that revision.

## Hit and terrain rectangles

| Object | Descriptor | Center | Half size | Contact damage |
| --- | --- | --- | --- | --- |
| Body | `$06:EC87` | (0, −3) | 30 × 26 | 3, rising to 5 during rush |
| Line and spread 1 | `$06:EFC2` | (0, 0) | 12 × 8 | 4 |
| Spread 2 and 3 | `$06:EFB8` | (0, 0) | 8 × 8 | 4 |
| Carry | `$06:EFCC` | (0, 0) | 8 × 16 | None |

Each pair of five-byte records has the same bounds. The last terrain byte
affects probes. The overlap test at `$04:CC5C` requires both descriptors,
drops the fractional positions and includes shared edges.

## Rush, carry and impact restraint

1. At `$3F:E97C` the boss advances horizontally, requests a periodic effect
   and checks the player slot `$09D8` directly. Each overlap attempts a carry
   allocation at `$3F:EBE1`, copying the player's integer coordinates. There
   is no explicit busy, invulnerability or already-carrying check here. The
   wall correction at `$3F:E997` can trigger impact on the same update.
2. The carry branch at `$08:ACED` bypasses the damaging projectile passes.
   After initialization it applies gravity and terrain correction. Ground
   contact retires it before any player write, including at a wall. Otherwise
   a wall clears horizontal speed and the corrected integer X/Y words replace
   `$09DD` and `$09E0`. Fraction bytes are untouched. Landing and owner defeat
   bypass the drill-count decrement. Carry itself issues no capture or
   release command.
3. Both impact waits use `$3F:EB66` while the countdown is nonzero. Player
   state `$12` sets the body latch and requests restraint through `$04:D1CA`,
   which requires positive player HP. Once latched, grounding clears it and
   requests release. Expiry also clears the latch. The unlatched fight path
   at `$3F:EB88` checks for a remaining state `$1E`. The release routine
   `$04:D1EF` acts only in that state. The player flag at `$0A7D` bit 4
   selects a separate command path in both routines.

## Damage order

The fight action runs before `$04:CB74`. Weapon columns `$0C` and `$15`
terminate the scan. Column `$12` skips one slot when object byte `+$2F` is
set. At `$04:CEDC`, offsets relative to `$06:E4A5` select body row `$18`,
flash row `$01` or rush and drill row `$0D`. Zero still records an impact.
`$80` takes the alternate response without subtracting HP. Only the ordinary
row can debit HP. The comparisons at `$3F:E838` select stagger for columns
`$07`, `$10`, `$18` and `$21`.

At `$3F:E7A7..E7C5`, a surviving boss attempts player contact even after
taking damage, unless player state is `$74` or `$0A43` is nonzero. The common
`$04:CB31` routine applies visibility, player and vehicle checks separately.

The geometry and receiver tests do not establish live weapon slot ordering,
player state mapping or audio parity. In particular, the source requests
`$34` on ordinary punch columns `$19/$1A` before the HP check, then `$20` on
the nonlethal path even for a zero response. The `$04:CFEC` reflection
path omits `$2A` for column `$12`.
