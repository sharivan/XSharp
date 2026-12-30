# X2 · Sole Solar projectile reservations

The [two-plant study](../native-solar-slots/README.md) separates the stem
and charge effects from the enemy projectile bank. Repeating the controlled
pair with all eight projectile headers occupied still produced four launches
in the host. Two free slots also produced all four launches. With space for
all four, the projectile bank remained free and neither kind reported a
reservation or slot order.

The [managed tests](../../../XSharp.Tests/X2SoleSolarShotSlotTests.cs)
admit the two original placement variants through the X2 enemy allocator.
They hold the launched shots while advancing the plants and their effects,
matching the allocation controls in
[test_x2_solar_slots.py](../../../tools/parity/test_x2_solar_slots.py).

| Free effects | Free projectiles | First plant | Accepted requests in order |
| ---: | ---: | --- | --- |
| 4 | 0 | Seeker | None |
| 4 | 1 | Seeker | Beam 206 |
| 4 | 2 | Seeker | Beam 206, seeker 212 |
| 4 | 3 | Seeker | Beam 206, seekers 212 and 232 |
| 4 | 4 or 7 | Seeker | Beam 206, seekers 212, 232 and 252 |
| 3 | 7 | Seeker | Seekers 212 and 232, beam 249, seeker 252 |
| 3 | 7 | Beam | Beam 206, seeker 255 |

## Allocation and release

Both paths request the first free 64-byte record at `$1318` through
`$14D8`. A failed `$07:B05D` request still starts beam recovery. A
failed `$07:B12A` request reduces the remaining burst to one and the
next end marker closes it. Neither failure posts a launch sound. The
movie inventory now reports dispatch 7 or 8, the actual reservation
and the projectile bank. The two kinds run in address order.

The launcher writes only the integer position words. The beam retains
the slot fractions before and after spawn for the four measured indices
1, 2, 4 and 7 with fraction pairs `41/D6`, `00/00` and `FF/FF` in hex.
The emitter's `BA/6F` does not replace them. The seeker path also
preserves fractions, as in the [counterfire checks](../../../tools/parity/test_x2_solar_flight.py).

Five outstanding seekers close the burst even when the earlier beam's
slot is free. The counter lives at the reserved body address. A new
plant clears it at `$07:AE4A`. Releasing an old projectile then decrements
the replacement byte from zero to 255 at `$02:D91B`. A managed reference
to the former body missed this case. Without a reserved body the host
continues to count its linked seekers.

The [routine notes](../native-code/x2/x2-actor-sole-solar.md) also
distinguish player damage from the response to Magnet Mine. The beam
clears the response at `$04:CE41`. The seeker clears its temporary
row-three response on ordinary return at `$02:D909`. Assigning the
shots to the native bank without this distinction moved each by five
horizontal and three vertical pixels on the next weapon pass.

These controls stop at reservation, ordinary response, and explicit
retirement. The [flight study](../native-solar-flight/README.md)
covers contact timing, display and natural expiry independently.
Neither test establishes uninterrupted movie parity.
