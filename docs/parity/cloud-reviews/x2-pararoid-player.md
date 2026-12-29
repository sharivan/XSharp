# X2 · Player contact while the S-38 armor is attached

The protected body can damage X while it reflects player weapons.
The two paths share a gate at $01:C323. Both stay closed during the
attachment and defeat. At $01:C69B the high bit in the pose flags
finishes assembly. The routine clears +$33, sets the descriptor to
$06:C33E and the contact strength to 4, then clears the weapon row.

| State | Descriptor | +$26 | +$28 | +$33 |
|---|---|---:|---:|---:|
| Large parasite | $06:C320 | 2 | 3 | 1 |
| First small pose | $06:C320 | 2 | 3 | 2 |
| Protected body | $06:C33E | 4 | 0 | 0 |

In a controlled approach to the first room these transitions occurred
on visits 1438, 1776 and 1788 from reset. The measurements use
BizHawk, BSNES v115+, normal speed, no frame skipping and muted output.
The other active receivers have strength 2. The two decorative side
plates have no descriptor. A hit from the covered body takes four HP
from a standing player, or three with body armor. The earlier two-point
strength belongs to the unprotected parasite.

$01:C32D tests the weapon first. $01:C343 then runs the player check.
At $08:D758, a zero prior submission byte rejects contact. Clearing
only the high bit still allows it. Facing left, the box is centered
at (9, −14) and its radii are (8,25). With X's standing box, the
horizontal limit relative to the actor is −5 through +23 inclusive.
The vertical limit is −52 through +26.

The original control `tools/parity/test_x2_pararoid_body_contact.py`
runs the attachment transition and the calls to both scanners. It
checks the neighboring flags, both facing directions, both armor
states and 48 samples on and around the four edges. The managed
controls live in `X2PararoidBodyTests.cs`. These checks do not cover
every possible collision with another part on the same visit.
