# X1 Sea Attacker contact at the descriptor change and during swimming

The stage 01 route starts at the camera admission of Launch Octopus marker 14 at $85:8618, with player (1760,656), camera (1632,537) and random seed $1234. The ROM executes the original movement and actor code. Each row below uses the last Right visit, followed by neutral input. Marker 14 reserves slots $0E68 and $0EA8 together. The comparison follows the lower body at $0EA8 through its first entry to $84:9D07.

| Right through | Player (X, Y) | Last visit | Body (X, Y) | Integer ΔX | ROM contact | XSharp contact | Unequal rows |
| ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| 33 | 1803.65625, 649 | 147 | 1815, 632 | 12 | 1 | 1 | 0 / 93 |
| 34 | 1805.125, 648 | 146 | 1819, 632 | 14 | 1 | 0 | 1 / 92 |
| 35 | 1806.59375, 648 | 146 | 1819, 632 | 13 | 1 | 1 | 0 / 92 |

On the middle route integer X is 1819 against 1805. The spherical body has radius 8, the player 6. The subtraction at $84:9CAB keeps carry on equality. The vertical gap also passes. The engine's Entity.IntersectsHitboxes rounds the two origins down before using Box.IsOverlaping. Its default intervals exclude the opposite endpoint.

Both records first store $CB24 into +$20 at $82:A1F7 on visit 55. Previous visibility is zero, so the comparison starts at 56. At visit 84, $82:A27D stores $CB29 before $84:9B1F reads the changed descriptor during that same update. On 124 the second facing test selects left. Movement begins on 125 at four pixels per visit.

## Artificial position controls

These independent branches start at the same pending slot. The player is placed on one side before initialization. The chosen actor runs through visit 56 for the tall body or 84 for the sphere. Only the contact sample varies the target relative to the body. For each side and corner, use one pixel inside, exact equality, then one outside. Counts below include all eight directions in each triplet.

| Body | Facing | ROM accepted (inside / equal / outside) | XSharp accepted | Changed contacts |
| --- | --- | ---: | ---: | ---: |
| tall | left | 8 / 8 / 0 | 8 / 0 / 0 | 8 |
| tall | right | 8 / 8 / 0 | 8 / 0 / 0 | 8 |
| sphere | left | 8 / 8 / 0 | 8 / 0 / 0 | 8 |
| sphere | right | 8 / 8 / 0 | 8 / 0 / 0 | 8 |

In pixel units the tall body uses center (+2,−4) facing left and (−2,−4) facing right with radii (7,19). The sphere uses (0,0) and (8,8). The player descriptor $86:A552 uses (0,−1) and (6,14). The controls retain player fraction 32/256. They do not require changing a native descriptor or seeding an enemy pointer.

## Measurement limits

The original right-edge scanner is run for this column alone. Its earlier camera history, object set 1 metadata, stock player state and window limits are initial conditions. The scheduler runs a bounded player movement path, terrain, actor and camera passes. No later positions are written on these routes. The three targets have settled by the first actor call. The foreground comes from the approved stage 01 image. Tests also cover the four other markers and the separate rising effect.

The .NET 9 fixture initializes a real SeaAttacker in the integration host. It supplies the stationary player and measured camera, advances UpdateController and calls Entity.CheckTouching, checking its result against IntersectsHitboxes. The first sample carries −1 to exclude contact before the native visibility gate opens. The comparison covers the predicate. Scene admission, spatial partition filtering, the complete engine update order, actual damage and invulnerability are outside it.

Both CSV files use the header in `native.csv`. The first field identifies the case. Positions and speeds use 1/256 pixel with rightward VX and upward speed positive. For an edge test the visit column counts trials in nested X and Y order −1, 0, +1 with the center omitted. `comparison.json` identifies the measured code, hit visits and differences by field. Set `XSHARP_TEST_ROM_X1` for a native replay. A fresh managed run also needs .NET 9.

```sh
python -B tools/parity/native_sea_attacker_contact.py
python -B tools/parity/native_sea_attacker_contact.py --compare-managed
python -B -m unittest discover -s tools/parity -p test_native_sea_attacker_contact.py
```
