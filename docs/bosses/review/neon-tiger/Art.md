# Neon Tiger OBJ art

The supplied X3 USA image has SHA-1
`B226F7EC59283B05C1E276E2F433893F45027CAC`. Dollar signs mark hexadecimal
values. Counts, selector numbers and pose numbers are decimal.

## Body and ray geometry

Event $56 at $06:E437 selects assembly $79, graphics $26. The body has 46
poses in assembly order at $0D:AA87. Its unflipped pose faces left. The
factory at $13:E461 increments the assembly ID and retains the tile offset
for projectile $25. Assembly $7A at $0D:AB11 has six poses. Script 1
at $3F:BDAA displays poses 0, 1 and 2, two updates each. Claws use the
body's drawing. The contact slot skips animation setup at $08:AB07,
then the branch at $08:AB64 temporarily sets visibility for collision
and clears it again before returning.

The recipe groups name broad categories for extraction. The host selects
poses by script and age. The centered body and ray rectangles use the
first descriptors at $06:ECA1 and $06:EF9A respectively. The claw
rectangles are separate from the atlas.

## Graphics transfers

Stage 08 load 9 at $08:8E45 and stage $0C load $0B at $08:9076 start
with `26 00 10 22 01 40`. The descriptor at $06:F7F0 points to $1F:AA4E.
The compressed stream uses $1075 bytes and expands to $1600 bytes.
$08:DA63 gives the layout `40 64 FF 40 66 FF 40 68 FF 40 6A FF 40 6C FF 20 EE`.
After adding $1000, the six uploads cover VRAM words $7400 through $7EFF.
All nine distinct ray tile indices fall in this static range. Subtract
$40 from each index when reading the decompressed resource directly.

$13:DD7A stores $F23C at +$31. The drawing path at $13:DDA0 invokes
$04:BCA2. Indexing $05:F23C by twice the body pose gives three transfer
lists. Each copies data to $7000, $7100, $7200 and $7300 in order.
This supplies the missing tiles flagged by the original packet diagnostic
in both manifests. The body combines these transfers with the static
range for each pose independently.

| List offset | First source | Transfer lengths | Body poses |
| --- | --- | --- | --- |
| $5C | $3B:A3C0 | $200, $200, $100, $100 | 0–3, 5, 6, 13, 16–19, 38, 42 |
| $74 | $3B:A9C0 | $200, $200, $1E0, $1E0 | 4, 7, 8, 11, 12, 37, 43–45 |
| $8C | $3B:B180 | $200, $200, $200, $1E0 | 9, 10, 14, 15, 20–36, 39–41 |

## Colors

$13:DD56 sets +$11 and +$38 to $29. The descriptor for palette $0122 at
$86:85FF loads 32 words from $8C:EC08. The first 16 colors belong to the
body in OBJ row 4. At $13:E478 the child combines the parent's two fields
and adds two to select row 5, starting at $8C:EC28. Both PNGs use the
initial body row during indexing. The renderer binds the ray palette at
draw time. Color zero stays transparent.

$13:E3BF looks up +$36 modulo four in the two tables at $06:EC91 and
$06:EC99 and calls $01:804A for offsets $C0 and $E0. The latter writes
row 7 after the row 6 upload, including when $0122 supplied two rows.

| Charge | Row 6 descriptor | Row 6 source | Row 7 descriptor |
| --- | --- | --- | --- |
| 0 | $0122 | $8C:EC08 | $0124 |
| 1 | $0124 | $8C:EC48 | $0122 |
| 2 | $0126 | $8C:EC68 | $0122 |
| 3 | $0128 | $8C:EC88 | $0122 |

At $13:E109, bit 1 of $09CB selects row 6 when set and row 4 when
clear. Entry resets the charge counter without calling the loader. The
first ten updates therefore depend on the existing row 6 contents. The
calls at $13:E106 reload levels 1–3. Level 4 restores row 4 at $13:E10D.
Recovery ($13:E26A and $13:E26F) and recoil ($13:E369) call the loader
without calling the alternating-row selector.

## Reproduction

Run from this directory with fresh packet and output directories.

```text
EnemyExtractor --rom <supplied-X3> --ids 56 --all-palettes --output <packets>
EnemyExtractor --rom <supplied-X3> --packets <packets> --recipe runtime-art.json --output <output>
```

Set `XSHARP_TEST_ROM_X3` to run `X3DynamicSpriteTilesTests` against the
source. The tests regenerate both PNGs and both manifests and compare
the poses to independently decoded SHA-256 references. For each pose
in order, append 64 unpacked color indices per distinct tile in ascending
tile order. The body uses 223 distinct OBJ indices across 201,600 bytes.
The ray assembly uses nine across 576 bytes. These checks cover static
composition. Display priority and live animation timing still need
comparison with consecutive reference frames.
