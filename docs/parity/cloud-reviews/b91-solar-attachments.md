# B91 · Sole Solar's missing stem and charge in X2

The first missing draw request occurs on **visit 2** at Wire Sponge marker 11.
At rest the body has a lower bound of Y=912 exclusive. A second request
extends to Y=968. On the compiled controller path only the body pose runs.
The frame metadata already has separate entries for the stem and charge.

## What each visit submits

The [original allocation and clipping tests](../native-sole-solar/README.md)
track the two links and the stage resource keys. The new control projects
the six CPU lists in order through the X2 OBJ assembler. Count the camera
crossing before visit 0. Keep the player 64 pixels left or right of
(1032,904), at Y=840. Set dim light before visit 151 and bright light
before 250. The camera stays at (904,792). One run per side gives the
same counts below.

| Owner | List | First through last visit | Requests per run | Anchor |
|---|---|---|---:|---|
| Charge $1838 | $0740 | 143–151 | 9 | Body origin |
| Body $0D18 | $0780 | 1–304 | 304 | X=1032, Y=840–904 |
| Stem $1818 | $07C0 | 2–304 | 303 | Body Y + 32 |

Stem pose 35 resolves to $0D:EEC6. The eight 8×8 objects have a combined
bounding rectangle [−3,+5) × [0,+64) **from the body origin**. The body
covers [−24,+8) vertically. Thus the two bounds share eight rows and the
stem extends 56 rows past the lower bound of the body at every height.
The upper stop gives stem Y=[840,904), the lower stop [904,968).
The stem contributes 2,424 OBJ placements per run.

With no HUD prefix, the first stem ordinal moves from 9 on visit 2 to
20 on 142, 23 on 143 and 29 on 151. The charge uses poses 36, 37 and 38
for three, four and two visits respectively. Facing affects body and
charge, leaving the stem unchanged. On 143, 145, 147 and 149 the body
switches to palette 0. Both attachments keep palette 6. All seven marker
controls project eight stem parts on visit 2. Stage sets 0 and 1 select
palette 6, set 5 selects palette 4. Each uses page 1. Marker 86 reserves
$1838 for the stem because the preceding row occupies $1818.

A separate lethal fork fires after 142. The last body request on 153
still has the stem and charge. On 154 charge pose 39 and stem pose 35
remain, then stem pose 44 persists on 155–157. Its anchor first moves
from Y=872 to 873 on 157. Releasing the two attachments together with
the body would lose these requests.

## Compiled comparison

The private `b278f85d` build excludes `X3GravityWellLightTests.cs`
(CS0103). The control checks PE/PDB identities and source digests, then
uses the existing `CommonEnemyIntegrationTests` in-memory fixture.
Translate its origin by (+932,+804). Step only `SoleSolar` and the fixture
clock. Across 610 sampled states the origin, body frame and facing follow
the native sequence in both directions. The entity count stays at three
with one sprite using the Sole Solar sheet. That sprite stays visible and
selects body frames 0–10. Every projected body and auxiliary bound matches
the corresponding rectangle in the compiled 55-frame metadata after
mirroring. Frames 35 and 44 both have size 8×64 and origin (3,32).

Inspect reservation on visit 1 and independent frame selection from
visit 2, including the second link on 142. The 312 additional requests
per direction each select a frame different from the active body frame.
These are actor and assembly controls. They leave transparency, terrain
occlusion, actual HUD reservation, scanline overflow and presentation
delay open. The light schedule and targets are controlled inputs.

Run from the XSharp root with the pinned X2 USA image in
`XSHARP_TEST_ROM_X2` and the local test output in `XSHARP_TEST_B2_BUILD`.

```sh
python tools/parity/test_x2_solar_attachments.py
python tools/parity/test_x2_solar_attachments_managed.py
```
