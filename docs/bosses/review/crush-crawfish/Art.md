# Crush Crawfish OBJ art

The supplied X3 USA image has SHA-1
`B226F7EC59283B05C1E276E2F433893F45027CAC`. Addresses and values prefixed
with a dollar sign are hexadecimal. Pose and selector numbers are decimal.

## Shared atlas

Event $54 at $06:E42D selects assembly $68 and graphics $5F. At $03:D664
projectile $24 inherits the assembly, tile offset and facing/palette bits.
The claw factory at $03:D5F4 also copies the parent's transfer table at
+$31. Both actors therefore use the same 39 frame origins from $0D:A4B4.
The atlas keeps the assembly order, including entries unused by the scripts.

The recipe groups are catalog selections. Animation timing comes from
$3F:B659. The claw uses selectors 7–10 (poses 8–13) and the volley uses
selector 16 (poses 26–28). Selector 6 leaves the body without a claw
(pose 25). Selectors 12 and 13 choose the two stagger poses 17 and 38.
The recipe's centered half-extents 34 and 24 describe the body at $06:EC65.
The projectile controller supplies its own contact rectangles.

## Static uploads and colors

Stage 06 load $0A at $08:8CF7 and stage $0C load $09 at $08:9068 begin
with `5F 00 10 FE 00 40`. Palette index $FE resolves through $86:827E to
$86:85AA. The first row begins at $8C:EB48. Every piece selects relative
row zero, with color zero transparent. The body initializes +$11 and +$38
to $29 at $03:D0FD.

The descriptor at $06:F90D points to $22:E10E. The compressed stream
occupies $10A1 bytes and expands to $14E0 bytes, or 167 tiles.
$08:DB88 gives the layout `40 64 FF 40 66 FF 40 68 FF 40 6A FF 40 6C FF 12 EE`.
With the stage's $1000 offset, the first five transfers populate $40–$DF.
The final transfer requests $120 bytes but only $E0 belong to this resource.
The extractor keeps indices $E0–$E6 and rejects references to $E7 and $E8.
This exception is limited to the reviewed final record for this graphics ID
and pose table. No pose references either undefined tile.

## Dynamic uploads

$03:D121 stores $F128 at +$31. The draw and clock paths at $03:D141 and
$03:D26B lead to $04:BCA2. Each word at $05:F128 + 2 × pose selects a
relative upload list. The four active lists copy consecutive source bytes
to VRAM words $7000, $7100, $7200 and $7300.

| Offset | First source | Bytes in final row | Poses |
| --- | --- | --- | --- |
| $4E | $2F:B820 | $1A0 | 1, 2, 8, 9, 14, 19, 20 |
| $66 | $2F:BFC0 | $200 | 10, 11, 13, 15, 16, 21, 22, 24 |
| $7E | $2F:C7C0 | $1E0 | 3, 12, 23 |
| $96 | $2F:CFA0 | $A0 | 0, 4–7, 17 |
| $AE | No upload | — | 18, 25–38 |

Pose 37 at $10:CB4A is the only entry without an upload that references
dynamic indices. Its 64 parts include all 45 parts of pose 17, with the same
coordinates, flags and tile numbers. The exporter reconstructs the retained
indices $22–$34 from pose 17's list. This is an inference for an unscripted
composite. None of the 21 animation selectors at $3F:B659 requests it.
All other poses are resolved independently from the static page and their
own transfer lists. The unloaded-tile diagnostic in the manifest describes
the initial packet before dynamic composition.

## Reproduction and checks

Run from this directory with fresh output directories and the same source
for both commands.

```text
EnemyExtractor --rom <supplied-X3> --ids 54 --all-palettes --output <packets>
EnemyExtractor --rom <supplied-X3> --packets <packets> --recipe runtime-art.json --output <output>
```

With `XSHARP_TEST_ROM_X3` set, `X3DynamicSpriteTilesTests` regenerates the
embedded PNG and JSON and checks 160 distinct tile indices. Concatenating
each pose's distinct tiles in ascending order, 64 unpacked color indices
per tile, yields 81,088 bytes with SHA-256
`122039C04A09AD9FEBEB481A5BF76CFAFBB8466F96B724C8CDC0465728E3D6AA`.
This covers source composition. Simultaneous in-game transfers, sprite
priority and frame-by-frame display remain unverified.
