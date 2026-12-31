# B424. Cap Sigma's shield on the ground and in the air

The shoulder, helmet and firing arm are part of Cap's body assembly.
Both records use OBJ priority 2. The body ($5E) stays on selector 6
and palette 4. The shield ($2C, subtype 0) uses palette 5. Its slot
at $1318 visits the preceding body pose before the boss changes pose.
$04:E663 selects both a position and a list. The offset table starts
at $06:F15F and the selector table at $06:F187.

The shield wins overlaps on selector 4. Selector 8 sends it behind
the body. The game previously changed the selector without moving
the existing draw entry, so the shield covered the helmet and arm
through both firing postures. The updated order changes only on the
selector transition. When the shield returns to the projectile list
it precedes the flames on higher slots. Its initial hidden visit also
counts toward the first four visits of image 41. Image 42 starts on
the fifth visit.

## Evidence

The [CPU and display test](../../../tools/parity/test_x3_cap_shield_order.py)
uses the private US revision. The fixed-camera route preserves the
opening allocation. The body-only opening omits the projectile sweep,
so this check separately advances the missing 565 shield visits from
opening visits 5 through 569 with the idle owner held fixed. This
establishes the shield's initial image without supplying a pose.
The regular projectile and boss dispatchers then run together. X
stays at x=1856 until visit 660, when x=1984 selects the other side
for the second jump.

| Combat visit | Facing | Shield offset | Selector | Shared opaque positions | Winner |
| ---: | --- | --- | ---: | ---: | --- |
| 64 | Left | −20, 0 | 4 | 32 | Shield |
| 65 | Left | −4, −4 | 8 | 404 | Body |
| 72 | Left | −3, −4 | 8 | 410 | Body |
| 323 | Left | −7, −17 | 8 | 438 | Body |
| 485 | Right | +3, −4 | 8 | 410 | Body |
| 736 | Right | +7, −17 | 8 | 438 | Body |

The [package fixture](../../../XSharp.Tests/DopplerSigmaShieldTests.cs)
enters the chamber through the hatch with both slot policies. For
each policy, [39 samples](b424-cap-shield.json) compare positions,
facing, images, list order and a 256×224 indexed projection of the two
actual draws. These include 11,615 overlapping positions and the turn
at visits 413–415. The firing arm follows the body in the turn, while
the shield changes direction one visit later. On visits 390 and 803
the shield returns to list 4 alongside airborne projectiles. The
limited pool additionally checks their relative order.

The independent [paired capture](b195-kaiser-display.md) covers
displays 4610 through 4648 of the left-facing ground attack.
All 11,108 overlap positions agree with the physical OAM winner,
CGRAM word and native 256×224 RGB output. The preceding command is
the producer in each case. The 15 samples in common between the CPU
projection and this window agree. The airborne and right-facing
checks use the controlled CPU and package. No full-room RGB or
Direct3D result is inferred.

Run `python -B tools/parity/test_x3_cap_shield_order.py --write` to
regenerate the receipt with the local game supplied. Verify without
`--write`. Set `XSHARP_TEST_KAISER_LIVE` to the existing paired
capture root for the physical check. Run `DopplerSigmaLayerTests`
with the prepared stage and object banks.
