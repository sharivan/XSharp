# X2 · Sole Solar support and submission order

The two Wire Sponge reports have separate causes. The body already
selected the correct opening poses. Its support response was absent
and no one reserved the two effects that share its sprite sheet.

## B92 · Landing, tracking and release

In the original open-body fall, the turret at (1032,904) faces right
and rises to Y=840 by visit 81. Supply X at (1035,780) on 82, then
follow the neutral fall into the actor update. Before the fix the
compiled controller applied a contact hit on visit 97. At the right
edge of the supporting interval the player instead went through the
turret. Disabling the damage alone still missed the lift.

| Visit | Input Y | Corrected Y | Player HP |
| ---: | ---: | ---: | ---: |
| 96 | 806.25 | 806.25 | 16 |
| 97 | 810 | 810 | 16 |
| 98 | 814 | 812 | 16 |
| 99 | 812 | 811 | 16 |
| 100 | 811 | 811 | 16 |

The active phases call $07:B3AE before their movement. It sets the
crush guard, then $08:CC7F resolves the body at (X−1,Y−3) facing right
or (X+1,Y−3) facing left. The radii are 11 and 13. The right-facing
top includes X=1014 through 1048. The adjacent columns miss. A side
push stops at six pixels. The underside can push down without hurting
X. A top contact remains a floor for the following player update.

While occupied, $07:B311 alternates the direction of travel. The
lower test permits one step below the base. The upper test blocks
movement at base−64. Each reversal consumes a stationary update.
$07:B3B7 transfers only the integer displacement after the correction.
The half-speed case retains the rider's own subpixels. With no rider,
tracking follows the target again. The active weather selects the rate,
while the attack keeps the strength sampled at opening.

A continuous rider in bright light follows 42 one-pixel steps on
143–184. The beam still launches on 206, at (1040,877) with damage 5.
The [support tests](../../../XSharp.Tests/X2SoleSolarSupportTests.cs)
translate the room by (−932,−804). They check the pre-actor inputs,
lift, release, half speed, contacts, HP writes and beam.

## B91 · Stem and charge

$07:AEAF reserves a stem before the first wake check. $07:AF90
requests a second small record at the end of opening. Each retries
if allocation fails. $07:B357 overwrites only the whole position
words. The two records keep their own fractions. Both initialize
on the small-effects pass without a draw and clip independently
at $00:D859 on subsequent passes.

| Request | List | Queue | Anchor | Facing |
| --- | --- | ---: | --- | --- |
| Charge | $0740 | 0 | body | latched at opening |
| Body | $0780 | 2 | body | tracks at wake and opening |
| Stem | $07C0 | 4 | body + (0,32) | fixed |

The earlier list wins a sprite overlap. The stem selects pose 35,
whose eight objects extend 56 pixels below the body. The charge
cycles through 36–43. Only the body flashes on odd logic visits
during active charging. The sampled palette is 6 for sets 0 and 1
and 4 for set 5. At the stem anchor there is no collision.

With dim light from 151 and bright light again on 250, both facings
and both allocation modes issue 303 stem and nine charge requests
over 304 body visits. The charge remains visible on the dim transition.
It clears on the following retraction. Ordinary charge overflow clears
it immediately. After a lethal hit, $07:B225 replaces the stem selector
with pose 44 on the next visit, while releasing the charge. The first
downward step follows two stationary visits. A normal removal releases
both attachments directly.

The [cycle comparison](../../../XSharp.Tests/X2SoleSolarAttachmentTests.cs)
and [slot tests](../../../XSharp.Tests/X2SoleSolarLinkTests.cs) use the
engine's after-camera controller pass. The [CPU tests](../../../tools/parity/test_x2_sole_solar_contact.py)
exercise the original support, reversal, link allocation and coordinate
writes with the authorized X2 image. See the [defeat sequence](x2-sole-solar-descent.md)
for the five fragments, slot reuse and final item draw. These controls
do not verify every field of the stage, full scanline contention,
terrain occlusion or the displayed image.
