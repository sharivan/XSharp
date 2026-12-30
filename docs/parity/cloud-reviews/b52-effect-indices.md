# B52 · Which explosion poses can change color?

**Use burst pose 5 as the first check.** All 208 opaque points use
indices that differ between the ordinary OBJ 2 row and its defeat
replacement. A smoke puff or a burst on pose 11 or 13 gives no such
test. Their occupied indices have the same colors under both rows.

## X2 and X3 USA

The ordinary and replacement addresses below are SNES bus addresses.
Index 0 is transparent. The tested rows differ on opaque indices 2–6
in X2 and 2–6 plus 12 in X3. None of these poses uses 12.

| Game | Ordinary | Defeat | Group $08 program | Group $17 program | Resource 10 |
|---|---|---|---|---|---|
| X2 | $05:B220 | $05:B9A0 | $2F:A982 | $2F:C69B | $06:FA33 |
| X3 | $0C:B0E0 | $0C:B760 | $3F:8598 | $3F:A98E | $06:F764 |

The counts are the same for both releases. Each row measures one
isolated assembly after internal overlap, without clipping by the
screen or other objects. Pose numbers are decimal. Group $08
visits 5, 6, 5, 7, 8, 9, 10, 11 and 13. A pose can persist for
more than one update.

| Burst pose | Opaque points | Points changing color | What survives a row swap |
|---:|---:|---:|---|
| 5 | 208 | 208 | No opaque points keep the same color |
| 6 | 812 | 244 | Index 1 remains unchanged |
| 7 | 454 | 258 | Indices 1, 7, 13 and 14 remain unchanged |
| 8 | 620 | 336 | Same four indices |
| 9 | 622 | 318 | Same four indices |
| 10 | 606 | 178 | Same four indices |
| 11 | 312 | 0 | All use 7, 13 or 14 |
| 13 | 144 | 0 | All use 7, 13 or 14 |

Group $17 smoke poses 3, 4, 5, 6, 7 and 31 use 49, 83, 119, 116,
74 and 6 opaque points respectively. Their indices are drawn only
from 1, 13 and 14. Check the effect ID and pose before using color
to diagnose [the reported transition](../native-x3-defeat-priority/README.md).

## Control from the first Morph Moth miniboss

The [private B98 continuation](b99-moth-refill.md) provides a
separate comparison for X2. For all 293 observations from +938
through +1230, the 15 opaque CGRAM words at byte offset $142
match the **ordinary** row. Across 38 distinct VRAM states,
$D000..DFFF always matches the independently expanded resource.
This encounter does not demonstrate the replacement on a stage
boss. It is a useful control for effects that share the same
indexed tiles.

## Reproduction

Run `python tools/parity/test_native_defeat_ink.py` with
`XSHARP_TEST_ROM_X2` and `XSHARP_TEST_ROM_X3`. The optional
playback check also uses `XSHARP_TEST_X2_REFILL`. The test runs
the [native resource workers](../native-resource-streams/README.md)
on resource 10 and stages the $1000 bytes from $7F:0000 at the
common OBJ page in memory. For each script selection it projects
the assembly centered on (128,112), takes the first nontransparent
part at each point and counts its low four index bits. The isolated
priority is 2. This calculation tests the color lookup after object
selection. It does not establish that a particular point beats a
background, another object or a scanline limit during a boss fight.
