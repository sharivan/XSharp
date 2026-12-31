# B447 · Charged fire after the playable Zero handoff

## What the dispatcher selected

The US X3 code reads the active character in $09D8+$B6. The input held
for a single charge enters the ordinary shot allocator at $04:A407.
The first and second stored attacks use distinct tables at $04:9C90 and
$04:9CBC. The following visits use the release as zero and a fresh attack
edge on visit 8 for the pairs.

| Held visits | Release state | First projectile | Buffered projectile |
| ---: | --- | --- | --- |
| 25 | +$59 = $02 | $0201, t0 | none |
| 85 | +$59 = $08 | $0203, t0 | none |
| 152 | +$02 = $4A, +$8E = $0101 | $0201, t7 | $0203, t24 |
| 211 | +$02 = $4A, +$8E = $0202 | $0203, t7 | $0203, t24 |

The identifier includes +$0B. Zero’s first stored shot uses tile offset
8 and selector 0. The follow-up uses tile offset 0 and selector 4. Effect
$34 stays on selector 2. The $04:9C31/$04:9C51 slide and kick interruptions
resolve size before allocation. Both use selector 0 at $04:A54A.

$01:8BA0 looks up Zero's gun in $39:9161/$39:91D9. The ordinary standing
muzzle is (±27,+1). On the first stored release image $54 places the
shot at (±8,−8). Image $55 moves it to x = ±29. A half charge adds
three to its prior y on each of the next three visits. A full charge
follows the muzzle y directly. The follow-up uses (±34,+3). Launches
preserve the selected weapon slot's fraction.

## Graphics and host

The host formerly created X's four-part orb for Zero's first stored
attack and selected X's ordinary gun positions and sheets elsewhere.
Before the change all nine packaged checks failed. For example, at
(2656,1191) a right-facing ordinary full charge started at (2670,1187)
instead of (2683,1192).

The state machine now uses the $4D and $4E scripts, including short
preparation, flight, impact and reflection. Effect $34 still selects
$9E. Its four one-tile cells match $4E images 12–15 and read the tiles
uploaded by the first full-charge frame. The projectile palette comes
from $0C:B5A0. All 15 foreground colors differ from X's $0C:A460.
The optional package contains 28 cells. It is produced by the X3 actor
build and validated against an independently assembled bank digest.
Only the verified control tables and checksums are versioned.
A separate build omitted ZeroBuster while retaining ZeroBlade and the
Intro actors. It entered Zero and rendered both launches over 31 visits
using the existing sheets. Accurate Zero artwork requires the new bank.

## Verification

- [CPU study](../../../tools/parity/test_x3_zero_buster.py) and
  [receipt](b447-zero-buster.json). The controlled runs cover 120 muzzle
  indices in each direction, four interrupted requests, 20 trajectories
  and 536 shot visits. The engine checks all 240 muzzle outcomes against
  the CPU digest. The checks hold a stationary player on flat
  support. The contact variants supply a receiver result at the end
  of visit 9. They do not measure receiver behavior.
- The 56 directional projections cover 16,686 opaque pixels at the
  original pivot. Each cell checks both tile offsets. These are indexed
  object projections, independent of the display backend.
- The stage fixture finishes the opening flight, hands the actual player
  to Zero through the scene-owner API on flat terrain and issues the
  shot buttons. It isolates the firing path from the route to Mac.
- To reproduce, set the private X3 source and run
  `python -B tools/parity/test_x3_zero_buster.py` and
  `python -B tools/parity/extract_x3_buster.py --rom "$XSHARP_TEST_ROM_X3" --check`.
  Only `--write` on the first command refreshes the CPU receipt.
