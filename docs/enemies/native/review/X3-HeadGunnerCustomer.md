# X3 Head Gunner Custom

Event 18 with the high placement bit set selects `HeadGunnerCustomer`. The local
USA revision (SHA-1 `B226F7EC59283B05C1E276E2F433893F45027CAC`) shares
`$07:C43F` with the standard gunner. The custom branch adds 6 HP and 2 contact
damage at `$07:C480`. Both use the horizontal fire path at `$07:C64B`.
The custom placement always sets +38. Before Blast Hornet the standard
placement sets the same flag and shares the reinforced attack cycle.
Both reinforced paths load the [same red palette](X3-HeadGunner.md#placement-reinforcement-and-colors)
for the body, shots and debris. All nine fixed `$80` placements are in
Doppler I and ignore the Maverick-stage override.

After the second pose the custom controller enters the volley at `$07:C606`.
The first expiration follows 144 eligible updates, then the counter reloads
to 48. Three expirations select pose 6 and fire. The fourth restores the
three-round counter and returns to the main attack with 64 ticks remaining.

## Ballistic launch

`$07:C6A5..C716` selects enemy projectile 0B, ballistic variant, with a muzzle
four pixels toward the facing direction and twenty pixels above the body
(`$06:C0C3`). The routine complements the integer muzzle-to-target subtraction
and shifts left three times. Its signed 16-bit result selects whether to add or
subtract the vertical difference. Even a target at the muzzle takes the negative
branch before height correction. A successful allocation requests sound 42.

The projectile dispatch word at `$80:F8EE` leads through `$80:F970` to
`$04:F62B`. The shared projectile starts ballistic flight at five pixels upward,
then applies gravity of 90/256 pixel per update before integration (`$02:D6F8`).
Selector 8 at `$3F:962E` cycles through frames 21, 26, 27 and 28.

## Coverage and limits

`X3HeadGunnerCustomerReviewTests.cs` checks a full facing-target attack cycle,
the three emissions and recovery interval, both muzzle directions, signed
arithmetic boundaries, height correction, spawn velocity, initial pose and cue.
The [shared gunner review](X3-HeadGunner.md) covers projectile slots,
effect 10, the ceiling mask, defeat and drops. The tests include a full
projectile pool with a free smoke slot and the inverse case. Live encounter
timing, simultaneous collision order and whole-scene parity remain open.
